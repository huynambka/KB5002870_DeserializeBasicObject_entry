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
public class BorderPicker : UserControl
{
	private TextBox textBox;

	private HtmlImage button;

	private HtmlGenericControl divFrame;

	private ColorPicker pickerLineColor;

	private DropDownList dropDownListLineStyle;

	private TextBox textBoxLineThickness;

	private HtmlInputButton buttonApply;

	private HtmlInputButton buttonCancel;

	private Label labelLineColor;

	private Label labelLineStyle;

	private Label labelLineThickness;

	private Type lineStyleType;

	private HtmlInputHidden orgLineColor = new HtmlInputHidden();

	private HtmlInputHidden orgLineStyle = new HtmlInputHidden();

	private HtmlInputHidden orgLineThickness = new HtmlInputHidden();

	private HtmlInputHidden apply = new HtmlInputHidden();

	private string resourcePath = "";

	private Unit textBoxWidth = Unit.Empty;

	private Unit buttonWidth = new Unit(20);

	private Unit buttonHeight = new Unit(20);

	private Unit buttonMargin = new Unit(3);

	private Unit totalWidth = Unit.Empty;

	private Unit listBoxWidth = new Unit(238);

	private Unit listBoxHeight = new Unit(365);

	private string inputCssClass = "";

	private string labelCssClass = "";

	private string styleSheet = "";

	private bool enabled = true;

	private string onApply = "";

	private string onCancel = "";

	public Color LineColor
	{
		get
		{
			EnsureChildControls();
			return pickerLineColor.Color;
		}
		set
		{
			EnsureChildControls();
			pickerLineColor.Color = value;
			orgLineColor.Value = AppearanceConverter.GetColorName(value);
		}
	}

	public object LineStyle
	{
		get
		{
			EnsureChildControls();
			if (dropDownListLineStyle.SelectedValue != null)
			{
				return Enum.Parse(lineStyleType, dropDownListLineStyle.SelectedValue);
			}
			return null;
		}
		set
		{
			Verify.ArgumentNotNull(value, "value", 0u, ULSCat.msoulscat_mosschart);
			EnsureChildControls();
			DropDownList dropDownList = dropDownListLineStyle;
			string selectedValue = (orgLineStyle.Value = value.ToString());
			dropDownList.SelectedValue = selectedValue;
		}
	}

	public Type LineStyleType
	{
		get
		{
			return lineStyleType;
		}
		set
		{
			lineStyleType = value;
			EnsureChildControls();
			FillLineStyles();
		}
	}

	public float LineThickness
	{
		get
		{
			EnsureChildControls();
			try
			{
				return float.Parse(textBoxLineThickness.Text, CultureInfo.InvariantCulture);
			}
			catch
			{
				return 0f;
			}
		}
		set
		{
			EnsureChildControls();
			TextBox obj = textBoxLineThickness;
			string text = (orgLineThickness.Value = value.ToString(CultureInfo.InvariantCulture));
			obj.Text = text;
		}
	}

	public Unit TextBoxWidth
	{
		get
		{
			return textBoxWidth;
		}
		set
		{
			textBoxWidth = value;
		}
	}

	public Unit ButtonWidth
	{
		get
		{
			return buttonWidth;
		}
		set
		{
			buttonWidth = value;
		}
	}

	public Unit ButtonHeight
	{
		get
		{
			return buttonHeight;
		}
		set
		{
			buttonHeight = value;
		}
	}

	public Unit ButtonMargin
	{
		get
		{
			return buttonMargin;
		}
		set
		{
			buttonMargin = value;
		}
	}

	public Unit TotalWidth
	{
		get
		{
			return totalWidth;
		}
		set
		{
			totalWidth = value;
		}
	}

	public Unit ListBoxWidth
	{
		get
		{
			return listBoxWidth;
		}
		set
		{
			listBoxWidth = value;
		}
	}

	public Unit ListBoxHeight
	{
		get
		{
			return listBoxHeight;
		}
		set
		{
			listBoxHeight = value;
		}
	}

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

	public string StyleSheet
	{
		get
		{
			return styleSheet;
		}
		set
		{
			styleSheet = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
		}
	}

	public TextBox TextBoxControl
	{
		get
		{
			EnsureChildControls();
			return textBox;
		}
	}

