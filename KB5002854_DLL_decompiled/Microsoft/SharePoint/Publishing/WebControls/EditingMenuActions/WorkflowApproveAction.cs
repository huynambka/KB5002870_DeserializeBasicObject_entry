using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowApproveAction : BaseApproveAction
{
	public override AuthoringStates RequiredStates => WorkflowApproveActionRequiredStates;

	public override SPBasePermissions UserRights => WorkflowApproveActionUserRights;

	internal static SPBasePermissions WorkflowApproveActionUserRights => (SPBasePermissions)1;

	internal static AuthoringStates WorkflowApproveActionRequiredStates => AuthoringStates.IsApprovalWorkflowConfiguredTrue | AuthoringStates.IsApprovalWorkflowTaskActiveForUserTrue;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0031: Expected O, but got Unknown
		if (!(eventArgument == "approvePage") || !ConsoleUtilities.GetIsSchedulingInformationValid())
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
			ULS.SendTraceTag(930035828u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to approve page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "approvePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
