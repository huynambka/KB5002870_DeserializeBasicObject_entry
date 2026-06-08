using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E96 RID: 11926
	internal sealed class MtgListToolPart : ToolPart, INamingContainer
	{
		// Token: 0x17009596 RID: 38294
		// (get) Token: 0x0601CDA0 RID: 118176 RVA: 0x009DA838 File Offset: 0x009D8A38
		// (set) Token: 0x0601CDA1 RID: 118177 RVA: 0x009DA840 File Offset: 0x009D8A40
		private MtgResultTable Table
		{
			get
			{
				return this.m_listTable;
			}
			set
			{
				this.m_listTable = value;
			}
		}

		// Token: 0x0601CDA2 RID: 118178 RVA: 0x009DA849 File Offset: 0x009D8A49
		public MtgListToolPart()
		{
			this.ChromeType = PartChromeType.None;
			base.PreRender += this.OnPreRender;
		}

		// Token: 0x0601CDA3 RID: 118179 RVA: 0x009DA86A File Offset: 0x009D8A6A
		private void OnPreRender(object sender, EventArgs e)
		{
			this.EnsureChildControls();
			this.Table.BrowseWebParts(0, 0);
		}

		// Token: 0x0601CDA4 RID: 118180 RVA: 0x009DA880 File Offset: 0x009D8A80
		protected override void CreateChildControls()
		{
			Panel panel = new Panel();
			panel.Attributes["id"] = "MtgTlPart_ListTable";
			this.Controls.Add(panel);
			this.Table = new MtgResultTable();
			panel.Controls.Add(this.Table);
			this.Table.ParentToolPane = base.ParentToolPane;
			this.AddFooter(base.ParentToolPane);
			MtgUtility.GetToolPaneState(this.Page, MtgToolPaneState.MtgAddList);
		}

		// Token: 0x0601CDA5 RID: 118181 RVA: 0x009DA8FC File Offset: 0x009D8AFC
		private void AddFooter(ToolPane toolpane)
		{
			PlaceHolder placeHolder = new PlaceHolder();
			LiteralControl literalControl = new LiteralControl("<table cellspacing='0' cellpadding='0' border='0' style='padding-left:5;padding-right:5;border-width:0px;width:100%;'><tr><td valign='Bottom' colspan='2'><table class='UserSectionFooter' style='margin-top:3px'><tr><td align='" + (Utility.IsBidiLocale(base.Web.Language) ? "left" : "right") + "'>");
			LiteralControl literalControl2 = new LiteralControl(string.Concat(new string[]
			{
				"<a id='MtgTlPart_ShowAllLink' href=\"",
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("create.aspx"), true)),
				"\">",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgShowAllLists")),
				"</a>"
			}));
			LiteralControl literalControl3 = new LiteralControl("</td></tr></table></td></tr></table>");
			placeHolder.Controls.Add(literalControl);
			placeHolder.Controls.Add(literalControl2);
			placeHolder.Controls.Add(literalControl3);
			this.Controls.Add(placeHolder);
		}

		// Token: 0x0601CDA6 RID: 118182 RVA: 0x009DA9DC File Offset: 0x009D8BDC
		public sealed override void ApplyChanges()
		{
			this.EnsureChildControls();
			Microsoft.SharePoint.WebPartPages.WebPartZone selectedZone = base.ParentToolPane.SelectedZone;
			this.Table.AddSelectedParts(selectedZone, (SPWebPartManager)base.WebPartManager);
		}

		// Token: 0x0401806F RID: 98415
		private MtgResultTable m_listTable;
	}
}
