using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RejectCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupReject";

	protected override string WaitForCallbackStringId => "PageStateWaitScreenRejecting";

	public override string HandlerCommand => base.DefaultCallbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isRejectEnabled();";

	public RejectCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		ApproveCommandHandler.HandleWorkflowPostback(this, eventArgument);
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
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
			SPPageStateContext.ContextualListItem.ModerationInformation.Status = SPModerationStatusType.Denied;
			SPPageStateContext.ContextualListItem.ModerationInformation.Comment = value;
			SPPageStateContext.ContextualListItem.Update();
			ULS.SendTraceTag(909404213u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Rejected page: {0}", parentStateControl.ContextUri);
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(1664444467u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to reject page {0} with exception {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationRejected"));
	}
}
