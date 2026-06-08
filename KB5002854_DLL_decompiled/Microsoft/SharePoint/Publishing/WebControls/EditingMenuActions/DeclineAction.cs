using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeclineAction : BaseDeclineAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.PageIsExpiredFalse | AuthoringStates.CheckedOutVersionExistsFalse | AuthoringStates.InEditModeFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.InSharedView | AuthoringStates.IsMajorVersionFalse | AuthoringStates.IsPendingApprovalTrue | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.IsApprovalWorkflowConfiguredFalse;

	public override SPBasePermissions UserRights => ApproveAction.NonWorkflowApproveActionUserRights;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0105: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		if (!(eventArgument == "declinePage"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				if (ConsoleContext.VersionConflictExists)
				{
					ULS.SendTraceTag(930035834u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current page not declined due to version conflict: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					ConsoleNode consoleNode = new ConsoleNode();
					ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
					consoleNode2.Action = new ExitWithoutSavingAction();
					consoleNode2.Action.ID = "declinePageErrorActionExitNoSave";
					consoleNode.ChildConsoleNodes.Add(consoleNode2);
					ShowError((Exception)new SPException(), new ConsoleError(Resources.GetString("ErrorFileVersionConflictApproveOrReject"), consoleNode));
				}
				else
				{
					ConsoleUtilities.ContextualListItem.ModerationInformation.Status = (SPModerationStatusType)1;
					((SPItem)ConsoleUtilities.ContextualListItem).Update();
					ULS.SendTraceTag(930036016u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Rejected current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459563u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to decline page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode3 = new ConsoleNode();
			ConsoleNode consoleNode4 = new ConsoleNode(consoleNode3);
			consoleNode4.Action = new ExitWithoutSavingAction();
			consoleNode4.Action.ID = "declinePageErrorActionExitNoSave";
			consoleNode3.ChildConsoleNodes.Add(consoleNode4);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode3));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
