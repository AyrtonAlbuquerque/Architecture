using Application.Abstractions;
using Application.Common;
using Domain.Interfaces;
using Domain.Results;

namespace Application.Authentication.Login
{
    public class Handler(IToken token, IUserRepository userRepository) : IHandler<Command, Response>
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