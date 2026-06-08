using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

internal class PreviewHeight
{
	private const string RADIO_GROUP = "PreviewWindowGroup";

	private const string DEFAULT_OPTION_ID = "DEFAULT_ID";

	private const string specific_OPTION_ID = "specific_ID";

	private const string TEXTBOX_ID = "PreviewWindowSizeTextBoxId";

	private const string CSS_CLASS = "UserInput";

	private const string TEXT_ALIGN_KEY = "text-align";

	private const string TEXT_ALIGN = "right";

	private const string USER_CONTROL_GROUP = "<div class=\"UserControlGroup\">";

	private const string END_DIV = "</div>";

	private const string USER_SECTION_HEAD = "<div class=\"UserSectionHead\">";

	private const string USER_SECTION_BODY = "<div class=\"UserSectionBody\">";

	private const string DOTTED_LINE = "<div style='width:100%' class='UserDottedLine'></div>";

	private const string DEFAULT_SIZE = "166";

	private const string DEFAULT_MEASURE = "px";

	private const int DEFAULT_INDEX = 5;

	private TextBox specificTextBox;

	private RadioButton useDefault;

	private RadioButton usespecific;

	private Label caption;

	public bool UseDefault
	{
		get
		{
			return useDefault.Checked;
		}
		set
		{
			useDefault.Checked = value;
			usespecific.Checked = !value;
		}
	}

	public string DefaultHeight => "166";

	public string WindowHeight
	{
		get
		{
			return specificTextBox.Text;
		}
		set
		{
			specificTextBox.Text = value;
		}
	}

	public PreviewHeight()
	{
		specificTextBox = new TextBox();
		useDefault = new RadioButton();
		usespecific = new RadioButton();
		caption = new Label();
	}

	public void AddToTable(Table SectionTable)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
		caption.Text = StringResourceManager.GetString(LocStringId.CoreResultsToolPart_PreviewWindowSizeLabel);
		tableCell.Controls.Add(caption);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableRow.Cells.Add(tableCell);
		SectionTable.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><nobr>"));
		useDefault.Text = StringResourceManager.GetString(LocStringId.CoreResultsToolPart_PreviewWindowSizeUseDefault);
		useDefault.GroupName = "PreviewWindowGroup";
		useDefault.ID = "DEFAULT_ID";
		tableCell2.Controls.Add(useDefault);
		tableCell2.Controls.Add(new LiteralControl("</nobr></div>"));
		tableRow2.Cells.Add(tableCell2);
		SectionTable.Rows.Add(tableRow2);
		TableRow tableRow3 = new TableRow();
		TableCell tableCell3 = new TableCell();
		tableCell3.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><nobr>"));
		usespecific.Text = StringResourceManager.GetString(LocStringId.CoreResultsToolPart_PreviewWindowSizeUseSpecific);
		usespecific.GroupName = "PreviewWindowGroup";
		usespecific.ID = "specific_ID";
		tableCell3.Controls.Add(usespecific);
		tableCell3.Controls.Add(new LiteralControl("&nbsp;"));
		tableRow3.Cells.Add(tableCell3);
		TableCell cell = new TableCell();
		specificTextBox.ToolTip = StringResourceManager.GetString(LocStringId.CoreResultsToolPart_PreviewWindowSizeTooltip);
		specificTextBox.CssClass = "UserInput";
		specificTextBox.ID = "PreviewWindowSizeTextBoxId";
		specificTextBox.Columns = 5;
		specificTextBox.Style["text-align"] = "right";
		tableCell3.Controls.Add(specificTextBox);
		tableCell3.Controls.Add(new LiteralControl("&nbsp;"));
		tableRow3.Cells.Add(cell);
		tableCell3.Controls.Add(new LiteralControl("</nobr></div>"));
		SectionTable.Rows.Add(tableRow3);
	}
}
