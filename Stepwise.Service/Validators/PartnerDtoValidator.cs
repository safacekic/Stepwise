using FluentValidation;
using Stepwise.Service.Dtos;
using System.Linq;

namespace Stepwise.Service.Validators
{
    public class PartnerDtoValidator : AbstractValidator<PartnerDto>
    {
        public PartnerDtoValidator(List<PartnerDto> existingPartners)
        {
            RuleFor(x => x.IdentityNumber)
                .NotEmpty()
                .WithMessage("{PropertyName} boş olamaz.");
            
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("{PropertyName} boş olamaz.");

            RuleFor(x => x.SharePercentage)
                .GreaterThan(0)
                .WithMessage("{PropertyName} sıfırdan büyük olmalıdır.")
                .LessThanOrEqualTo(100)
                .WithMessage("{PropertyName} 100’ü aşamaz.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("{PropertyName} boş olamaz.")
                .EmailAddress()
                .WithMessage("{PropertyName} geçerli bir email olmalıdır.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("{PropertyName} boş olamaz.");
            
            RuleFor(x => x)
                .Must(dto =>
                    (existingPartners?.Sum(p => p.SharePercentage) ?? 0)
                    + dto.SharePercentage <= 100)
                .WithMessage("Tüm ortakların payı toplamı 100’ü geçemez.");
            
        }
        // Toplam pay kontrolü için helper metod (controller'dan liste geçilecek)
       /* public IRuleBuilderOptions<PartnerDto, decimal> TotalShareRule(List<PartnerDto> existingPartners)
        {
            return RuleFor(x => x.SharePercentage)
                .Must(sp => existingPartners.Sum(p => p.SharePercentage) + sp <= 100)
                .WithMessage("Tüm ortakların payı toplamı 100’ü geçemez.");
        }*/
    }
}