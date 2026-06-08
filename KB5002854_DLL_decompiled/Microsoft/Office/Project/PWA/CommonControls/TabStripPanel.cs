using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TabStripPanel : Panel
{
	protected string _tabStripID;

	protected string _alias;

	protected string _title;

	protected string _iconurl;

	protected TabStrip.ExpandedStatus _TabExpandedStatus;

	public string TabStripID
	{
		get
		{
			return _tabStripID;
		}
		set
		{
			_tabStripID = value;
		}
	}

	public string Alias
	{
		get
		{
			return _alias;
		}
		set
		{
			_alias = value;
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public string IconURL
	{
		get
		{
			return _iconurl;
		}
		set
		{
			_iconurl = value;
		}
	}

	public TabStrip.ExpandedStatus TabExpandedStatus
	{
		get
		{
			return _TabExpandedStatus;
		}
		set
		{
			_TabExpandedStatus = value;
		}
	}

	public TabStripPanel()
	{
	}

	public TabStripPanel(string alias, string tabStripID)
		: this()
	{
		_alias = alias;
		_tabStripID = tabStripID;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_tabStripID == null || _tabStripID == string.Empty)
		{
			_tabStripID = Parent.ID;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		Panel panel = new Panel();
		panel.Attributes.Add("alias", Alias);
		panel.Style.Add(HtmlTextWriterStyle.Display, (_TabExpandedStatus == TabStrip.ExpandedStatus.Collapsed) ? "none" : "");
		panel.Style.Add("border-top", "5px solid #FFB56B");
		panel.Style.Add("border-left", "1px solid #A5ADBD");
		panel.Style.Add("border-right", "1px solid #A5ADBD");
		panel.Style.Add("border-bottom", "1px solid #A5ADBD");
		panel.Style.Add("padding-left", "7px");
		panel.Style.Add("padding-right", "7px");
		panel.Style.Add("padding-bottom", "7px");
		panel.Style.Add("padding-top", "2px");
		Table table = new Table();
		panel.Controls.Add(table);
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Style.Add("width", "100%");
		table.Style.Add("height", "100%");
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Style.Add("width", "100%");
		tableCell.Style.Add("vertical-align", "top");
		tableCell.Style.Add("padding-top", "6px");
		TableCell tableCell2 = new TableCell();
		tableCell2.HorizontalAlign = (PJContext.Current.IsLanguageCultureRightToLeft ? HorizontalAlign.Left : HorizontalAlign.Right);
		tableCell2.Style.Add("vertical-align", "top");
		tableRow.Cells.Add(tableCell2);
		ImageButton imageButton = new ImageButton();
		imageButton.ImageUrl = PJUtility.WSSImagePath("ptclose.gif");
		imageButton.AlternateText = PJUtility.GetLocalizedString("WEBCONTROLS_TABSTRIP_CLOSE_ALT");
		imageButton.OnClientClick = PJUtility.FormatString("{0}.CloseTab('{1}'); return false;", _tabStripID, Alias);
		tableCell2.Controls.Add(imageButton);
		panel.RenderBeginTag(writer);
		table.RenderBeginTag(writer);
		tableRow.RenderBeginTag(writer);
		tableCell.RenderBeginTag(writer);
		RenderChildren(writer);
		tableCell.RenderEndTag(writer);
		tableCell2.RenderControl(writer);
		tableRow.RenderEndTag(writer);
		table.RenderEndTag(writer);
		panel.RenderEndTag(writer);
	}
}
