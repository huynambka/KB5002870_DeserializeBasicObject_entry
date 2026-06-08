using System.Globalization;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class InDocUI : LeafControl
{
	internal enum InDocUIType
	{
		xCollectionInsert,
		xOptionalInsert
	}

	private const string EditingActionAttributeName = "editingAction";

	private const string TemplateName = "InDocUI_Template";

	private const string PrintTemplateName = "InDocUI_PrintTemplate";

	internal static ControlManifest inDocUIControlManifest = ControlManifest.GetControlManifest("InDocUI");

	private ControlField<string> _text;

	private ControlField<string> _xmlToEdit;

	private ControlField<string> _action;

	private ControlField<InDocUIType> _type;

	internal override ControlManifest ControlManifest => inDocUIControlManifest;

	internal string Text
	{
		get
		{
			return _text.Get();
		}
		set
		{
			_text.Set(value);
		}
	}

	internal string XmlToEdit
	{
		get
		{
			return _xmlToEdit.Get();
		}
		set
		{
			_xmlToEdit.Set(value);
		}
	}

	private string Action
	{
		get
		{
			return _action.Get();
		}
		set
		{
			_action.Set(value);
		}
	}

	private InDocUIType Type
	{
		get
		{
			return _type.Get();
		}
		set
		{
			_type.Set(value);
		}
	}

	internal InDocUI(Solution solution, XslElement element)
		: base(solution, element)
	{
		_text = new ControlField<string>();
		_xmlToEdit = new ControlField<string>();
		_action = new ControlField<string>();
		_type = new ControlField<InDocUIType>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_text.Serialize());
		writer.WriteStringOrNull(_xmlToEdit.Serialize());
		writer.WriteStringOrNull(_action.Serialize());
		writer.Write((int)Type);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_text.Deserialize(reader.ReadStringOrNull());
		_xmlToEdit.Deserialize(reader.ReadStringOrNull());
		_action.Deserialize(reader.ReadStringOrNull());
		_type.Deserialize((InDocUIType)reader.ReadInt32());
	}

	protected override void RenderClientSnippetDataInformation(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(XmlToEdit);
		writer.WriteValue(Action);
		writer.WriteValue((int)Type);
		writer.WriteValue(Text);
		writer.WriteValue(PostCssNormalizationVisitor.GetAlignStyleUsingMargins(base.TextAlign));
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		bool flag = false;
		if (element.GetAttribute("class") != null && element.GetAttribute("class").GetValue() == "optionalPlaceholder")
		{
			flag = true;
		}
		if (!flag)
		{
			return ControlMatchType.Unmatched;
		}
		return ControlMatchType.Matched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		InDocUI inDocUI = new InDocUI(solution, element);
		LeafControl.ProcessLeafControlProperties(element, inDocUI);
		XslAttribute attribute = element.GetAttribute("xmlToEdit", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			inDocUI.XmlToEdit = Microsoft.Office.InfoPath.Server.SolutionLifetime.XmlToEdit.SanitizeXmlToEditName(attribute.GetValue());
		}
		attribute = element.GetAttribute("action", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			inDocUI.Action = attribute.GetValue();
			inDocUI.Type = InDocUIType.xCollectionInsert;
		}
		else
		{
			inDocUI.Action = "xOptional::insert";
			inDocUI.Type = InDocUIType.xOptionalInsert;
		}
		inDocUI.Text = element.GetValue();
		return inDocUI;
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		images.AddImage(ServerFile.OptionalPlaceholderImage);
		images.AddImage(ServerFile.InsertPlaceholderImage);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "InDocUI_Template";
			break;
		case TemplateType.Print:
			variableName = "InDocUI_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		if (templateType != TemplateType.Print)
		{
			RenderControlTemplateLeafStartQuirks(htmlTemplateWriter, browser, templateType);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Table);
			if (browser.RootBrowserType == BrowserType.IE)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "width:100%");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "width:100%;float:none");
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellpadding, "0");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellspacing, "0");
			htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "width:20px;vertical-align:middle");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, string.Empty);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:relative;");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnClick, "OnClick");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, string.Format(CultureInfo.InvariantCulture, "display:inline-block;vertical-align:middle;overflow:hidden;position:relative;width:{0};height:{1};", new object[2]
			{
				UrlManager.GetImageWidth(ServerFile.InsertPlaceholderImage),
				UrlManager.GetImageHeight(ServerFile.InsertPlaceholderImage)
			}));
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 13);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Src, 10);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteSpecialAttributeValue(14);
			htmlTemplateWriter.WriteAttributeValue("vertical-align:middle;");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 12);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Class, "IndocUI");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnFocus, "OnFocus");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnClick, "OnClick");
			htmlTemplateWriter.WriteSpecialElementValue(11);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			RenderControlTemplateLeafEnd(htmlTemplateWriter);
		}
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		if (browser.Type == BrowserType.None)
		{
			AspxInfoPathControl aspxInfoPathControl2 = ConverterUtils.FindParentInfoPathControl(aspxInfoPathControl);
			if (aspxInfoPathControl2.Control is ViewContainer)
			{
				solution.PostViewConversionSqm.IncrementTopLevelInDocUi();
			}
		}
		writer.WriteInfoPathEndControl();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "InDocUI_Template";
			break;
		case TemplateType.Print:
			variableName = "InDocUI_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		if (templateType != TemplateType.Print)
		{
			RenderControlTemplateLeafStartStandards(htmlTemplateWriter, templateType);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Table);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "width:100%;float:none");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellpadding, "0");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellspacing, "0");
			htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "width:20px;vertical-align:middle");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, string.Empty);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:relative;");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnClick, "OnClick");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, string.Format(CultureInfo.InvariantCulture, "display:inline-block;vertical-align:middle;overflow:hidden;position:relative;width:{0};height:{1};", new object[2]
			{
				UrlManager.GetImageWidth(ServerFile.InsertPlaceholderImage),
				UrlManager.GetImageHeight(ServerFile.InsertPlaceholderImage)
			}));
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 13);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Src, 10);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteSpecialAttributeValue(14);
			htmlTemplateWriter.WriteAttributeValue("vertical-align:middle;");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 12);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Class, "IndocUI");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnFocus, "OnFocus");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnClick, "OnClick");
			htmlTemplateWriter.WriteSpecialElementValue(11);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			RenderControlTemplateLeafEnd(htmlTemplateWriter);
		}
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathEndControl();
	}
}
