using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MtgListToolPart : ToolPart, INamingContainer
{
	private MtgResultTable m_listTable;

	private MtgResultTable Table
	{
		get
		{
			return m_listTable;
		}
		set
		{
			m_listTable = value;
		}
	}

	public MtgListToolPart()
	{
		ChromeType = PartChromeType.None;
		base.PreRender += OnPreRender;
	}

	private void OnPreRender(object sender, EventArgs e)
	{
		EnsureChildControls();
		Table.BrowseWebParts(0, 0);
	}

	protected override void CreateChildControls()
	{
		Panel panel = new Panel();
		panel.Attributes["id"] = "MtgTlPart_ListTable";
		Controls.Add(panel);
		Table = new MtgResultTable();
		panel.Controls.Add(Table);
		Table.ParentToolPane = base.ParentToolPane;
		AddFooter(base.ParentToolPane);
		MtgUtility.GetToolPaneState(Page, MtgToolPaneState.MtgAddList);
	}

	private void AddFooter(ToolPane toolpane)
	{
		PlaceHolder placeHolder = new PlaceHolder();
		LiteralControl child = new LiteralControl("<table cellspacing='0' cellpadding='0' border='0' style='padding-left:5;padding-right:5;border-width:0px;width:100%;'><tr><td valign='Bottom' colspan='2'><table class='UserSectionFooter' style='margin-top:3px'><tr><td align='" + (Utility.IsBidiLocale(base.Web.Language) ? "left" : "right") + "'>");
		LiteralControl child2 = new LiteralControl("<a id='MtgTlPart_ShowAllLink' href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("create.aspx"), allowHashParameter: true)) + "\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgShowAllLists")) + "</a>");
		LiteralControl child3 = new LiteralControl("</td></tr></table></td></tr></table>");
		placeHolder.Controls.Add(child);
		placeHolder.Controls.Add(child2);
		placeHolder.Controls.Add(child3);
		Controls.Add(placeHolder);
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		Microsoft.SharePoint.WebPartPages.WebPartZone selectedZone = base.ParentToolPane.SelectedZone;
		Table.AddSelectedParts(selectedZone, (SPWebPartManager)base.WebPartManager);
	}
}
