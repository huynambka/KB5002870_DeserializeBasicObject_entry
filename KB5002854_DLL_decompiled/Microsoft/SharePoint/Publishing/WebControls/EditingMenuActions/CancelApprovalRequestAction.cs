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
public sealed class CancelApprovalRequestAction : ConsoleAction
{
	private const string CancelApprovalRequestPostBackEventArgument = "cancelPageApprovalRequest";

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.InSharedView | AuthoringStates.IsItemWaitingForApprovalTrue | AuthoringStates.MinorVersionsEnabledTrue | AuthoringStates.IsApprovalWorkflowConfiguredFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "cancelPageApprovalRequest");

	public CancelApprovalRequestAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CancelPageApprovalRequest"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_007b: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (!(eventArgument == "cancelPageApprovalRequest"))
		{
			return;
		}
		try
		{
			if (ConsoleUtilities.ContextualListItem.ModerationInformation != null && (int)ConsoleUtilities.ContextualListItem.ModerationInformation.Status == 2)
			{
				ConsoleUtilities.ContextualFile.UnPublish(string.Empty);
			}
			ULS.SendTraceTag(930036018u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Canceled approval request of current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459567u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to cancel approval request for page: {0}", ((Exception)(object)ex2).Message);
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
