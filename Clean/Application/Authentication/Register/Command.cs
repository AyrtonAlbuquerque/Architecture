using Application.Abstractions;

namespace Application.Authentication.Register
{
    public record Command(string Email, string Password) : ICommand<Response>;
}