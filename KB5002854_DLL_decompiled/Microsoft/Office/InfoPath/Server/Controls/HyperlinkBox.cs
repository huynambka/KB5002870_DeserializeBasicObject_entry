using System;
using System.Collections.Generic;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class HyperlinkBox : LeafControl
{
	private const string TemplateName = "HyperlinkBox_Template";

	private const string PrintTemplateName = "HyperlinkBox_PrintTemplate";

	internal static ControlManifest HyperlinkBoxControlManifest = ControlManifest.GetControlManifest("HyperlinkBox");

	private ControlField<string> _promptText;

	private ControlField<string> _color;

	private ControlField<ParsedXPath> _primaryDynamicXPath;

	private ControlField<string> _primaryBindingExpressionName;

	private ControlField<ParsedXPath> _secondaryDynamicXPath;

	private ControlField<string> _secondaryBindingExpressionName;

	internal override ControlManifest ControlManifest => HyperlinkBoxControlManifest;

	private string PromptText
	{
		get
		{
			return _promptText.Get();
		}
		set
		{
			_promptText.Set(value);
		}
	}

	private string Color
	{
		get
		{
			return _color.Get();
		}
		set
		{
			_color.Set(value);
		}
	}

	private ParsedXPath DynamicPrimaryXPath
	{
		get
		{
			return _primaryDynamicXPath.Get();
		}
		set
		{
			_primaryDynamicXPath.Set(value);
		}
	}

	private string PrimaryBindingExpressionName
	{
		get
		{
			return _primaryBindingExpressionName.Get();
		}
		set
		{
			_primaryBindingExpressionName.Set(value);
		}
	}

	internal ParsedXPath DynamicSecondaryXPath
	{
		get
		{
			return _secondaryDynamicXPath.Get();
		}
		set
		{
			_secondaryDynamicXPath.Set(value);
		}
	}

	private string SecondaryBindingExpressionName
	{
		get
		{
			return _secondaryBindingExpressionName.Get();
		}
		set
		{
			_secondaryBindingExpressionName.Set(value);
		}
	}

	internal HyperlinkBox(Solution solution, XslElement element)
		: base(solution, element)
	{
		_promptText = new ControlField<string>();
		_color = new ControlField<string>();
		_primaryDynamicXPath = new ControlField<ParsedXPath>();
		_primaryBindingExpressionName = new ControlField<string>();
		_secondaryDynamicXPath = new ControlField<ParsedXPath>();
		_secondaryBindingExpressionName = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_promptText.Serialize());
		writer.Write(_color.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _primaryDynamicXPath.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _secondaryDynamicXPath.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		base.Deserialize(reader, view);
		_promptText.Deserialize(reader.ReadString());
		_color.Deserialize(reader.ReadString());
		_primaryDynamicXPath.Deserialize(serializationHelper.Deserialize(reader));
		_secondaryDynamicXPath.Deserialize(serializationHelper.Deserialize(reader));
	}

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		if (DynamicPrimaryXPath != null && snippetNavigator.MoveToSnippetElement(base.SnippetElement.Parent))
		{
			PrimaryBindingExpressionName = RegisterExpression(DynamicPrimaryXPath, view, snippetNavigator);
		}
		if (DynamicSecondaryXPath != null)
		{
			SnippetElement parent = base.SnippetElement.Parent;
			if (snippetNavigator.MoveToSnippetElement(parent))
			{
				SecondaryBindingExpressionName = RegisterExpression(DynamicSecondaryXPath, view, snippetNavigator);
			}
		}
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (PrimaryBindingExpressionName != null)
		{
			writer.WriteVariableReference(PrimaryBindingExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		if (SecondaryBindingExpressionName != null)
		{
			writer.WriteVariableReference(SecondaryBindingExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteValue(PromptText);
		writer.WriteValue(Color);
		writer.WriteValue(base.Has100PercentWidth);
		writer.WriteValue("Has100PercentWidth");
		writer.WriteEndArray();
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "hyperlinkbox"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	protected override XslAttribute GetAccessKeyAttribute(XslElement formattingElement)
	{
		if (formattingElement != null && formattingElement.ChildInstructions.Count > 0 && formattingElement.ChildInstructions[formattingElement.ChildInstructions.Count - 1] is XslChoose { Conditions: not null } xslChoose && xslChoose.Conditions.Count > 0)
		{
			XslWhen xslWhen = xslChoose.Conditions[0];
			if (xslWhen.ChildInstructions != null && xslWhen.ChildInstructions.Count > 0)
			{
				return xslWhen.ChildInstructions[0].GetAttribute(HtmlAttribute.Accesskey);
			}
		}
		return null;
	}

	protected override XslAttribute GetTabIndexAttribute(XslElement formattingElement)
	{
		if (formattingElement != null && formattingElement.ChildInstructions.Count > 0 && formattingElement.ChildInstructions[formattingElement.ChildInstructions.Count - 1] is XslChoose xslChoose && xslChoose.Conditions.Count > 0)
		{
			XslWhen xslWhen = xslChoose.Conditions[0];
			if (xslWhen != null && xslWhen.ChildInstructions.Count > 0)
			{
				return xslWhen.ChildInstructions[0].GetAttribute(HtmlAttribute.Tabindex);
			}
		}
		return null;
	}

	protected override XslAttribute GetDisableEditingAttribute(XslElement formattingElement)
	{
		return formattingElement.GetAttribute("disableEditing", "http://schemas.microsoft.com/office/infopath/2003");
	}

	private static string GetPromptText(XslElement element)
	{
		if (element != null && element.ChildInstructions.Count > 0 && element.ChildInstructions[element.ChildInstructions.Count - 1] is XslChoose { Otherwise: { } otherwise } && otherwise.ChildInstructions.Count > 0 && otherwise.ChildInstructions[0] is XslText xslText)
		{
			return xslText.Value;
		}
		return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterHyperlinkBoxInsertUI);
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		HyperlinkBox hyperlinkBox = new HyperlinkBox(solution, element);
		XslAttribute disableEditingAttribute = GetDisableEditingAttribute(element);
		if (disableEditingAttribute != null)
		{
			XslAttribute attribute = element.GetAttribute("binding", "http://schemas.microsoft.com/office/infopath/2003");
			ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(attribute.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
			if (!ParsedXPath.ValidateBindingXPath(parsedXPath))
			{
				hyperlinkBox.DynamicPrimaryXPath = parsedXPath;
				element.Attributes.Remove(attribute);
			}
		}
		ConverterUtils.AddXPathBindingInformation(element, solution, hyperlinkBox);
		LeafControl.ProcessLeafControlProperties(element, hyperlinkBox);
		XslAttribute attribute2 = element.GetAttribute("style", string.Empty);
		if (attribute2 != null)
		{
			RuleSet ruleSet = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + attribute2.GetValue() + "}");
			if (ruleSet.Style.Declarations.TryGetValue("color", out var value) && value != null)
			{
				hyperlinkBox.Color = value;
			}
			else
			{
				hyperlinkBox.Color = string.Empty;
			}
		}
		hyperlinkBox.PromptText = GetPromptText(element);
		XslAttribute attribute3 = element.GetAttribute("binding_secondary", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute3 != null)
		{
			hyperlinkBox.DynamicSecondaryXPath = solution.XPathManager.CreateXPath(attribute3.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
		}
		ConverterUtils.ProcessConditionalFormatting(element, solution, hyperlinkBox, currentView);
		currentView.ConverterData.CalculatedControls.Add(hyperlinkBox);
		return hyperlinkBox;
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "HyperlinkBox_Template";
			break;
		case TemplateType.Print:
			variableName = "HyperlinkBox_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		RenderControlTemplateAttributesExQuirks(htmlTemplateWriter, browser, templateType, boolFocusable: false);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.PrimaryValue, 10, HtmlEncodingType.UsingWhitespacesEncoding);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.SecondaryValue, 11, HtmlEncodingType.UsingWhitespacesEncoding);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("cursor:default; ");
		htmlTemplateWriter.WriteSpecialAttributeValue(17);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "HyperlinkBox.OnClick(this, event, false);");
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Button);
			HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "button");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "button");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 7, HtmlEncodingType.UsingWhitespacesEncoding);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return HyperlinkBox.OnClick(this, event, true);");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return HyperlinkBox.OnFocus(this, event);");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "return HyperlinkBox.OnBlur(this, event);");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnKeyDown, "return HyperlinkBox.OnKeyDown(this, event);");
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 14);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border-width:1px;border-style:outset;padding:0px; margin:5px;min-width:16px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.HyperlinkBox, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Alt, 15);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteSpecialAttributeValue(13);
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.HyperlinkBox, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, string.Empty);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border:0px;padding:5px;");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.A);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "anchor");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return HyperlinkBox.OnFocus(this, event);");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "return HyperlinkBox.OnBlur(this, event);");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnKeyDown, "return HyperlinkBox.OnKeyDown(this, event);");
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("vertical-align:bottom;TEXT-DECORATION: underline;overflow:hidden;padding:5px;" + browser.TextOverflow + ":ellipsis;");
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Target, "_blank");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 10, HtmlEncodingType.UsingWhitespacesEncoding);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Href, 10, HtmlEncodingType.UsingWhitespacesEncoding);
		htmlTemplateWriter.WriteSpecialElementValue(11);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "prompt");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteSpecialAttributeValue(13);
		htmlTemplateWriter.WriteAttributeValue("unselectable:true;cursor:default;padding:5px;");
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteSpecialElementValue(16, HtmlEncodingType.UsingWhitespacesEncoding);
		}
		else
		{
			htmlTemplateWriter.WriteElementValue(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterHyperlinkBoxPrint));
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesQuirks(Browser browser, AspxControlCssClasses controlClasses)
	{
		controlClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.ConditionalFormatting];
		foreach (RuleSet item in list)
		{
			if (item.Style.Declarations.TryGetValue("color", out var value))
			{
				item.Style.Declarations["color"] = value + " !important";
			}
		}
		controlClasses.SetStyle(CssClassType.Normal, "margin", "0px", base.Solution);
	}

	private static void RemovePaddingFromDefaultHyperLinkStyleQuirks(AspxControlCssClasses controlClasses)
	{
		foreach (RuleSet item in controlClasses.ClassReferences[CssClassType.Normal])
		{
			if (item.Selectors.Count != 1)
			{
				continue;
			}
			List<Selector.SelectorOperatorPair> simpleSelectors = item.Selectors[0].SimpleSelectors;
			if (simpleSelectors.Count == 1)
			{
				List<string> classes = simpleSelectors[0].Selector.Classes;
				if (classes.Count == 1 && classes[0].Equals("xdhyperlinkbox", StringComparison.Ordinal))
				{
					Thickness padding = item.Style.Padding;
					padding.Top = new Length(0.0, Length.LengthType.Pixel);
					padding.Bottom = new Length(0.0, Length.LengthType.Pixel);
					padding.Left = new Length(0.0, Length.LengthType.Pixel);
					padding.Right = new Length(0.0, Length.LengthType.Pixel);
				}
			}
		}
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.ProcessNormalizedCssQuirks(aspxInfoPathControl, document, browser, view);
		RemovePaddingFromDefaultHyperLinkStyleQuirks(aspxInfoPathControl.CssClasses);
		if (browser.Type == BrowserType.IE7Strict)
		{
			FixWidthAndHeighForIE7StrictQuirks(aspxInfoPathControl, browser, document);
		}
	}

	private void FixWidthAndHeighForIE7StrictQuirks(AspxInfoPathControl aspxInfoPathControl, Browser browser, AspxDocument document)
	{
		CssBoxModelUtils cssBoxModelUtils = new CssBoxModelUtils(base.Solution.ConverterLog, browser);
		Length heightLength = cssBoxModelUtils.GetHeightLength(aspxInfoPathControl, CssClassType.Normal);
		Length widthLength = cssBoxModelUtils.GetWidthLength(aspxInfoPathControl, CssClassType.Normal);
		if (heightLength.Type != Length.LengthType.Auto && heightLength.Type != Length.LengthType.Uninitialized)
		{
			heightLength.Value += 10.0;
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "height", heightLength.Render());
		}
		if (widthLength.Type != Length.LengthType.Auto && widthLength.Type != Length.LengthType.Uninitialized)
		{
			widthLength.Value += 10.0;
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "width", widthLength.Render());
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "HyperlinkBox_Template";
			break;
		case TemplateType.Print:
			variableName = "HyperlinkBox_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		RenderControlTemplateAttributesExStandards(htmlTemplateWriter, templateType, boolFocusable: false);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.PrimaryValue, 10, HtmlEncodingType.UsingWhitespacesEncoding);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.SecondaryValue, 11, HtmlEncodingType.UsingWhitespacesEncoding);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("cursor:default; ");
		htmlTemplateWriter.WriteSpecialAttributeValue(17);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "HyperlinkBox.OnClick(this, event, false);");
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Button);
			HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "button");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "button");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 7, HtmlEncodingType.UsingWhitespacesEncoding);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return HyperlinkBox.OnClick(this, event, true);");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return HyperlinkBox.OnFocus(this, event);");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "return HyperlinkBox.OnBlur(this, event);");
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 14);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border-width:1px;border-style:outset;padding:0px;margin:5px;min-width:16px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.HyperlinkBox, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Alt, 15);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteSpecialAttributeValue(13);
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.HyperlinkBox, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, string.Empty);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border:0px;padding:5px;");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.A);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "anchor");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return HyperlinkBox.OnFocus(this, event);");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnBlur, "return HyperlinkBox.OnBlur(this, event);");
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("vertical-align:middle;TEXT-DECORATION: underline;overflow:hidden;padding:5px;" + browser.TextOverflow + ":ellipsis;");
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Target, "_blank");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 10, HtmlEncodingType.UsingWhitespacesEncoding);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Href, 10, HtmlEncodingType.UsingWhitespacesEncoding);
		htmlTemplateWriter.WriteSpecialElementValue(11);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "prompt");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteSpecialAttributeValue(13);
		htmlTemplateWriter.WriteAttributeValue("unselectable:true;cursor:default;padding:5px;");
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteSpecialElementValue(16, HtmlEncodingType.UsingWhitespacesEncoding);
		}
		else
		{
			htmlTemplateWriter.WriteElementValue(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterHyperlinkBoxPrint));
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		controlClasses.SetStyle(CssClassType.Normal, "display", "inline-block", base.Solution);
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.ConditionalFormatting];
		foreach (RuleSet item in list)
		{
			if (item.Style.Declarations.TryGetValue("color", out var value))
			{
				item.Style.Declarations["color"] = value + " !important";
			}
		}
		RemovePaddingFromDefaultHyperLinkStyleStandards(controlClasses);
		controlClasses.SetStyle(CssClassType.Normal, "margin", "0px", base.Solution);
	}

	private static void RemovePaddingFromDefaultHyperLinkStyleStandards(AspxControlCssClasses controlClasses)
	{
		foreach (RuleSet item in controlClasses.ClassReferences[CssClassType.Normal])
		{
			if (item.Selectors.Count != 1)
			{
				continue;
			}
			List<Selector.SelectorOperatorPair> simpleSelectors = item.Selectors[0].SimpleSelectors;
			if (simpleSelectors.Count == 1)
			{
				List<string> classes = simpleSelectors[0].Selector.Classes;
				if (classes.Count == 1 && classes[0].Equals("xdhyperlinkbox", StringComparison.Ordinal))
				{
					item.Style.Padding.AllSides = new Length(0.0, Length.LengthType.Pixel);
					break;
				}
			}
		}
	}
}