	public HtmlInputText LineColorControl
	{
		get
		{
			EnsureChildControls();
			return pickerLineColor.TextBoxControl;
		}
	}

	public DropDownList LineStyleControl
	{
		get
		{
			EnsureChildControls();
			return dropDownListLineStyle;
		}
	}

	public TextBox LineThicknessControl
	{
		get
		{
			EnsureChildControls();
			return textBoxLineThickness;
		}
	}

	public HtmlImage ButtonControl
	{
		get
		{
			EnsureChildControls();
			return button;
		}
	}

	public string OnApply
	{
		get
		{
			return onApply;
		}
		set
		{
			onApply = value;
		}
	}

	public string OnCancel
	{
		get
		{
			return onCancel;
		}
		set
		{
			onCancel = value;
		}
	}

	private void SetSizes(HtmlGenericControl totalDiv, TextBox inputText, HtmlGenericControl buttonDiv, HtmlImage imageButton)
	{
		if (ButtonWidth != Unit.Empty)
		{
			imageButton.Style[HtmlTextWriterStyle.Width] = ButtonWidth.ToString();
		}
		if (TextBoxWidth != Unit.Empty)
		{
			inputText.Style[HtmlTextWriterStyle.Width] = TextBoxWidth.ToString();
		}
		if (TotalWidth != Unit.Empty)
		{
			totalDiv.Style[HtmlTextWriterStyle.Width] = TotalWidth.ToString();
		}
		if (TotalWidth != Unit.Empty && TextBoxWidth != Unit.Empty)
		{
			buttonDiv.Style[HtmlTextWriterStyle.Width] = (TotalWidth.Value - TextBoxWidth.Value).ToString(CultureInfo.InvariantCulture);
		}
		else if (TotalWidth != Unit.Empty && ButtonWidth != Unit.Empty)
		{
			buttonDiv.Style[HtmlTextWriterStyle.Width] = (ButtonWidth.Value + buttonMargin.Value).ToString(CultureInfo.InvariantCulture);
			inputText.Style[HtmlTextWriterStyle.Width] = (TotalWidth.Value - ButtonWidth.Value - buttonMargin.Value).ToString(CultureInfo.InvariantCulture);
		}
		else if (TextBoxWidth != Unit.Empty && ButtonWidth != Unit.Empty)
		{
			totalDiv.Style[HtmlTextWriterStyle.Width] = (TextBoxWidth.Value + ButtonWidth.Value + buttonMargin.Value).ToString(CultureInfo.InvariantCulture);
			buttonDiv.Style[HtmlTextWriterStyle.Width] = (ButtonWidth.Value + buttonMargin.Value).ToString(CultureInfo.InvariantCulture);
		}
	}

	private string GetOnButtonClickScript()
	{
		string text = "var divFrame  = document.getElementById('" + divFrame.ClientID + "');";
		text = text + "var resourcePath = '" + resourcePath + "';";
		text = text + "var image = document.getElementById('" + button.ClientID + "');";
		text += "if( divFrame.style.display == 'none' )";
		text += "{";
		text += "divFrame.style.display = 'block';";
		text += "image.src = resourcePath+'/Images/Buttons/BorderPickerDownOver.gif';";
		text += "}";
		text += " else ";
		text += "{";
		text += "divFrame.style.display = 'none';";
		text = text + "apply = document.getElementById('" + apply.ClientID + "');";
		text += " if( apply.value == 'false' )";
		text += "{";
		string text2 = text;
		text = text2 + "document.getElementById('" + LineColorControl.ClientID + "').value = document.getElementById('" + orgLineColor.ClientID + "').value;";
		string text3 = text;
		text = text3 + "document.getElementById('" + LineStyleControl.ClientID + "').value = document.getElementById('" + orgLineStyle.ClientID + "').value;";
		string text4 = text;
		text = text4 + "document.getElementById('" + LineThicknessControl.ClientID + "').value = document.getElementById('" + orgLineThickness.ClientID + "').value;";
		text += OnChangeScript();
		text += "}";
		text += "else";
		text += "{";
		string text5 = text;
		text = text5 + "document.getElementById('" + orgLineColor.ClientID + "').value = document.getElementById('" + LineColorControl.ClientID + "').value;";
		string text6 = text;
		text = text6 + "document.getElementById('" + orgLineStyle.ClientID + "').value = document.getElementById('" + LineStyleControl.ClientID + "').value;";
		string text7 = text;
		text = text7 + "document.getElementById('" + orgLineThickness.ClientID + "').value = document.getElementById('" + LineThicknessControl.ClientID + "').value;";
		text += "}";
		text += "image.src = resourcePath+'/Images/Buttons/BorderPickerOver.gif';";
		return text + "}";
	}

