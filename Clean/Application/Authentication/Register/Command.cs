using Application.Abstractions;
using Application.Attributes;

namespace Application.Authentication.Register
{
    public record Command(string Email, [property: SensitiveInformation] string Password) : ICommand<Response>;
}