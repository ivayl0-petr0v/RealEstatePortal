using Microsoft.EntityFrameworkCore;
using RealEstatePortal.Data.Models;
using RealEstatePortal.Data.Repository.Contracts;
using RealEstatePortal.Services.Core.Contracts;
using RealEstatePortal.Web.ViewModels.RealEstate.Common;

namespace RealEstatePortal.Services.Core;

public class CityService : ICityService
{
    private readonly IBaseRepository baseRepository;

    public CityService(IBaseRepository baseRepository)
    {
        this.baseRepository = baseRepository;
    }

    public async Task<IEnumerable<SelectListItemViewModel>> GetAllCitiesAsync()
    {
        return await baseRepository
            .AllReadonly<City>()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItemViewModel
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();
    }
}
