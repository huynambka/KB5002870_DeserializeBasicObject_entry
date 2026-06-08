using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ImportWebPartsAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:MSOTlPn_ShowToolPane2('Import');";

	public ImportWebPartsAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ImportWebParts"));
	}
}
