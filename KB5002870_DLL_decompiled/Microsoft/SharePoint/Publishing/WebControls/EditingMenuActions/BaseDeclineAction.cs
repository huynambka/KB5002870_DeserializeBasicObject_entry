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
public abstract class BaseDeclineAction : ConsoleAction
{
	internal const string DeclinePostBackEventArgument = "declinePage";

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "declinePage");

	internal BaseDeclineAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("DeclinePage"));
	}
}
