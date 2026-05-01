using AutoMapper;
using BL.Dtos;
using Domain;

namespace BL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // TbUser → UserDto  (admin read model)
            CreateMap<TbUser, UserDto>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));

            // TbUser → UserInfoDto  (embedded in AuthResponseDto and /me)
            CreateMap<TbUser, UserInfoDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.Role, opt => opt.Ignore());

            // TbUserProfile <-> UserProfileDto
            CreateMap<TbUserProfile, UserProfileDto>().ReverseMap()
                .ForMember(dest => dest.LastSalaryConfirmationDate, opt => opt.Ignore());

            // TbUserProfile <- UpdateUserProfileDto  (never overwrite salary confirmation date)
            CreateMap<UpdateUserProfileDto, TbUserProfile>()
                .ForMember(dest => dest.LastSalaryConfirmationDate, opt => opt.Ignore());

            // TbTransaction mappings
            CreateMap<TbTransaction, TransactionResponseDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty));
            CreateMap<CreateTransactionDto, TbTransaction>();
            CreateMap<UpdateTransactionDto, TbTransaction>();

            // TbCategory mappings
            CreateMap<TbCategory, CategoryDto>();

            // TbGoal mappings
            CreateMap<CreateGoalDto, TbGoal>();
            CreateMap<UpdateGoalDto, TbGoal>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())   // never overwrite owner
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentState, opt => opt.Ignore());
        }
    }
}
