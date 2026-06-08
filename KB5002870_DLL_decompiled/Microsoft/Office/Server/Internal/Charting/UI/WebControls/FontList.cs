using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FontList : UserControl
{
	private Color backColor = SystemColors.Window;

	private Color foreColor = SystemColors.WindowText;

	private Color selectionBackColor = SystemColors.Highlight;

	private Color selectionForeColor = SystemColors.HighlightText;

	private string selectedFontName = "Arial";

	private float selectedFontSize = 10f;

	private string selectedFontColor = "Black";

	private bool isBold;

	private bool isItalic;

	private bool isUnderline;

	private bool isStrikeout;

	private string fontNameControlID = "";

	private string fontSizeControlID = "";

	private string fontColorControlID = "";

	private string boldControlID = "";

	private string italicControlID = "";

	private string underlineControlID = "";

	private string strikeoutControlID = "";

	private string applyId = "";

	private bool showColor = true;

	private string sampleTextID = "divSampleText";

	private string resourcePath = "";

	private HtmlGenericControl divSampleText;

	protected ColorPicker ColorPicker1;

	protected Label LabelFontName;

	protected Label LabelFontSize;

	protected Table fontEffectsTable;

	protected CheckBox checkBoxBold;

	protected CheckBox checkBoxItalic;

	protected CheckBox checkBoxUnderline;

	protected CheckBox checkBoxStrikeout;

	protected TextBox textBoxFontName;

	protected TextBox textBoxFontSize;

	protected Table tableFontName;

	protected Table tableFontSize;

	protected HtmlInputButton buttonApply;

	protected HtmlInputButton buttonCancel;

	private string inputCssClass = "";

	private string labelCssClass = "";

	private string editBoxColorId = "";

	private string iFrameFontId = "";

	private string imageId = "";

	public string ResourcePath
	{
		get
		{
			return resourcePath;
		}
		set
		{
			resourcePath = value;
		}
	}

	public bool ShowColor
	{
		get
		{
			return showColor;
		}
		set
		{
			showColor = value;
		}
	}

	public string FontNameControlID
	{
		get
		{
			return fontNameControlID;
		}
		set
		{
			fontNameControlID = value;
		}
	}

	public string FontSizeControlID
	{
		get
		{
			return fontSizeControlID;
		}
		set
		{
			fontSizeControlID = value;
		}
	}

	public string FontColorControlID
	{
		get
		{
			return fontColorControlID;
		}
		set
		{
			fontColorControlID = value;
		}
	}

	public string BoldControlID
	{
		get
		{
			return boldControlID;
		}
		set
		{
			boldControlID = value;
		}
	}

	public string ItalicControlID
	{
		get
		{
			return italicControlID;
		}
		set
		{
			italicControlID = value;
		}
	}

	public string UnderlineControlID
	{
		get
		{
			return underlineControlID;
		}
		set
		{
			underlineControlID = value;
		}
	}

	public string StrikeoutControlID
	{
		get
		{
			return strikeoutControlID;
		}
		set
		{
			strikeoutControlID = value;
		}
	}

	public string ApplyId
	{
		get
		{
			return applyId;
		}
		set
		{
			applyId = value;
		}
	}

	public string SelectedFontName
	{
		get
		{
			return selectedFontName;
		}
		set
		{
			selectedFontName = value;
		}
	}

	public float SelectedFontSize
	{
		get
		{
			return selectedFontSize;
		}
		set
		{
			selectedFontSize = value;
		}
	}

	public string SelectedFontColor
	{
		get
		{
			return selectedFontColor;
		}
		set
		{
			selectedFontColor = value;
		}
	}

	public bool IsBold
	{
		get
		{
			return isBold;
		}
		set
		{
			isBold = value;
		}
	}

	public bool IsItalic
	{
		get
		{
			return isItalic;
		}
		set
		{
			isItalic = value;
		}
	}

	public bool IsUnderline
	{
		get
		{
			return isUnderline;
		}
		set
		{
			isUnderline = value;
		}
	}

	public bool IsStrikeout
	{
		get
		{
			return isStrikeout;
		}
		set
		{
			isStrikeout = value;
		}
	}

	public string StyleSheet
	{
		get
		{
			return ColorPicker1.StyleSheet;
		}
		set
		{
			ColorPicker1.StyleSheet = value;
		}
	}

	public string InputCssClass
	{
		get
		{
			return inputCssClass;
		}
		set
		{
			inputCssClass = value;
		}
	}

	public string LabelCssClass
	{
		get
		{
			return labelCssClass;
		}
		set
		{
			labelCssClass = value;
		}
	}

	public string EditBoxColorId
	{
		get
		{
			return editBoxColorId;
		}
		set
		{
			editBoxColorId = value;
		}
	}

	public string IFrameFontId
	{
		get
		{
			return iFrameFontId;
		}
		set
		{
			iFrameFontId = value;
		}
	}

	public string ImageId
	{
		get
		{
			return imageId;
		}
		set
		{
			imageId = value;
		}
	}

	protected void Page_Init(object sender, EventArgs e)
	{
		EnableViewState = false;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		buttonApply.Attributes["onclick"] = GetApplyButtonJavaScript();
		buttonCancel.Attributes["onclick"] = GetCancelButtonJavaScript();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		LoadFonNameTable();
		LoadFontSizeTable();
		LoadFontEffectsTable();
		LoadFontColor();
		LoadSampeTextDiv();
		LoadApplyCancel();
	}

	private string GetSampleTextID()
	{
		return ClientID + "_" + sampleTextID;
	}

	private void LoadFontColor()
	{
		ColorPicker1 = new ColorPicker();
		if (SelectedFontColor != null && AppearanceConverter.IsValidColor(SelectedFontColor, out var color))
		{
			ColorPicker1.Color = color;
		}
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Text = "Color:";
		tableCell.CssClass = inputCssClass;
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(ColorPicker1);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		Controls.Add(table);
		if (!showColor)
		{
			table.Style[HtmlTextWriterStyle.Display] = "none";
		}
	}

	private void LoadSampeTextDiv()
	{
		CreateSampleTextDiv();
		divSampleText.Style[HtmlTextWriterStyle.FontSize] = new Unit(SelectedFontSize, UnitType.Point).ToString();
		divSampleText.Style[HtmlTextWriterStyle.FontFamily] = SPHttpUtility.EcmaScriptStringLiteralEncode(SelectedFontName);
		divSampleText.Style[HtmlTextWriterStyle.FontWeight] = (IsBold ? "bold" : "normal");
		divSampleText.Style[HtmlTextWriterStyle.FontStyle] = (IsItalic ? "italic" : "normal");
		string text = "";
		if (IsUnderline)
		{
			text += "underline";
		}
		if (IsStrikeout)
		{
			text += " line-through";
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "none";
		}
		divSampleText.Style[HtmlTextWriterStyle.TextDecoration] = text;
		if (AppearanceConverter.IsValidColor(SelectedFontColor, out var color))
		{
			divSampleText.Style[HtmlTextWriterStyle.Color] = ToHtmlColor(color);
		}
	}

	private void CreateSampleTextDiv()
	{
		divSampleText = new HtmlGenericControl();
		divSampleText.TagName = "div";
		divSampleText.ID = sampleTextID;
		divSampleText.Style[HtmlTextWriterStyle.BorderColor] = "black";
		divSampleText.Style[HtmlTextWriterStyle.BorderWidth] = "1px";
		divSampleText.Style[HtmlTextWriterStyle.BorderStyle] = "solid";
		divSampleText.Style[HtmlTextWriterStyle.TextAlign] = "center";
		divSampleText.Style[HtmlTextWriterStyle.MarginLeft] = "8px";
		divSampleText.Style[HtmlTextWriterStyle.Height] = "90px";
		divSampleText.Style[HtmlTextWriterStyle.Width] = "200px";
		divSampleText.Style[HtmlTextWriterStyle.Overflow] = "hidden";
		divSampleText.Attributes["nowrap"] = "nowrap";
		divSampleText.Style.Add("line-height", "90px");
		divSampleText.InnerText = "Sample text";
		Controls.Add(divSampleText);
		ColorPicker1.CssClass = InputCssClass;
		ColorPicker1.ResourcePath = ResourcePath;
		ColorPicker1.OnChangeColorFromEditBoxHandlerName = "onChangeColorFromEditBox";
		ColorPicker1.OnChangeColorFromEditBoxHandlerParameter = divSampleText.ClientID + "','" + FontColorControlID;
		ColorPicker1.OnChangeColorFromComboBoxHandlerName = "onChangeColorFromComboBox";
		ColorPicker1.OnChangeColorFromComboBoxHandlerParameter = divSampleText.ClientID + "," + FontColorControlID;
	}

	private void LoadFontEffectsTable()
	{
		fontEffectsTable.CssClass = LabelCssClass;
		if (IsBold)
		{
			checkBoxBold.Checked = true;
		}
		if (IsItalic)
		{
			checkBoxItalic.Checked = true;
		}
		if (IsUnderline)
		{
			checkBoxUnderline.Checked = true;
		}
		if (IsStrikeout)
		{
			checkBoxStrikeout.Checked = true;
		}
		checkBoxBold.Attributes["onclick"] = "setFontBold('" + SPHttpUtility.EcmaScriptStringLiteralEncode(BoldControlID) + "', '" + checkBoxBold.ClientID + "', '" + GetSampleTextID() + "')";
		checkBoxItalic.Attributes["onclick"] = "setFontItalic('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ItalicControlID) + "', '" + checkBoxItalic.ClientID + "', '" + GetSampleTextID() + "')";
		checkBoxUnderline.Attributes["onclick"] = "setFontUnderline('" + SPHttpUtility.EcmaScriptStringLiteralEncode(UnderlineControlID) + "', '" + checkBoxUnderline.ClientID + "', '" + GetSampleTextID() + "')";
		checkBoxStrikeout.Attributes["onclick"] = "setFontStrikeout('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StrikeoutControlID) + "', '" + checkBoxStrikeout.ClientID + "', '" + GetSampleTextID() + "')";
	}

	private void LoadFontSizeTable()
	{
		textBoxFontSize.Text = SelectedFontSize.ToString(CultureInfo.InvariantCulture);
		textBoxFontSize.Attributes["onchange"] = "setFontSizeFromEditBox('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FontSizeControlID) + "', '" + textBoxFontSize.ClientID + "', '" + GetSampleTextID() + "', '" + tableFontSize.ClientID + "', '" + ToHtmlColor(backColor) + "' , '" + ToHtmlColor(foreColor) + "', '" + ToHtmlColor(selectionBackColor) + "', '" + ToHtmlColor(selectionForeColor) + "' )";
		textBoxFontSize.Attributes["onkeydown"] = "if (event.keyCode == 13) setFontSizeFromEditBox('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FontSizeControlID) + "', '" + textBoxFontSize.ClientID + "', '" + GetSampleTextID() + "', '" + tableFontSize.ClientID + "', '" + ToHtmlColor(backColor) + "' , '" + ToHtmlColor(foreColor) + "', '" + ToHtmlColor(selectionBackColor) + "', '" + ToHtmlColor(selectionForeColor) + "' )";
		textBoxFontSize.CssClass = InputCssClass;
		tableFontSize.CssClass = InputCssClass;
		LabelFontSize.CssClass = LabelCssClass;
		tableFontSize.Style[HtmlTextWriterStyle.Cursor] = "default";
		FillSizeTable(tableFontSize);
	}

	private void LoadFonNameTable()
	{
		if (SelectedFontName != null)
		{
			textBoxFontName.Text = SelectedFontName.ToString();
		}
		textBoxFontName.Attributes["onchange"] = "setFontNameFromEditBox('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FontNameControlID) + "', '" + textBoxFontName.ClientID + "', '" + GetSampleTextID() + "', '" + tableFontName.ClientID + "', '" + ToHtmlColor(backColor) + "' , '" + ToHtmlColor(foreColor) + "', '" + ToHtmlColor(selectionBackColor) + "', '" + ToHtmlColor(selectionForeColor) + "' )";
		textBoxFontName.Attributes["onkeydown"] = "if (event.keyCode == 13) setFontNameFromEditBox('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FontNameControlID) + "', '" + textBoxFontName.ClientID + "', '" + GetSampleTextID() + "', '" + GetSampleTextID() + "', '" + ToHtmlColor(backColor) + "' , '" + ToHtmlColor(foreColor) + "', '" + ToHtmlColor(selectionBackColor) + "', '" + ToHtmlColor(selectionForeColor) + "' )";
		textBoxFontName.CssClass = InputCssClass;
		tableFontName.CssClass = InputCssClass;
		LabelFontName.CssClass = LabelCssClass;
		tableFontName.Style[HtmlTextWriterStyle.Cursor] = "default";
		FillNameTable(tableFontName);
	}

	private void FillNameTable(Table fontNameTable)
	{
		FontFamily[] families = FontFamily.Families;
		foreach (FontFamily fontFamily in families)
		{
			TableRow tableRow = new TableRow();
			fontNameTable.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Text = SPHttpUtility.HtmlEncode(fontFamily.Name);
			tableRow.Attributes["onclick"] = "setFontName('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FontNameControlID) + "', '" + fontFamily.Name + "', '" + textBoxFontName.ClientID + "', '" + GetSampleTextID() + "', '" + fontNameTable.ClientID + "', '" + ToHtmlColor(tableRow.BackColor) + "' , '" + ToHtmlColor(tableRow.ForeColor) + "', '" + ToHtmlColor(selectionBackColor) + "', '" + ToHtmlColor(selectionForeColor) + "' )";
			if (SelectedFontName != null && string.Compare(fontFamily.Name, SelectedFontName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				tableRow.BackColor = selectionBackColor;
				tableRow.ForeColor = selectionForeColor;
			}
		}
	}

	private void LoadApplyCancel()
	{
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Width = new Unit(100.0, UnitType.Percentage);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		buttonApply = new HtmlInputButton();
		buttonApply.Value = "Apply";
		buttonApply.Attributes["class"] = InputCssClass;
		tableCell.Controls.Add(buttonApply);
		Literal literal = new Literal();
		literal.Text = "&#160";
		tableCell.Controls.Add(literal);
		buttonCancel = new HtmlInputButton();
		buttonCancel.Value = "Cancel";
		buttonCancel.Attributes["class"] = InputCssClass;
		tableCell.Controls.Add(buttonCancel);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		Controls.Add(table);
	}

	private string GetApplyButtonJavaScript()
	{
		string text = "parent.document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ApplyId) + "').value = true;";
		return text + "parent.document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(imageId) + "').onclick();";
	}

	private string GetCancelButtonJavaScript()
	{
		string text = "parent.document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ApplyId) + "').value = false;";
		return text + "parent.document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(imageId) + "').onclick();";
	}

	private void FillSizeTable(Table fontSizeTable)
	{
		float[] array = new float[14]
		{
			8f, 9f, 10f, 11f, 12f, 14f, 16f, 18f, 24f, 28f,
			32f, 36f, 48f, 72f
		};
		float[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			float num = array2[i];
			TableRow tableRow = new TableRow();
			fontSizeTable.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableRow.Attributes["onclick"] = "setFontSize('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FontSizeControlID) + "', '" + num.ToString(CultureInfo.InvariantCulture) + "', '" + textBoxFontSize.ClientID + "', '" + GetSampleTextID() + "', '" + fontSizeTable.ClientID + "', '" + ToHtmlColor(tableRow.BackColor) + "' , '" + ToHtmlColor(tableRow.ForeColor) + "', '" + ToHtmlColor(selectionBackColor) + "', '" + ToHtmlColor(selectionForeColor) + "' )";
			if (num == SelectedFontSize)
			{
				tableRow.BackColor = selectionBackColor;
				tableRow.ForeColor = selectionForeColor;
			}
			tableCell.Text = SPHttpUtility.HtmlEncode(num.ToString(CultureInfo.InvariantCulture) + "pt");
		}
	}

	private static string ToHtmlColor(Color color)
	{
		if (color == Color.Empty)
		{
			return "";
		}
		return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", new object[3] { color.R, color.G, color.B }).ToLower(CultureInfo.InvariantCulture);
	}
}
