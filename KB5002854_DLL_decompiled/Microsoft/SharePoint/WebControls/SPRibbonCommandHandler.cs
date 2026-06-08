using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class SPRibbonCommandHandler : WebControl
{
	internal const string DefaultCallbackPreambleStatements = "__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();";

	protected SPPageStateControl parentStateControl;

	protected string waitScreenTitle;

	protected string waitScreenText;

	protected string CallbackPreamble
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.popupWaitScreen('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(waitScreenTitle));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(waitScreenText));
			stringBuilder.Append("');");
			stringBuilder.Append("__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();");
			return stringBuilder.ToString();
		}
	}

	protected virtual string WaitForCallbackStringId => "PageStateWaitScreenBody";

	protected string DefaultCallbackHandlerCommand => CallbackPreamble + Page.ClientScript.GetCallbackEventReference(this, "'" + ClientSideCommandId + "'", "SP.Ribbon.PageState.Handlers.GenericCompleteHandler", "SP.Ribbon.PageState.Handlers.GenericError", useAsync: true);

	public string DefaultPostbackHandlerCommand => Page.ClientScript.GetPostBackEventReference(this, ClientSideCommandId);

	protected string WorkflowPostbackCommand
	{
		get
		{
			if (SPPageStateContext.ApprovalWorkflowConfigured)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(BuildReturnValue(string.Empty));
				stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
				stringBuilder.Append(DefaultPostbackHandlerCommand);
				return stringBuilder.ToString();
			}
			return null;
		}
	}

	protected string DefaultSwitchModeHandlerCommand
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (PageState['ViewModeIsEdit'] != null) {");
			stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
			stringBuilder.Append(DefaultPostbackHandlerCommand);
			stringBuilder.Append("}else{");
			stringBuilder.Append(CallbackPreamble);
			stringBuilder.Append(Page.ClientScript.GetCallbackEventReference(this, "'" + ClientSideCommandId + "'", "SP.Ribbon.PageState.Handlers.GenericCompleteHandler", "SP.Ribbon.PageState.Handlers.GenericErrorHandler", useAsync: true));
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}

	public virtual string HandlerCommand => string.Empty;

	public virtual string IsEnabledHandler => string.Empty;

	public virtual string ClientSideCommandId => string.Empty;

	protected SPRibbonCommandHandler(SPPageStateControl psc)
	{
		parentStateControl = psc;
		waitScreenTitle = SPResource.GetString("PageStateWaitScreenTitle");
		waitScreenText = SPResource.GetString(WaitForCallbackStringId);
	}

	protected void RefreshPageState()
	{
		parentStateControl.OnPageStateChanged();
		parentStateControl.PopulateStates();
		parentStateControl.PopulateStatusMessages();
	}

	protected string BuildReturnValue(string notification)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("document.forms['");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name));
		stringBuilder.Append("'].elements['");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPPageStateContext.AuthoringItemFormField));
		stringBuilder.Append("'].value=");
		if (parentStateControl != null && parentStateControl.IsPageSaveConflict && !string.IsNullOrEmpty(SPPageStateContext.AuthoredItemVersion))
		{
			stringBuilder.Append(SPPageStateContext.AuthoredItemVersion);
		}
		else
		{
			stringBuilder.Append(parentStateControl.CurrentItemVersion);
		}
		stringBuilder.Append(";");
		stringBuilder.Append("var result = {");
		stringBuilder.Append("'Notification' : '");
		if (!parentStateControl.HasError)
		{
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(notification));
		}
		stringBuilder.Append("'};");
		stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.CallbackResult = result;");
		stringBuilder.Append(parentStateControl.SerializedPageState);
		stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.PageState = PageState;");
		stringBuilder.Append(parentStateControl.SerializedPageStatusMessages);
		stringBuilder.Append("var error=");
		stringBuilder.Append(parentStateControl.SerializedErrorState);
		stringBuilder.Append("; SP.Ribbon.PageState.NativeErrorState=error;");
		stringBuilder.Append(";");
		return stringBuilder.ToString();
	}

	public void SetGenericErrorMessage(Exception e)
	{
		string genericErrorMessage = SPResource.GetString("PageStateGenericSPException", e.Message);
		SetGenericErrorMessage(genericErrorMessage);
	}

	public void SetGenericErrorMessage(string s)
	{
		parentStateControl.SetErrorCondition(s, 1u, new string[1] { SPResource.GetString("PageStateExitNoSaveButton") }, new string[1] { parentStateControl.GetClientSideCommandAction(SPPageStateControl.TransitionCommandHandler.DontSaveAndStopEdit) });
	}

	public void SetGenericBlockingMessage(string s)
	{
		parentStateControl.SetGenericBlockingMessage(s);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
	}
}
