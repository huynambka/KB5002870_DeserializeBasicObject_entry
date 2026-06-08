using System.Security.Permissions;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SiteAdminPage : SiteAdminPageNoBrowserCheck
{
}
