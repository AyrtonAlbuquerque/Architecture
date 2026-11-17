using Api.Extensions;
using Application.Authentication.Login;
using MediatR;

namespace Api.Endpoints.Authentication
{
    public class Login : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/login", async (Command command, ISender sender) =>
            {
                return (await sender.Send(command)).ToResult();
            })
            .WithTags("Auth")
            .WithValidation<Command>()
            .Produces<Response>();
        }
    }
}