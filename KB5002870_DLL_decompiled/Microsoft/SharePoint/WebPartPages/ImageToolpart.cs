using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ImageToolpart : FrameworkClassesToolPart
{
	private const string ToolpartQualifier = "MsoImageToolpart";

	private const string FileButtonID = "MsoImageToolpartFilePicker";

	private const string BackgroundColorBuilderButtonKeyEventHandler = "javascript:if(event.keyCode==32 || event.keyCode==13) {this.click(); event.returnValue=false; event.cancelBubble=true;}";

	private const string BackgroundColorValue = "MsoImageToolpartBackgroundColorValue";

	private const string backgroundColorDisplayID = "MsoImageToolpartbackgroundColorDisplay";

	private const string backgroundColorButtonID = "MsoImageToolpartbackgroundColorBuilderButton";

	private const string backgroundColorButtonTemplate = "<table cellspacing=\"0\" cellpadding=\"0\"><tr onselectstart=\"javascript:event.returnValue=false; event.cancelBubble=true;\"><td title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"border-style:solid;border-width:1px;border-color:inactivecaption;background-color:window;cursor:hand\"><a id=\"{1}\" href=\"#\" title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"display:inline-block;background-color:{0};height:16px;width:150px;text-align:center;border-style:solid;border-width:2px;border-color:window\">{6}</a></td><td>&#160;</td><td><img alt=\"{8}\" title=\"{8}\" id=\"{3}\" src=\"{4}\" onkeydown=\"{5}\" onclick=\"{2}\"style=\"position:relative;top:0;border-style:solid;border-width:1;border-color:inactivecaption;background-color:buttonface;width:20;height:20;\" /></td></tr></table>";

	private TextBox m_imageLink;

	private TextBox m_alternativeText;

	private DropDownList m_verticalAlignment;

	private DropDownList m_horizontalAlignment;

	private TextBox m_downLevelBackgroundColor;

	private Literal m_error;

	private Literal m_colorError;

	private string m_previewButton;

	private ImageWebPart m_imagePart;

	private string m_backgroundColorValue;

	private string BuilderFunctionCall
	{
		get
		{
			if (Utility.CheckForCustomToolpane(Page))
			{
				return "javascript:MsoImageToolpartBackgroundColorBuilder(null);event.returnValue=false; event.cancelBubble=true;";
			}
			return "javascript:MsoImageToolpartBackgroundColorBuilder('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Utility.MakeLayoutsLangRootServerRelative("selcolor.htm")) + "');event.returnValue=false; event.cancelBubble=true;";
		}
	}

	private string BackgroundColorBuilderButtons => string.Format("<table cellspacing=\"0\" cellpadding=\"0\"><tr onselectstart=\"javascript:event.returnValue=false; event.cancelBubble=true;\"><td title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"border-style:solid;border-width:1px;border-color:inactivecaption;background-color:window;cursor:hand\"><a id=\"{1}\" href=\"#\" title=\"{7}\" onclick=\"{2}\" onkeydown=\"{5}\" style=\"display:inline-block;background-color:{0};height:16px;width:150px;text-align:center;border-style:solid;border-width:2px;border-color:window\">{6}</a></td><td>&#160;</td><td><img alt=\"{8}\" title=\"{8}\" id=\"{3}\" src=\"{4}\" onkeydown=\"{5}\" onclick=\"{2}\"style=\"position:relative;top:0;border-style:solid;border-width:1;border-color:inactivecaption;background-color:buttonface;width:20;height:20;\" /></td></tr></table>", SPHttpUtility.HtmlEncode(m_backgroundColorValue), SPHttpUtility.HtmlEncode("MsoImageToolpartbackgroundColorDisplay"), SPHttpUtility.NoEncode(BuilderFunctionCall), SPHttpUtility.HtmlEncode("MsoImageToolpartbackgroundColorBuilderButton"), SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/bgcolor.gif")), SPHttpUtility.NoEncode("javascript:if(event.keyCode==32 || event.keyCode==13) {this.click(); event.returnValue=false; event.cancelBubble=true;}"), (string.Compare(m_backgroundColorValue, "transparent", ignoreCase: true, CultureInfo.CurrentUICulture) == 0) ? SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TransparentLiteral")) : string.Empty, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BackgroundColorToolTip")), SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BuilderToolTip")));

	public ImageToolpart()
	{
		Title = WebPartPageResource.GetString("ImageToolPartCaption");
	}

	protected override void CreateChildControls()
	{
		ScriptLink.Register(this, Page, "itp.js", SPUtility.ContextCompatibilityLevel < 15);
		SPPageContentManager.RegisterStartupScript(Page, typeof(ImageToolpart), "MsoImageToolpartOnLoadPageScript", " if(typeof(MsoImageToolpartSetColorNameText) != 'undefined')   { MsoImageToolpartSetColorNameText(); }");
		m_imagePart = (ImageWebPart)base.ParentToolPane.SelectedAspWebPart;
		m_imageLink = new TextBox();
		m_imageLink.Text = m_imagePart.ImageLink;
		m_imageLink.CssClass = "UserInput";
		int num = (Utility.IsToolPaneMaximized(Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
		m_imageLink.Style["width"] = num + "px";
		m_imageLink.Style["direction"] = "ltr";
		m_imageLink.ID = "MsoImageToolpartimagelink";
		m_imageLink.ToolTip = WebPartPageResource.GetString("ImageLinkLiteral");
		m_imageLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		Controls.Add(m_imageLink);
		if (!Utility.CheckForCustomToolpane(Page))
		{
			m_previewButton = CreatePreviewButton(WebPartPageResource.GetString("TestLink"), m_imageLink.ClientID, WebPartPageResource.GetString("GenericPathError", WebPartPageResource.GetString("ImageLinkLiteral")), "15", "MsoImageToolpartTestLink");
		}
		m_alternativeText = new TextBox();
		m_alternativeText.Text = m_imagePart.AlternativeText;
		m_alternativeText.CssClass = "UserInput";
		int num2 = (Utility.IsToolPaneMaximized(Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
		m_alternativeText.Style["width"] = num2 + "px";
		m_alternativeText.ID = "MsoImageToolpartalternativeText";
		m_alternativeText.ToolTip = WebPartPageResource.GetString("AlternativeTextLiteral");
		m_alternativeText.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		Controls.Add(m_alternativeText);
		m_verticalAlignment = new DropDownList();
		m_verticalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("TopLiteral"), "0"));
		m_verticalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("MiddleLiteral"), "1"));
		m_verticalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("BottomLiteral"), "2"));
		m_verticalAlignment.Style["width"] = "180px";
		m_verticalAlignment.ID = "MsoImageToolpartverticalAlignment";
		m_verticalAlignment.Attributes["title"] = WebPartPageResource.GetString("VerticalAlignmentLabel");
		m_verticalAlignment.SelectedIndex = (int)m_imagePart.VerticalAlignment;
		Controls.Add(m_verticalAlignment);
		m_horizontalAlignment = new DropDownList();
		m_horizontalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("LeftLiteral"), "0"));
		m_horizontalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("CenterLiteral"), "1"));
		m_horizontalAlignment.Items.Add(new ListItem(WebPartPageResource.GetString("RightLiteral"), "2"));
		m_horizontalAlignment.Style["width"] = "180px";
		m_horizontalAlignment.ID = "MsoImageToolparthorizontalAlignment";
		m_horizontalAlignment.Attributes["title"] = WebPartPageResource.GetString("HorizontalAlignmentLabel");
		m_horizontalAlignment.SelectedIndex = (int)m_imagePart.HorizontalAlignment;
		Controls.Add(m_horizontalAlignment);
		if (_downLevel)
		{
			m_downLevelBackgroundColor = new TextBox();
			m_downLevelBackgroundColor.Text = m_imagePart.BackgroundColor;
			m_downLevelBackgroundColor.CssClass = "UserInput";
			m_downLevelBackgroundColor.Style["width"] = "180px";
			m_downLevelBackgroundColor.ID = "MsoImageToolpartm_downLevelBackgroundColor";
			m_downLevelBackgroundColor.ToolTip = WebPartPageResource.GetString("BackgroundColorLabel");
			Controls.Add(m_downLevelBackgroundColor);
		}
		base.CreateChildControls();
	}

	public override void ApplyChanges()
	{
		EnsureChildControls();
		if (m_alternativeText.Text != null && m_alternativeText.Text.Length > 0)
		{
			m_imagePart.AlternativeText = m_alternativeText.Text;
		}
		else
		{
			m_imagePart.AlternativeText = string.Empty;
		}
		if (Enum.IsDefined(typeof(VerticalAlignment), m_verticalAlignment.SelectedIndex))
		{
			m_imagePart.VerticalAlignment = (VerticalAlignment)m_verticalAlignment.SelectedIndex;
		}
		if (Enum.IsDefined(typeof(HorizontalAlignment), m_horizontalAlignment.SelectedIndex))
		{
			m_imagePart.HorizontalAlignment = (HorizontalAlignment)m_horizontalAlignment.SelectedIndex;
		}
		try
		{
			if (_downLevel)
			{
				m_imagePart.BackgroundColor = m_downLevelBackgroundColor.Text;
			}
			else
			{
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MsoImageToolpartBackgroundColorValue", SPRequestParameterSource.Form);
				if (value != null)
				{
					m_imagePart.BackgroundColor = value;
				}
			}
		}
		catch (Exception ex)
		{
			m_colorError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidColorError"));
			if (ex is WebPartPageUserException)
			{
				throw;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
		}
		if (m_imagePart.IsConnected)
		{
			return;
		}
		if (IsLinkValueEmpty(m_imageLink.Text))
		{
			m_imageLink.Text = string.Empty;
		}
		try
		{
			m_imagePart.ImageLink = m_imageLink.Text;
		}
		catch (Exception ex2)
		{
			m_error = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("GenericPathError", WebPartPageResource.GetString("ImageLinkLiteral")));
			if (ex2 is WebPartPageUserException)
			{
				throw;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("GenericErrorText"));
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		m_backgroundColorValue = SPRequestParameterUtility.GetValue<string>(Page.Request, "MsoImageToolpartBackgroundColorValue", SPRequestParameterSource.Form) ?? m_imagePart.BackgroundColor;
		SPPageContentManager.RegisterHiddenField(Page, "MsoImageToolpartBackgroundColorValue", SPHttpUtility.NoEncode(m_backgroundColorValue));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (m_imagePart.IsConnected)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImagePartConnectedMessage")));
			output.RenderEndTag();
			RenderSeperator(output);
		}
		else
		{
			if (m_imageLink.Text.Length == 0)
			{
				m_imageLink.Text = "http://";
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImageLinkLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (Utility.CheckForCustomToolpane(Page))
			{
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImageLinkInstructionCustomToolPane")));
			}
			else
			{
				output.WriteLine(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImageLinkInstruction")) + "&#160;" + SPHttpUtility.NoEncode(m_previewButton)));
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			CreateLinkTextBoxAndBuilder(m_imageLink, output);
			output.WriteLine("<br/>");
			if (m_error != null)
			{
				m_error.RenderControl(output);
				output.WriteLine("<br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AlternativeTextToolTip")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("AlternativeTextLiteral")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		CreateStringTextBoxAndBuilder(m_alternativeText, output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("VerticalAlignmentToolTip")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("VerticalAlignmentLabel")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		m_verticalAlignment.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HorizontalAlignmentToolTip")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("HorizontalAlignmentLabel")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		m_horizontalAlignment.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BackgroundColorToolTip")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("BackgroundColorLabel")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (_downLevel)
		{
			m_downLevelBackgroundColor.RenderControl(output);
		}
		else
		{
			output.WriteLine(SPHttpUtility.NoEncode(BackgroundColorBuilderButtons));
		}
		if (m_colorError != null)
		{
			m_colorError.RenderControl(output);
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
