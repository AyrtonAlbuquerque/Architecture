using Domain.Models;

namespace Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<bool> ExistsAsync(string email);
        Task<User> GetByEmailAsync(string email);
    }
}