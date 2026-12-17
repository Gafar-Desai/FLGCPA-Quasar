using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Vsky.Models;
using Vsky.Models.Entities;

namespace Vsky.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string, ApplicationUserClaim, ApplicationUserRole,
        ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

       
        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<Download> Downloads { get; set; }
        public virtual DbSet<DropDown> DropDowns { get; set; }
        public virtual DbSet<DropDownType> DropDownTypes { get; set; }
        public virtual DbSet<EmailAccount> EmailAccounts { get; set; }
        public virtual DbSet<Log> Logs { get; set; }
        public virtual DbSet<MessageTemplate> MessageTemplates { get; set; }
        public virtual DbSet<PermissionRecord> PermissionRecords { get; set; }
        public virtual DbSet<Picture> Pictures { get; set; }
        public virtual DbSet<PictureBinary> PictureBinaries { get; set; }
        public virtual DbSet<QueuedEmail> QueuedEmails { get; set; }
        public virtual DbSet<Setting> Settings { get; set; }
        public virtual DbSet<StateProvince> StateProvinces { get; set; }
        public virtual DbSet<Address> Address { get; set; }
        public virtual DbSet<ContactUs> FSContactUs { get; set; }
        public virtual DbSet<SEOTag> SEOTags { get; set; }
        public virtual DbSet<ClientIntake> ClientIntakes { get; set; }
        public virtual DbSet<Volunteers> Volunteers { get; set; }
        public DbSet<GalleryImage> GalleryImages { get; set; }
        public DbSet<Presentation> Presentation { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<RequestVerification> RequestVerifications { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<TimeLog> TimeLog { get; set; }
        public DbSet<ClientNote> ClientNotes { get; set; }
        public DbSet<TrainingProgress> TrainingProgress { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>(b =>
            {
                b.HasMany(e => e.Claims).WithOne(e => e.User).HasForeignKey(uc => uc.UserId).IsRequired();
                b.HasMany(e => e.Logins).WithOne(e => e.User).HasForeignKey(ul => ul.UserId).IsRequired();
                b.HasMany(e => e.Tokens).WithOne(e => e.User).HasForeignKey(ut => ut.UserId).IsRequired();
                b.HasMany(e => e.UserRoles).WithOne(e => e.User).HasForeignKey(ur => ur.UserId).IsRequired();
            });

            builder.Entity<ClientNote>(entity =>
            {
                entity.ToTable("ClientNotes");

                entity.HasKey(x => x.NoteId);

                entity.Property(x => x.NoteText)
                      .HasMaxLength(2000);

                entity.Property(x => x.Role)
                      .HasMaxLength(20);

                entity.HasOne(x => x.Client)
                      .WithMany()
                      .HasForeignKey(x => x.ClientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.User)
                      .WithMany()
                      .HasForeignKey(x => x.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ApplicationRole>(b =>
            {
                b.HasMany(e => e.UserRoles).WithOne(e => e.Role).HasForeignKey(ur => ur.RoleId).IsRequired();
                b.HasMany(e => e.RoleClaims).WithOne(e => e.Role).HasForeignKey(rc => rc.RoleId).IsRequired();
            });

            builder.Entity<ApplicationUserRole>(b =>
            {
                b.HasKey(ur => new { ur.UserId, ur.RoleId });
                b.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId).IsRequired();
                b.HasOne(ur => ur.User).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.UserId).IsRequired();
            });

            builder.Entity<EmailAccount>(entity =>
            {
                entity.ToTable("EmailAccount");
                entity.Property(e => e.DisplayName).HasMaxLength(255);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Host).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(255);
            });

            builder.Entity<MessageTemplate>(entity =>
            {
                entity.ToTable("MessageTemplate");
                entity.Property(e => e.BccEmailAddresses).HasMaxLength(200);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Subject).HasMaxLength(1000);
            });

            builder.Entity<Setting>(entity =>
            {
                entity.ToTable("Setting");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Value).IsRequired().HasMaxLength(2000);
            });


            builder.Entity<Log>(entity =>
            {
                entity.ToTable("Log");
                entity.Property(e => e.CreatedOnUtc).HasPrecision(6);
                entity.Property(e => e.IpAddress).HasMaxLength(200);
                entity.Property(e => e.ShortMessage).IsRequired();

                entity.Ignore(e => e.LogLevel);

                entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
            });

          


            builder.Entity<Country>(entity =>
            {
                entity.ToTable("Country");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ThreeLetterIsoCode).HasMaxLength(3);
                entity.Property(e => e.TwoLetterIsoCode).HasMaxLength(2);
            });


            builder.Entity<Download>(entity =>
            {
                entity.ToTable("Download");
            });

            builder.Entity<DropDown>(entity =>
            {
                entity.ToTable("DropDown");

                entity.Property(e => e.CreatedById).IsRequired().HasMaxLength(450);
                entity.Property(e => e.CreatedOnUtc).HasPrecision(6);
                entity.Property(e => e.DropDownTypeId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.DropDownValue).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UpdatedById).HasMaxLength(450);
                entity.Property(e => e.UpdatedOnUtc).HasPrecision(6);

                entity.HasOne(d => d.DropDownType).WithMany().HasForeignKey(d => d.DropDownTypeId);
            });

            builder.Entity<DropDownType>(entity =>
            {
                entity.ToTable("DropDownType");

                entity.Property(e => e.Type).IsRequired().HasMaxLength(128);
            });

           

            builder.Entity<PermissionRecord>(entity =>
            {
                entity.ToTable("PermissionRecord");

                entity.Property(e => e.Category).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.SystemName).IsRequired().HasMaxLength(255);

                entity.HasMany(d => d.Roles).WithMany(p => p.PermissionRecords)
                    .UsingEntity<Dictionary<string, object>>(
                        "PermissionRecordRoleMapping",
                        r => r.HasOne<ApplicationRole>().WithMany().HasForeignKey("RoleId"),
                        l => l.HasOne<PermissionRecord>().WithMany().HasForeignKey("PermissionRecordId"),
                        j =>
                        {
                            j.HasKey("PermissionRecordId", "RoleId");
                            j.ToTable("PermissionRecord_Role_Mapping");
                            j.HasIndex(new[] { "PermissionRecordId" }, "IX_PermissionRecord_Role_Mapping_PermissionRecord_Id");
                            j.HasIndex(new[] { "RoleId" }, "IX_PermissionRecord_Role_Mapping_Role_Id");
                            j.IndexerProperty<string>("PermissionRecordId").HasColumnName("PermissionRecord_Id");
                            j.IndexerProperty<string>("RoleId").HasColumnName("Role_Id");
                        });
            });

            builder.Entity<Picture>(entity =>
            {
                entity.ToTable("Picture");

                entity.Property(e => e.MimeType).IsRequired().HasMaxLength(40);
                entity.Property(e => e.SeoFilename).HasMaxLength(300);
            });

            builder.Entity<PictureBinary>(entity =>
            {
                entity.ToTable("PictureBinary");

                entity.Property(e => e.PictureId).IsRequired();
            });

            builder.Entity<QueuedEmail>(entity =>
            {
                entity.ToTable("QueuedEmail");
                entity.Property(e => e.AttachedDownloadId).HasMaxLength(450);
                entity.Property(e => e.Bcc).HasMaxLength(500);
                entity.Property(e => e.Cc).HasMaxLength(500);
                entity.Property(e => e.CreatedOnUtc).HasPrecision(6);
                entity.Property(e => e.DontSendBeforeDateUtc).HasPrecision(6);
                entity.Property(e => e.EmailAccountId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.From).IsRequired().HasMaxLength(500);
                entity.Property(e => e.FromName).HasMaxLength(500);
                entity.Property(e => e.ReplyTo).HasMaxLength(500);
                entity.Property(e => e.ReplyToName).HasMaxLength(500);
                entity.Property(e => e.SentOnUtc).HasPrecision(6);
                entity.Property(e => e.Subject).HasMaxLength(1000);
                entity.Property(e => e.To).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ToName).HasMaxLength(500);
            });

            builder.Entity<Setting>(entity =>
            {
                entity.ToTable("Setting");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ReferenceId).HasMaxLength(450);
                entity.Property(e => e.Value).IsRequired();
            });

            builder.Entity<StateProvince>(entity =>
            {
                entity.ToTable("StateProvince");

                entity.Property(e => e.Abbreviation).HasMaxLength(100);
                entity.Property(e => e.CountryId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

                entity.HasOne(d => d.Country).WithMany(p => p.StateProvinces).HasForeignKey(d => d.CountryId);
            });
            
            builder.Entity<Address>(entity =>
            {
                entity.ToTable("Address");
                entity.Property(e => e.City).HasMaxLength(128);
                entity.Property(e => e.ZipCode).HasMaxLength(6);
                entity.Property(e => e.AddressLine1).HasMaxLength(500);
                entity.Property(e => e.AddressLine2).HasMaxLength(500);
                entity.Property(e => e.CreatedOnUtc).HasPrecision(6);
                entity.Property(e => e.CreatedById).IsRequired().HasPrecision(450);
                entity.Property(e => e.UpdatedById).HasPrecision(450);
                entity.Property(e => e.UpdatedOnUtc).HasPrecision(6);
                entity.Property(e => e.CountryId).HasMaxLength(450);
                entity.Property(e => e.StateProvinceId).HasMaxLength(450);

                entity.HasOne(d => d.AddressCountry).WithMany().HasForeignKey(d => d.CountryId);
                entity.HasOne(d => d.AddressStateProvince).WithMany().HasForeignKey(d => d.StateProvinceId);
            });

            builder.Entity<ContactUs>(entity =>
            {
                entity.ToTable("FSContactUs");
                entity.Property(e => e.Active).IsRequired().HasMaxLength(1);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.EmailAddress).IsRequired().HasMaxLength(500);
                entity.Property(e => e.PhoneNo).HasMaxLength(500);
                entity.Property(e => e.ProductOfInterest).HasMaxLength(99999);
                entity.Property(e => e.AdditonalComment).HasMaxLength(500);
                entity.Property(e => e.CreatedOnUtc).IsRequired().HasPrecision(6);
                entity.Property(e => e.Deleted).IsRequired().HasMaxLength(1);
            });

            builder.Entity<SEOTag>(entity =>
            {
                entity.ToTable("SEOTags");
                entity.Property(e => e.CreatedOnUtc).HasPrecision(6);
            });
            builder.Entity<Volunteers>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.FullAddress).HasMaxLength(500);

                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.Phone);
                entity.Property(e => e.EmergencyContactName)
                                        .HasMaxLength(255);

                entity.Property(e => e.EmergencyContactRelationship)
                                        .HasMaxLength(100);

                entity.Property(e => e.EmergencyContactPhoneNumber)
                                     .HasMaxLength(20);
                entity.Property(e => e.AvailableDaysForVolunteering).HasMaxLength(255);
                entity.Property(e => e.PreferredTime).HasMaxLength(255);
                entity.Property(e => e.VolunteerInterest).HasMaxLength(255);
                entity.Property(e => e.SkillExpTraining).HasMaxLength(255);
                entity.Property(e => e.VolunteeredBeforeWithSeniors);
                entity.Property(e => e.WillingBackgroundCheck);

            });
            builder.Entity<ClientIntake>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ServiceStatus).HasMaxLength(255);
                entity.Property(e => e.DateOfBirth)
                   .HasColumnType("date"); 

                entity.Property(e => e.Gender)
                    .HasMaxLength(50); 

                entity.Property(e => e.PrimaryLanguage)
                    .HasMaxLength(100);

                entity.Property(e => e.NeedsTranslationSupport)
                    .HasColumnType("bit"); 

                entity.Property(e => e.Address)
                    .HasMaxLength(500);

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(20);

                entity.Property(e => e.EmailAddress)
                    .HasMaxLength(255);

                entity.Property(e => e.PreferredContactMethods)
                    .HasMaxLength(100);
                entity.Property(e => e.ServiceRequired).HasMaxLength(255);  




            });
            builder.Entity<RequestVerification>(entity =>
            {
                entity.ToTable("RequestVerifications");
            });

            builder.Entity<Task>(entity =>
            {
                entity.ToTable("Tasks"); 

                entity.HasKey(t => t.Id);

                entity.HasOne(t => t.Volunteer)
                    .WithMany()
                    .HasForeignKey(t => t.VolunteerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Client)
                    .WithMany()
                    .HasForeignKey(t => t.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(t => t.Status).HasMaxLength(255);
                entity.Property(t => t.Note).HasMaxLength(2000);
            });

            builder.Entity<Volunteers>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.FullAddress).HasMaxLength(500);

                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.Phone);

                entity.Property(e => e.EmergencyContactName).HasMaxLength(255);
                entity.Property(e => e.EmergencyContactRelationship).HasMaxLength(100);
                entity.Property(e => e.EmergencyContactPhoneNumber).HasMaxLength(20);

                entity.Property(e => e.AvailableDaysForVolunteering).HasMaxLength(255);
                entity.Property(e => e.PreferredTime).HasMaxLength(255);
                entity.Property(e => e.VolunteerInterest).HasMaxLength(255);
                entity.Property(e => e.SkillExpTraining).HasMaxLength(255);
                entity.Property(e => e.VolunteeredBeforeWithSeniors);
                entity.Property(e => e.WillingBackgroundCheck);
            });


        }
    }
}