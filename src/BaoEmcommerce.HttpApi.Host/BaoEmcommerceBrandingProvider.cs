using Microsoft.Extensions.Localization;
using BaoEmcommerce.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace BaoEmcommerce;

[Dependency(ReplaceServices = true)]
public class BaoEmcommerceBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<BaoEmcommerceResource> _localizer;

    public BaoEmcommerceBrandingProvider(IStringLocalizer<BaoEmcommerceResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
