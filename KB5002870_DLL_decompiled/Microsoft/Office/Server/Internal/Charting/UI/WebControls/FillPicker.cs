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
public class FillPicker : UserControl
{
	private HtmlInputText textBox;

	private HtmlImage button;

	private HtmlGenericControl divFrame;

	private ColorPicker pickerStartColor;

	private ColorPicker pickerEndColor;

	private DropDownList dropDownListGradientStyle;

	private DropDownList dropDownListHatchingStyle;

	private HtmlInputButton buttonApply;

	private HtmlInputButton buttonCancel;

	private Label labelStartColor;

	private Label labelEndColor;

	private Label labelGradientStyle;

	private Label labelHatchingStyle;

	private Color startColor = Color.Empty;

	private Color endColor = Color.Empty;

	private Type gradientStyleType;

	private Type hatchingStyleType;

	private object gradientStyle;

	private object hatchingStyle;

	private HtmlInputHidden orgStartColor = new HtmlInputHidden();

	private HtmlInputHidden orgEndColor = new HtmlInputHidden();

	private HtmlInputHidden orgGradientStyle = new HtmlInputHidden();

	private HtmlInputHidden orgHatchingStyle = new HtmlInputHidden();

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

	private string onStartColorChanged = "";

	public Color StartColor
	{
		get
		{
			EnsureChildControls();
			return pickerStartColor.Color;
		}
		set
		{
			startColor = value;
			EnsureChildControls();
			HtmlInputText htmlInputText = textBox;
			string value2 = (orgStartColor.Value = AppearanceConverter.GetColorName(startColor));
			htmlInputText.Value = value2;
			pickerStartColor.Color = startColor;
		}
	}

	public Color EndColor
	{
		get
		{
			EnsureChildControls();
			return pickerEndColor.Color;
		}
		set
		{
			endColor = value;
			EnsureChildControls();
			pickerEndColor.Color = endColor;
			orgEndColor.Value = AppearanceConverter.GetColorName(endColor);
		}
	}

	public object GradientStyle
	{
		get
		{
			EnsureChildControls();
			if (dropDownListGradientStyle.SelectedValue != null)
			{
				gradientStyle = Enum.Parse(gradientStyleType, dropDownListGradientStyle.SelectedValue);
			}
			return gradientStyle;
		}
		set
		{
			Verify.ArgumentNotNull(value, "value", 0u, ULSCat.msoulscat_mosschart);
			gradientStyle = value;
			EnsureChildControls();
			DropDownList dropDownList = dropDownListGradientStyle;
			string selectedValue = (orgGradientStyle.Value = gradientStyle.ToString());
			dropDownList.SelectedValue = selectedValue;
		}
	}

	public Type GradientStyleType
	{
		get
		{
			return gradientStyleType;
		}
		set
		{
			gradientStyleType = value;
			EnsureChildControls();
			FillGradientStyles();
		}
	}

	public Type HatchingStyleType
	{
		get
		{
			return hatchingStyleType;
		}
		set
		{
			hatchingStyleType = value;
			EnsureChildControls();
			FillHatchingStyles();
		}
	}

