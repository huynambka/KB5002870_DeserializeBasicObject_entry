using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002419 RID: 9241
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class RejectCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
	{
		// Token: 0x06016B3A RID: 92986 RVA: 0x008AA9F7 File Offset: 0x008A8BF7
		public RejectCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CE9 RID: 27881
		// (get) Token: 0x06016B3B RID: 92987 RVA: 0x008AAA00 File Offset: 0x008A8C00
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupReject";
			}
		}

		// Token: 0x17006CEA RID: 27882
		// (get) Token: 0x06016B3C RID: 92988 RVA: 0x008AAA07 File Offset: 0x008A8C07
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenRejecting";
			}
		}

		// Token: 0x06016B3D RID: 92989 RVA: 0x008AAA0E File Offset: 0x008A8C0E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			ApproveCommandHandler.HandleWorkflowPostback(this, eventArgument);
		}

		// Token: 0x06016B3E RID: 92990 RVA: 0x008AAA17 File Offset: 0x008A8C17
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B3F RID: 92991 RVA: 0x008AAA1C File Offset: 0x008A8C1C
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
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
				SPPageStateContext.ContextualListItem.ModerationInformation.Status = SPModerationStatusType.Denied;
				SPPageStateContext.ContextualListItem.ModerationInformation.Comment = value;
				SPPageStateContext.ContextualListItem.Update();
				ULS.SendTraceTag(909404213U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Rejected page: {0}", new object[] { this.parentStateControl.ContextUri });
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1664444467U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to reject page {0} with exception {1}", new object[]
				{
					this.parentStateControl.ContextUri,
					ex.Message
				});
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationRejected", new object[0]));
		}

		// Token: 0x17006CEB RID: 27883
		// (get) Token: 0x06016B40 RID: 92992 RVA: 0x008AAB18 File Offset: 0x008A8D18
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultCallbackHandlerCommand;
			}
		}

		// Token: 0x17006CEC RID: 27884
		// (get) Token: 0x06016B41 RID: 92993 RVA: 0x008AAB20 File Offset: 0x008A8D20
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isRejectEnabled();";
			}
		}
	}
}
