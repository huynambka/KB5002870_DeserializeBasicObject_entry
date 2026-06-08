using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SavePublishingPageAction : ConsoleAction
{
	private const string CallbackSuccess = "save succeeded";

	private const string CallbackFailure = "save failed";

	private const string OverlappedSave = "overlapped save";

	private const string SavePagePostBackEventArgument = "savePage";

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeTrue | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.SaveConflictExistsFalse;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "savePage");

	public SavePublishingPageAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SavePage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "savePage")
		{
			EnsureItemSavedIfEditMode(forceSave: false);
		}
	}
}
