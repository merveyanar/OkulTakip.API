using AutoMapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Ogrenci, OgrenciDto>().ReverseMap();
        CreateMap<Ogrenci, OgrenciCreateDto>().ReverseMap();

        CreateMap<Ogretmen, OgretmenDto>().ReverseMap();
        CreateMap<Ders, DersDto>().ReverseMap();

        CreateMap<OgrenciDers, OgrenciDersDto>().ReverseMap();
    }
}
