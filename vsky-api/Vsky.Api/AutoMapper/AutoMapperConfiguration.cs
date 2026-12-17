using AutoMapper;
using Vsky.Api.Models;
using Vsky.Models;

namespace Vsky.Api.AutoMapper
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            CreateMap<ApplicationUser, UserModel>();
            CreateMap<UserModel, ApplicationUser>();

            CreateMap<Country, CountryModel>();
            CreateMap<CountryModel, Country>();

            CreateMap<StateProvince, StateProvinceModel>();
            CreateMap<StateProvinceModel, StateProvince>();

            CreateMap<DropDown, DropDownModel>();
            CreateMap<DropDownModel, DropDown>();

            CreateMap<DropDown, DropDownViewModel>();
            CreateMap<DropDown, DropDownViewModel>();

            CreateMap<PictureBinary, PictureBinaryModel>();
            CreateMap<PictureBinaryModel, PictureBinary>();

            CreateMap<ApplicationRole, RoleModel>();
            CreateMap<RoleModel, ApplicationRole>();

            CreateMap<Address, AddressModels>();
            CreateMap<AddressModels, Address>();
            
            CreateMap<ContactUs, ContactUsModel>();
            CreateMap<ContactUsModel, ContactUs>();

            CreateMap<SEOTag, SEOTagModel>();
            CreateMap<SEOTagModel, SEOTag>();

            CreateMap<Volunteers, VolunteerModels>();
            CreateMap<VolunteerModels, Volunteers>();

            CreateMap<ClientIntake, ClientIntakeModel>();
            CreateMap<ClientIntakeModel, ClientIntake>();

            CreateMap<RequestVerification, RequestVerificationModel>();
            CreateMap<RequestVerificationModel, RequestVerification>();
        }
    }
}