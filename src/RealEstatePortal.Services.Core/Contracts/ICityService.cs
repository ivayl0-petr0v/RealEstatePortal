using RealEstatePortal.Web.ViewModels.RealEstate.Common;

namespace RealEstatePortal.Services.Core.Contracts;

public interface ICityService
{
    Task<IEnumerable<SelectListItemViewModel>> GetAllCitiesAsync();
}
