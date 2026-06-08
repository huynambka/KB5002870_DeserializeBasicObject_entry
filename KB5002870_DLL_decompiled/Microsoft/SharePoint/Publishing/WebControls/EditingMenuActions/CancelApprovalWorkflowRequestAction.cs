using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CancelApprovalWorkflowRequestAction : ConsoleAction
{
	private const string CancelApprovalWorkflowRequestPostBackEventArgument = "cancelPageApprovalWorkflowRequest";

	public override AuthoringStates RequiredStates => AuthoringStates.IsApprovalWorkflowCancelEnabledTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "cancelPageApprovalWorkflowRequest");

	public CancelApprovalWorkflowRequestAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CancelPageApprovalRequest"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0097: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (!(eventArgument == "cancelPageApprovalWorkflowRequest"))
		{
			return;
		}
		try
		{
			if (ConsoleUtilities.ContextualListItem.ModerationInformation != null && (int)ConsoleUtilities.ContextualListItem.ModerationInformation.Status == 2)
			{
				ConsoleUtilities.ContextualFile.UnPublish(string.Empty);
			}
			SPWorkflow runningDefaultApprovalWorkflow = WorkflowUtilities.GetRunningDefaultApprovalWorkflow(ConsoleUtilities.ContextualListItem);
			if (runningDefaultApprovalWorkflow != null)
			{
				ConsoleUtilities.CancelWorkflowAppropriately(runningDefaultApprovalWorkflow, ConsoleUtilities.ContextualSite);
			}
			ULS.SendTraceTag(947549288u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Canceled approval workflow request of current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(947549289u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to cancel approval workflow request for page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "declinePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
	}
}
