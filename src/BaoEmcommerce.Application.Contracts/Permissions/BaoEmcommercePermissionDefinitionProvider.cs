using BaoEmcommerce.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace BaoEmcommerce.Permissions;

public class BaoEmcommercePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(BaoEmcommercePermissions.GroupName);

        var booksPermission = myGroup.AddPermission(BaoEmcommercePermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(BaoEmcommercePermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(BaoEmcommercePermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(BaoEmcommercePermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(BaoEmcommercePermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BaoEmcommerceResource>(name);
    }
}
