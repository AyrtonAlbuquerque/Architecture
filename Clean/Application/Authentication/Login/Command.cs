using Application.Abstractions;

namespace Application.Authentication.Login
{
    public record Command(string Email, string Password) : ICommand<Response>;
}