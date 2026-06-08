using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002414 RID: 9236
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class OverrideCheckoutCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
	{
		// Token: 0x06016B14 RID: 92948 RVA: 0x008AA339 File Offset: 0x008A8539
		public OverrideCheckoutCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CD7 RID: 27863
		// (get) Token: 0x06016B15 RID: 92949 RVA: 0x008AA342 File Offset: 0x008A8542
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupOverrideCheckout";
			}
		}

		// Token: 0x06016B16 RID: 92950 RVA: 0x008AA349 File Offset: 0x008A8549
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B17 RID: 92951 RVA: 0x008AA34C File Offset: 0x008A854C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			try
			{
				if (string.Equals(SPPageStateContext.AuthoredItemOwner, this.parentStateControl.CurrentItemCheckoutOwner, StringComparison.OrdinalIgnoreCase))
				{
					SPFile contextualFile = SPPageStateContext.ContextualFile;
					contextualFile.UndoCheckOut();
					contextualFile.CheckOut();
					ULS.SendTraceTag(909403446U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Console: Successful override of checkout on current page: {0}", new object[] { this.parentStateControl.ContextUri });
				}
				else
				{
					ULS.SendTraceTag(909403447U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Console: Current checkout not overridden due to version conflict: {0}", new object[] { this.parentStateControl.ContextUri });
					base.SetGenericErrorMessage(SPResource.GetString("PageStatePageOverrideCheckoutVersionConflict", new object[0]));
				}
			}
			catch (SPException ex)
			{
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationOverrideCheckout", new object[0]));
		}

		// Token: 0x17006CD8 RID: 27864
		// (get) Token: 0x06016B18 RID: 92952 RVA: 0x008AA42C File Offset: 0x008A862C
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultCallbackHandlerCommand;
			}
		}

		// Token: 0x17006CD9 RID: 27865
		// (get) Token: 0x06016B19 RID: 92953 RVA: 0x008AA434 File Offset: 0x008A8634
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isOverrideCheckoutEnabled();";
			}
		}
	}
}
