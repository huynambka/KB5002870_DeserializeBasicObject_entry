using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CancelApprovalCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupCancelApproval";

	public override string HandlerCommand => Page.ClientScript.GetCallbackEventReference(this, "'" + ClientSideCommandId + "'", "SP.Ribbon.PageState.Handlers.GenericCompleteHandler", "SP.Ribbon.PageState.Handlers.GenericError", useAsync: true);

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isCancelApprovalEnabled();";

	public CancelApprovalCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string evtHandler)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetCallbackResult()
	{
		try
		{
			if (SPPageStateContext.ContextualListItem.ModerationInformation != null && SPPageStateContext.ContextualListItem.ModerationInformation.Status == SPModerationStatusType.Pending)
			{
				SPPageStateContext.ContextualFile.UnPublish(string.Empty);
			}
			SPWorkflow runningDefaultApprovalWorkflow = PageStateUtilities.GetRunningDefaultApprovalWorkflow(SPPageStateContext.ContextualListItem);
			if (runningDefaultApprovalWorkflow != null)
			{
				PageStateUtilities.CancelWorkflowAppropriately(runningDefaultApprovalWorkflow, SPContext.GetContext(HttpContext.Current).Site);
			}
			ULS.SendTraceTag(909403955u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Canceled approval request of current page: {0}", parentStateControl.ContextUri);
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(1664444466u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to cancel approval request for page ({0}): {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationApprovalCancelled"));
	}
}
