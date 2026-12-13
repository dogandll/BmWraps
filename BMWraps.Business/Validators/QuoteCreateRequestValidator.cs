using BMWraps.Business.DTOs;
using FluentValidation;

namespace BMWraps.Business.Validators;

public class QuoteCreateRequestValidator : AbstractValidator<QuoteCreateRequestDto>
{
    public QuoteCreateRequestValidator()
    {
        RuleFor(x => x.VehicleTypeId).GreaterThan(0).WithMessage("Araç tipi seçiniz.");
        RuleFor(x => x.PpfPackageId).GreaterThan(0).WithMessage("PPF paketi seçiniz.");
        RuleFor(x => x.CoatingAreaIds).NotEmpty().WithMessage("En az bir kaplama alanı seçiniz.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CustomerEmail).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.CustomerPhone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.CustomerNotes).MaximumLength(2000);
        RuleFor(x => x.PreferredDate).Must(d => d.Date > DateTime.Today)
            .WithMessage("Randevu tarihi yarından itibaren olmalıdır.");
        RuleFor(x => x.PreferredTimeSlot)
            .NotEmpty()
            .Matches(@"^\d{2}:\d{2}-\d{2}:\d{2}$")
            .WithMessage("Geçerli bir randevu saati seçiniz.");
    }
}
