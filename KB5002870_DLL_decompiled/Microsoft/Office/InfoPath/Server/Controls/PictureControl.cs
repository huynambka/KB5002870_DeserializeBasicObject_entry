using System;
using System.Collections.Generic;
using System.Text;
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

internal abstract class PictureControl : LeafControl
{
	protected const int PicturePaddingValue = 5;

	protected const string PicturePaddingString = "padding:5px;";

	private ControlField<string> _style;

	private ControlField<string> _altText;

	private ControlField<string> _anchorTitle;

	private ControlField<string> _wrappingSpanStyle;

	private ControlField<string> _anchorStyle;

	private ControlField<string> _promptTextHolderWidth;

	private ControlField<ParsedXPath> _primaryDynamicXPath;

	protected ControlField<string> _primaryBindingExpressionName;

	private ControlField<ParsedXPath> _dynamicTitleXPath;

	protected ControlField<string> _dynamicTitleExpressionName;

	private string AltText
	{
		get
		{
			return _altText.Get();
		}
		set
		{
			_altText.Set(value);
		}
	}

	private string Style
	{
		get
		{
			return _style.Get();
		}
		set
		{
			_style.Set(value);
		}
	}

	private string AnchorTitle
	{
		get
		{
			return _anchorTitle.Get();
		}
		set
		{
			_anchorTitle.Set(value);
		}
	}

	private string WrappingSpanStyle
	{
		get
		{
			return _wrappingSpanStyle.Get();
		}
		set
		{
			_wrappingSpanStyle.Set(value);
		}
	}

