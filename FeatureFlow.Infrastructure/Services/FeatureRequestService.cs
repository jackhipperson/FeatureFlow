namespace FeatureFlow.Infrastructure.Services;

using FeatureFlow.Core.Enums;
using FeatureFlow.Core.Interfaces;
using FeatureFlow.Core.Models;
using Microsoft.EntityFrameworkCore;

public class FeatureRequestService : IFeatureRequestService
{
    private readonly AppDbContext _db;

    public FeatureRequestService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<FeatureRequest>> GetAllAsync(string? sortBy, string? direction)
    {
        var query = _db.FeatureRequests.AsQueryable();

        bool asc = !string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy?.ToLowerInvariant() switch
        {
            "priority" => asc ? query.OrderBy(r => r.Priority) : query.OrderByDescending(r => r.Priority),
            "status"   => asc ? query.OrderBy(r => r.Status)   : query.OrderByDescending(r => r.Status),
            "date"     => asc ? query.OrderBy(r => r.CreatedAt) : query.OrderByDescending(r => r.CreatedAt),
            _          => query.OrderByDescending(r => r.CreatedAt)
        };

        return await query.ToListAsync();
    }

    public async Task<FeatureRequest?> GetByIdAsync(int id)
        => await _db.FeatureRequests.FindAsync(id);

    public async Task<FeatureRequest> CreateAsync(FeatureRequest request)
    {
        request.CreatedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        _db.FeatureRequests.Add(request);
        await _db.SaveChangesAsync();
        return request;
    }

    public async Task UpdateAsync(FeatureRequest request)
    {
        request.UpdatedAt = DateTime.UtcNow;
        _db.FeatureRequests.Update(request);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var request = await _db.FeatureRequests.FindAsync(id);
        if (request is not null)
        {
            _db.FeatureRequests.Remove(request);
            await _db.SaveChangesAsync();
        }
    }

    public async Task UpdateStatusAsync(int id, Status status)
    {
        var request = await _db.FeatureRequests.FindAsync(id);
        if (request is not null)
        {
            request.Status = status;
            request.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}
