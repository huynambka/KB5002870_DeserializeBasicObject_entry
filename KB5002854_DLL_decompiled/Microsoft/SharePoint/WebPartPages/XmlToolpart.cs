using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class XmlToolpart : FrameworkClassesToolPart
{
	private TextBox _xmlLink;

	private TextBox _xslLink;

	private Literal _xmlLinkError;

	private Literal _xslLinkError;

	private TextBox _downLevelXmlField;

	private TextBox _downLevelXslField;

	private string _editXslButton;

	private string _editXmlButton;

	private string _testXslLinkButton;

	private string _testXmlLinkButton;

	private XmlWebPart _xmlPart;

	private static string ToolpartQualifier = "MsoXmlToolpartBasic";

	private static string XmlField = ToolpartQualifier + "XmlProperty";

	private static string XslField = ToolpartQualifier + "XslProperty";

	private string EditButtonEventHandler = "javascript:MsoXmlToolpartSourceEdit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true)) + "?culture=" + Thread.CurrentThread.CurrentUICulture.Name + "',{0})";

	public XmlToolpart()
	{
		Title = WebPartPageResource.GetString("XmlToolPartCaption");
	}

	private string CreateEditButton(string buttonText, string targetProperty, string editButtonEventHandler, string buttonID)
	{
		return "<input id=\"" + ToolpartQualifier + buttonID + "\" type=\"button\" class=\"UserButton\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, (targetProperty == "XML") ? XmlField : XslField)) + "\" />";
	}

	protected override void CreateChildControls()
	{
		ScriptLink.Register(this, Page, "xtp.js", SPUtility.ContextCompatibilityLevel < 15);
		_xmlPart = (XmlWebPart)base.ParentToolPane.SelectedAspWebPart;
		_xmlLink = new TextBox();
		_xmlLink.Text = _xmlPart.XmlLink;
		int num = (Utility.IsToolPaneMaximized(Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
		_xmlLink.Style["width"] = num + "px";
		_xmlLink.Style["direction"] = "ltr";
		_xmlLink.CssClass = "UserInput";
		_xmlLink.ID = ToolpartQualifier + "xmllink";
		_xmlLink.ToolTip = WebPartPageResource.GetString("XmlLinkLiteral");
		_xmlLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		Controls.Add(_xmlLink);
		_xslLink = new TextBox();
		_xslLink.Text = _xmlPart.XslLink;
		int num2 = (Utility.IsToolPaneMaximized(Page) ? (175 + Utility.ChangeInToolPaneWidthWhenMaximized) : 175);
		_xslLink.Style["width"] = num2 + "px";
		_xslLink.Style["direction"] = "ltr";
		_xslLink.CssClass = "UserInput";
		_xslLink.ID = ToolpartQualifier + "xsllink";
		_xslLink.ToolTip = WebPartPageResource.GetString("XslLinkLiteral");
		_xslLink.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		Controls.Add(_xslLink);
		if (!Utility.CheckForCustomToolpane(Page))
		{
			_testXmlLinkButton = CreatePreviewButton(WebPartPageResource.GetString("TestLink"), _xmlLink.ClientID, WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("XmlLinkLiteral")), "12", ToolpartQualifier + "TestLink_xml");
			_testXslLinkButton = CreatePreviewButton(WebPartPageResource.GetString("TestLink"), _xslLink.ClientID, WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("XslLinkLiteral")), "12", ToolpartQualifier + "TestLink_xsl");
		}
		if (_downLevel)
		{
			_downLevelXmlField = new TextBox();
			_downLevelXmlField.TextMode = TextBoxMode.MultiLine;
			_downLevelXmlField.Text = _xmlPart.Xml.InnerText;
			_downLevelXmlField.Style["width"] = "180px";
			_downLevelXmlField.ID = ToolpartQualifier + "_downLevelXmlField";
			_downLevelXmlField.ToolTip = WebPartPageResource.GetString("XmlLinkLiteral");
			Controls.Add(_downLevelXmlField);
			_downLevelXslField = new TextBox();
			_downLevelXslField.TextMode = TextBoxMode.MultiLine;
			_downLevelXslField.Text = _xmlPart.Xsl.InnerText;
			_downLevelXslField.Style["width"] = "180px";
			_downLevelXslField.ID = ToolpartQualifier + "_downLevelXslField";
			_downLevelXslField.ToolTip = WebPartPageResource.GetString("XslLinkLiteral");
			Controls.Add(_downLevelXslField);
		}
		else
		{
			_editXmlButton = CreateEditButton(WebPartPageResource.GetString("AddXml"), "XML", EditButtonEventHandler, "AddXml");
			_editXslButton = CreateEditButton(WebPartPageResource.GetString("AddXsl"), "XSL", EditButtonEventHandler, "AddXsl");
		}
		base.CreateChildControls();
	}

	public sealed override void ApplyChanges()
	{
		EnsureChildControls();
		try
		{
			_xmlPart.XmlLink = _xmlLink.Text;
		}
		catch (Exception)
		{
			_xmlLinkError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("XmlLinkLiteral")));
		}
		try
		{
			_xmlPart.XslLink = _xslLink.Text;
		}
		catch (Exception)
		{
			_xslLinkError = FrameworkClassesToolPart.CreateErrorMessage(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("XslLinkLiteral")));
		}
		if (_xmlLinkError != null || _xslLinkError != null)
		{
			throw new WebPartPageUserException();
		}
		if (_downLevel)
		{
			_xmlPart.Xml = FrameworkClassesToolPart.GetDataAsXmlElement("XML", "http://schemas.microsoft.com/WebPart/v2/Xml", _downLevelXmlField.Text);
			_xmlPart.Xsl = FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/Xml", _downLevelXslField.Text);
			return;
		}
		string value;
		if ((value = SPRequestParameterUtility.GetValue<string>(Page.Request, XmlField, SPRequestParameterSource.Form)) != null)
		{
			_xmlPart.Xml = FrameworkClassesToolPart.GetDataAsXmlElement("XML", "http://schemas.microsoft.com/WebPart/v2/Xml", value);
		}
		string value2;
		if ((value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, XslField, SPRequestParameterSource.Form)) != null)
		{
			_xmlPart.Xsl = FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/Xml", value2);
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		SPPageContentManager.RegisterHiddenField(Page, XmlField, SPHttpUtility.NoEncode(_xmlPart.Xml.InnerText));
		SPPageContentManager.RegisterHiddenField(Page, XslField, SPHttpUtility.NoEncode(_xmlPart.Xsl.InnerText));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (!ShouldHideProperty(typeof(XmlWebPart), "Xml"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XmlEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(_downLevel ? "XmlDownLevelInstruction" : "XmlInstruction")));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			if (_downLevel)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				_downLevelXmlField.RenderControl(output);
			}
			else
			{
				output.WriteLine("<br/>");
				output.AddStyleAttribute("padding-top", "5px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editXmlButton));
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		if (!ShouldHideProperty(typeof(XmlWebPart), "XmlLink"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XmlLinkLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XmlLinkInstruction")));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			CreateLinkTextBoxAndBuilder(_xmlLink, output);
			output.WriteLine("<br/>");
			output.WriteLine(SPHttpUtility.NoEncode(_testXmlLinkButton));
			if (_xmlLinkError != null)
			{
				_xmlLinkError.RenderControl(output);
				output.WriteLine("<br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
			RenderSeperator(output);
		}
		if (!ShouldHideProperty(typeof(XmlWebPart), "Xsl"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslEditorLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(_downLevel ? "XslDownLevelInstruction" : "XslInstruction")));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			if (_downLevel)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				_downLevelXslField.RenderControl(output);
			}
			else
			{
				output.WriteLine("<br/>");
				output.AddStyleAttribute("padding-top", "5px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.NoEncode(_editXslButton));
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		if (!ShouldHideProperty(typeof(XmlWebPart), "XslLink"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslLinkLiteral")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("XslLinkInstruction")));
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:2px");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			CreateLinkTextBoxAndBuilder(_xslLink, output);
			output.WriteLine("<br/>");
			output.WriteLine(SPHttpUtility.NoEncode(_testXslLinkButton));
			if (_xslLinkError != null)
			{
				_xslLinkError.RenderControl(output);
				output.WriteLine("<br/>");
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
	}
}
