using FacebookFack.Communication.Requests;
using FacebookFack.Communication.Responses;
using FacebookFack.Domain.Entities;
using FacebookFack.Infrastruture.DataAccess;


namespace FacebookFack.Application.useCase.Users.Register
{
    public class RegisterUsersUseCase : IRegisterUsersUseCase
    {
        public async Task<ResponseUsersJson> Execute(RequestUsersJson request)
        {
            // 1. Validar a requisição
            Validate(request);


            var user = new Domain.Entities.Users
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Username = request.Username,
                Email = request.Email,
                Password = request.Password,
                Gender = request.Gender,
                Birthday = request.Birthday,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // 3. Salvar no banco de dados
            using var dbContext = new FacebookDbContext();
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            // 4. Retornar a resposta com os dados do usuário criado
            return new ResponseUsersJson
            {
                Id = user.Id,
                Name = user.Name,
                Username = user.Username,
                Email = user.Email
            };
        }

        private void Validate(RequestUsersJson request)
        {
            // Adicione suas validações aqui, por exemplo:
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Name is required");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Password is required");
        }
    }
}