	public object HatchingStyle
	{
		get
		{
			EnsureChildControls();
			if (dropDownListHatchingStyle.SelectedValue != null)
			{
				hatchingStyle = Enum.Parse(hatchingStyleType, dropDownListHatchingStyle.SelectedValue);
			}
			return hatchingStyle;
		}
		set
		{
			Verify.ArgumentNotNull(value, "value", 0u, ULSCat.msoulscat_mosschart);
			hatchingStyle = value;
			EnsureChildControls();
			DropDownList dropDownList = dropDownListHatchingStyle;
			string selectedValue = (orgHatchingStyle.Value = hatchingStyle.ToString());
			dropDownList.SelectedValue = selectedValue;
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

	public HtmlInputText TextBoxControl
	{
		get
		{
			EnsureChildControls();
			return textBox;
		}
	}

	public HtmlInputText StartColorControl
	{
		get
		{
			EnsureChildControls();
			return pickerStartColor.TextBoxControl;
		}
	}

	public HtmlInputText EndColorControl
	{
		get
		{
			EnsureChildControls();
			return pickerEndColor.TextBoxControl;
		}
	}

	public DropDownList GradientStyleControl
	{
		get
		{
			EnsureChildControls();
			return dropDownListGradientStyle;
		}
	}

	public DropDownList HatchingStyleControl
	{
		get
		{
			EnsureChildControls();
			return dropDownListHatchingStyle;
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

	public string OnStartColorChanged
	{
		get
		{
			return onStartColorChanged;
		}
		set
		{
			onStartColorChanged = value;
		}
	}

	private void SetSizes(HtmlGenericControl totalDiv, HtmlInputText inputTextBox, HtmlGenericControl buttonDiv, HtmlImage imageButton)
	{
		if (ButtonWidth != Unit.Empty)
		{
			imageButton.Style[HtmlTextWriterStyle.Width] = ButtonWidth.ToString();
		}
		if (TextBoxWidth != Unit.Empty)
		{
			inputTextBox.Style[HtmlTextWriterStyle.Width] = TextBoxWidth.ToString();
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
			inputTextBox.Style[HtmlTextWriterStyle.Width] = (TotalWidth.Value - ButtonWidth.Value - buttonMargin.Value).ToString(CultureInfo.InvariantCulture);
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
		text += "image.src = resourcePath+'/Images/Buttons/BackgroundPickerDownOver.gif';";
		text += "}";
		text += " else ";
		text += "{";
		text += "divFrame.style.display = 'none';";
		text = text + "apply = document.getElementById('" + apply.ClientID + "');";
		text += " if( apply.value == 'false' )";
		text += "{";
		string text2 = text;
		text = text2 + "document.getElementById('" + TextBoxControl.ClientID + "').value = document.getElementById('" + StartColorControl.ClientID + "').value = document.getElementById('" + orgStartColor.ClientID + "').value;";
		string text3 = text;
		text = text3 + "document.getElementById('" + EndColorControl.ClientID + "').value = document.getElementById('" + orgEndColor.ClientID + "').value;";
		string text4 = text;
		text = text4 + "document.getElementById('" + GradientStyleControl.ClientID + "').value = document.getElementById('" + orgGradientStyle.ClientID + "').value;";
		string text5 = text;
		text = text5 + "document.getElementById('" + HatchingStyleControl.ClientID + "').value = document.getElementById('" + orgHatchingStyle.ClientID + "').value;";
		text += "}";
		text += "else";
		text += "{";
		string text6 = text;
		text = text6 + "document.getElementById('" + orgStartColor.ClientID + "').value = document.getElementById('" + StartColorControl.ClientID + "').value;";
		string text7 = text;
		text = text7 + "document.getElementById('" + orgEndColor.ClientID + "').value = document.getElementById('" + EndColorControl.ClientID + "').value;";
		string text8 = text;
		text = text8 + "document.getElementById('" + orgGradientStyle.ClientID + "').value = document.getElementById('" + GradientStyleControl.ClientID + "').value;";
		string text9 = text;
		text = text9 + "document.getElementById('" + orgHatchingStyle.ClientID + "').value = document.getElementById('" + HatchingStyleControl.ClientID + "').value;";
		text += "}";
		text += "image.src = resourcePath+'/Images/Buttons/BackgroundPickerOver.gif';";
		return text + "}";
	}

	private string GetOnButtonMouseEnterScript()
	{
		string text = "var divFrame  = document.getElementById('" + divFrame.ClientID + "');";
		text = text + "var resourcePath = '" + resourcePath + "';";
		text = text + "var image = document.getElementById('" + button.ClientID + "');";
		text += "if( divFrame.style.display == 'none' )";
		text += "image.src = resourcePath+'/Images/Buttons/BackgroundPickerOver.gif';";
		text += " else ";
		return text + "image.src = resourcePath+'/Images/Buttons/BackgroundPickerDownOver.gif';";
	}

	private string GetOnButtonMouseLeave()
	{
		string text = "var divFrame  = document.getElementById('" + divFrame.ClientID + "');";
		text = text + "var resourcePath = '" + resourcePath + "';";
		text = text + "var image = document.getElementById('" + button.ClientID + "');";
		text += "if( divFrame.style.display == 'none' )";
		text += "image.src = resourcePath+'/Images/Buttons/BackgroundPicker.gif';";
		text += " else ";
		return text + "image.src = resourcePath+'/Images/Buttons/BackgroundPickerDown.gif';";
	}

	private string OnStartColorChangeScript()
	{
		string text = "var textBoxStartColor = document.getElementById('" + textBox.ClientID + "');";
		return text + "textBoxStartColor.value = document.getElementById('" + pickerStartColor.TextBoxControl.ClientID + "').value;";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.TagName = "div";
		Controls.Add(htmlGenericControl);
		textBox = new HtmlInputText();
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
		pickerStartColor = new ColorPicker();
		pickerEndColor = new ColorPicker();
		dropDownListGradientStyle = new DropDownList();
		dropDownListHatchingStyle = new DropDownList();
		labelStartColor = new Label();
		labelEndColor = new Label();
		labelGradientStyle = new Label();
		labelHatchingStyle = new Label();
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		labelStartColor.Text = "Start Color:";
		tableCell.Controls.Add(labelStartColor);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(pickerStartColor);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		labelEndColor.Text = "End Color:";
		tableCell.Controls.Add(labelEndColor);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(pickerEndColor);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		labelGradientStyle.Text = "Gradient Style:";
		tableCell.Controls.Add(labelGradientStyle);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(dropDownListGradientStyle);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		labelHatchingStyle.Text = "Hatching Style:";
		tableCell.Controls.Add(labelHatchingStyle);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(dropDownListHatchingStyle);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		divFrame.Controls.Add(table);
		Controls.Add(divFrame);
		Controls.Add(orgStartColor);
		Controls.Add(orgEndColor);
		Controls.Add(orgGradientStyle);
		Controls.Add(orgHatchingStyle);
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
		if (!enabled)
		{
			textBox.Disabled = true;
			button.Disabled = true;
			button.Src = ResourcePath + "/Images/Buttons/BackgroundPickerDisabled.gif";
		}
		else
		{
			button.Src = ResourcePath + "/Images/Buttons/BackgroundPicker.gif";
		}
		labelStartColor.CssClass = LabelCssClass;
		labelEndColor.CssClass = LabelCssClass;
		labelGradientStyle.CssClass = LabelCssClass;
		labelHatchingStyle.CssClass = LabelCssClass;
		pickerStartColor.CssClass = InputCssClass;
		pickerStartColor.ResourcePath = resourcePath;
		pickerStartColor.OnTextBoxColorChanged = OnStartColorChangeScript();
		pickerEndColor.CssClass = InputCssClass;
		pickerEndColor.ResourcePath = resourcePath;
		dropDownListGradientStyle.CssClass = InputCssClass;
		dropDownListHatchingStyle.CssClass = InputCssClass;
		button.Attributes["onclick"] = GetOnButtonClickScript() + "if( document.getElementById('" + divFrame.ClientID + "').style.display == 'none' ){if( document.getElementById('" + apply.ClientID + "').value == 'true' ){ document.getElementById('" + apply.ClientID + "').value = 'false';" + OnApply + "}else{" + OnCancel + "}}";
		button.Attributes["onmouseover"] = GetOnButtonMouseEnterScript();
		button.Attributes["onmouseout"] = GetOnButtonMouseLeave();
		textBox.Attributes["onblur"] = OnStartColorChanged;
		buttonApply.Attributes["onclick"] = "document.getElementById('" + apply.ClientID + "').value = true;document.getElementById('" + button.ClientID + "').onclick();";
		buttonCancel.Attributes["onclick"] = "document.getElementById('" + apply.ClientID + "').value = false;document.getElementById('" + button.ClientID + "').onclick();";
	}

	private void FillGradientStyles()
	{
		if (base.IsPostBack || !(gradientStyleType != null))
		{
			return;
		}
		foreach (object value in Enum.GetValues(gradientStyleType))
		{
			dropDownListGradientStyle.Items.Add(value.ToString());
		}
	}

	private void FillHatchingStyles()
	{
		if (base.IsPostBack || !(hatchingStyleType != null))
		{
			return;
		}
		foreach (object value in Enum.GetValues(hatchingStyleType))
		{
			dropDownListHatchingStyle.Items.Add(value.ToString());
		}
	}
}
