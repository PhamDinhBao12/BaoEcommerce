using BaoEmcommerce.Books;
using Xunit;

namespace BaoEmcommerce.EntityFrameworkCore.Applications.Books;

[Collection(BaoEmcommerceTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<BaoEmcommerceEntityFrameworkCoreTestModule>
{

}