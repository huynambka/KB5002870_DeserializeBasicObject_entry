using System.Collections.Generic;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class RichTextBox : LeafControl
{
	private const string SimpleTemplateName = "RichTextBox_Template";

	private const string SimplePrintTemplateName = "RichTextBox_PrintTemplate";

	internal static ControlManifest RichTextControlManifest = ControlManifest.GetControlManifest("RichTextBox");

	private ControlField<bool> _basicRichText;

	private ControlField<bool> _richTextTypeDetermined;

	internal override ControlManifest ControlManifest => RichTextControlManifest;

	private bool BasicRichText
	{
		get
		{
			return _basicRichText.Get();
		}
		set
		{
			_basicRichText.Set(value);
		}
	}

	private bool RichTextTypeDetermined
	{
		get
		{
			return _richTextTypeDetermined.Get();
		}
		set
		{
			_richTextTypeDetermined.Set(value);
		}
	}

	internal RichTextBox(Solution solution, XslElement element)
		: base(solution, element)
	{
		_basicRichText = new ControlField<bool>();
		_richTextTypeDetermined = new ControlField<bool>();
		_basicRichText.DisableUpdatesControl();
		_richTextTypeDetermined.DisableUpdatesControl();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (!RichTextTypeDetermined)
		{
			string expressionString = GetAspxControl(BrowserType.None).AbsoluteBinding.ExpressionString;
			foreach (XmlToEdit value in renderContext.CurrentView.Editing.XmlToEditItems.Values)
			{
				if (value.ItemXPath.ExpressionString.Equals(expressionString))
				{
					BasicRichText = value.BasicRichTextBox;
					if (BasicRichText)
					{
						renderContext.CurrentView.HasBasicRichText = true;
					}
					RichTextTypeDetermined = true;
					break;
				}
			}
		}
		writer.WriteValue(BasicRichText);
		AspxInfoPathControl aspxControl = GetAspxControl(BrowserType.None);
		writer.WriteValue(aspxControl.CssClasses.Contains100PercentWidth());
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override string GetFormattedValue(XPathNavigator selectedValue, string unformattedValue)
	{
		FormattingInfo formattingInfo = base.SnippetElement.FormattingInfo;
		if (formattingInfo != null && GenericUtils.IsDatatypeValid(base.SnippetElement, unformattedValue))
		{
			return formattingInfo.Format(unformattedValue);
		}
		return EventRichTextChange.HtmlToCleanXHtml(selectedValue.InnerXml, makeDomCompatible: false);
	}

	internal static bool ContainsRichText(XPathNavigator navigator)
	{
		return ContainsRichText(navigator.InnerXml);
	}

	internal static bool ContainsRichText(string xml)
	{
		return xml.Contains("<");
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "richtext"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		RichTextBox richTextBox = new RichTextBox(solution, element);
		currentView.RequiresRichTextScript = true;
		ConverterUtils.AddXPathBindingInformation(element, solution, richTextBox);
		LeafControl.ProcessLeafControlProperties(element, richTextBox);
		ConverterUtils.ProcessConditionalFormatting(element, solution, richTextBox, currentView);
		string value = element.Attributes["CtrlId", "http://schemas.microsoft.com/office/infopath/2003"].GetValue();
		if (currentView.Editing.XmlToEditItemsByControlId.ContainsKey(value))
		{
			BasicRichText = currentView.Editing.XmlToEditItemsByControlId[value].BasicRichTextBox;
			if (BasicRichText)
			{
				currentView.HasBasicRichText = true;
			}
			RichTextTypeDetermined = true;
		}
		return richTextBox;
	}

	protected override string ProcessXmlValueForControl(string xmlValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!ContainsRichText(xmlValue))
		{
			return xmlValue;
		}
		if (!string.IsNullOrEmpty(xmlValue))
		{
			SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			safeXmlDocument.SafeLoadXml("<html>" + xmlValue + "</html>");
			foreach (XmlNode childNode in safeXmlDocument.DocumentElement.ChildNodes)
			{
				GenerateUnformattedString(childNode, stringBuilder);
			}
		}
		return stringBuilder.ToString();
	}

	internal override int CalculateConditionalFormattings(XPathNavigator context, IRenderContext renderContext)
	{
		if (renderContext.ConditionalFormattings == null || (renderContext.ConditionalFormattings.Count != 1 && renderContext.ConditionalFormattings.Count != 2))
		{
			return -1;
		}
		int result = renderContext.ConditionalFormattings[0];
		renderContext.ConditionalFormattings.RemoveAt(0);
		return result;
	}

	internal override SnippetNavigator AdjustConditionalFormattingTargetNavigator(Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator targetNavigator)
	{
		SnippetElement snippetElement = targetNavigator.SnippetElement;
		SnippetElement parent = snippetElement.Parent;
		SnippetElement parent2 = parent.Parent;
		SnippetElement parent3 = parent2.Parent;
		return view.Snippet.CreateNavigatorFromSnippetElement(solution.XPathManager, parent3);
	}

	internal static void GenerateUnformattedString(XmlNode xmlNode, StringBuilder finalString)
	{
		if (xmlNode.NodeType == XmlNodeType.Text)
		{
			finalString.Append(xmlNode.Value);
		}
		else if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.PreviousSibling != null && (xmlNode.LocalName == "div" || xmlNode.LocalName == "br"))
		{
			finalString.Append("\r\n");
		}
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			GenerateUnformattedString(childNode, finalString);
		}
	}

	protected override string GenerateValueForProcessing(ControlViewData controlViewData)
	{
		return controlViewData.SelectedValue.InnerXml;
	}

	private static void RichTextRenderAttributeRendererTemplateHelper(HtmlTemplateWriter templateWriter)
	{
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.Id, 1);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.OriginalId, 104);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(templateWriter, HtmlAttribute.ViewDataNode, 4);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Accesskey, 5);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(templateWriter, HtmlAttribute.Tabindex, 6);
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "RichTextBox_Template";
			break;
		case TemplateType.Print:
			variableName = "RichTextBox_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
		if (browser.RootBrowserType == BrowserType.IE)
		{
			RichTextRenderAttributeRendererTemplateHelper(htmlTemplateWriter);
			if (templateType != TemplateType.Print)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "RichTextBox.OnFocus(this, event);");
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "margin: 0px; padding: 0px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.TextArea);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display: none;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
			htmlTemplateWriter.WriteSpecialAttributeValue(102);
			htmlTemplateWriter.WriteAttributeValue("_plainText");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteEndElement();
			if (browser.Type != BrowserType.IE7Strict)
			{
				LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: false);
				LeafControl.WriteVisuals(htmlTemplateWriter, "SignIcon", SetDisplayInlineBlockSpan: false);
				LeafControl.WriteVisuals(htmlTemplateWriter, "ErrorTip", SetDisplayInlineBlockSpan: false);
			}
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position: relative;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.TextArea);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
			htmlTemplateWriter.WriteSpecialAttributeValue(102);
			htmlTemplateWriter.WriteAttributeValue("_plainText");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "RichTextBox.PersistPlainText(this);");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:none");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "richtext");
			if (templateType == TemplateType.Editing)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:block;overflow: visible;");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:block; border-style:none");
			}
			RenderControlTemplateAttributesQuirks(htmlTemplateWriter, browser, templateType);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:inline-block;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
			htmlTemplateWriter.WriteSpecialAttributeValue(102);
			htmlTemplateWriter.WriteAttributeValue("_RichTextValue");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteEndElement();
			LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: false);
			LeafControl.WriteVisuals(htmlTemplateWriter, "SignIcon", SetDisplayInlineBlockSpan: false);
			LeafControl.WriteVisuals(htmlTemplateWriter, "ErrorTip", SetDisplayInlineBlockSpan: false);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		if (browser.Type == BrowserType.IE7Strict)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ContentEditable, true.ToString());
			if (templateType == TemplateType.Editing)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Class, "ms-rtestate-field ms-rtestate-write");
			}
			if (templateType == TemplateType.Editing)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display: inline; width:100%; min-height: 100%; border-style: none;");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "RichTextBox.V4UI_Focus(this.parentNode.parentNode);");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "RichTextBox.V4UI_Blur(this.parentNode.parentNode);");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "RichTextBox.V4UI_Click(this.parentNode.parentNode);");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnMouseOver, "RichTextBox.OnMouseOver(this.parentNode.parentNode, window.event);");
			}
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
			htmlTemplateWriter.WriteSpecialAttributeValue(102);
			htmlTemplateWriter.WriteAttributeValue("_newRichText");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: false);
			LeafControl.WriteVisuals(htmlTemplateWriter, "SignIcon", SetDisplayInlineBlockSpan: false);
			LeafControl.WriteVisuals(htmlTemplateWriter, "ErrorTip", SetDisplayInlineBlockSpan: false);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		XslAttribute attribute = element.GetAttribute("style");
		string text = "display: inline;" + browser.LayoutGridType + ":loose;" + browser.LayoutGridChar + ":0px;" + browser.LayoutGridLine + ":0px;";
		if (attribute == null)
		{
			writer.WriteAttributeString("style", text);
		}
		else
		{
			writer.WriteAttributeString("style", attribute.GetValue() + ";" + text);
		}
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesQuirks(Browser browser, AspxControlCssClasses controlClasses)
	{
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			if (browser.Type == BrowserType.IE7Strict && item.Style.Declarations.ContainsKey("min-height"))
			{
				if (item.Style.Declarations.ContainsKey("overflow-y"))
				{
					string text = item.Style.Declarations["overflow-y"];
					if (text.ToUpperInvariant() == "SCROLL" || text.ToUpperInvariant() == "HIDDEN" || text.ToUpperInvariant() == "AUTO")
					{
						string value = item.Style.Declarations["min-height"];
						item.Style.Declarations["min-height"] = "auto";
						item.Style.Declarations["height"] = value;
					}
				}
			}
			else if (item.Style.Declarations.ContainsKey("overflow-y") && item.Style.Declarations.ContainsKey("height") && item.Style.Declarations["height"] == "18px")
			{
				item.Style.Declarations.Remove("overflow-y");
			}
			if ((browser.RootBrowserType == BrowserType.Netscape || browser.RootBrowserType == BrowserType.Safari) && item.Style.Border.Initialized)
			{
				item.Style.Border = new Border();
			}
		}
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (browser.RootBrowserType != BrowserType.IE)
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("overflow-y");
			if (string.IsNullOrEmpty(styleProperty) || styleProperty == "visible")
			{
				PostCssNormalizationVisitor.ReplaceHeightWithMinHeightQuirks(aspxInfoPathControl, base.Solution.ConverterLog, document, browser);
			}
		}
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return browser.RootBrowserType == BrowserType.Safari;
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "RichTextBox_Template";
			break;
		case TemplateType.Print:
			variableName = "RichTextBox_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
		RichTextRenderAttributeRendererTemplateHelper(htmlTemplateWriter);
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "RichTextBox.OnFocus(this, event);");
		}
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position: relative; margin: 0px; padding: 0px;");
		if (browser.RootBrowserType == BrowserType.IE)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.TextArea);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display: none;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
			htmlTemplateWriter.WriteSpecialAttributeValue(102);
			htmlTemplateWriter.WriteAttributeValue("_plainText");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display:none");
			htmlTemplateWriter.WriteEndElement();
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.TextArea);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "display: none;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Id);
			htmlTemplateWriter.WriteSpecialAttributeValue(102);
			htmlTemplateWriter.WriteAttributeValue("_plainText");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "RichTextBox.PersistPlainText(this);");
			htmlTemplateWriter.WriteEndElement();
		}
		RenderV4RichTextControl(templateType, htmlTemplateWriter);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	private static void RenderV4RichTextControl(TemplateType templateType, HtmlTemplateWriter templateWriter)
	{
		LeafControl.WriteVisuals(templateWriter, "ErrorTip", SetDisplayInlineBlockSpan: false);
		templateWriter.WriteStartElement(HtmlElement.Span);
		templateWriter.WriteStartElement(HtmlElement.Div);
		templateWriter.WriteAttribute(HtmlAttribute.ContentEditable, (templateType == TemplateType.Editing).ToString());
		if (templateType == TemplateType.Editing)
		{
			templateWriter.WriteAttribute(HtmlAttribute.Class, "ms-rtestate-field ms-rtestate-write");
		}
		templateWriter.WriteAttribute(HtmlAttribute.Style, "display: inline-block; width:100%; min-height: 100%; border-style: none; outline-width:0px; outline-style:none;");
		if (templateType == TemplateType.Editing)
		{
			templateWriter.WriteAttribute(HtmlAttribute.OnFocus, "RichTextBox.V4UI_Focus(this.parentNode.parentNode);");
			templateWriter.WriteAttribute(HtmlAttribute.OnBlur, "RichTextBox.V4UI_Blur(this.parentNode.parentNode);");
			templateWriter.WriteAttribute(HtmlAttribute.OnClick, "RichTextBox.V4UI_Click(this.parentNode.parentNode);");
			templateWriter.WriteAttribute(HtmlAttribute.OnResize, "RichTextBox.V4UI_OnResize(this.parentNode.parentNode);");
			templateWriter.WriteAttribute(HtmlAttribute.OnMouseOver, "RichTextBox.OnMouseOver(this.parentNode.parentNode, window.event);");
		}
		templateWriter.WriteStartAttribute(HtmlAttribute.Id);
		templateWriter.WriteSpecialAttributeValue(102);
		templateWriter.WriteAttributeValue("_newRichText");
		templateWriter.WriteEndAttribute();
		templateWriter.WriteEndElement();
		LeafControl.WriteVisuals(templateWriter, "Asterisk", SetDisplayInlineBlockSpan: false);
		LeafControl.WriteVisuals(templateWriter, "SignIcon", SetDisplayInlineBlockSpan: false);
		templateWriter.WriteEndElement();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		XslAttribute attribute = element.GetAttribute("style");
		string text = browser.LayoutGridType + ":loose;" + browser.LayoutGridChar + ":0px;" + browser.LayoutGridLine + ":0px;";
		if (attribute == null)
		{
			writer.WriteAttributeString("style", text);
		}
		else
		{
			writer.WriteAttributeString("style", attribute.GetValue() + ";" + text);
		}
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			if (item.Style.Declarations.ContainsKey("min-height"))
			{
				if (item.Style.Declarations.ContainsKey("overflow-y"))
				{
					string text = item.Style.Declarations["overflow-y"];
					if (text.ToUpperInvariant() == "scroll".ToUpperInvariant() || text.ToUpperInvariant() == "hidden".ToUpperInvariant() || text.ToUpperInvariant() == "auto".ToUpperInvariant())
					{
						string value = item.Style.Declarations["min-height"];
						item.Style.Declarations["min-height"] = "auto";
						item.Style.Declarations["height"] = value;
					}
				}
				continue;
			}
			if (item.Style.Declarations.ContainsKey("height"))
			{
				bool flag = true;
				if (item.Style.Declarations.ContainsKey("overflow-y"))
				{
					string text2 = item.Style.Declarations["overflow-y"];
					if (item.Style.Declarations["height"] == "18px")
					{
						item.Style.Declarations.Remove("-ms-overflow-y");
					}
					else if (text2.ToUpperInvariant() == "scroll".ToUpperInvariant() || text2.ToUpperInvariant() == "hidden".ToUpperInvariant() || text2.ToUpperInvariant() == "auto".ToUpperInvariant())
					{
						flag = false;
					}
				}
				if (item.Style.Declarations.ContainsKey("-ms-overflow-y"))
				{
					string text3 = item.Style.Declarations["-ms-overflow-y"];
					if (item.Style.Declarations["height"] == "18px")
					{
						item.Style.Declarations.Remove("-ms-overflow-y");
					}
					else if (text3.ToUpperInvariant() == "scroll".ToUpperInvariant() || text3.ToUpperInvariant() == "hidden".ToUpperInvariant() || text3.ToUpperInvariant() == "auto".ToUpperInvariant())
					{
						flag = false;
					}
				}
				if (flag)
				{
					string value2 = item.Style.Declarations["height"];
					item.Style.Declarations["min-height"] = value2;
					item.Style.Declarations["height"] = "auto";
				}
			}
			if (item.Style.Declarations.ContainsKey("white-space") && item.Style.Declarations["white-space"] == "nowrap")
			{
				item.Style.Declarations["overflow-x"] = "hidden";
			}
		}
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return false;
	}

	internal override void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
	}
}
