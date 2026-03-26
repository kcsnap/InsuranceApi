using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryCoverageRepository : ICoverageRepository
{
    private static readonly IReadOnlyList<Coverage> Seed =
    [
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Third Party", Description = "Covers damage to third parties", ApplicablePolicyType = PolicyType.Auto, MinimumLimit = 1_000_000, MaximumLimit = 5_000_000, BasePremiumRate = 0.02m },
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Comprehensive", Description = "Full comprehensive cover", ApplicablePolicyType = PolicyType.Auto, MinimumLimit = 500_000, MaximumLimit = 2_000_000, BasePremiumRate = 0.05m },
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Buildings", Description = "Covers structural damage to property", ApplicablePolicyType = PolicyType.Home, MinimumLimit = 100_000, MaximumLimit = 2_000_000, BasePremiumRate = 0.003m },
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Contents", Description = "Covers personal belongings", ApplicablePolicyType = PolicyType.Home, MinimumLimit = 10_000, MaximumLimit = 500_000, BasePremiumRate = 0.005m },
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Term Life", Description = "Fixed term life assurance", ApplicablePolicyType = PolicyType.Life, MinimumLimit = 50_000, MaximumLimit = 5_000_000, BasePremiumRate = 0.01m },
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Critical Illness", Description = "Covers serious illness diagnosis", ApplicablePolicyType = PolicyType.Life, MinimumLimit = 25_000, MaximumLimit = 1_000_000, BasePremiumRate = 0.015m },
        new Coverage { CoverageId = Guid.NewGuid(), Name = "Public Liability", Description = "Covers commercial public liability", ApplicablePolicyType = PolicyType.Commercial, MinimumLimit = 1_000_000, MaximumLimit = 10_000_000, BasePremiumRate = 0.008m },
    ];

    public Task<IReadOnlyList<Coverage>> GetByPolicyTypeAsync(PolicyType policyType, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Coverage>>(Seed.Where(c => c.ApplicablePolicyType == policyType).ToList());

    public Task<Coverage?> GetByIdAsync(Guid coverageId, CancellationToken ct = default) =>
        Task.FromResult(Seed.FirstOrDefault(c => c.CoverageId == coverageId));
}
