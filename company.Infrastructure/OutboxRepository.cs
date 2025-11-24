using company.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace company.Infrastructure;

public interface IOutboxRepository
{
    void AddOutboxMessage(OutboxMessage outboxMessage);
    Task<int> DeleteExpiredOutboxRecords(int count = 1000);
    Task<IEnumerable<OutboxMessage>> GetUndispatchedItems(int count = 100);
    Task SaveChangesAsync();
}

public class OutboxRepository : IOutboxRepository
{
    private readonly CompanyDbContext _companyDbContext;

    public OutboxRepository(CompanyDbContext companyDbContext)
    {
        _companyDbContext = companyDbContext ?? throw new ArgumentException(nameof(companyDbContext));
    }

    public void AddOutboxMessage(OutboxMessage outboxMessage)
    {
        _companyDbContext.OutboxMessages.Add(outboxMessage);
    }

    public Task<int> DeleteExpiredOutboxRecords(int count = 1000)
    {
        return _companyDbContext.OutboxMessages.Where(x => x.Dispatched == true && x.ModifiedDatetime < DateTime.UtcNow.AddDays(-45)).Take(count).ExecuteDeleteAsync();
    }

    public async Task<IEnumerable<OutboxMessage>> GetUndispatchedItems(int count = 100)
    {
        return await _companyDbContext.OutboxMessages.Where(x => x.Dispatched == false).OrderBy(x => x.Id).Take(count).ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _companyDbContext.SaveChangesAsync();
    }
}
