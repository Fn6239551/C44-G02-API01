using E_Commerce.Factories;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Extations
{
    public static class PersentationServicesExtensions
    {
        public static IServiceCollection AddPresentationServices(this IServiceCollection Services)
        {
            Services.AddControllers().AddApplicationPart(typeof(Persentation.AssemplyReference).Assembly);
          Services.Configure<ApiBehaviorOptions>((options) =>
            {
                options.InvalidModelStateResponseFactory = APIResponseFactory.GenerateApiValidationResponse;
            });
            return Services;
        }
    }
}
