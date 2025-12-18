
using FacebookFake.Domain.Repositories.Users;
using FacebookFake.Infrastruture.DataAccess.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FacebookFake.Infrastruture
{
    public static class DependencyInjectionUsers
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
             services.AddScoped<IUsersRepository, UsersRepository>(); // injeção de dependência
        }
    }
}
