using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002413 RID: 9235
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class DiscardCheckoutCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016B0F RID: 92943 RVA: 0x008AA203 File Offset: 0x008A8403
		public DiscardCheckoutCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CD4 RID: 27860
		// (get) Token: 0x06016B10 RID: 92944 RVA: 0x008AA20C File Offset: 0x008A840C
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupDiscardCheckout";
			}
		}

		// Token: 0x06016B11 RID: 92945 RVA: 0x008AA214 File Offset: 0x008A8414
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == this.ClientSideCommandId)
			{
				try
				{
					SPPageStateContext.ContextualFile.UndoCheckOut();
					ULS.SendTraceTag(909402981U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Checkout discarded for current page: {0}", new object[] { this.parentStateControl.ContextUri });
					PageStateUtilities.CleanRedirect(this.parentStateControl.ContextUri, false, true);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(909402993U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to discard page ({0}) checkout: {1}", new object[]
					{
						this.parentStateControl.ContextUri,
						ex.Message
					});
					base.SetGenericErrorMessage(ex);
				}
			}
		}

		// Token: 0x17006CD5 RID: 27861
		// (get) Token: 0x06016B12 RID: 92946 RVA: 0x008AA2CC File Offset: 0x008A84CC
		public override string HandlerCommand
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("if (confirm('");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateExitNoSaveConfirmation", new object[0])));
				stringBuilder.Append("')) {");
				stringBuilder.Append(base.DefaultPostbackHandlerCommand);
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006CD6 RID: 27862
		// (get) Token: 0x06016B13 RID: 92947 RVA: 0x008AA332 File Offset: 0x008A8532
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isDiscardCheckoutEnabled();";
			}
		}
	}
}
