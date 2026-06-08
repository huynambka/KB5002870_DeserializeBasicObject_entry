using System.Collections.Generic;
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
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class ExpressionBoxControl : LeafControl
{
	private const string ExpressionBoxXctName = "ExpressionBox";

	private const string WritingModeStyle = "writing-mode";

	private const string WritingModeNormal = "LR-TB";

	private const string TemplateName = "ExpressionBox_Template";

	internal static ControlManifest ExpressionBoxControlManifest = ControlManifest.GetControlManifest("ExpressionBoxControl");

	private ControlField<ParsedXPath> _expression;

	private ControlField<string> _expressionName;

	internal override ControlManifest ControlManifest => ExpressionBoxControlManifest;

	private ParsedXPath Expression
	{
		get
		{
			return _expression.Get();
		}
		set
		{
			_expression.Set(value);
		}
	}

	private string ExpressionName
	{
		get
		{
			return _expressionName.Get();
		}
		set
		{
			_expressionName.Set(value);
		}
	}

	protected override bool AlwaysRenderMobileClientViewDataLeafContent => true;

	internal ExpressionBoxControl(Solution solution, XslElement element)
		: base(solution, element)
	{
		_expression = new ControlField<ParsedXPath>();
		_expressionName = new ControlField<string>();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		ParsedXPath.SerializationHelper.Serialize(writer, _expression.Serialize());
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_expression.Deserialize(ParsedXPath.SerializationHelper.Deserialize(reader, base.Solution.XPathManager));
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		if (ExpressionName != null)
		{
			writer.WriteVariableReference(ExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		TextView textView = new TextView();
		textView.Text = SPHttpUtility.HtmlEncode(controlViewData.FormattedValue);
		control.Controls.Add(textView);
	}

	internal override ControlViewData GetControlViewData(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData result = new ControlViewData
		{
			Unbound = true,
			Disabled = true,
			Signed = false
		};
		string xmlValue = string.Empty;
		if (Expression != null)
		{
			object result2 = context.Evaluate(Expression.GetExpression(context, ProcessorObject.ExecutionMode.Xsl));
			xmlValue = Calculations.CalculatedField.ConvertExecutionResultToString(result2);
		}
		result.UnformattedValue = ProcessXmlValueForControl(xmlValue);
		FormattingInfo formattingInfo = base.SnippetElement.FormattingInfo;
		if (formattingInfo != null)
		{
			result.FormattedValue = formattingInfo.Format(result.UnformattedValue);
		}
		else
		{
			result.FormattedValue = result.UnformattedValue;
		}
		return result;
	}

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		SnippetElement parent = base.SnippetElement.Parent;
		if (snippetNavigator.MoveToSnippetElement(parent) && Expression != null)
		{
			ExpressionName = RegisterExpression(Expression, view, snippetNavigator);
		}
	}

	internal override bool IsImmutable()
	{
		if (Expression != null)
		{
			return Expression.IsImmutable;
		}
		return true;
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "ExpressionBox"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		ExpressionBoxControl expressionBoxControl = new ExpressionBoxControl(solution, element);
		XslAttribute attribute = element.GetAttribute("binding", "http://schemas.microsoft.com/office/infopath/2003");
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLEXPRESSIONBOXTEMPLATE);
		if (attribute == null)
		{
			XslInstruction xslInstruction = element;
			if (element.ChildInstructions.Count == 1 && element.ChildInstructions[0].InstructionType == XslInstructionType.If)
			{
				xslInstruction = element.ChildInstructions[0];
			}
			foreach (XslInstruction childInstruction in xslInstruction.ChildInstructions)
			{
				if (childInstruction.InstructionType == XslInstructionType.ValueOf)
				{
					expressionBoxControl.Expression = solution.XPathManager.CreateXPath(((XslValueOf)childInstruction).SelectXPath, childInstruction.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
					break;
				}
				if (childInstruction.InstructionType == XslInstructionType.Choose)
				{
					XslChoose xslChoose = (XslChoose)childInstruction;
					XslOtherwise otherwise = xslChoose.Otherwise;
					if (otherwise != null && otherwise.ChildInstructions.Count == 1 && otherwise.ChildInstructions[0] is XslValueOf xslValueOf)
					{
						expressionBoxControl.Expression = solution.XPathManager.CreateXPath(xslValueOf.SelectXPath, xslValueOf.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
					}
					if (expressionBoxControl.Expression != null)
					{
						break;
					}
				}
				else if (childInstruction.InstructionType == XslInstructionType.Text)
				{
					XslText xslText = (XslText)childInstruction;
					expressionBoxControl.Expression = solution.XPathManager.CreateXPath("string(" + XPathPrintVisitor.EscapeQuotesForXPath(xslText.Value) + ")", element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
				}
			}
		}
		else
		{
			expressionBoxControl.Expression = solution.XPathManager.CreateXPath(attribute.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
			element.Attributes.Remove(attribute);
		}
		currentView.ConverterData.CalculatedControls.Add(expressionBoxControl);
		ConverterUtils.AddXPathBindingInformation(element, solution, expressionBoxControl);
		LeafControl.ProcessLeafControlProperties(element, expressionBoxControl);
		ConverterUtils.ProcessConditionalFormatting(element, solution, expressionBoxControl, currentView);
		ConverterUtils.ProcessFilters(element, solution, expressionBoxControl, currentView);
		return expressionBoxControl;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("ExpressionBox_Template"))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("ExpressionBox_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
				htmlTemplateWriter.WriteBreak();
				htmlTemplateWriter.WriteSpecialElementValue(5);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		XslAttribute attribute = element.GetAttribute("style");
		if (attribute != null)
		{
			CssScanner scanner = new CssScanner(solution.ConverterLog, attribute.LogLocation, attribute.GetValue());
			CssStyle cssStyle = new CssStyle();
			cssStyle.Parse(scanner);
			if (cssStyle.Declarations.TryGetValue("writing-mode", out var value) && value.ToUpperInvariant() != "LR-TB")
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlVerticalLabel, ConverterLogLocation.Create(element));
			}
		}
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt", "datafmt");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt2", "datafmt2");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		string styleProperty = aspxInfoPathControl.GetStyleProperty("overflow-y");
		if (!string.IsNullOrEmpty(styleProperty))
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "overflow", styleProperty);
		}
		string value = aspxInfoPathControl.GetStyleProperty("white-space");
		if (string.IsNullOrEmpty(value))
		{
			value = "normal";
		}
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "white-space", value);
	}

	internal override void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesQuirks(browser, wrappedClasses, controlClasses);
		if (browser.Type != BrowserType.IE7Strict)
		{
			CssBoxModelUtils.MoveBorder(wrappedClasses, controlClasses);
			CssBoxModelUtils.MovePadding(wrappedClasses, controlClasses);
		}
		else
		{
			CssBoxModelUtils.CopyStyle(controlClasses, wrappedClasses, "background-color");
		}
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("ExpressionBox_Template"))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("ExpressionBox_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
				htmlTemplateWriter.WriteBreak();
				htmlTemplateWriter.WriteSpecialElementValue(5);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		XslAttribute attribute = element.GetAttribute("style");
		if (attribute != null)
		{
			CssScanner scanner = new CssScanner(solution.ConverterLog, attribute.LogLocation, attribute.GetValue());
			CssStyle cssStyle = new CssStyle();
			cssStyle.Parse(scanner);
			if (cssStyle.Declarations.TryGetValue("writing-mode", out var value) && value.ToUpperInvariant() != "LR-TB")
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlVerticalLabel, ConverterLogLocation.Create(element));
			}
		}
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt", "datafmt");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt2", "datafmt2");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		string styleProperty = aspxInfoPathControl.GetStyleProperty("overflow-y");
		if (!string.IsNullOrEmpty(styleProperty))
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "overflow", styleProperty);
		}
		string value = aspxInfoPathControl.GetStyleProperty("white-space");
		if (string.IsNullOrEmpty(value))
		{
			value = "normal";
		}
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "white-space", value);
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}
}
