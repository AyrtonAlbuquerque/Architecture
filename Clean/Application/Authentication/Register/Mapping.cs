using Application.Abstractions;
using Application.Common;
using Domain.Models;
using Mapster;

namespace Application.Authentication.Register
{
    public class Mapping : IMapping
    {
        public void AddMapping()
        {
            TypeAdapterConfig<Command, User>
                .NewConfig()
                .Map(dest => dest.Email, source => source.Email)
                .Map(dest => dest.Password, source => Hasher.Hash(source.Password));
        }
    }
}