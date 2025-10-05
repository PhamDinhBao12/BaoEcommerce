using BaoEmcommerce.Localization;
using Volo.Abp.Application.Services;

namespace BaoEmcommerce;

/* Inherit your application services from this class.
 */
public abstract class BaoEmcommerceAppService : ApplicationService
{
    protected BaoEmcommerceAppService()
    {
        LocalizationResource = typeof(BaoEmcommerceResource);
    }
}
