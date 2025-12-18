
using FacebookFake.Domain.Repositories.Users;

namespace FacebookFake.Infrastruture.DataAccess.Repositories
{
    internal class UsersRepository : IUsersRepository
    {
        public void Add(Domain.Entities.Users users)
        {
            var dbContext = new FacebookDbContext();

            dbContext.Users.Add(users);

            dbContext.SaveChanges();
        }
    }
}
