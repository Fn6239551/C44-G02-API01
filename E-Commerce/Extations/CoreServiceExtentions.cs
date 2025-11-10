namespace E_Commerce.Extations
{
    public static class CoreServiceExtentions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection Services)
        {
           Services.AddScoped<ServiceAbstraction.IServiceManger, Service.ServiceManger>();
            Services.AddAutoMapper(typeof(Service.AssemblyReference).Assembly);
            return Services;
        }
    }
}
