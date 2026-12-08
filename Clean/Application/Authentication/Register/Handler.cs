using Application.Abstractions;
using Application.Common;
using Domain.Models;
using Domain.Interfaces;
using Domain.Results;
using Mapster;

namespace Application.Authentication.Register
{
    public class Handler(IToken token, IUnitOfWork unitOfWork, IUserRepository userRepository) : IHandler<Command, Response>
    {
        public async Task<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
        {
            var user = await userRepository.InsertAsync(command.Adapt<User>());

            if (await userRepository.ExistsAsync(command.Email))
            {
                return Result.BadRequest<Response>("User with this email already exists");
            }

            await unitOfWork.SaveAsync();

            return Result.Success(new Response("Bearer", token.Create(user)));
        }
    }
}