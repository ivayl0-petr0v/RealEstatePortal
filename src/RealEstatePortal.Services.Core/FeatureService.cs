using Microsoft.EntityFrameworkCore;
using RealEstatePortal.Data.Models;
using RealEstatePortal.Data.Repository.Contracts;
using RealEstatePortal.Services.Core.Contracts;
using RealEstatePortal.Web.ViewModels.RealEstate.Common;

namespace RealEstatePortal.Services.Core;

public class FeatureService : IFeatureService
{
    private readonly IBaseRepository baseRepository;

    public FeatureService(IBaseRepository baseRepository)
    {
        this.baseRepository = baseRepository;
    }

    public async Task<IEnumerable<FeatureCheckboxViewModel>> GetAllFeaturesAsync()
    {
        return await baseRepository
            .AllReadonly<Feature>()
            .OrderBy(c => c.Name)
            .Select(f => new FeatureCheckboxViewModel
            {
                Id = f.Id,
                Name = f.Name
            })
            .ToListAsync();
    }
}
