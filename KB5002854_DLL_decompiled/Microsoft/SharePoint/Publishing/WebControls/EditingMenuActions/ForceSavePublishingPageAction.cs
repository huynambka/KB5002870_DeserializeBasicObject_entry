using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ForceSavePublishingPageAction : ConsoleAction
{
	private const string ForceSavePagePostBackEventArgument = "forceSavePage";

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeTrue | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.SaveConflictExistsFalse;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "forceSavePage");

	public ForceSavePublishingPageAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SavePageAnyway"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "forceSavePage")
		{
			EnsureItemSavedIfEditMode(forceSave: true);
		}
	}
}
