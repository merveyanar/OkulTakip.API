using FluentValidation;

public class OgrenciCreateValidator : AbstractValidator<OgrenciCreateDto>
{
    public OgrenciCreateValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().WithMessage("Ad boş olamaz");
        RuleFor(x => x.Soyad).NotEmpty().WithMessage("Soyad boş olamaz");
        RuleFor(x => x.DogumTarihi)
            .LessThan(DateTime.Today).WithMessage("Doğum tarihi bugünden küçük olmalı");
    }
}
