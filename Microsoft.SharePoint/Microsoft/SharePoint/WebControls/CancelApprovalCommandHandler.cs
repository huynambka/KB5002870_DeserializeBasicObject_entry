using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002417 RID: 9239
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class CancelApprovalCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
	{
		// Token: 0x06016B2A RID: 92970 RVA: 0x008AA72B File Offset: 0x008A892B
		public CancelApprovalCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CE2 RID: 27874
		// (get) Token: 0x06016B2B RID: 92971 RVA: 0x008AA734 File Offset: 0x008A8934
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupCancelApproval";
			}
		}

		// Token: 0x06016B2C RID: 92972 RVA: 0x008AA73B File Offset: 0x008A893B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B2D RID: 92973 RVA: 0x008AA740 File Offset: 0x008A8940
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
				ULS.SendTraceTag(909403955U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Canceled approval request of current page: {0}", new object[] { this.parentStateControl.ContextUri });
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1664444466U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to cancel approval request for page ({0}): {1}", new object[]
				{
					this.parentStateControl.ContextUri,
					ex.Message
				});
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationApprovalCancelled", new object[0]));
		}

		// Token: 0x17006CE3 RID: 27875
		// (get) Token: 0x06016B2E RID: 92974 RVA: 0x008AA838 File Offset: 0x008A8A38
		public override string HandlerCommand
		{
			get
			{
				return this.Page.ClientScript.GetCallbackEventReference(this, "'" + this.ClientSideCommandId + "'", "SP.Ribbon.PageState.Handlers.GenericCompleteHandler", "SP.Ribbon.PageState.Handlers.GenericError", true);
			}
		}

		// Token: 0x17006CE4 RID: 27876
		// (get) Token: 0x06016B2F RID: 92975 RVA: 0x008AA86B File Offset: 0x008A8A6B
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isCancelApprovalEnabled();";
			}
		}
	}
}
