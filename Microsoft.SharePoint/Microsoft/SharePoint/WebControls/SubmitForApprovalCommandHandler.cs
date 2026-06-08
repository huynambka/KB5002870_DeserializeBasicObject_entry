using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002416 RID: 9238
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SubmitForApprovalCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
	{
		// Token: 0x06016B21 RID: 92961 RVA: 0x008AA52B File Offset: 0x008A872B
		public SubmitForApprovalCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CDE RID: 27870
		// (get) Token: 0x06016B22 RID: 92962 RVA: 0x008AA534 File Offset: 0x008A8734
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupSubmitForApproval";
			}
		}

		// Token: 0x17006CDF RID: 27871
		// (get) Token: 0x06016B23 RID: 92963 RVA: 0x008AA53B File Offset: 0x008A873B
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenSubmittingForApproval";
			}
		}

		// Token: 0x06016B24 RID: 92964 RVA: 0x008AA542 File Offset: 0x008A8742
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B25 RID: 92965 RVA: 0x008AA544 File Offset: 0x008A8744
		private void SubmitForApproval()
		{
			SPList contextualList = SPPageStateContext.ContextualList;
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
			if (SPPageStateContext.ContextualFile.CheckOutType != SPFile.SPCheckOutType.None)
			{
				SPPageStateContext.ContextualFile.CheckIn(value);
				ULS.SendTraceTag(909403698U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Checked in current page: {0}", new object[] { this.parentStateControl.ContextUri });
			}
			Guid defaultContentApprovalWorkflowId = SPPageStateContext.ContextualListItem.ParentList.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				PublishCommandHandler.LaunchDefaultApprovalWorkflow(SPPageStateContext.ContextualListItem, defaultContentApprovalWorkflowId, null);
				return;
			}
			if (contextualList.EnableModeration)
			{
				SPPageStateContext.ContextualFile.Publish(value);
			}
		}

		// Token: 0x06016B26 RID: 92966 RVA: 0x008AA5F0 File Offset: 0x008A87F0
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
				this.SubmitForApproval();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(909403700U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to submit page ({0}) for approval: {1}", new object[]
				{
					this.parentStateControl.ContextUri,
					ex.Message
				});
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationFileSubmittedForApproval", new object[0]));
		}

		// Token: 0x06016B27 RID: 92967 RVA: 0x008AA688 File Offset: 0x008A8888
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == this.ClientSideCommandId)
			{
				try
				{
					if (this.parentStateControl.EnsureItemSavedIfEditMode(false))
					{
						this.SubmitForApproval();
						PageStateUtilities.CleanRedirect(this.parentStateControl.ContextUri, false, true);
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(909403759U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to submit page ({0}) for approval: {1}", new object[]
					{
						this.parentStateControl.ContextUri,
						ex.Message
					});
					base.SetGenericErrorMessage(ex);
				}
			}
		}

		// Token: 0x17006CE0 RID: 27872
		// (get) Token: 0x06016B28 RID: 92968 RVA: 0x008AA71C File Offset: 0x008A891C
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultSwitchModeHandlerCommand;
			}
		}

		// Token: 0x17006CE1 RID: 27873
		// (get) Token: 0x06016B29 RID: 92969 RVA: 0x008AA724 File Offset: 0x008A8924
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isSubmitForApprovalEnabled();";
			}
		}
	}
}
