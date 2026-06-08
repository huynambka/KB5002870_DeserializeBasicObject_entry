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
public class ColorPicker : UserControl
{
	private HtmlInputText textBox;

	private HtmlImage button;

	private HtmlGenericControl divFrame;

	private HtmlGenericControl frame;

	private HtmlInputHidden hideFrameFlag;

	private HtmlInputHidden mouseOnButton;

	private HtmlGenericControl script;

	private string onTextBoxColorChanged = "";

	private Color color = Color.Empty;

	private bool isValidColor = true;

	private bool enabled = true;

	private Unit textBoxWidth = new Unit(150);

	private Unit buttonWidth = new Unit(20);

	private Unit buttonHeight = new Unit(20);

	private Unit totalWidth = Unit.Empty;

	private Unit buttonMargin = new Unit(3);

	private Unit listBoxWidth = new Unit(190);

	private Unit listBoxHeight = new Unit(100);

	private string resourcePath = "";

	private string cssClass = "";

	private string styleSheet = "";

	private string onChangeColorFromEditBoxHandlerName = "";

	private string onChangeColorFromEditBoxHandlerParameter = "";

	private string onChangeColorFromComboBoxHandlerName = "";

	private string onChangeColorFromComboBoxHandlerParameter = "";

	public bool IsValidColor => isValidColor;

	public Color Color
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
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

