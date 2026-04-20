using Microsoft.EntityFrameworkCore;
using RealEstatePortal.Data.Models;
using RealEstatePortal.Data.Repository.Contracts;
using RealEstatePortal.Services.Core.Contracts;
using RealEstatePortal.Web.ViewModels.RealEstate.Common;

namespace RealEstatePortal.Services.Core;

public class CategoryService : ICategoryService
{
    private readonly IBaseRepository baseRepository;

    public CategoryService(IBaseRepository baseRepository)
    {
        this.baseRepository = baseRepository;
    }

    public async Task<IEnumerable<SelectListItemViewModel>> GetAllCategoriesAsync()
    {
        return await baseRepository
            .AllReadonly<Category>()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
            })
            .ToListAsync();
    }
}
