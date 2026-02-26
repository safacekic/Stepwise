using FluentValidation;
using Stepwise.Service.Dtos;
using System.Linq;
using System.Collections.Generic;
using FluentValidation.Results;

namespace Stepwise.Service.Validators
{
    public class PartnerDtoValidator : AbstractValidator<PartnerDto>
    {
        public PartnerDtoValidator()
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
            
           /* RuleFor(x => x)
                .Must(dto =>
                    (existingPartners?.Sum(p => p.SharePercentage) ?? 0)
                    + dto.SharePercentage <= 100)
                .WithMessage("Tüm ortakların payı toplamı 100’ü geçemez.");*/
            
        }
        public void ValidateTotalShare(List<PartnerDto> existingPartners, PartnerDto dto)
        {
            var total = (existingPartners?.Sum(p => p.SharePercentage) ?? 0) + dto.SharePercentage;
            if (total > 100)
            {
                // FluentValidation ValidationFailure kullan
                var failures = new List<FluentValidation.Results.ValidationFailure>
                {
                    new ValidationFailure("SharePercentage", "Tüm ortakların payı toplamı 100’ü geçemez.")
                };
                throw new ValidationException(failures);
            }
        }
    
    }
}