	public string CssClass
	{
		get
		{
			return cssClass;
		}
		set
		{
			cssClass = value;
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

	public string OnChangeColorFromEditBoxHandlerName
	{
		get
		{
			return onChangeColorFromEditBoxHandlerName;
		}
		set
		{
			onChangeColorFromEditBoxHandlerName = value;
		}
	}

	public string OnChangeColorFromEditBoxHandlerParameter
	{
		get
		{
			return onChangeColorFromEditBoxHandlerParameter;
		}
		set
		{
			onChangeColorFromEditBoxHandlerParameter = value;
		}
	}

	public string OnChangeColorFromComboBoxHandlerName
	{
		get
		{
			return onChangeColorFromComboBoxHandlerName;
		}
		set
		{
			onChangeColorFromComboBoxHandlerName = value;
		}
	}

	public string OnChangeColorFromComboBoxHandlerParameter
	{
		get
		{
			return onChangeColorFromComboBoxHandlerParameter;
		}
		set
		{
			onChangeColorFromComboBoxHandlerParameter = value;
		}
	}

	public string OnTextBoxColorChanged
	{
		get
		{
			return onTextBoxColorChanged;
		}
		set
		{
			onTextBoxColorChanged = value;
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

	protected void Page_Init(object sender, EventArgs e)
	{
		EnableViewState = false;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		if (base.IsPostBack && textBox != null)
		{
			isValidColor = AppearanceConverter.IsValidColor(textBox.Value, out color);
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
		hideFrameFlag.ID = "hideFrameFlagID";
		mouseOnButton.ID = "mouseOnButtonID";
		Controls.Add(hideFrameFlag);
		Controls.Add(mouseOnButton);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.TagName = "div";
		htmlGenericControl.Style[HtmlTextWriterStyle.ZIndex] = "0";
		Controls.Add(htmlGenericControl);
		textBox = new HtmlInputText();
		textBox.ID = "textBoxColor";
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl();
		if (!enabled)
		{
			textBox.Disabled = true;
		}
		else
		{
			textBox.Value = AppearanceConverter.GetColorName(color);
		}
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
		divFrame.Style[HtmlTextWriterStyle.Display] = "none";
		divFrame.Style[HtmlTextWriterStyle.ZIndex] = "32767";
		frame = new HtmlGenericControl();
		frame.ID = "ColorPicker_iFrame";
		frame.Attributes["runat"] = "server";
		frame.Style[HtmlTextWriterStyle.Width] = ListBoxWidth.ToString();
		frame.Style[HtmlTextWriterStyle.Height] = ListBoxHeight.ToString();
		frame.TagName = "iframe";
		divFrame.Controls.Add(frame);
		Controls.Add(divFrame);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		script.Attributes["src"] = ResourcePath + "/PickersScript.js";
		if (!enabled)
		{
			button.Disabled = true;
			button.Src = ResourcePath + "/Images/Buttons/ColorPickerDisabled.gif";
		}
		else
		{
			button.Src = ResourcePath + "/Images/Buttons/ColorPicker.gif";
		}
		frame.Attributes["src"] = Constant.Path.WebControlsUrl + "/ColorIFrame.aspx";
		button.Attributes["onclick"] = "onButtonColorClick('" + button.ClientID;
		AttributeCollection attributeCollection2;
		AttributeCollection attributeCollection = (attributeCollection2 = button.Attributes);
		string text = attributeCollection2["onclick"];
		attributeCollection["onclick"] = text + "','" + divFrame.ClientID + "','" + frame.ClientID;
		AttributeCollection attributeCollection4;
		AttributeCollection attributeCollection3 = (attributeCollection4 = button.Attributes);
		string text2 = attributeCollection4["onclick"];
		attributeCollection3["onclick"] = text2 + "','" + textBox.ClientID + "','" + hideFrameFlag.ClientID;
		AttributeCollection attributeCollection6;
		AttributeCollection attributeCollection5 = (attributeCollection6 = button.Attributes);
		string text3 = attributeCollection6["onclick"];
		attributeCollection5["onclick"] = text3 + "','" + resourcePath + "','" + onChangeColorFromComboBoxHandlerName;
		AttributeCollection attributeCollection7;
		(attributeCollection7 = button.Attributes)["onclick"] = attributeCollection7["onclick"] + "','" + onChangeColorFromComboBoxHandlerParameter;
		AttributeCollection attributeCollection9;
		AttributeCollection attributeCollection8 = (attributeCollection9 = button.Attributes);
		string text4 = attributeCollection9["onclick"];
		attributeCollection8["onclick"] = text4 + "','" + styleSheet + "','" + cssClass + "','');";
		button.Attributes["onmouseover"] = "onButtonColorMouseEnter('" + button.ClientID + "','" + divFrame.ClientID + "', '" + mouseOnButton.ClientID + "' , '" + resourcePath + "');";
		button.Attributes["onmouseout"] = "onButtonColorMouseLeave('" + button.ClientID + "','" + divFrame.ClientID + "', '" + mouseOnButton.ClientID + "' , '" + resourcePath + "');";
		textBox.Attributes["class"] = cssClass;
		if (!string.IsNullOrEmpty(onChangeColorFromEditBoxHandlerName))
		{
			AttributeCollection attributeCollection11;
			AttributeCollection attributeCollection10 = (attributeCollection11 = textBox.Attributes);
			string text5 = attributeCollection11["onchange"];
			attributeCollection10["onchange"] = text5 + onChangeColorFromEditBoxHandlerName + "('" + textBox.ClientID + "','" + onChangeColorFromEditBoxHandlerParameter + "');";
			AttributeCollection attributeCollection13;
			AttributeCollection attributeCollection12 = (attributeCollection13 = textBox.Attributes);
			string text6 = attributeCollection13["onkeydown"];
			attributeCollection12["onkeydown"] = text6 + "if (event.keyCode == 13) " + onChangeColorFromEditBoxHandlerName + "('" + textBox.ClientID + "','" + onChangeColorFromEditBoxHandlerParameter + "');";
		}
		else
		{
			textBox.Attributes.Remove("onchange");
			textBox.Attributes.Remove("onkeydown");
		}
		textBox.Attributes["onblur"] = OnTextBoxColorChanged;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter writer)
	{
		EnsureChildControls();
		base.RenderChildren(writer);
		if (!IsValidColor)
		{
			writer.Write("<p style=\"color:red;\">Invalid Color</p><br />");
		}
	}
}
