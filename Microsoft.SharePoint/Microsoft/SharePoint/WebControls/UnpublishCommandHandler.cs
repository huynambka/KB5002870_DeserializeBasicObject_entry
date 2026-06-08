using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002415 RID: 9237
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class UnpublishCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
	{
		// Token: 0x06016B1A RID: 92954 RVA: 0x008AA43B File Offset: 0x008A863B
		public UnpublishCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CDA RID: 27866
		// (get) Token: 0x06016B1B RID: 92955 RVA: 0x008AA444 File Offset: 0x008A8644
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupUnpublish";
			}
		}

		// Token: 0x17006CDB RID: 27867
		// (get) Token: 0x06016B1C RID: 92956 RVA: 0x008AA44B File Offset: 0x008A864B
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenUnpublishing";
			}
		}

		// Token: 0x06016B1D RID: 92957 RVA: 0x008AA452 File Offset: 0x008A8652
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B1E RID: 92958 RVA: 0x008AA454 File Offset: 0x008A8654
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			try
			{
				SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
				if (contextualListItem != null && contextualListItem.File != null)
				{
					contextualListItem.File.UnPublish(string.Empty);
					ULS.SendTraceTag(909403512U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "unpublished page : {0}", new object[] { this.parentStateControl.ContextUri });
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(909403513U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to unpublish page ({0}) : {1}", new object[]
				{
					this.parentStateControl.ContextUri,
					ex.Message
				});
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationFileUnpublished", new object[0]));
		}

		// Token: 0x17006CDC RID: 27868
		// (get) Token: 0x06016B1F RID: 92959 RVA: 0x008AA51C File Offset: 0x008A871C
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultCallbackHandlerCommand;
			}
		}

		// Token: 0x17006CDD RID: 27869
		// (get) Token: 0x06016B20 RID: 92960 RVA: 0x008AA524 File Offset: 0x008A8724
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isUnpublishEnabled();";
			}
		}
	}
}
