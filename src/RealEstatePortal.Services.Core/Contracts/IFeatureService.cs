using RealEstatePortal.Web.ViewModels.RealEstate.Common;

namespace RealEstatePortal.Services.Core.Contracts;

public interface IFeatureService
{
    Task<IEnumerable<FeatureCheckboxViewModel>> GetAllFeaturesAsync();
}
