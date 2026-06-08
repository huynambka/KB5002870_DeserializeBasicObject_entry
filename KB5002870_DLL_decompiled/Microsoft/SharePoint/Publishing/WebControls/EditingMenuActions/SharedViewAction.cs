using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SharedViewAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override AuthoringStates RequiredStates => AuthoringStates.InPersonalView;

	public override string NavigateUrl => ConsoleUtilities.AddQueryStringParameterToUrl(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.OriginalString), "PageView", "Shared");

	public SharedViewAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PageViewShared"));
	}
}
