using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002418 RID: 9240
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ApproveCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
	{
		// Token: 0x06016B30 RID: 92976 RVA: 0x008AA872 File Offset: 0x008A8A72
		public ApproveCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CE5 RID: 27877
		// (get) Token: 0x06016B31 RID: 92977 RVA: 0x008AA87B File Offset: 0x008A8A7B
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupApprove";
			}
		}

		// Token: 0x17006CE6 RID: 27878
		// (get) Token: 0x06016B32 RID: 92978 RVA: 0x008AA882 File Offset: 0x008A8A82
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenApproving";
			}
		}

		// Token: 0x06016B33 RID: 92979 RVA: 0x008AA88C File Offset: 0x008A8A8C
		internal static void HandleWorkflowPostback(SPRibbonCommandHandler handler, string eventArgument)
		{
			if (eventArgument == handler.ClientSideCommandId)
			{
				try
				{
					SPWorkflowTask currentUserApprovalTask = PageStateUtilities.GetCurrentUserApprovalTask(SPPageStateContext.ContextualListItem);
					if (currentUserApprovalTask != null)
					{
						SPUtility.Redirect(PageStateUtilities.GetTaskNavigationUrl(currentUserApprovalTask), SPRedirectFlags.DoNotEndResponse, HttpContext.Current);
					}
					else
					{
						handler.SetGenericBlockingMessage(SPResource.GetString("PageStateNoApprovalTaskFound", new object[0]));
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(947531887U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to go to workflow approval page: {0} ", new object[] { ex.Message });
					handler.SetGenericErrorMessage(ex);
				}
			}
		}

		// Token: 0x06016B34 RID: 92980 RVA: 0x008AA924 File Offset: 0x008A8B24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			ApproveCommandHandler.HandleWorkflowPostback(this, eventArgument);
		}

		// Token: 0x06016B35 RID: 92981 RVA: 0x008AA92D File Offset: 0x008A8B2D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B36 RID: 92982 RVA: 0x008AA930 File Offset: 0x008A8B30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			string workflowPostbackCommand = base.WorkflowPostbackCommand;
			if (!string.IsNullOrEmpty(workflowPostbackCommand))
			{
				return workflowPostbackCommand;
			}
			this.ApproveFileWithComments();
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationApproved", new object[0]));
		}

		// Token: 0x06016B37 RID: 92983 RVA: 0x008AA970 File Offset: 0x008A8B70
		protected void ApproveFileWithComments()
		{
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
				SPPageStateContext.ContextualFile.Approve(value);
			}
			catch (SPException ex)
			{
				base.SetGenericErrorMessage(ex);
			}
			ULS.SendTraceTag(909404008U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Approved page: {0}", new object[] { this.parentStateControl.ContextUri });
		}

		// Token: 0x17006CE7 RID: 27879
		// (get) Token: 0x06016B38 RID: 92984 RVA: 0x008AA9E8 File Offset: 0x008A8BE8
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultCallbackHandlerCommand;
			}
		}

		// Token: 0x17006CE8 RID: 27880
		// (get) Token: 0x06016B39 RID: 92985 RVA: 0x008AA9F0 File Offset: 0x008A8BF0
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isApproveEnabled();";
			}
		}
	}
}
