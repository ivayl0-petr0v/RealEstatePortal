using RealEstatePortal.Web.ViewModels.RealEstate.Common;

namespace RealEstatePortal.Services.Core.Contracts;

public interface ICategoryService
{
    Task<IEnumerable<SelectListItemViewModel>> GetAllCategoriesAsync();
}