	private string GetOnButtonMouseEnterScript()
	{
		string text = "var divFrame  = document.getElementById('" + divFrame.ClientID + "');";
		text = text + "var resourcePath = '" + resourcePath + "';";
		text = text + "var image = document.getElementById('" + button.ClientID + "');";
		text += "if( divFrame.style.display == 'none' )";
		text += "image.src = resourcePath+'/Images/Buttons/BorderPickerOver.gif';";
		text += " else ";
		return text + "image.src = resourcePath+'/Images/Buttons/BorderPickerDownOver.gif';";
	}

	private string GetOnButtonMouseLeave()
	{
		string text = "var divFrame  = document.getElementById('" + divFrame.ClientID + "');";
		text = text + "var resourcePath = '" + resourcePath + "';";
		text = text + "var image = document.getElementById('" + button.ClientID + "');";
		text += "if( divFrame.style.display == 'none' )";
		text += "image.src = resourcePath+'/Images/Buttons/BorderPicker.gif';";
		text += " else ";
		return text + "image.src = resourcePath+'/Images/Buttons/BorderPickerDown.gif';";
	}

	private string OnChangeScript()
	{
		string text = "var textBox = document.getElementById('" + textBox.ClientID + "');";
		text += "textBox.value = '';";
		text = text + "var color = document.getElementById('" + pickerLineColor.TextBoxControl.ClientID + "').value;";
		text += "if( color != '' )";
		text += "textBox.value += color + ', ';";
		text = text + "var lineStyle = document.getElementById('" + dropDownListLineStyle.ClientID + "').value;";
		text += "if( lineStyle != '' )";
		text += "textBox.value +=  lineStyle + ', ';";
		return text + "textBox.value +=  document.getElementById('" + textBoxLineThickness.ClientID + "').value;";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.TagName = "div";
		Controls.Add(htmlGenericControl);
		textBox = new TextBox();
		textBox.ReadOnly = true;
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl();
		htmlGenericControl2.Controls.Add(textBox);
		htmlGenericControl2.TagName = "div";
		htmlGenericControl2.Style["float"] = "left";
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		button = new HtmlImage();
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl();
		htmlGenericControl3.TagName = "div";
		htmlGenericControl3.Style["float"] = "left";
		htmlGenericControl3.Attributes["align"] = "right";
		htmlGenericControl3.Controls.Add(button);
		htmlGenericControl.Controls.Add(htmlGenericControl3);
		SetSizes(htmlGenericControl, textBox, htmlGenericControl3, button);
		if (ButtonHeight != Unit.Empty)
		{
			button.Style[HtmlTextWriterStyle.Height] = ButtonHeight.ToString();
		}
		divFrame = new HtmlGenericControl();
		divFrame.TagName = "div";
		divFrame.ID = "divIFrame";
		divFrame.Style[HtmlTextWriterStyle.BackgroundColor] = "white";
		divFrame.Style[HtmlTextWriterStyle.BorderStyle] = "solid";
		divFrame.Style[HtmlTextWriterStyle.BorderWidth] = "1px";
		divFrame.Style[HtmlTextWriterStyle.Width] = htmlGenericControl.Style[HtmlTextWriterStyle.Width];
		divFrame.Style[HtmlTextWriterStyle.Display] = "none";
		pickerLineColor = new ColorPicker();
		dropDownListLineStyle = new DropDownList();
		textBoxLineThickness = new TextBox();
		labelLineColor = new Label();
		labelLineStyle = new Label();
		labelLineThickness = new Label();
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		labelLineColor.Text = "Line Color:";
		tableCell.Controls.Add(labelLineColor);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(pickerLineColor);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		labelLineStyle.Text = "Line Style:";
		tableCell.Controls.Add(labelLineStyle);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(dropDownListLineStyle);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		labelLineThickness.Text = "Line Thickness:";
		tableCell.Controls.Add(labelLineThickness);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(textBoxLineThickness);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		divFrame.Controls.Add(table);
		Controls.Add(divFrame);
		Controls.Add(orgLineColor);
		Controls.Add(orgLineStyle);
		Controls.Add(orgLineThickness);
		apply.Value = "false";
		Controls.Add(apply);
		table = new Table();
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Width = new Unit(100.0, UnitType.Percentage);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		buttonApply = new HtmlInputButton();
		buttonApply.Value = "Apply";
		buttonApply.Attributes["class"] = InputCssClass;
		tableCell.Controls.Add(buttonApply);
		buttonCancel = new HtmlInputButton();
		buttonCancel.Value = "Cancel";
		buttonCancel.Attributes["class"] = InputCssClass;
		tableCell.Controls.Add(buttonCancel);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		divFrame.Controls.Add(table);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		textBox.Attributes["class"] = InputCssClass;
		textBox.Enabled = false;
		if (!enabled)
		{
			button.Disabled = true;
			button.Src = ResourcePath + "/Images/Buttons/BorderPickerDisabled.gif";
		}
		else
		{
			button.Src = ResourcePath + "/Images/Buttons/BorderPicker.gif";
		}
		textBox.Text = "";
		string colorName = AppearanceConverter.GetColorName(LineColor);
		if (!string.IsNullOrEmpty(colorName))
		{
			TextBox obj = textBox;
			obj.Text = obj.Text + colorName + ", ";
		}
		if (dropDownListLineStyle.SelectedValue.Length != 0)
		{
			TextBox obj2 = textBox;
			obj2.Text = obj2.Text + dropDownListLineStyle.SelectedValue + ", ";
		}
		textBox.Text += textBoxLineThickness.Text;
		labelLineColor.CssClass = LabelCssClass;
		labelLineStyle.CssClass = LabelCssClass;
		labelLineThickness.CssClass = LabelCssClass;
		pickerLineColor.CssClass = InputCssClass;
		pickerLineColor.ResourcePath = resourcePath;
		dropDownListLineStyle.CssClass = InputCssClass;
		textBoxLineThickness.CssClass = InputCssClass;
		ColorPicker colorPicker = pickerLineColor;
		AttributeCollection attributeCollection = dropDownListLineStyle.Attributes;
		string text = (textBoxLineThickness.Attributes["onblur"] = OnChangeScript());
		string onTextBoxColorChanged = (attributeCollection["onchange"] = text);
		colorPicker.OnTextBoxColorChanged = onTextBoxColorChanged;
		button.Attributes["onclick"] = GetOnButtonClickScript() + "if( document.getElementById('" + divFrame.ClientID + "').style.display == 'none' ){if( document.getElementById('" + apply.ClientID + "').value == 'true' ){ document.getElementById('" + apply.ClientID + "').value = 'false';" + OnApply + "}else{" + OnCancel + "}}";
		button.Attributes["onmouseover"] = GetOnButtonMouseEnterScript();
		button.Attributes["onmouseout"] = GetOnButtonMouseLeave();
		buttonApply.Attributes["onclick"] = "document.getElementById('" + apply.ClientID + "').value = true;document.getElementById('" + button.ClientID + "').onclick();";
		buttonCancel.Attributes["onclick"] = "document.getElementById('" + apply.ClientID + "').value = false;document.getElementById('" + button.ClientID + "').onclick();";
	}

	private void FillLineStyles()
	{
		if (base.IsPostBack || !(lineStyleType != null))
		{
			return;
		}
		foreach (object value in Enum.GetValues(lineStyleType))
		{
			dropDownListLineStyle.Items.Add(value.ToString());
		}
	}

	public static string GetTextBoxString(Color lineColor, object lineStyle, Type lineStyleType, string lineThickness)
	{
		string text = "";
		string colorName = AppearanceConverter.GetColorName(lineColor);
		if (!string.IsNullOrEmpty(colorName))
		{
			text = text + colorName + ", ";
		}
		text = text + Enum.GetName(lineStyleType, lineStyle) + ", ";
		return text + lineThickness;
	}
}
