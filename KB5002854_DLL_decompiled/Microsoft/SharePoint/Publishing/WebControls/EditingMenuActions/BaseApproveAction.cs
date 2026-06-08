using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseApproveAction : ConsoleAction
{
	internal const string ApprovePostBackEventArgument = "approvePage";

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "approvePage");

	internal BaseApproveAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ApprovePage"));
	}
}
