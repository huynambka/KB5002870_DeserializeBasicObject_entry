using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PublishCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
{
	protected override string WaitForCallbackStringId => "PageStateWaitScreenPublishing";

	public override string ClientSideCommandId => "PageStateGroupPublish";

	public override string HandlerCommand => base.DefaultSwitchModeHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isPublishEnabled();";

	public PublishCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string evtHandler)
	{
	}

	internal static void LaunchDefaultApprovalWorkflow(SPListItem item, Guid approvalWorkflowId, string sourceParam)
	{
		SPList parentList = item.ParentList;
		if (parentList.WorkflowAssociations.UpdateAssociationsToLatestVersion())
		{
			parentList.Lists.SetListsStateAsDirty();
			SPList list = parentList.ParentWeb.GetList(SPResourcePath.GetDecodedUrlOrDefault(parentList.RootFolder.ServerRelativePath));
			approvalWorkflowId = list.DefaultContentApprovalWorkflowId;
		}
		string url = (string.IsNullOrEmpty(sourceParam) ? SPPageStateContext.RealCurrentUri.PathAndQuery : sourceParam);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUtility.DetermineLayoutsUrl(null, HttpContext.Current, includeLCID: false, doNotInitWeb: false));
		stringBuilder.Append("IniWrkflIp.aspx");
		stringBuilder.Append("?List=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(parentList.ID.ToString()));
		stringBuilder.Append("&ID=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item.ID.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("&TemplateId=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(approvalWorkflowId.ToString()));
		stringBuilder.Append("&Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(PageStateUtilities.CleanDisplayModeUrl(url)));
		PageStateUtilities.CleanRedirect(stringBuilder.ToString(), encodeUrl: true, endResponse: true);
	}

	private void Publish()
	{
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
		if (SPPageStateContext.ContextualFile.CheckOutType != SPFile.SPCheckOutType.None)
		{
			SPPageStateContext.ContextualFile.CheckIn(value);
			ULS.SendTraceTag(909403448u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Checked in current page: {0}", parentStateControl.ContextUri);
		}
		Guid defaultContentApprovalWorkflowId = SPPageStateContext.ContextualListItem.ParentList.DefaultContentApprovalWorkflowId;
		if (defaultContentApprovalWorkflowId != Guid.Empty)
		{
			LaunchDefaultApprovalWorkflow(SPPageStateContext.ContextualListItem, defaultContentApprovalWorkflowId, null);
			return;
		}
		if (SPPageStateContext.ContextualList.EnableMinorVersions)
		{
			SPPageStateContext.ContextualFile.Publish(value);
			ULS.SendTraceTag(909403449u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Published current page: {0}", parentStateControl.ContextUri);
		}
		if (SPPageStateContext.ContextualList.EnableModeration)
		{
			SPPageStateContext.ContextualFile.Approve(value);
			ULS.SendTraceTag(909403489u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Approved current page: {0}", parentStateControl.ContextUri);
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
			Publish();
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(909403505u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to publish page ({0}) : {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationFilePublished"));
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
				Publish();
				PageStateUtilities.CleanRedirect(parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(909403510u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to publish page ({0}) : {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
	}
}
