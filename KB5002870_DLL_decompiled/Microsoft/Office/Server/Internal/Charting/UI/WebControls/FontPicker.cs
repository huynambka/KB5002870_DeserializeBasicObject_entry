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

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FontPicker : UserControl
{
	private HtmlInputText textBox;

	private HtmlImage button;

	private HtmlGenericControl div;

	private HtmlGenericControl divButton;

	private HtmlGenericControl divFrame;

	private HtmlGenericControl frame;

	private HtmlInputHidden fontSize;

	private HtmlInputHidden fontColor;

	private HtmlInputHidden isBold;

	private HtmlInputHidden isItalic;

	private HtmlInputHidden isUnderline;

	private HtmlInputHidden isStrikeout;

	private HtmlInputHidden hideFrameFlag;

	private HtmlInputHidden mouseOnButton;

	private HtmlInputHidden apply;

	private HtmlInputHidden orgFontName;

	private HtmlInputHidden orgFontSize;

	private HtmlInputHidden orgFontColor;

	private HtmlInputHidden orgBold;

	private HtmlInputHidden orgItalic;

	private HtmlInputHidden orgUnderline;

	private HtmlInputHidden orgStrikeout;

	private HtmlGenericControl script;

	private Color color = Color.Black;

	private bool isValidColor = true;

	private Font font = new Font("Arial", 10f);

	private string resourcePath = "";

	private Unit textBoxWidth = Unit.Empty;

	private Unit buttonWidth = new Unit(20);

	private Unit buttonHeight = new Unit(20);

	private Unit buttonMargin = new Unit(3);

	private Unit totalWidth = Unit.Empty;

	private Unit listBoxWidth = new Unit(238);

	private Unit listBoxHeight = new Unit(360);

	private string inputCssClass = "";

	private string labelCssClass = "";

	private string styleSheet = "";

	private bool enabled = true;

	private string onFontDialogCancel = "";

	private string onFontDialogApply = "";

	private bool showColor = true;

	public bool IsValidColor => isValidColor;

	public Color FontColor
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
			EnsureChildControls();
			fontColor.Value = AppearanceConverter.GetColorName(FontColor);
		}
	}

	public Font Font
	{
		get
		{
			return font;
		}
		set
		{
			font = value;
			EnsureChildControls();
			fontSize.Value = Font.SizeInPoints.ToString(CultureInfo.InvariantCulture);
			isBold.Value = Font.Bold.ToString();
			isItalic.Value = Font.Italic.ToString();
			isUnderline.Value = Font.Underline.ToString();
			isStrikeout.Value = Font.Strikeout.ToString();
			textBox.Value = Font.Name;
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

	public HtmlGenericControl IFrameControl
	{
		get
		{
			EnsureChildControls();
			return divFrame;
		}
	}

	public HtmlInputText FontNameControl
	{
		get
		{
			EnsureChildControls();
			return textBox;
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

	public HtmlInputHidden FontSizeControl
	{
		get
		{
			EnsureChildControls();
			return fontSize;
		}
	}

	public HtmlInputHidden FontColorControl
	{
		get
		{
			EnsureChildControls();
			return fontColor;
		}
	}

	public HtmlInputHidden BoldControl
	{
		get
		{
			EnsureChildControls();
			return isBold;
		}
	}

	public HtmlInputHidden ItalicControl
	{
		get
		{
			EnsureChildControls();
			return isItalic;
		}
	}

	public HtmlInputHidden UnderlineControl
	{
		get
		{
			EnsureChildControls();
			return isUnderline;
		}
	}

	public HtmlInputHidden StrikOutControl
	{
		get
		{
			EnsureChildControls();
			return isStrikeout;
		}
	}

	public string OnFontDialogCancel
	{
		get
		{
			return onFontDialogCancel;
		}
		set
		{
			onFontDialogCancel = value;
		}
	}

	public string OnFontDialogApply
	{
		get
		{
			return onFontDialogApply;
		}
		set
		{
			onFontDialogApply = value;
		}
	}

	public string OnFontNameChanged
	{
		get
		{
			return textBox.Attributes["onblur"];
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				EnsureChildControls();
				textBox.Attributes["onblur"] = value;
			}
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

	protected void Page_Init(object sender, EventArgs e)
	{
		EnableViewState = false;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		EnsureChildControls();
		if (!base.IsPostBack)
		{
			return;
		}
		float emSize = 10f;
		try
		{
			if (fontSize != null)
			{
				emSize = float.Parse(fontSize.Value, CultureInfo.InvariantCulture);
			}
		}
		catch
		{
			emSize = 10f;
		}
		FontStyle fontStyle = FontStyle.Regular;
		if (isBold != null && string.Compare(isBold.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Bold;
		}
		if (isItalic != null && string.Compare(isItalic.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Italic;
		}
		if (isUnderline != null && string.Compare(isUnderline.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Underline;
		}
		if (isStrikeout != null && string.Compare(isStrikeout.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Strikeout;
		}
		if (textBox != null)
		{
			font = new Font(textBox.Value, emSize, fontStyle);
		}
		else
		{
			font = new Font("Arial", emSize, fontStyle);
		}
		if (fontColor != null)
		{
			isValidColor = AppearanceConverter.IsValidColor(fontColor.Value, out color);
		}
	}

	private void SetSizes(HtmlGenericControl totalDiv, HtmlInputText inputText, HtmlGenericControl buttonDiv, HtmlImage imageButton)
	{
		if (ButtonWidth != Unit.Empty)
		{
			imageButton.Style[HtmlTextWriterStyle.Width] = ButtonWidth.ToString(CultureInfo.InvariantCulture);
		}
		if (TextBoxWidth != Unit.Empty)
		{
			inputText.Style[HtmlTextWriterStyle.Width] = TextBoxWidth.ToString(CultureInfo.InvariantCulture);
		}
		if (TotalWidth != Unit.Empty)
		{
			totalDiv.Style[HtmlTextWriterStyle.Width] = TotalWidth.ToString(CultureInfo.InvariantCulture);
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		script = new HtmlGenericControl();
		script.TagName = "script";
		script.Attributes["type"] = "text/javascript";
		Controls.Add(script);
		hideFrameFlag = new HtmlInputHidden();
		mouseOnButton = new HtmlInputHidden();
		hideFrameFlag.Value = "true";
		mouseOnButton.Value = "false";
		Controls.Add(hideFrameFlag);
		Controls.Add(mouseOnButton);
		fontSize = new HtmlInputHidden();
		fontSize.Value = Font.SizeInPoints.ToString(CultureInfo.InvariantCulture);
		Controls.Add(fontSize);
		fontColor = new HtmlInputHidden();
		fontColor.ID = "ChartFontPikerFontColor";
		fontColor.Value = AppearanceConverter.GetColorName(FontColor);
		Controls.Add(fontColor);
		isBold = new HtmlInputHidden();
		isBold.Value = Font.Bold.ToString(CultureInfo.InvariantCulture);
		Controls.Add(isBold);
		isItalic = new HtmlInputHidden();
		isItalic.Value = Font.Italic.ToString(CultureInfo.InvariantCulture);
		Controls.Add(isItalic);
		isUnderline = new HtmlInputHidden();
		isUnderline.Value = Font.Underline.ToString(CultureInfo.InvariantCulture);
		Controls.Add(isUnderline);
		isStrikeout = new HtmlInputHidden();
		isStrikeout.Value = Font.Strikeout.ToString(CultureInfo.InvariantCulture);
		Controls.Add(isStrikeout);
		apply = new HtmlInputHidden();
		apply.Value = "false";
		Controls.Add(apply);
		orgFontName = new HtmlInputHidden();
		orgFontName.Value = Font.Name;
		Controls.Add(orgFontName);
		orgFontSize = new HtmlInputHidden();
		orgFontSize.Value = Font.SizeInPoints.ToString(CultureInfo.InvariantCulture);
		Controls.Add(orgFontSize);
		orgFontColor = new HtmlInputHidden();
		orgFontColor.Value = AppearanceConverter.GetColorName(FontColor);
		Controls.Add(orgFontColor);
		orgBold = new HtmlInputHidden();
		orgBold.Value = Font.Bold.ToString(CultureInfo.InvariantCulture);
		Controls.Add(orgBold);
		orgItalic = new HtmlInputHidden();
		orgItalic.Value = Font.Italic.ToString(CultureInfo.InvariantCulture);
		Controls.Add(orgItalic);
		orgUnderline = new HtmlInputHidden();
		orgUnderline.Value = Font.Underline.ToString(CultureInfo.InvariantCulture);
		Controls.Add(orgUnderline);
		orgStrikeout = new HtmlInputHidden();
		orgStrikeout.Value = Font.Strikeout.ToString(CultureInfo.InvariantCulture);
		Controls.Add(orgStrikeout);
		div = new HtmlGenericControl();
		div.TagName = "div";
		Controls.Add(div);
		textBox = new HtmlInputText();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		textBox.Value = Font.Name;
		htmlGenericControl.Controls.Add(textBox);
		htmlGenericControl.TagName = "div";
		htmlGenericControl.Style["float"] = "left";
		div.Controls.Add(htmlGenericControl);
		button = new HtmlImage();
		divButton = new HtmlGenericControl();
		divButton.TagName = "div";
		divButton.Style["float"] = "left";
		divButton.Attributes["align"] = "right";
		divButton.Controls.Add(button);
		div.Controls.Add(divButton);
		if (ButtonHeight != Unit.Empty)
		{
			button.Style[HtmlTextWriterStyle.Height] = ButtonHeight.ToString();
		}
		divFrame = new HtmlGenericControl();
		divFrame.TagName = "div";
		divFrame.ID = "divIFrame";
		divFrame.Style[HtmlTextWriterStyle.Display] = "none";
		frame = new HtmlGenericControl();
		frame.ID = "FontPicker_iFrame";
		frame.Attributes["runat"] = "server";
		frame.Style[HtmlTextWriterStyle.Width] = ListBoxWidth.ToString(CultureInfo.InvariantCulture);
		frame.Style[HtmlTextWriterStyle.Height] = ListBoxHeight.ToString(CultureInfo.InvariantCulture);
		frame.Style[HtmlTextWriterStyle.ZIndex] = "32767";
		frame.TagName = "iframe";
		divFrame.Controls.Add(frame);
		Controls.Add(divFrame);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SetSizes(div, textBox, divButton, button);
		script.Attributes["src"] = ResourcePath + "/PickersScript.js";
		textBox.Attributes["class"] = InputCssClass;
		if (!enabled)
		{
			textBox.Disabled = true;
			button.Disabled = true;
			button.Src = ResourcePath + "/Images/Buttons/FontPickerDisabled.gif";
		}
		else
		{
			button.Src = ResourcePath + "/Images/Buttons/FontPicker.gif";
		}
		button.Attributes["onclick"] = string.Format(CultureInfo.InvariantCulture, JavaScriptUtil.GetJScriptFunctionCallFormatString("onButtonFontClick", 24), textBox.ClientID, fontSize.ClientID, fontColor.ClientID, isBold.ClientID, isItalic.ClientID, isUnderline.ClientID, isStrikeout.ClientID, divFrame.ClientID, frame.ClientID, button.ClientID, resourcePath, hideFrameFlag.ClientID, StyleSheet, InputCssClass, LabelCssClass, showColor.ToString(), apply.ClientID, orgFontName.ClientID, orgFontSize.ClientID, orgFontColor.ClientID, orgBold.ClientID, orgItalic.ClientID, orgUnderline.ClientID, orgStrikeout.ClientID);
		AttributeCollection attributeCollection2;
		AttributeCollection attributeCollection = (attributeCollection2 = button.Attributes);
		string text = attributeCollection2["onclick"];
		attributeCollection["onclick"] = text + "if( document.getElementById('" + divFrame.ClientID + "').style.display == 'none' );{if( document.getElementById('" + apply.ClientID + "').value == 'true'){document.getElementById('" + apply.ClientID + "').value = 'false';" + OnFontDialogApply + ";}else {" + OnFontDialogCancel + ";}}";
		button.Attributes["onmouseover"] = "onButtonFontMouseEnter('" + button.ClientID + "','" + divFrame.ClientID + "', '" + mouseOnButton.ClientID + "' , '" + resourcePath + "');";
		button.Attributes["onmouseout"] = "onButtonFontMouseLeave('" + button.ClientID + "','" + divFrame.ClientID + "', '" + mouseOnButton.ClientID + "' , '" + resourcePath + "');";
		frame.Attributes["src"] = Constant.Path.WebControlsUrl + "/FontIFrame.aspx";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter writer)
	{
		base.RenderChildren(writer);
		if (!IsValidColor)
		{
			writer.Write("<p style=\"color:red;\">Invalid Color</p><br />");
		}
	}
}
