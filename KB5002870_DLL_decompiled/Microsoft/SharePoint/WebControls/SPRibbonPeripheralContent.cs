using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonPeripheralContent : RibbonPeripheralContent
{
}
