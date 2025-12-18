using FacebookFake.Communication.Requests;
using FacebookFake.Communication.Responses;

namespace FacebookFake.Application.useCase.Users.Register;

public interface IRegisterUsersUseCase
{
    Task<ResponseUsersJson> Execute(RequestUsersJson request);
}
