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
	// Token: 0x0200241A RID: 9242
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class DeleteCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016B42 RID: 92994 RVA: 0x008AAB27 File Offset: 0x008A8D27
		public DeleteCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CED RID: 27885
		// (get) Token: 0x06016B43 RID: 92995 RVA: 0x008AAB30 File Offset: 0x008A8D30
		public override string ClientSideCommandId
		{
			get
			{
				return "DeletePage";
			}
		}

		// Token: 0x06016B44 RID: 92996 RVA: 0x008AAB38 File Offset: 0x008A8D38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
			if (contextualListItem == null)
			{
				return;
			}
			try
			{
				if (SPContext.Current.Site.WebApplication.RecycleBinEnabled)
				{
					contextualListItem.Recycle();
					ULS.SendTraceTag(1664120165U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Item {0} is sent to Recycle bin.", new object[] { this.parentStateControl.ContextUri });
				}
				else
				{
					ULS.SendTraceTag(1664120166U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Item {0} is deleted.", new object[] { this.parentStateControl.ContextUri });
					contextualListItem.Delete();
				}
				SPWeb contextualWeb = SPPageStateContext.ContextualWeb;
				string url = contextualWeb.Url;
				string text;
				if (SPPageStateContext.ContextualList.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					text = SPUtility.ConcatUrls(url, SPUtility.ContextLayoutsFolder + "/listform.aspx");
				}
				else
				{
					text = url;
				}
				PageStateUtilities.CleanRedirect(text, true, true);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1664120167U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to delete/recycle item ({0}) : {1}", new object[]
				{
					this.parentStateControl.ContextUri,
					ex.Message
				});
				base.SetGenericErrorMessage(ex);
			}
		}

		// Token: 0x17006CEE RID: 27886
		// (get) Token: 0x06016B45 RID: 92997 RVA: 0x008AAC6C File Offset: 0x008A8E6C
		public override string HandlerCommand
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("if (confirm('");
				if (SPContext.Current.Site.WebApplication.RecycleBinEnabled)
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateRecycleConfirmation", new object[0])));
				}
				else
				{
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateDeleteConfirmation", new object[0])));
				}
				stringBuilder.Append("')) {");
				stringBuilder.Append(base.DefaultPostbackHandlerCommand);
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006CEF RID: 27887
		// (get) Token: 0x06016B46 RID: 92998 RVA: 0x008AAD06 File Offset: 0x008A8F06
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isDeleteEnabled();";
			}
		}
	}
}
