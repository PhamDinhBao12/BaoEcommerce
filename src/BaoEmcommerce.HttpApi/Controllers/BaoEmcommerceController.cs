using BaoEmcommerce.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BaoEmcommerce.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class BaoEmcommerceController : AbpControllerBase
{
    protected BaoEmcommerceController()
    {
        LocalizationResource = typeof(BaoEmcommerceResource);
    }
}
