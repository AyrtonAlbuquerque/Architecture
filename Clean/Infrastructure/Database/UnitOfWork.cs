using Domain.Interfaces;
using Infrastructure.Database;
using Infrastructure.Database.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database
{
    public class UnitOfWork(Context context) : IUnitOfWork
    {
        public void Save()
        {
            try
            {
                context.SaveChanges();
            }
            catch
            {
                foreach (var entry in context.ChangeTracker.Entries().ToList())
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            entry.State = EntityState.Detached;
                            break;
                        case EntityState.Modified:
                            entry.CurrentValues.SetValues(entry.OriginalValues);
                            entry.State = EntityState.Unchanged;
                            break;
                        case EntityState.Deleted:
                            entry.State = EntityState.Unchanged;
                            break;
                    }
                }

                throw;
            }
        }

        public async Task SaveAsync(CancellationToken ct = default)
        {
            try
            {
                await context.SaveChangesAsync(ct);
            }
            catch
            {
                foreach (var entry in context.ChangeTracker.Entries().ToList())
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            entry.State = EntityState.Detached;
                            break;
                        case EntityState.Modified:
                            entry.CurrentValues.SetValues(entry.OriginalValues);
                            entry.State = EntityState.Unchanged;
                            break;
                        case EntityState.Deleted:
                            entry.State = EntityState.Unchanged;
                            break;
                    }
                }

                throw;
            }
        }

        public DateTime ServerDateTime()
        {
            if (context.Database.ProviderName?.Contains("Oracle", StringComparison.OrdinalIgnoreCase) == true)
                return Convert.ToDateTime(new Command(context, "SELECT SYSDATE FROM DUAL").ExecuteScalar());

            return Convert.ToDateTime(new Command(context, "SELECT CURRENT_TIMESTAMP").ExecuteScalar());
        }

        public async Task<DateTime> ServerDateTimeAsync()
        {
            if (context.Database.ProviderName?.Contains("Oracle", StringComparison.OrdinalIgnoreCase) == true)
                return Convert.ToDateTime(await new Command(context, "SELECT SYSDATE FROM DUAL").ExecuteScalarAsync());

            return Convert.ToDateTime(await new Command(context, "SELECT CURRENT_TIMESTAMP").ExecuteScalarAsync());
        }
    }
}