	private string AnchorStyle
	{
		get
		{
			return _anchorStyle.Get();
		}
		set
		{
			_anchorStyle.Set(value);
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

	internal ParsedXPath DynamicTitleXPath
	{
		get
		{
			return _dynamicTitleXPath.Get();
		}
		set
		{
			_dynamicTitleXPath.Set(value);
		}
	}

	private string DynamicTitleExpressionName
	{
		get
		{
			return _dynamicTitleExpressionName.Get();
		}
		set
		{
			_dynamicTitleExpressionName.Set(value);
		}
	}

	private string PromptTextHolderWidth
	{
		get
		{
			return _promptTextHolderWidth.Get();
		}
		set
		{
			_promptTextHolderWidth.Set(value);
		}
	}

	internal PictureControl(Solution solution, XslElement element)
		: base(solution, element)
	{
		_altText = new ControlField<string>();
		_anchorTitle = new ControlField<string>();
		_style = new ControlField<string>();
		_wrappingSpanStyle = new ControlField<string>();
		_anchorStyle = new ControlField<string>();
		_promptTextHolderWidth = new ControlField<string>();
		_primaryDynamicXPath = new ControlField<ParsedXPath>();
		_primaryBindingExpressionName = new ControlField<string>();
		_dynamicTitleXPath = new ControlField<ParsedXPath>();
		_dynamicTitleExpressionName = new ControlField<string>();
		_altText.Initialize(string.Empty);
		_anchorTitle.Initialize(string.Empty);
		_style.Initialize(string.Empty);
		_wrappingSpanStyle.Initialize(string.Empty);
		_anchorStyle.Initialize(string.Empty);
		_promptTextHolderWidth.Initialize(string.Empty);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_altText.Serialize());
		writer.WriteStringOrNull(_style.Serialize());
		writer.WriteStringOrNull(_wrappingSpanStyle.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _primaryDynamicXPath.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _dynamicTitleXPath.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_altText.Deserialize(reader.ReadStringOrNull());
		_style.Deserialize(reader.ReadStringOrNull());
		_wrappingSpanStyle.Deserialize(reader.ReadStringOrNull());
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		_primaryDynamicXPath.Deserialize(serializationHelper.Deserialize(reader));
		_dynamicTitleXPath.Deserialize(serializationHelper.Deserialize(reader));
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(AltText);
		writer.WriteValue(Style);
		writer.WriteValue(WrappingSpanStyle);
		writer.WriteValue(AnchorStyle);
		writer.WriteValue(AnchorTitle);
		if (DynamicTitleExpressionName != null)
		{
			writer.WriteVariableReference(DynamicTitleExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteValue(PromptTextHolderWidth);
		if (PrimaryBindingExpressionName != null)
		{
			writer.WriteVariableReference(PrimaryBindingExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (base.DetectControl(element) == ControlMatchType.Matched && element.IsHtmlControl("img"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal void Initialize(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		XslAttribute disableEditingAttribute = GetDisableEditingAttribute(element);
		if (disableEditingAttribute != null)
		{
			XslAttribute attribute = element.GetAttribute("binding", "http://schemas.microsoft.com/office/infopath/2003");
			ParsedXPath parsedXPath = solution.XPathManager.CreateXPath(attribute.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
			if (!ParsedXPath.ValidateBindingXPath(parsedXPath))
			{
				DynamicPrimaryXPath = parsedXPath;
				element.Attributes.Remove(attribute);
			}
		}
		ConverterUtils.AddXPathBindingInformation(element, solution, this);
		LeafControl.ProcessLeafControlProperties(element, this);
		ConverterUtils.ProcessConditionalFormatting(element, solution, this, currentView);
		AltText = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.PictureInsertDefaultAlt);
		AnchorTitle = ParseTitleText(element);
		string text = "cursor:default;";
		bool flag = false;
		XslAttribute attribute2 = element.GetAttribute("align");
		if (attribute2 != null)
		{
			string value = attribute2.GetValue();
			if (string.Compare(value, "left", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "right", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text = text + "float:" + value + ";";
			}
		}
		attribute2 = element.GetAttribute("style");
		bool flag2 = false;
		if (attribute2 != null)
		{
			string value2 = attribute2.GetValue();
			if (!string.IsNullOrEmpty(value2))
			{
				flag2 = true;
				StringBuilder stringBuilder = new StringBuilder();
				CssScanner scanner = new CssScanner(solution.ConverterLog, attribute2.LogLocation, value2);
				CssStyle cssStyle = new CssStyle();
				cssStyle.Parse(scanner);
				flag = RemoveWidth100Percent(cssStyle);
				text = ComputeWrappingSpanStyle(cssStyle, text, flag);
				CssBuildHelper(stringBuilder, cssStyle, "height");
				CssBuildHelper(stringBuilder, cssStyle, "width");
				CssBuildHelper(stringBuilder, cssStyle, "color");
				CssBuildHelper(stringBuilder, cssStyle, "background-color");
				if (flag)
				{
					ConditionalCssBuildHelper(stringBuilder, cssStyle, "width", "100%");
				}
				Style = stringBuilder.ToString();
				stringBuilder = new StringBuilder();
				ConditionalCssBuildHelper(stringBuilder, cssStyle, "text-decoration", "none");
				ConditionalCssBuildHelper(stringBuilder, cssStyle, "color", "black");
				if (cssStyle.Declarations.TryGetValue("height", out var value3) && !value3.Equals("auto", StringComparison.OrdinalIgnoreCase))
				{
					CssBuildHelperAddStyle(stringBuilder, "overflow-y", "hidden");
				}
				if (cssStyle.Declarations.TryGetValue("width", out value3) && !value3.Equals("auto", StringComparison.OrdinalIgnoreCase))
				{
					CssBuildHelperAddStyle(stringBuilder, "overflow-x", "hidden");
				}
				if (flag)
				{
					ConditionalCssBuildHelper(stringBuilder, cssStyle, "width", "100%");
				}
				AnchorStyle = stringBuilder.ToString();
				PromptTextHolderWidth = ComputePromptTextHolderWidth(cssStyle, solution.ConverterLog, attribute2.LogLocation);
			}
		}
		if (!flag2)
		{
			text += "display:inline-block;";
			AnchorStyle = "text-decoration:none; color:black;";
		}
		WrappingSpanStyle = text;
		base.Has100PercentWidth = flag;
	}

	private string ComputePromptTextHolderWidth(CssStyle style, ConverterLog converterLog, ConverterLogLocation logLocation)
	{
		if (style.Declarations.TryGetValue("width", out var value) && !string.IsNullOrEmpty(value))
		{
			Length length = new Length();
			CssScanner scanner = new CssScanner(converterLog, logLocation, value);
			length.Parse(scanner);
			if (length.Type != Length.LengthType.Percent && length.Type != Length.LengthType.Auto)
			{
				CssControlStateStylesVisitor.ConvertToPixels(length, this, "width", BrowserType.None, base.Solution.ConverterLog);
				double value2 = length.Value;
				value2 = value2 - 20.0 - 17.0;
				if (value2 < 0.0)
				{
					value2 = 0.0;
				}
				StringBuilder stringBuilder = new StringBuilder();
				CssBuildHelperAddStyle(stringBuilder, "width", value2 + "px");
				return stringBuilder.ToString();
			}
		}
		return string.Empty;
	}

	private static string ComputeWrappingSpanStyle(CssStyle style, string additionalStyles, bool fHas100PercentWidth)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(additionalStyles);
		if (fHas100PercentWidth)
		{
			CssBuildHelperAddStyle(stringBuilder, "display", "block");
		}
		else
		{
			CssBuildHelperAddStyle(stringBuilder, "display", "inline-block");
		}
		stringBuilder.Append(style.StyleToString());
		stringBuilder.Append(";");
		return stringBuilder.ToString();
	}

	private static bool RemoveWidth100Percent(CssStyle cssStyle)
	{
		if (cssStyle.Declarations.TryGetValue("width", out var value) && value == "100%")
		{
			cssStyle.Declarations.Remove("width");
			return true;
		}
		return false;
	}

	internal static bool CssBuildHelper(StringBuilder stringBuilder, CssStyle style, string cssString)
	{
		if (style.Declarations.TryGetValue(cssString, out var value))
		{
			CssBuildHelperAddStyle(stringBuilder, cssString, value);
			return true;
		}
		return false;
	}

	internal static void CssBuildHelperAddStyle(StringBuilder stringBuilder, string cssString, string cssValue)
	{
		stringBuilder.Append(cssString);
		stringBuilder.Append(":");
		stringBuilder.Append(cssValue);
		stringBuilder.Append(";");
	}

	internal static void ConditionalCssBuildHelper(StringBuilder stringBuilder, CssStyle style, string cssString, string alternateStyleString)
	{
		if (!CssBuildHelper(stringBuilder, style, cssString))
		{
			CssBuildHelperAddStyle(stringBuilder, cssString, alternateStyleString);
		}
	}

	private static string ParseTitleText(XslElement element)
	{
		XslAttribute attribute = element.GetAttribute("title");
		if (attribute != null)
		{
			return attribute.GetValue();
		}
		List<XslInstruction> childInstructions = element.ChildInstructions;
		foreach (XslInstruction item in childInstructions)
		{
			if (item.InstructionType == XslInstructionType.If)
			{
				attribute = item.GetAttribute("title");
				if (attribute != null)
				{
					return attribute.GetValue();
				}
			}
		}
		return null;
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		if (DynamicPrimaryXPath != null && snippetNavigator.MoveToSnippetElement(base.SnippetElement.Parent))
		{
			PrimaryBindingExpressionName = RegisterExpression(DynamicPrimaryXPath, view, snippetNavigator);
		}
		if (DynamicTitleXPath != null)
		{
			SnippetElement parent = base.SnippetElement.Parent;
			if (snippetNavigator.MoveToSnippetElement(parent))
			{
				DynamicTitleExpressionName = RegisterExpression(DynamicTitleXPath, view, snippetNavigator);
			}
		}
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string text = null;
		switch (templateType)
		{
		default:
			return;
		case TemplateType.Editing:
			text = ControlManifest.ControlName + "_Template";
			break;
		case TemplateType.Print:
			text = ControlManifest.ControlName + "_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(text))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(text);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		RenderControlTemplateAttributesExQuirks(htmlTemplateWriter, browser, templateType, boolFocusable: false);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.PrimaryValue, 10);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.SecondaryValue, 18);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.AriaInvalid, 17);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("display: inline-block;");
		if (browser.RootBrowserType != BrowserType.IE)
		{
			htmlTemplateWriter.WriteAttributeValue("max-width:100%;");
		}
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnFocus, "OnFocus");
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 16);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "pictureanchor");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		}
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		if (browser.RootBrowserType != BrowserType.IE)
		{
			htmlTemplateWriter.WriteAttributeValue("max-width:100%;");
		}
		htmlTemplateWriter.WriteSpecialAttributeValue(13);
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:relative;display:inline-block;vertical-align:top;margin:0px;padding:0px;border:0px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "icon");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:absolute;display:none;border-style:none;padding:5px;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.PictureControl, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "picture");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Src, 10);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 18);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Alt, 11);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("border-style:none;");
		if (browser.RootBrowserType != BrowserType.IE)
		{
			htmlTemplateWriter.WriteAttributeValue("max-width:100%;");
		}
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnError, "PictureControl.OnError(this);");
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnFocus, "OnFocus");
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "prompt");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 16);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		}
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("cursor: default;");
		htmlTemplateWriter.WriteSpecialAttributeValue(14);
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteSpecialAttributeValue(21);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border: rgb(200,200,200) 1px none; height: 10px; vertical-align: middle; cursor: default;");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
		htmlTemplateWriter.WriteSpecialAttributeValue(105);
		htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.PictureControl, includeLayouts: false));
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "vertical-align: top;border-style:none;padding:5px;");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "prompttext");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 19);
		htmlTemplateWriter.WriteSpecialElementValue(20);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		element.GetAttribute("style")?.SetValue("");
		XslAttribute attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			element.Attributes.Remove(attribute);
		}
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixUp100PercentageWidthQuirks(Browser browser, AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (base.Has100PercentWidth)
		{
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string text = null;
		switch (templateType)
		{
		default:
			return;
		case TemplateType.Editing:
			text = ControlManifest.ControlName + "_Template";
			break;
		case TemplateType.Print:
			text = ControlManifest.ControlName + "_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(text))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(text);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		RenderControlTemplateAttributesExStandards(htmlTemplateWriter, templateType, boolFocusable: false);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.PrimaryValue, 10);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.SecondaryValue, 18);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.AriaInvalid, 17);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("display: inline-block;max-width:100%;");
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnFocus, "OnFocus");
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 16);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "pictureanchor");
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		}
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("max-width:100%;");
		htmlTemplateWriter.WriteSpecialAttributeValue(13);
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:relative;display:inline-block;vertical-align:top;margin:0px;padding:0px;border:0px;");
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "icon");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "position:absolute;padding:" + 5 + "px;display:none;border-style:none;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.PictureControl, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "picture");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Src, 10);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 18);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Alt, 11);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("border-style:none;max-width:100%;");
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnError, "PictureControl.OnError(this);");
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, HtmlAttribute.OnFocus, "OnFocus");
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "prompt");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 16);
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Accesskey, 5);
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
		}
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("cursor: default;");
		htmlTemplateWriter.WriteSpecialAttributeValue(14);
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteSpecialAttributeValue(21);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "border: rgb(200,200,200) 1px none; height: 10px; vertical-align: middle; cursor: default;");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
		htmlTemplateWriter.WriteSpecialAttributeValue(105);
		htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.PictureControl, includeLayouts: false));
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "vertical-align: top;border-style:none; padding:" + 5 + "px;");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Alt, "");
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "prompttext");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 19);
		htmlTemplateWriter.WriteSpecialElementValue(20);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		element.GetAttribute("style")?.SetValue("");
		XslAttribute attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			element.Attributes.Remove(attribute);
		}
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixUp100PercentageWidthStandards(AspxInfoPathControl control, CssStyleSheet cssStyleSheet)
	{
		if (base.Has100PercentWidth)
		{
			CssBoxModelUtils.SetDisplayStyleInAncestorUpToControlLevel(control, "block", base.Solution);
		}
	}
}
