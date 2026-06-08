using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SubmitForApprovalCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupSubmitForApproval";

	protected override string WaitForCallbackStringId => "PageStateWaitScreenSubmittingForApproval";

	public override string HandlerCommand => base.DefaultSwitchModeHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isSubmitForApprovalEnabled();";

	public SubmitForApprovalCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string evtHandler)
	{
	}

	private void SubmitForApproval()
	{
		SPList contextualList = SPPageStateContext.ContextualList;
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
		if (SPPageStateContext.ContextualFile.CheckOutType != SPFile.SPCheckOutType.None)
		{
			SPPageStateContext.ContextualFile.CheckIn(value);
			ULS.SendTraceTag(909403698u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Checked in current page: {0}", parentStateControl.ContextUri);
		}
		Guid defaultContentApprovalWorkflowId = SPPageStateContext.ContextualListItem.ParentList.DefaultContentApprovalWorkflowId;
		if (defaultContentApprovalWorkflowId != Guid.Empty)
		{
			PublishCommandHandler.LaunchDefaultApprovalWorkflow(SPPageStateContext.ContextualListItem, defaultContentApprovalWorkflowId, null);
		}
		else if (contextualList.EnableModeration)
		{
			SPPageStateContext.ContextualFile.Publish(value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetCallbackResult()
	{
		try
		{
			string workflowPostbackCommand = base.WorkflowPostbackCommand;
			if (!string.IsNullOrEmpty(workflowPostbackCommand))
			{
				return workflowPostbackCommand;
			}
			SubmitForApproval();
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(909403700u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to submit page ({0}) for approval: {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationFileSubmittedForApproval"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (!(eventArgument == ClientSideCommandId))
		{
			return;
		}
		try
		{
			if (parentStateControl.EnsureItemSavedIfEditMode(forceSave: false))
			{
				SubmitForApproval();
				PageStateUtilities.CleanRedirect(parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(909403759u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to submit page ({0}) for approval: {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
	}
}
