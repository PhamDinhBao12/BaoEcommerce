using BaoEmcommerce.Samples;
using Xunit;

namespace BaoEmcommerce.EntityFrameworkCore.Applications;

[Collection(BaoEmcommerceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<BaoEmcommerceEntityFrameworkCoreTestModule>
{

}
