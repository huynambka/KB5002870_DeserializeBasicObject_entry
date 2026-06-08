using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ApproveCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupApprove";

	protected override string WaitForCallbackStringId => "PageStateWaitScreenApproving";

	public override string HandlerCommand => base.DefaultCallbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isApproveEnabled();";

	public ApproveCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	internal static void HandleWorkflowPostback(SPRibbonCommandHandler handler, string eventArgument)
	{
		if (!(eventArgument == handler.ClientSideCommandId))
		{
			return;
		}
		try
		{
			SPWorkflowTask currentUserApprovalTask = PageStateUtilities.GetCurrentUserApprovalTask(SPPageStateContext.ContextualListItem);
			if (currentUserApprovalTask != null)
			{
				SPUtility.Redirect(PageStateUtilities.GetTaskNavigationUrl(currentUserApprovalTask), SPRedirectFlags.DoNotEndResponse, HttpContext.Current);
			}
			else
			{
				handler.SetGenericBlockingMessage(SPResource.GetString("PageStateNoApprovalTaskFound"));
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(947531887u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to go to workflow approval page: {0} ", ex.Message);
			handler.SetGenericErrorMessage(ex);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		HandleWorkflowPostback(this, eventArgument);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string evtHandler)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetCallbackResult()
	{
		string workflowPostbackCommand = base.WorkflowPostbackCommand;
		if (!string.IsNullOrEmpty(workflowPostbackCommand))
		{
			return workflowPostbackCommand;
		}
		ApproveFileWithComments();
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationApproved"));
	}

	protected void ApproveFileWithComments()
	{
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
			SPPageStateContext.ContextualFile.Approve(value);
		}
		catch (SPException genericErrorMessage)
		{
			SetGenericErrorMessage(genericErrorMessage);
		}
		ULS.SendTraceTag(909404008u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Approved page: {0}", parentStateControl.ContextUri);
	}
}
