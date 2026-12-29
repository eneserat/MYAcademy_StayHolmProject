using AutoMapper;
using MYAcademy_StayHolmProject.Dtos.AboutDtos;
using MYAcademy_StayHolmProject.Dtos.AppUserDtos;
using MYAcademy_StayHolmProject.Dtos.CategoryDtos;
using MYAcademy_StayHolmProject.Dtos.HeroDtos;
using MYAcademy_StayHolmProject.Dtos.HouseDtos;
using MYAcademy_StayHolmProject.Dtos.RegionDtos;
using MYAcademy_StayHolmProject.Dtos.ReservationDtos;
using MYAcademy_StayHolmProject.Dtos.ReviewDtos;
using MYAcademy_StayHolmProject.Entities;

namespace MYAcademy_StayHolmProject.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category,CreateCategoryDto>().ReverseMap();
            CreateMap<Category,UpdateCategoryDto>().ReverseMap();
            CreateMap<Category,ResultCategoryDto>().ReverseMap();
            CreateMap<Category,GetByIdCategoryDto>().ReverseMap();


            CreateMap<Review,CreateReviewDto>().ReverseMap();
            CreateMap<Review,UpdateReviewDto>().ReverseMap();
            CreateMap<Review,ResultReviewDto>().ReverseMap();
            CreateMap<Review,GetByIdReviewDto>().ReverseMap();


            CreateMap<Reservation,CreateReservationDto>().ReverseMap();
            CreateMap<Reservation,UpdateReservationDto>().ReverseMap();
            CreateMap<Reservation,ResultReservationDto>().ReverseMap();
            CreateMap<Reservation,GetByIdReservationDto>().ReverseMap();

            CreateMap<House,CreateHouseDto>().ReverseMap();
            CreateMap<House,UpdateHouseDto>().ReverseMap();
            CreateMap<House,ResultHouseDto>().ReverseMap();
            CreateMap<House,GetByIdHouseDto>().ReverseMap();

            CreateMap<AppUser,CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser,UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser,ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser,GetByIdAppUserDto>().ReverseMap();

            CreateMap<Hero,CreateHeroDto>().ReverseMap();
            CreateMap<Hero,UpdateHeroDto>().ReverseMap();
            CreateMap<Hero,ResultHeroDto>().ReverseMap();
            CreateMap<Hero, GetByIdHeroDto>().ReverseMap();

            CreateMap<Region,CreateRegionDto>().ReverseMap();
            CreateMap<Region,UpdateRegionDto>().ReverseMap();
            CreateMap<Region,ResultRegionDto>().ReverseMap();
            CreateMap<Region,GetByIdRegionDto>().ReverseMap();

            CreateMap<CreateAboutDto, About>();
            CreateMap<UpdateAboutDto, About>();
            CreateMap<About, ResultAboutDto>();



        }
    }
}
