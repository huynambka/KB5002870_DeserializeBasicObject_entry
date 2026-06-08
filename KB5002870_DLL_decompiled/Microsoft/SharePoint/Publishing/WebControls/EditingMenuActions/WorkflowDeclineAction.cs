using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowDeclineAction : BaseDeclineAction
{
	public override AuthoringStates RequiredStates => WorkflowApproveAction.WorkflowApproveActionRequiredStates;

	public override SPBasePermissions UserRights => WorkflowApproveAction.WorkflowApproveActionUserRights;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0029: Expected O, but got Unknown
		if (!(eventArgument == "declinePage"))
		{
			return;
		}
		try
		{
			ICachedWorkflowTask currentUserApprovalTask = WorkflowUtilities.GetCurrentUserApprovalTask(ConsoleUtilities.ContextualListItemCached);
			ConsoleUtilities.CleanRedirect(WorkflowUtilities.GetTaskNavigationUrl(currentUserApprovalTask));
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(930035833u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to decline page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "declinePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
