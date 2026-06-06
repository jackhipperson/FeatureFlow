namespace FeatureFlow.Core.Interfaces;

using FeatureFlow.Core.Enums;
using FeatureFlow.Core.Models;

public interface IFeatureRequestService
{
    Task<IEnumerable<FeatureRequest>> GetAllAsync(string? sortBy, string? direction);
    Task<FeatureRequest?> GetByIdAsync(int id);
    Task<FeatureRequest> CreateAsync(FeatureRequest request);
    Task UpdateAsync(FeatureRequest request);
    Task DeleteAsync(int id);
    Task UpdateStatusAsync(int id, Status status);
}
