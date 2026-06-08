using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class Hyperlink : LeafControl
{
	private const string StaticDisplayTemplateName = "HyperLink_Template_StaticDisplay";

	private const string StaticDisplayPrintTemplateName = "HyperLink_PrintTemplate_StaticDisplay";

	private const string DynamicDisplayTemplateName = "HyperLink_Template_DynamicDisplay";

	private const string DynamicDisplayPrintTemplateName = "HyperLink_PrintTemplate_DynamicDisplay";

	internal static ControlManifest HyperlinkManifest = ControlManifest.GetControlManifest("Hyperlink");

	private ControlField<bool> _hasDynamicHref;

	private ControlField<bool> _hasDynamicDisplay;

	private ControlField<ParsedXPath> _dynamicHrefXPath;

	private ControlField<ParsedXPath> _dynamicDisplayXPath;

	private ControlField<string> _staticHrefValue;

	private BrowserSpecificField<string> _htmlTemplateVariable;

	private ControlField<XslInstruction> _hyperlinkInstruction;

	private ControlField<string> _hrefExpressionName;

	private ControlField<string> _displayExpressionName;

	internal override ControlManifest ControlManifest => HyperlinkManifest;

	public bool HasDynamicDisplay
	{
		get
		{
			return _hasDynamicDisplay.Get();
		}
		private set
		{
			_hasDynamicDisplay.Set(value);
		}
	}

	public bool HasDynamicHref
	{
		get
		{
			return _hasDynamicHref.Get();
		}
		private set
		{
			_hasDynamicHref.Set(value);
		}
	}

	private ParsedXPath DynamicHrefXPath
	{
		get
		{
			return _dynamicHrefXPath.Get();
		}
		set
		{
			_dynamicHrefXPath.Set(value);
		}
	}

	private ParsedXPath DynamicDisplayXPath
	{
		get
		{
			return _dynamicDisplayXPath.Get();
		}
		set
		{
			_dynamicDisplayXPath.Set(value);
		}
	}

	private string StaticHrefValue
	{
		get
		{
			return _staticHrefValue.Get();
		}
		set
		{
			_staticHrefValue.Set(value);
		}
	}

	private XslInstruction HyperlinkInstruction
	{
		get
		{
			return _hyperlinkInstruction.Get();
		}
		set
		{
			_hyperlinkInstruction.Set(value);
		}
	}

	private string HrefExpressionName
	{
		get
		{
			return _hrefExpressionName.Get();
		}
		set
		{
			_hrefExpressionName.Set(value);
		}
	}

	private string DisplayExpressionName
	{
		get
		{
			return _displayExpressionName.Get();
		}
		set
		{
			_displayExpressionName.Set(value);
		}
	}

	private string GetHtmlTemplateVariable(BrowserType browserType)
	{
		return _htmlTemplateVariable.Get(browserType);
	}

	private void SetHtmlTemplateVariable(string value, BrowserType browserType)
	{
		_htmlTemplateVariable.Set(value, browserType);
	}

	internal Hyperlink(Solution solution, XslElement element)
		: base(solution, element)
	{
		_hasDynamicHref = new ControlField<bool>();
		_hasDynamicDisplay = new ControlField<bool>();
		_dynamicHrefXPath = new ControlField<ParsedXPath>();
		_dynamicDisplayXPath = new ControlField<ParsedXPath>();
		_staticHrefValue = new ControlField<string>();
		_htmlTemplateVariable = new BrowserSpecificField<string>();
		_hyperlinkInstruction = new ControlField<XslInstruction>();
		_hrefExpressionName = new ControlField<string>();
		_displayExpressionName = new ControlField<string>();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_hasDynamicDisplay.Serialize());
		writer.Write(_hasDynamicHref.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _dynamicDisplayXPath.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _dynamicHrefXPath.Serialize());
		writer.WriteStringOrNull(_staticHrefValue.Serialize());
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			writer.Write(childSnippetElement.BaseControl.SerializationTypeName());
			childSnippetElement.BaseControl.Serialize(writer);
		}
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		base.Deserialize(reader, view);
		_hasDynamicDisplay.Deserialize(reader.ReadBoolean());
		_hasDynamicHref.Deserialize(reader.ReadBoolean());
		_dynamicDisplayXPath.Deserialize(serializationHelper.Deserialize(reader));
		_dynamicHrefXPath.Deserialize(serializationHelper.Deserialize(reader));
		_staticHrefValue.Deserialize(reader.ReadStringOrNull());
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			string typeName = reader.ReadString();
			childSnippetElement.BaseControl = ControlsManifest.CreateControlByName(base.Solution, typeName);
			childSnippetElement.BaseControl.Deserialize(reader, view);
		}
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		if (renderContext.Browser.IsStandard)
		{
			RenderClientSnippetLeafContentStandards(writer, renderContext);
		}
		else
		{
			RenderClientSnippetLeafContentQuirks(writer, renderContext);
		}
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		writer.WriteStartArray();
		if (HasDynamicHref)
		{
			object result = context.Evaluate(DynamicHrefXPath.GetExpression(context, ProcessorObject.ExecutionMode.Xsl));
			writer.WriteValue(Calculations.CalculatedField.ConvertExecutionResultToString(result));
		}
		else
		{
			writer.WriteValue(StaticHrefValue);
		}
		if (HasDynamicDisplay)
		{
			object result2 = context.Evaluate(DynamicDisplayXPath.GetExpression(context, ProcessorObject.ExecutionMode.Xsl));
			writer.WriteValue(Calculations.CalculatedField.ConvertExecutionResultToString(result2));
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteStartArray();
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			childSnippetElement.BaseControl.RenderClientViewData(context, renderContext, writer);
		}
		writer.WriteEndArray();
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		SnippetElement parent = base.SnippetElement.Parent;
		if (snippetNavigator.MoveToSnippetElement(parent))
		{
			if (HasDynamicHref)
			{
				HrefExpressionName = RegisterExpression(DynamicHrefXPath, view, snippetNavigator);
			}
			if (HasDynamicDisplay)
			{
				DisplayExpressionName = RegisterExpression(DynamicDisplayXPath, view, snippetNavigator);
			}
		}
	}

	internal override bool IsImmutable()
	{
		bool result = true;
		if (HasDynamicDisplay && !DynamicDisplayXPath.IsImmutable)
		{
			result = false;
		}
		if (HasDynamicHref && !DynamicHrefXPath.IsImmutable)
		{
			result = false;
		}
		return result;
	}

	internal override void OnControlTreeVisit(ControlTreeVisitor visitor)
	{
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			visitor.VisitControl(childSnippetElement.BaseControl);
		}
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "hyperlink"))
		{
			return ControlMatchType.Matched;
		}
		if (string.Compare(element.Name.Name, "a", StringComparison.OrdinalIgnoreCase) == 0)
		{
			RemoveDoubleCurlyFromHref(element);
			if (element.GetAttribute("disableEditing", "http://schemas.microsoft.com/office/infopath/2003") != null)
			{
				return ControlMatchType.Matched;
			}
		}
		return ControlMatchType.Unmatched;
	}

	internal void RemoveDoubleCurlyFromHref(XslElement element)
	{
		HyperlinkInstruction = element;
		XslAttribute attribute = HyperlinkInstruction.GetAttribute("href");
		if (attribute != null)
		{
			string value = attribute.GetValue();
			if (value.Contains("{{") && value.Contains("}}"))
			{
				string pattern = "{{";
				string replacement = "{";
				string pattern2 = "}}";
				string replacement2 = "}";
				Regex regex = new Regex(pattern);
				Regex regex2 = new Regex(pattern2);
				attribute.SetValue(regex2.Replace(regex.Replace(value, replacement), replacement2));
			}
		}
	}

	internal void SetControlPropertiesFromElement(XslElement element, Solution solution)
	{
		HyperlinkInstruction = element;
		if (element.ChildInstructions.Count == 1 && element.ChildInstructions[0].InstructionType == XslInstructionType.If)
		{
			HyperlinkInstruction = element.ChildInstructions[0];
		}
		foreach (XslInstruction childInstruction in HyperlinkInstruction.ChildInstructions)
		{
			if (childInstruction.InstructionType == XslInstructionType.ValueOf)
			{
				HasDynamicDisplay = true;
				DynamicDisplayXPath = solution.XPathManager.CreateXPath(((XslValueOf)childInstruction).SelectXPath, childInstruction.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
			}
		}
		XslAttribute attribute = HyperlinkInstruction.GetAttribute("href");
		if (attribute == null || attribute.ChildInstructions.Count <= 0)
		{
			return;
		}
		foreach (XslInstruction childInstruction2 in attribute.ChildInstructions)
		{
			if (childInstruction2.InstructionType == XslInstructionType.ValueOf)
			{
				HasDynamicHref = true;
				DynamicHrefXPath = solution.XPathManager.CreateXPath(((XslValueOf)childInstruction2).SelectXPath, childInstruction2.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
			}
			else if (childInstruction2.InstructionType == XslInstructionType.Text)
			{
				StaticHrefValue = ((XslText)childInstruction2).Value;
			}
		}
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		Hyperlink hyperlink = new Hyperlink(solution, element);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLHYPERLINKTEMPLATE);
		if (ConverterUtils.CompareXctName(element, "hyperlink"))
		{
			if (element.ChildInstructions.Count != 1)
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterControlHyperlinkNoAnchor, ConverterLogLocation.Create(element));
			}
			XslElement element2 = element.ChildInstructions[0] as XslElement;
			hyperlink.SetControlPropertiesFromElement(element2, solution);
			LeafControl.ProcessLeafControlProperties(element2, hyperlink);
		}
		else
		{
			hyperlink.SetControlPropertiesFromElement(element, solution);
			LeafControl.ProcessLeafControlProperties(element, hyperlink);
		}
		currentView.ConverterData.CalculatedControls.Add(hyperlink);
		return hyperlink;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = ((!HasDynamicDisplay) ? "HyperLink_Template_StaticDisplay" : "HyperLink_Template_DynamicDisplay");
			break;
		case TemplateType.Print:
			variableName = ((!HasDynamicDisplay) ? "HyperLink_PrintTemplate_StaticDisplay" : "HyperLink_PrintTemplate_DynamicDisplay");
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			if (HasDynamicDisplay)
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			}
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Target, "_blank");
			if (browser.Type == BrowserType.IE7Strict)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration: underline");
			}
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return Hyperlink.OnClick(this, event);");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteSpecialElementValue(5);
			htmlTemplateWriter.WriteEndElement();
			if (HasDynamicDisplay)
			{
				htmlTemplateWriter.WriteEndElement();
			}
			htmlTemplateWriter.WriteEndTemplate();
		}
		string variableName2;
		if (!HasDynamicDisplay)
		{
			using (ScriptWriter scriptWriter2 = scriptRepository.RegisterVariable(out variableName2))
			{
				SetHtmlTemplateVariable(variableName2, browser.Type);
				HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2, useSafeHtml: true, solution.ConverterLog, view);
				htmlTemplateWriter2.WriteStartTemplate();
				HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter2);
				htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
				htmlTemplateWriter2.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitChildInstructions(((Hyperlink)control).HyperlinkInstruction);
		writer.WriteInfoPathEndControl();
	}

	private void RenderClientSnippetLeafContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(HasDynamicDisplay ? 1 : 0);
		if (HrefExpressionName != null)
		{
			writer.WriteVariableReference(HrefExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		if (DisplayExpressionName != null)
		{
			writer.WriteVariableReference(DisplayExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		string htmlTemplateVariable = GetHtmlTemplateVariable(renderContext.Browser.Type);
		if (htmlTemplateVariable != null)
		{
			writer.WriteVariableReference(htmlTemplateVariable);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteStartArray();
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			childSnippetElement.BaseControl.RenderClientSnippetQuirks(writer, renderContext);
		}
		writer.WriteEndArray();
		writer.WriteEndArray();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = ((!HasDynamicDisplay) ? "HyperLink_Template_StaticDisplay" : "HyperLink_Template_DynamicDisplay");
			break;
		case TemplateType.Print:
			variableName = ((!HasDynamicDisplay) ? "HyperLink_PrintTemplate_StaticDisplay" : "HyperLink_PrintTemplate_DynamicDisplay");
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			if (HasDynamicDisplay)
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			}
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Target, "_blank");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration: underline");
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return Hyperlink.OnClick(this, event);");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteSpecialElementValue(5);
			htmlTemplateWriter.WriteEndElement();
			if (HasDynamicDisplay)
			{
				htmlTemplateWriter.WriteEndElement();
			}
			htmlTemplateWriter.WriteEndTemplate();
		}
		string variableName2;
		if (!HasDynamicDisplay)
		{
			using (ScriptWriter scriptWriter2 = scriptRepository.RegisterVariable(out variableName2))
			{
				SetHtmlTemplateVariable(variableName2, browser.Type);
				HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2, useSafeHtml: true, solution.ConverterLog, view);
				htmlTemplateWriter2.WriteStartTemplate();
				HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter2);
				htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
				htmlTemplateWriter2.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitChildInstructions(((Hyperlink)control).HyperlinkInstruction);
		writer.WriteInfoPathEndControl();
	}

	private void RenderClientSnippetLeafContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(HasDynamicDisplay ? 1 : 0);
		if (HrefExpressionName != null)
		{
			writer.WriteVariableReference(HrefExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		if (DisplayExpressionName != null)
		{
			writer.WriteVariableReference(DisplayExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		string htmlTemplateVariable = GetHtmlTemplateVariable(renderContext.Browser.Type);
		if (htmlTemplateVariable != null)
		{
			writer.WriteVariableReference(htmlTemplateVariable);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteStartArray();
		foreach (SnippetElement childSnippetElement in base.SnippetElement.ChildSnippetElements)
		{
			childSnippetElement.BaseControl.RenderClientSnippetStandards(writer, renderContext);
		}
		writer.WriteEndArray();
		writer.WriteEndArray();
	}
}
