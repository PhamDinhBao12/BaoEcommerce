using BaoEmcommerce.Samples;
using Xunit;

namespace BaoEmcommerce.EntityFrameworkCore.Domains;

[Collection(BaoEmcommerceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<BaoEmcommerceEntityFrameworkCoreTestModule>
{

}
