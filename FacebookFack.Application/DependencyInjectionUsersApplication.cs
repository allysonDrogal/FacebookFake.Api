using FacebookFake.Application.useCase.Users.Register;
using Microsoft.Extensions.DependencyInjection;

namespace FacebookFake.Application
{
    public static class DependencyInjectionUsersApplication
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IRegisterUsersUseCase, RegisterUsersUseCase>();
        }

    }
}
