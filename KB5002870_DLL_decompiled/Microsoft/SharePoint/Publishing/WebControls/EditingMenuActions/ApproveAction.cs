using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ApproveAction : BaseApproveAction
{
	public override AuthoringStates RequiredStates => ApproveActionRequiredStates | AuthoringStates.IsPendingApprovalTrue | AuthoringStates.IsCheckedOutToCurrentUserFalse | AuthoringStates.InEditModeFalse;

	internal static AuthoringStates ApproveActionRequiredStates => AuthoringStates.PageIsExpiredFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.InSharedView | AuthoringStates.IsMajorVersionFalse | AuthoringStates.IsScheduledStatusFalse | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.ContentApprovalEnabledTrue | AuthoringStates.IsApprovalWorkflowConfiguredFalse;

	public override SPBasePermissions UserRights => NonWorkflowApproveActionUserRights;

	internal static SPBasePermissions NonWorkflowApproveActionUserRights => (SPBasePermissions)16;

	public ApproveAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ApprovePage"));
	}

	internal static void ExecuteRaisedPostBackEvent(ConsoleAction thisAction)
	{
		//IL_01aa: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		try
		{
			CmsSecurityUtilities.EnsureEvaluationNotExpired();
			if (!thisAction.EnsureItemSavedIfEditMode(forceSave: false) || !ConsoleUtilities.GetIsSchedulingInformationValid())
			{
				return;
			}
			if (ConsoleContext.VersionConflictExists)
			{
				ULS.SendTraceTag(930035829u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current page not approved due to version conflict: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleNode consoleNode = new ConsoleNode();
				ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
				consoleNode2.Action = new ExitWithoutSavingAction();
				consoleNode2.Action.ID = "approvePageErrorActionExitNoSave";
				consoleNode.ChildConsoleNodes.Add(consoleNode2);
				thisAction.ShowError((Exception)new SPException(), new ConsoleError(Resources.GetString("ErrorFileVersionConflictApproveOrReject"), consoleNode));
				return;
			}
			if (ConsoleUtilities.IsCheckedOutToCurrentUser(ConsoleUtilities.ContextualFile))
			{
				if (!thisAction.EnsureAllRequiredFieldsPopulated())
				{
					return;
				}
				ConsoleUtilities.ContextualFile.CheckIn(string.Empty);
				ULS.SendTraceTag(930035830u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Checked in current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			if (PublishingPage.IsPublishingPage(ConsoleUtilities.ContextualListItem) && ScheduledItem.GetIsSchedulingEnabledOnList(ConsoleUtilities.ContextualList))
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(ConsoleUtilities.ContextualListItem);
				publishingPage.Schedule();
				ULS.SendTraceTag(930035831u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Scheduled current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			else
			{
				ConsoleUtilities.ContextualFile.Approve(string.Empty);
				ULS.SendTraceTag(930035832u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Approved current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459560u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to approve page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode3 = new ConsoleNode();
			ConsoleNode consoleNode4 = new ConsoleNode(consoleNode3);
			consoleNode4.Action = new ExitWithoutSavingAction();
			consoleNode4.Action.ID = "approvePageErrorActionExitNoSave";
			consoleNode3.ChildConsoleNodes.Add(consoleNode4);
			thisAction.ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode3));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "approvePage")
		{
			ExecuteRaisedPostBackEvent(this);
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
