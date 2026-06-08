using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BrowseWebPartsAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:MSOTlPn_ShowToolPane2('Catalog');";

	public BrowseWebPartsAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("BrowseWebParts"));
	}
}
