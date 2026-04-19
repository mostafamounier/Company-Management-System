using AutoMapper;
using CompanyG02DAL.models;
using CompanyG02PL.ViewModels;

namespace CompanyG02PL.EmpolyeeProfiles
{
    public class EmpolyeeProfile :Profile
    {
    public  EmpolyeeProfile() {
        
            CreateMap<EmpolyeeViewModel, Empolyee>().ReverseMap();
             
        }
    }
}
