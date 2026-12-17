using Api.Abstractions;
using Api.Attributes;
using Api.Common;
using Api.Domain.Interfaces;
using Api.Domain.Results;
using Api.Extensions;
using FluentValidation;
using MediatR;

namespace Api.Features.Authentication
{
    public static class Login
    {
        public sealed record Command(string Email, [property: SensitiveInformation] string Password) : ICommand<Response>;
        public sealed record Response(string Type, string Value);

        public sealed class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Email)
                    .NotEmpty()
                    .EmailAddress()
                    .WithMessage("Email is required");
                RuleFor(x => x.Password)
                    .NotEmpty()
                    .WithMessage("Password is required");
            }
        }

        public sealed class Endpoint : IEndpoint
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

        public sealed class Handler(IToken token, IUserRepository userRepository) : IHandler<Command, Response>
        {
            public async Task<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
            {
                var user = await userRepository.GetByEmailAsync(command.Email);

                if (user is null || !Hasher.Verify(command.Password, user.Password))
                {
                    return Result.Unauthorized<Response>("Incorrect email or password");
                }

                return Result.Success(new Response("Bearer", token.Create(user)));
            }
        }
    }
}