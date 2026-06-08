using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class VisualBestBetToolPart : ToolPart
{
	protected VisualBestBetWebPart _SelectedWebpart;

	protected Table _ToolPaneTable;

	protected TextBox _IFrameHeightTextBox;

	protected string _VisualBestBetSectionId;

	protected HtmlGenericControl _VisualBestBetSection;

	private string _VisualBestBetSectionLabel = StringResourceManager.GetString(LocStringId.VisualBestBetToolPart_VisualBestBetSection_Label);

	private string _IFrameHeightTextBoxLabel = StringResourceManager.GetString(LocStringId.VisualBestBetToolPart_IFrameHeight_Property).Replace("{0}", "IFrame");

	private string _IFrameHeightTextBoxToolTip = StringResourceManager.GetString(LocStringId.VisualBestBetToolPart_IFrameHeight_Property_Tooltip).Replace("{0}", "IFrame");

	protected string _ExpandToggleSwitchTooltip = StringResourceManager.GetString(LocStringId.VisualBestBetToolPart_ExpandToggleSwitch_Tooltip);

	protected string _CollapseToggleSwitchTooltip = StringResourceManager.GetString(LocStringId.VisualBestBetToolPart_CollapseToggleSwitch_Tooltip);

	internal static string ToolPartQualifier => "VisualBestBet";

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		ApplyVisualBestBetChanges();
		((ToolPart)this).ApplyChanges();
	}

	internal void ApplyVisualBestBetChanges()
	{
		if (_IFrameHeightTextBox != null)
		{
			try
			{
				_SelectedWebpart.IFrameHeight = Convert.ToInt16(_IFrameHeightTextBox.Text, CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException ex)
			{
				ULS.SendTraceTag(1731488056u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Invalid value for height of IFrame in Visual Best Bet, keeping original value {0}. Ex: {1}", _SelectedWebpart.IFrameHeight, ex);
			}
		}
	}

	protected override void CreateChildControls()
	{
		_SelectedWebpart = (VisualBestBetWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		CreateVisualBestBetSection();
		((Control)this).CreateChildControls();
	}

	internal static Table CreateSectionTable()
	{
		Table table = new Table();
		table.CellPadding = 2;
		table.CellSpacing = 2;
		table.Style["border-collapse"] = "collapse";
		return table;
	}

	internal virtual void CreateVisualBestBetSection()
	{
		Table table = CreateSectionTable();
		_VisualBestBetSectionId = ToolPartQualifier + "_VisualBestBetSection";
		_VisualBestBetSection = CreateToolPartToggleSwitch((Control)(object)this, string.Format(_ExpandToggleSwitchTooltip, _VisualBestBetSectionLabel), string.Format(_CollapseToggleSwitchTooltip, _VisualBestBetSectionLabel), _VisualBestBetSectionLabel, _VisualBestBetSectionId, null);
		_VisualBestBetSection.Controls.Add(table);
		_IFrameHeightTextBox = new TextBox();
		_IFrameHeightTextBox.Text = (string.IsNullOrEmpty(_SelectedWebpart.IFrameHeight.ToString()) ? "0" : _SelectedWebpart.IFrameHeight.ToString());
		_IFrameHeightTextBox.ToolTip = _IFrameHeightTextBoxToolTip;
		AddToolPaneControl(table, _IFrameHeightTextBoxLabel, _IFrameHeightTextBox, ShowDottedLine: false);
	}

	internal WebControl AddToolPaneControl(string label, Control newControl, bool showDottedLine)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (!string.IsNullOrEmpty(label))
		{
			tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
			Label label2 = new Label();
			label2.Text = SPHttpUtility.HtmlEncode(label);
			tableCell.Controls.Add(label2);
			tableCell.Controls.Add(new LiteralControl("</div>"));
		}
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><nobr>"));
		tableCell.Controls.Add(newControl);
		tableCell.Controls.Add(new LiteralControl("</nobr></div>"));
		if (showDottedLine)
		{
			tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		}
		tableRow.Cells.Add(tableCell);
		_ToolPaneTable.Rows.Add(tableRow);
		return tableRow;
	}

	internal static void AddToolPaneControl(Table SectionTable, string LabelText, Control NewControl, bool ShowDottedLine)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (!string.IsNullOrEmpty(LabelText))
		{
			tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode(LabelText);
			tableCell.Controls.Add(label);
			tableCell.Controls.Add(new LiteralControl("</div>"));
		}
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><nobr>"));
		tableCell.Controls.Add(NewControl);
		tableCell.Controls.Add(new LiteralControl("</nobr></div>"));
		if (ShowDottedLine)
		{
			tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		}
		tableRow.Cells.Add(tableCell);
		SectionTable.Rows.Add(tableRow);
	}

	internal static HtmlGenericControl CreateToolPartToggleSwitch(Control toolPart, string expandToolTip, string collapseToolTip, string displayText, string id, string helpTopic)
	{
		DataVerification.ThrowIfNull(toolPart, "toolPart");
		Table table = new Table();
		table.CellSpacing = 0;
		table.CellPadding = 0;
		table.Style.Add(HtmlTextWriterStyle.Width, "100%");
		toolPart.Controls.Add(table);
		TableRow tableRow = new TableRow();
		table.Controls.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Controls.Add(tableCell);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.ID = id;
		toolPart.Controls.Add(htmlGenericControl);
		HyperLink hyperLink = new HyperLink();
		hyperLink.ID = id + "_IMAGEANCHOR";
		hyperLink.Attributes.Add("onkeydown", "javascript:MSOMenu_KeyboardClick(this, 13, 32);");
		hyperLink.Attributes.Add("TabIndex", "0");
		hyperLink.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		Image image = new Image();
		image.ID = id + "_IMAGE";
		HyperLink hyperLink2 = new HyperLink();
		hyperLink2.Attributes.Add("onkeydown", "MSOMenu_KeyboardClick(this, 13, 32);");
		hyperLink2.Attributes.Add("TabIndex", "-1");
		hyperLink2.ID = id + "_ANCHOR";
		hyperLink2.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		hyperLink2.Text = " &nbsp;" + SPHttpUtility.HtmlEncode(displayText);
		Table table2 = new Table();
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		table2.Width = Unit.Percentage(100.0);
		table2.CellSpacing = 0;
		table2.CellPadding = 0;
		tableCell.Controls.Add(table2);
		table2.Controls.Add(tableRow2);
		tableRow2.Controls.Add(tableCell2);
		tableRow2.Controls.Add(tableCell3);
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		htmlGenericControl2.Attributes.Add("class", "UserSectionTitle");
		tableCell2.Controls.Add(htmlGenericControl2);
		htmlGenericControl2.Controls.Add(hyperLink);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		hyperLink.Controls.Add(image);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		htmlGenericControl2.Controls.Add(hyperLink2);
		if (!string.IsNullOrEmpty(helpTopic))
		{
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
			htmlGenericControl3.Attributes.Add("class", "UserSectionTitle");
			tableCell3.Controls.Add(htmlGenericControl3);
			if (string.Compare(SPResource.GetString("AlignRight", new object[0]), "Right", StringComparison.OrdinalIgnoreCase) == 0)
			{
				tableCell3.HorizontalAlign = HorizontalAlign.Right;
			}
			else
			{
				tableCell3.HorizontalAlign = HorizontalAlign.Left;
			}
			HyperLink hyperLink3 = new HyperLink();
			hyperLink3.NavigateUrl = "javascript:HelpWindowKey('" + helpTopic + "');";
			hyperLink3.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_Help_Text));
			htmlGenericControl3.Controls.Add(hyperLink3);
		}
		hyperLink.Attributes.Add("name", hyperLink.ClientID);
		image.Attributes.Add("name", image.ClientID);
		string script = string.Format(CultureInfo.InvariantCulture, "function mso_onclick{0}() {{ MSOTlPn_ToggleDisplay('{1}', '{2}', '{3}', '{4}', '{5}', '{6}'); }}", id, SPHttpUtility.EcmaScriptStringLiteralEncode(htmlGenericControl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(image.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(hyperLink2.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(expandToolTip), SPHttpUtility.EcmaScriptStringLiteralEncode(collapseToolTip), SPHttpUtility.EcmaScriptStringLiteralEncode(hyperLink.ClientID));
		toolPart.Page.ClientScript.RegisterClientScriptBlock(typeof(SearchResultsBaseToolPart), "mso_onclick" + id, script, addScriptTags: true);
		hyperLink.Attributes.Add("onclick", "javascript:mso_onclick" + id + "();");
		hyperLink2.Attributes.Add("onclick", "javascript:mso_onclick" + id + "();");
		hyperLink2.Attributes.Add("title", expandToolTip);
		image.Attributes.Add("alt", expandToolTip);
		image.ImageUrl = "/_layouts/images/TPMax2.gif";
		htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "none");
		return htmlGenericControl;
	}
}
