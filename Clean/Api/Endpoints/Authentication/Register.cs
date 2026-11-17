using Api.Extensions;
using Application.Authentication.Register;
using MediatR;

namespace Api.Endpoints.Authentication
{
    public class Register : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/register", async (Command command, ISender sender) =>
            {
                return (await sender.Send(command)).ToResult();
            })
            .WithTags("Auth")
            .WithValidation<Command>()
            .Produces<Response>();
        }
    }
}