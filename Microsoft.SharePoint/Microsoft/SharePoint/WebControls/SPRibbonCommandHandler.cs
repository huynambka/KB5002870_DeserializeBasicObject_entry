using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002409 RID: 9225
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public abstract class SPRibbonCommandHandler : WebControl
	{
		// Token: 0x06016AC9 RID: 92873 RVA: 0x008A93FC File Offset: 0x008A75FC
		protected SPRibbonCommandHandler(SPPageStateControl psc)
		{
			this.parentStateControl = psc;
			this.waitScreenTitle = SPResource.GetString("PageStateWaitScreenTitle", new object[0]);
			this.waitScreenText = SPResource.GetString(this.WaitForCallbackStringId, new object[0]);
		}

		// Token: 0x17006CAE RID: 27822
		// (get) Token: 0x06016ACA RID: 92874 RVA: 0x008A9438 File Offset: 0x008A7638
		protected string CallbackPreamble
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.popupWaitScreen('");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.waitScreenTitle));
				stringBuilder.Append("','");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.waitScreenText));
				stringBuilder.Append("');");
				stringBuilder.Append("__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006CAF RID: 27823
		// (get) Token: 0x06016ACB RID: 92875 RVA: 0x008A94A5 File Offset: 0x008A76A5
		protected virtual string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenBody";
			}
		}

		// Token: 0x17006CB0 RID: 27824
		// (get) Token: 0x06016ACC RID: 92876 RVA: 0x008A94AC File Offset: 0x008A76AC
		protected string DefaultCallbackHandlerCommand
		{
			get
			{
				return this.CallbackPreamble + this.Page.ClientScript.GetCallbackEventReference(this, "'" + this.ClientSideCommandId + "'", "SP.Ribbon.PageState.Handlers.GenericCompleteHandler", "SP.Ribbon.PageState.Handlers.GenericError", true);
			}
		}

		// Token: 0x17006CB1 RID: 27825
		// (get) Token: 0x06016ACD RID: 92877 RVA: 0x008A94EA File Offset: 0x008A76EA
		public string DefaultPostbackHandlerCommand
		{
			get
			{
				return this.Page.ClientScript.GetPostBackEventReference(this, this.ClientSideCommandId);
			}
		}

		// Token: 0x17006CB2 RID: 27826
		// (get) Token: 0x06016ACE RID: 92878 RVA: 0x008A9504 File Offset: 0x008A7704
		protected string WorkflowPostbackCommand
		{
			get
			{
				if (SPPageStateContext.ApprovalWorkflowConfigured)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(this.BuildReturnValue(string.Empty));
					stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
					stringBuilder.Append(this.DefaultPostbackHandlerCommand);
					return stringBuilder.ToString();
				}
				return null;
			}
		}

		// Token: 0x17006CB3 RID: 27827
		// (get) Token: 0x06016ACF RID: 92879 RVA: 0x008A9554 File Offset: 0x008A7754
		protected string DefaultSwitchModeHandlerCommand
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("if (PageState['ViewModeIsEdit'] != null) {");
				stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
				stringBuilder.Append(this.DefaultPostbackHandlerCommand);
				stringBuilder.Append("}else{");
				stringBuilder.Append(this.CallbackPreamble);
				stringBuilder.Append(this.Page.ClientScript.GetCallbackEventReference(this, "'" + this.ClientSideCommandId + "'", "SP.Ribbon.PageState.Handlers.GenericCompleteHandler", "SP.Ribbon.PageState.Handlers.GenericErrorHandler", true));
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06016AD0 RID: 92880 RVA: 0x008A95EF File Offset: 0x008A77EF
		protected void RefreshPageState()
		{
			this.parentStateControl.OnPageStateChanged();
			this.parentStateControl.PopulateStates();
			this.parentStateControl.PopulateStatusMessages();
		}

		// Token: 0x06016AD1 RID: 92881 RVA: 0x008A9614 File Offset: 0x008A7814
		protected string BuildReturnValue(string notification)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("document.forms['");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.Page.Form.Name));
			stringBuilder.Append("'].elements['");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPPageStateContext.AuthoringItemFormField));
			stringBuilder.Append("'].value=");
			if (this.parentStateControl != null && this.parentStateControl.IsPageSaveConflict && !string.IsNullOrEmpty(SPPageStateContext.AuthoredItemVersion))
			{
				stringBuilder.Append(SPPageStateContext.AuthoredItemVersion);
			}
			else
			{
				stringBuilder.Append(this.parentStateControl.CurrentItemVersion);
			}
			stringBuilder.Append(";");
			stringBuilder.Append("var result = {");
			stringBuilder.Append("'Notification' : '");
			if (!this.parentStateControl.HasError)
			{
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(notification));
			}
			stringBuilder.Append("'};");
			stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.CallbackResult = result;");
			stringBuilder.Append(this.parentStateControl.SerializedPageState);
			stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.PageState = PageState;");
			stringBuilder.Append(this.parentStateControl.SerializedPageStatusMessages);
			stringBuilder.Append("var error=");
			stringBuilder.Append(this.parentStateControl.SerializedErrorState);
			stringBuilder.Append("; SP.Ribbon.PageState.NativeErrorState=error;");
			stringBuilder.Append(";");
			return stringBuilder.ToString();
		}

		// Token: 0x17006CB4 RID: 27828
		// (get) Token: 0x06016AD2 RID: 92882 RVA: 0x008A977B File Offset: 0x008A797B
		public virtual string HandlerCommand
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17006CB5 RID: 27829
		// (get) Token: 0x06016AD3 RID: 92883 RVA: 0x008A9782 File Offset: 0x008A7982
		public virtual string IsEnabledHandler
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17006CB6 RID: 27830
		// (get) Token: 0x06016AD4 RID: 92884 RVA: 0x008A9789 File Offset: 0x008A7989
		public virtual string ClientSideCommandId
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x06016AD5 RID: 92885 RVA: 0x008A9790 File Offset: 0x008A7990
		public void SetGenericErrorMessage(Exception e)
		{
			string @string = SPResource.GetString("PageStateGenericSPException", new object[] { e.Message });
			this.SetGenericErrorMessage(@string);
		}

		// Token: 0x06016AD6 RID: 92886 RVA: 0x008A97C0 File Offset: 0x008A79C0
		public void SetGenericErrorMessage(string s)
		{
			this.parentStateControl.SetErrorCondition(s, 1U, new string[] { SPResource.GetString("PageStateExitNoSaveButton", new object[0]) }, new string[] { this.parentStateControl.GetClientSideCommandAction(SPPageStateControl.TransitionCommandHandler.DontSaveAndStopEdit) });
		}

		// Token: 0x06016AD7 RID: 92887 RVA: 0x008A980C File Offset: 0x008A7A0C
		public void SetGenericBlockingMessage(string s)
		{
			this.parentStateControl.SetGenericBlockingMessage(s);
		}

		// Token: 0x06016AD8 RID: 92888 RVA: 0x008A981A File Offset: 0x008A7A1A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
		}

		// Token: 0x06016AD9 RID: 92889 RVA: 0x008A981C File Offset: 0x008A7A1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderEndTag(HtmlTextWriter writer)
		{
		}

		// Token: 0x0400E807 RID: 59399
		internal const string DefaultCallbackPreambleStatements = "__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();";

		// Token: 0x0400E808 RID: 59400
		protected SPPageStateControl parentStateControl;

		// Token: 0x0400E809 RID: 59401
		protected string waitScreenTitle;

		// Token: 0x0400E80A RID: 59402
		protected string waitScreenText;
	}
}
