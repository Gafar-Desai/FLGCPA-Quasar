using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Profiling;
using Swashbuckle.AspNetCore.SwaggerUI;
using Vsky.Api.ApiErrors;
using Vsky.Api.Converter;
using Vsky.Api.Extensions;
using Vsky.Core.Configuration;
using Vsky.Core.Infrastructure;
using Vsky.Data;
using Vsky.Models;
using Vsky.Services.ClientIntakeService;
using Vsky.Services.Configuration;
using Vsky.Services.DropDowns;
using Vsky.Services.Logging;
using Vsky.Services.Messages;
using Vsky.Services.NEFLContactUs;
using Vsky.Services.Requests;
using Vsky.Services.Security;
using Vsky.Services.SEOTags;
using Vsky.Services.Users;
using Vsky.Services.Volunteer;
namespace Vsky.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // add services to the container
            var mvcBuilder = builder.Services.AddControllers(options =>
            {
                options.MaxModelValidationErrors = 50;
            });

            mvcBuilder.AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.Converters.Add(new CustomDateTimeConverter());
            });


            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) => new BadRequestObjectResult(new ValidationError(actionContext.ModelState));
            });


            // add fluent validation
            builder.Services.AddFluentValidationAutoValidation();

            // register all available validators from vsky assemblies
            var assemblies = mvcBuilder.PartManager.ApplicationParts
                .OfType<AssemblyPart>()
                .Where(part => part.Name.StartsWith("Vsky", StringComparison.InvariantCultureIgnoreCase))
                .Select(part => part.Assembly);

            builder.Services.AddValidatorsFromAssemblies(assemblies);

            // db context
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // configure the data protection system to persist keys to the specified directory
            var dataProtectionKeysFolder = new DirectoryInfo("App_Data/DataProtectionKeys");
            builder.Services.AddDataProtection().PersistKeysToFileSystem(dataProtectionKeysFolder);

            // add identity
            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredLength = 5;
                options.SignIn.RequireConfirmedAccount = true;
            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            // identity options
            builder.Services.Configure<IdentityOptions>(options =>
            {
                // password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;

                // lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 10;
                options.Lockout.AllowedForNewUsers = true;

                // user settings
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;

                // sign in
                options.SignIn.RequireConfirmedEmail = true;
            });

            // jwt token config
            var jwtTokenConfig = builder.Configuration.GetSection("JwtTokenConfig").Get<JwtTokenConfig>();
            builder.Services.AddSingleton(jwtTokenConfig);

            // add authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(cfg =>
            {
                cfg.RequireHttpsMetadata = false;
                cfg.SaveToken = true;
                cfg.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtTokenConfig.Issuer,
                    ValidAudience = jwtTokenConfig.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtTokenConfig.SecurityKey)),
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    NameClaimType = JwtRegisteredClaimNames.Sub
                };
                cfg.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async ctx =>
                    {
                        var user = (ApplicationUser)null;

                        if (ctx.SecurityToken is JwtSecurityToken accessToken)
                        {
                            var subClaim = ctx.Principal.FindFirst(ClaimTypes.NameIdentifier);
                            var roleClaim = ctx.Principal.FindFirst(ClaimTypes.Role);

                            if (subClaim != null && roleClaim != null)
                            {
                                var userManager = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();

                                if (userManager != null)
                                {
                                    user = await userManager.GetUserAsync(ctx.Principal);
                                }
                            }
                        }

                        if (user == null || !user.Active || user.Deleted)
                        {
                            ctx.Fail("No active user account found.");
                        }
                    },
                    OnAuthenticationFailed = async ctx =>
                    {
                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        ctx.Response.ContentType = "application/json";

                        var error = new AuthError(StatusCodes.Status401Unauthorized, "An error occurred processing your authentication.");
                        await System.Text.Json.JsonSerializer.SerializeAsync(ctx.Response.Body, error);
                        await ctx.Response.Body.FlushAsync();
                    }
                };
            });

            // mini profiler
            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddMiniProfiler(options =>
                {
                    options.RouteBasePath = "/profiler";
                    options.IgnoredPaths.Add("/swagger");
                    options.ResultsAuthorize = request => IsUserAuthorized(request);
                    options.ResultsListAuthorize = request => IsUserAuthorized(request);
                    options.ShouldProfile = request => ShouldProfile(request);
                    options.ColorScheme = ColorScheme.Dark;
                }).AddEntityFramework();
            }

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            builder.Services.AddResponseCompression();

            ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;

            // services
            builder.Services.AddScoped<IAppFileProvider, AppFileProvider>();
            builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            builder.Services.AddScoped<ILogger, DefaultLogger>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IWorkflowMessageService, WorkflowMessageService>();
            builder.Services.AddScoped<ISmtpBuilder, SmtpBuilder>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddScoped<IEmailAccountService, EmailAccountService>();
            builder.Services.AddScoped<ITokenizer, Tokenizer>();
            builder.Services.AddScoped<IMessageTokenProvider, MessageTokenProvider>();
            builder.Services.AddScoped<IEncryptionService, EncryptionService>();
            builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
            builder.Services.AddScoped<IDropDownService, DropDownService>();
            builder.Services.AddScoped<IContactUsService, ContactUsService>();
            builder.Services.AddScoped<ISEOTagService, SEOTagService>();
            builder.Services.AddScoped<IVolunteerService, VolunteerService>();
            builder.Services.AddScoped<IClientIntakeService, ClientIntakeService>();
            builder.Services.AddScoped<IRequestVerificationService, RequestVerificationService>();



            builder.Services.ConfigureCors();
            builder.Services.ConfigureIISIntegration();

            builder.Services.AddAutoMapper(typeof(Program).Assembly);

            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "Vsky Solutions", Version = "v1" }));
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Bridges Of NEFL 1.0 APIs",
                    Version = "v1"
                });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    //Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter your token in the text input below.\r\n\r\nExample: \"1safsfsdfdfd\"",
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                {
                    new OpenApiSecurityScheme {
                        Reference = new OpenApiReference {
                            Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
                });
            });

            // Mohit
            builder.Services.AddCors(options =>
            {
                // Specify allowed origins
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder.WithOrigins("https://uat.thebridgesofnefl.org", "https://thebridgesofnefl.vskyapplications.com", "http://localhost:9000", "https://www.thebridgesofnefl.org", "https://thebridgesofnefl.org")
                    .AllowAnyHeader()   // Allow any headers (for access to images)
                    .AllowAnyMethod()   // Allow any HTTP methods (GET, POST, etc.)
                    .AllowCredentials(); // Allow cookies and credentials if needed
                });
            });

            var app = builder.Build();

            // configure the http request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseMiniProfiler();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    var path = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
                    c.SwaggerEndpoint($"{path}/swagger/v1/swagger.json", "Meldep 3.2 v1");
                    c.DocExpansion(DocExpansion.None);
                });
            }
            else
            {
                app.MapGet("/", () => "Meldep 3.2");
            }

            // configure the http request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseResponseCompression();

            app.UseExceptionHandler(handler =>
            {
                handler.Run(async ctx =>
                {
                    var exception = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;

                    if (exception == null)
                    {
                        return;
                    }

                    var logId = string.Empty;

                    try
                    {
                        var logger = ctx.RequestServices.GetRequiredService<ILogger>();

                        logId = logger?.Error(exception.Message, exception);
                    }
                    finally
                    {
                        ctx.Response.ContentType = "application/json";
                        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;

                        var error = new AuthError(StatusCodes.Status401Unauthorized, $"An error occurred while processing your request. Reference id is {logId}");
                        await System.Text.Json.JsonSerializer.SerializeAsync(ctx.Response.Body, error);
                        await ctx.Response.Body.FlushAsync();
                    }
                });
            });

            //app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.All
            });

            app.UseCors("CorsPolicy");

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }

        public static bool IsUserAuthorized(HttpRequest request)
        {
            return request.HttpContext.User.Identity.IsAuthenticated;
        }

        public static bool ShouldProfile(HttpRequest request)
        {
            return request.HttpContext.User.Identity.IsAuthenticated;
        }
    }
}