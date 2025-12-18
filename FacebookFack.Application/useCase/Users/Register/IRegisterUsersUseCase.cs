using FacebookFack.Communication.Requests;
using FacebookFack.Communication.Responses;

namespace FacebookFack.Application.useCase.Users.Register;

public interface IRegisterUsersUseCase
{
    Task<ResponseUsersJson> Execute(RequestUsersJson request);
}
