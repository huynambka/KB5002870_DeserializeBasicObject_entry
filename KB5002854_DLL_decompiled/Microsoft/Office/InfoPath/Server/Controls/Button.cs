using System;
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

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class Button : LeafControl
{
	private const string ButtonIdHtmlAttributeName = "buttonid";

	private const string TemplateName = "Button_Template";

	private const string PrintTemplateName = "Button_PrintTemplate";

	internal static ControlManifest ButtonControlManifest = ControlManifest.GetControlManifest("Button");

	private ControlField<bool> _hasDynamicValue;

	private ControlField<ParsedXPath> _dynamicValueXPath;

	protected ControlField<string> _buttonId;

	private ControlField<string> _buttonText;

	protected ControlField<KnownButtonTypes> _buttonType;

	private ControlField<bool?> _hasFixedWidth;

	private ControlField<bool?> _hasFixedHeight;

	private ControlField<string> _valueExpressionName;

	internal override ControlManifest ControlManifest => ButtonControlManifest;

	internal string ButtonId
	{
		get
		{
			return _buttonId.Get();
		}
		set
		{
			_buttonId.Set(value);
		}
	}

	internal string ButtonText
	{
		get
		{
			return _buttonText.Get();
		}
		private set
		{
			_buttonText.Set(value);
		}
	}

	internal KnownButtonTypes ButtonType
	{
		get
		{
			return _buttonType.Get();
		}
		private set
		{
			_buttonType.Set(value);
		}
	}

	public bool HasDynamicValue
	{
		get
		{
			return _hasDynamicValue.Get();
		}
		private set
		{
			_hasDynamicValue.Set(value);
		}
	}

	private ParsedXPath DynamicValueXPath
	{
		get
		{
			return _dynamicValueXPath.Get();
		}
		set
		{
			_dynamicValueXPath.Set(value);
		}
	}

	private string ValueExpressionName
	{
		get
		{
			return _valueExpressionName.Get();
		}
		set
		{
			_valueExpressionName.Set(value);
		}
	}

	private bool HasFixedWidth
	{
		get
		{
			bool? flag = _hasFixedWidth.Get();
			if (!flag.HasValue)
			{
				AspxInfoPathControl aspxControl = GetAspxControl(BrowserType.None);
				flag = PropertyHasFixedValue("width", aspxControl);
				_hasFixedWidth.Set(flag.Value);
			}
			return flag.Value;
		}
	}

	private bool HasFixedHeight
	{
		get
		{
			bool? flag = _hasFixedHeight.Get();
			if (!flag.HasValue)
			{
				AspxInfoPathControl aspxControl = GetAspxControl(BrowserType.None);
				flag = PropertyHasFixedValue("height", aspxControl);
				_hasFixedHeight.Set(flag.Value);
			}
			return flag.Value;
		}
	}

	protected override bool AlwaysRenderMobileClientViewDataLeafContent => true;

	internal override bool RequiresSPCssOverride => true;

	internal Button(Solution solution, XslElement element)
		: base(solution, element)
	{
		_hasDynamicValue = new ControlField<bool>();
		_dynamicValueXPath = new ControlField<ParsedXPath>();
		_buttonId = new ControlField<string>();
		_buttonText = new ControlField<string>();
		_buttonType = new ControlField<KnownButtonTypes>();
		_hasFixedWidth = new ControlField<bool?>();
		_hasFixedHeight = new ControlField<bool?>();
		_valueExpressionName = new ControlField<string>();
		if (element != null && base.SnippetElement.RoundTripModel == RoundTripModel.Forbidden)
		{
			solution.ConverterLog.Add(ConverterLogId.ButtonControlSetToNeverPostBack, element.LogLocation);
			base.SnippetElement.SetRoundtripModelToAuto();
		}
		_buttonId.Initialize(string.Empty);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_buttonId.Serialize());
		writer.WriteStringOrNull(_buttonText.Serialize());
		writer.Write(_hasDynamicValue.Serialize());
		writer.WriteBooleanOrNull(_hasFixedWidth.Serialize());
		writer.WriteBooleanOrNull(_hasFixedHeight.Serialize());
		ParsedXPath.SerializationHelper.Serialize(writer, _dynamicValueXPath.Serialize());
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(base.Solution.XPathManager);
		base.Deserialize(reader, view);
		_buttonId.Deserialize(reader.ReadStringOrNull());
		_buttonText.Deserialize(reader.ReadStringOrNull());
		_hasDynamicValue.Deserialize(reader.ReadBoolean());
		_hasFixedWidth.Deserialize(reader.ReadBooleanOrNull());
		_hasFixedHeight.Deserialize(reader.ReadBooleanOrNull());
		_dynamicValueXPath.Deserialize(serializationHelper.Deserialize(reader));
	}

	protected override void RenderClientSnippetDataInformationContent(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(ButtonId);
		writer.WriteValue((int)ButtonType);
		writer.WriteValue(HasDynamicValue ? 1 : 0);
		if (ValueExpressionName != null)
		{
			writer.WriteVariableReference(ValueExpressionName);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteValue(HasFixedWidth ? 1 : 0);
		writer.WriteValue(HasFixedHeight ? 1 : 0);
		writer.WriteEndArray();
	}

	private string GetButtonText(XPathNavigator context)
	{
		if (HasDynamicValue)
		{
			object result = context.Evaluate(DynamicValueXPath.GetExpression(context, ProcessorObject.ExecutionMode.Xsl));
			return Calculations.CalculatedField.ConvertExecutionResultToString(result);
		}
		return ButtonText;
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteValue(GetButtonText(context));
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		MobileXmlFormView mobileXmlFormView = (MobileXmlFormView)control;
		Command command = new Command();
		command.Text = GetButtonText(context);
		command.ID = ButtonId;
		command.Click += mobileXmlFormView.OnButtonClicked;
		control.Controls.Add(command);
	}

	internal override void RegisterForClientSideCalculations(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator snippetNavigator, Dictionary<SnippetElement, bool> emptyVisitedSnippetElements)
	{
		SnippetElement parent = base.SnippetElement.Parent;
		if (snippetNavigator.MoveToSnippetElement(parent) && HasDynamicValue)
		{
			ValueExpressionName = RegisterExpression(DynamicValueXPath, view, snippetNavigator);
		}
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "button"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		Button button = new Button(solution, element);
		SetButtonControlProperties(button, element, currentView, solution);
		return button;
	}

	internal static void SetButtonControlProperties(Button control, XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		LeafControl.ProcessLeafControlProperties(element, control);
		XslAttribute attribute = element.GetAttribute("CtrlId", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLBUTTONTEMPLATE);
			control.ButtonId = attribute.GetValue();
			XslAttribute attribute2 = element.GetAttribute("value");
			if (attribute2 != null && attribute2.ChildInstructions.Count > 0)
			{
				foreach (XslInstruction childInstruction in attribute2.ChildInstructions)
				{
					if (childInstruction.InstructionType == XslInstructionType.ValueOf)
					{
						control.HasDynamicValue = true;
						control.DynamicValueXPath = solution.XPathManager.CreateXPath(((XslValueOf)childInstruction).SelectXPath, childInstruction.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedControls, ConverterLogLocation.Create(element));
					}
					else if (childInstruction.InstructionType == XslInstructionType.Text)
					{
						control.ButtonText = ((XslText)childInstruction).Value;
					}
				}
			}
			control.ButtonType = currentView.Buttons.CreateAndAddNewButton(control.ButtonId, element, solution);
		}
		ConverterUtils.ProcessConditionalFormatting(element, solution, control, currentView);
		currentView.ConverterData.CalculatedControls.Add(control);
	}

	protected override bool ReadOnly(IRenderContext renderContext)
	{
		return false;
	}

	private static bool PropertyHasFixedValue(string property, AspxInfoPathControl control)
	{
		List<RuleSet> list = control.CssClasses.ClassReferences[CssClassType.Normal];
		bool result = false;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			RuleSet ruleSet = list[num];
			if (ruleSet.Style.Declarations.ContainsKey(property))
			{
				string a = ruleSet.Style.Declarations[property];
				result = !string.Equals(a, "auto", StringComparison.OrdinalIgnoreCase);
				break;
			}
		}
		return result;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "Button_Template";
			break;
		case TemplateType.Print:
			variableName = "Button_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-align:center");
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		htmlTemplateWriter.WriteBreak();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "button");
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "hidden");
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		visitBaseElement(element);
		writer.WriteInfoPathEndControl();
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	internal override void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesQuirks(browser, wrappedClasses, controlClasses);
		CssStyle effectiveCssStyle = wrappedClasses.GetEffectiveCssStyle(CssClassType.Normal, "border");
		if (!(this is PictureButton) && effectiveCssStyle != null && !effectiveCssStyle.Border.Initialized)
		{
			CssBoxModelUtils.TurnDefaultBorders(controlClasses, CssClassType.Normal);
		}
		else
		{
			CssBoxModelUtils.MoveBorder(wrappedClasses, controlClasses);
		}
		CssBoxModelUtils.MovePadding(wrappedClasses, controlClasses);
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "Button_Template";
			break;
		case TemplateType.Print:
			variableName = "Button_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-align:center");
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		htmlTemplateWriter.WriteBreak();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "button");
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "hidden");
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		visitBaseElement(element);
		writer.WriteInfoPathEndControl();
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		controlClasses.CopyStyleTo(wrappedClasses, "background-color");
	}

	public override string FormatStylesToOverrideSPDefaultCss(string style)
	{
		if (style == null)
		{
			return null;
		}
		style = BaseControl.AddImportant(style, new string[3] { "background-color", "color", "font-style" });
		return style;
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		FixupStylesBrokenBySPCss(browser, list);
		Thickness padding = list[1].Style.Padding;
		LeafControl.EnsureExplicitThickness(padding, new Length(0.0, Length.LengthType.Pixel));
		Thickness margin = list[1].Style.Margin;
		LeafControl.EnsureExplicitThickness(margin, new Length(0.0, Length.LengthType.Pixel));
		foreach (RuleSet item in list)
		{
			LeafControl.AddImportantStyle(list, item, "background-color", "#d6d3ce", overwrite: false);
			LeafControl.AddImportantStyle(list, item, "color", "#000000", overwrite: false);
			LeafControl.AddImportantStyle(list, item, "font-size", "12px", overwrite: false);
			LeafControl.AddImportantStyle(list, item, "font-family", "Tahoma", overwrite: false);
			LeafControl.AddImportantStyle(list, item, "min-width", "0px", overwrite: false);
			LeafControl.AddImportantStyle(list, item, "border-radius", "0px", overwrite: false);
		}
	}
}
