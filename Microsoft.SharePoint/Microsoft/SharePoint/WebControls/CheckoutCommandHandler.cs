using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002410 RID: 9232
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class CheckoutCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
	{
		// Token: 0x06016AFC RID: 92924 RVA: 0x008A9EBA File Offset: 0x008A80BA
		public CheckoutCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CC9 RID: 27849
		// (get) Token: 0x06016AFD RID: 92925 RVA: 0x008A9EC3 File Offset: 0x008A80C3
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenCheckingOut";
			}
		}

		// Token: 0x17006CCA RID: 27850
		// (get) Token: 0x06016AFE RID: 92926 RVA: 0x008A9ECA File Offset: 0x008A80CA
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupCheckout";
			}
		}

		// Token: 0x06016AFF RID: 92927 RVA: 0x008A9ED1 File Offset: 0x008A80D1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016B00 RID: 92928 RVA: 0x008A9ED4 File Offset: 0x008A80D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			SPListItem listItem = SPContext.Current.ListItem;
			try
			{
				if (listItem != null && listItem.File != null)
				{
					if (!SPUtility.IsCheckedOut(listItem))
					{
						listItem.File.CheckOut();
						SPPageStateContext.SetAuthoredItemInformation(this.Page, this.parentStateControl.CurrentItemVersion, this.parentStateControl.CurrentItemCheckoutOwner);
						ULS.SendTraceTag(909402418U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Console: Checked out current page: {0}", new object[] { this.parentStateControl.ContextUri });
					}
					else
					{
						base.SetGenericBlockingMessage(SPResource.GetString("PageStatePageCheckedOutBySomebodyElse", new object[0]));
					}
				}
			}
			catch (SPException ex)
			{
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationFileCheckedOut", new object[0]));
		}

		// Token: 0x17006CCB RID: 27851
		// (get) Token: 0x06016B01 RID: 92929 RVA: 0x008A9FAC File Offset: 0x008A81AC
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultCallbackHandlerCommand;
			}
		}

		// Token: 0x17006CCC RID: 27852
		// (get) Token: 0x06016B02 RID: 92930 RVA: 0x008A9FB4 File Offset: 0x008A81B4
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isCheckoutEnabled();";
			}
		}

		// Token: 0x0400E80B RID: 59403
		private const string PostBackArgument = "checkout";
	}
}
