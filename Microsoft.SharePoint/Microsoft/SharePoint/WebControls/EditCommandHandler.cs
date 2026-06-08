using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002412 RID: 9234
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class EditCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016B09 RID: 92937 RVA: 0x008AA0C7 File Offset: 0x008A82C7
		public EditCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CD1 RID: 27857
		// (get) Token: 0x06016B0A RID: 92938 RVA: 0x008AA0D0 File Offset: 0x008A82D0
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupEdit";
			}
		}

		// Token: 0x06016B0B RID: 92939 RVA: 0x008AA0D8 File Offset: 0x008A82D8
		private static string WebPartOpenToolPaneJavascript(Page currentPage, int toolPaneID, bool showWebPartDesignModeOnly)
		{
			HtmlForm htmlForm = null;
			if (currentPage != null)
			{
				htmlForm = currentPage.Form;
			}
			if (htmlForm == null)
			{
				return string.Empty;
			}
			string name = htmlForm.Name;
			bool flag = 0 != toolPaneID;
			string text = (flag ? "1" : "0");
			string text2 = (flag ? "1" : "0");
			string text3 = toolPaneID.ToString(CultureInfo.InvariantCulture);
			string text4 = PageStateUtilities.SetFormFieldInJavascript(name, "MSOLayout_InDesignMode", text);
			if (!showWebPartDesignModeOnly)
			{
				text4 += PageStateUtilities.SetFormFieldInJavascript(name, "MSOAuthoringConsole_FormContext", text2);
			}
			string text5;
			if (flag)
			{
				text5 = "'" + WebPartManager.DesignDisplayMode.Name + "'";
			}
			else
			{
				text5 = "'" + WebPartManager.BrowseDisplayMode.Name + "'";
			}
			text4 += PageStateUtilities.SetFormFieldInJavascript(name, "MSOSPWebPartManager_DisplayModeName", text5);
			if (1 != toolPaneID)
			{
				text4 += PageStateUtilities.SetFormFieldInJavascript(name, "MSOTlPn_View", text3);
			}
			return text4;
		}

		// Token: 0x17006CD2 RID: 27858
		// (get) Token: 0x06016B0C RID: 92940 RVA: 0x008AA1D0 File Offset: 0x008A83D0
		public override string HandlerCommand
		{
			get
			{
				return EditCommandHandler.WebPartOpenToolPaneJavascript(this.Page, 1, false) + this.Page.ClientScript.GetPostBackEventReference(this, "edit");
			}
		}

		// Token: 0x17006CD3 RID: 27859
		// (get) Token: 0x06016B0D RID: 92941 RVA: 0x008AA1FA File Offset: 0x008A83FA
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isEditEnabled();";
			}
		}

		// Token: 0x06016B0E RID: 92942 RVA: 0x008AA201 File Offset: 0x008A8401
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
		}

		// Token: 0x0400E80C RID: 59404
		internal const string WssJavascriptSwitchToDesignModeTrue = "1";

		// Token: 0x0400E80D RID: 59405
		internal const string WssJavascriptSwitchToDesignModeFalse = "0";

		// Token: 0x0400E80E RID: 59406
		internal const string CmsJavascriptSwitchToFormEditModeTrue = "1";

		// Token: 0x0400E80F RID: 59407
		internal const string CmsJavascriptSwitchToFormEditModeFalse = "0";

		// Token: 0x0400E810 RID: 59408
		private const string PostBackArgument = "edit";
	}
}
