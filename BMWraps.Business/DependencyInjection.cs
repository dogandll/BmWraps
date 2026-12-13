using BMWraps.Business.Abstract;
using BMWraps.Business.Concrete;
using BMWraps.Business.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BMWraps.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFaqService, FaqService>();
        services.AddScoped<IShopContactService, ShopContactService>();
        services.AddScoped<IWhatsAppService, WhatsAppService>();
        services.AddScoped<ICorporateContentService, CorporateContentService>();
        services.AddScoped<IBrandLogoService, BrandLogoService>();
        services.AddScoped<IGalleryService, GalleryService>();
        services.AddScoped<IExtraServiceService, ExtraServiceService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddValidatorsFromAssemblyContaining<QuoteCreateRequestValidator>();
        return services;
    }
}
