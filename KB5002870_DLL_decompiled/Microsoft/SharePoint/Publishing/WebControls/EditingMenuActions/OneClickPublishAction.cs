using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OneClickPublishAction : ConsoleAction
{
	private const string OneClickPublishPostBackEventArgument = "oneClickPublishPage";

	public override AuthoringStates RequiredStates => ApproveAction.ApproveActionRequiredStates | AuthoringStates.IsPendingApprovalFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)(ApproveAction.NonWorkflowApproveActionUserRights | 4);

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "oneClickPublishPage");

	public OneClickPublishAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePublishContentApprovalDisabled"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "oneClickPublishPage")
		{
			ApproveAction.ExecuteRaisedPostBackEvent(this);
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		if ((ConsoleNode.IsValidStateForNode(AuthoringStates.InEditModeTrue | AuthoringStates.IsCheckedOutToOtherUserFalse, currentState2) || ConsoleNode.IsValidStateForNode(AuthoringStates.IsCheckedOutToCurrentUserTrue, currentState2)) && ConsoleNode.IsValidStateForNode(AuthoringStates.IsDocLibListItemTrue | AuthoringStates.InSharedView | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.ContentApprovalEnabledTrue | AuthoringStates.IsApprovalWorkflowConfiguredFalse, currentState2))
		{
			return true;
		}
		return ConsoleNode.IsValidStateForNode(RequiredStates, currentState2);
	}
}
