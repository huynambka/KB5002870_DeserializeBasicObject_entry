using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class TextBox : LeafControl
{
	internal enum MultiLineState
	{
		Off,
		On,
		OverrideOn,
		OverrideOff
	}

	private const string SimpleTemplateName = "TextBox_Template_Simple";

	private const string SimplePrintTemplateName = "TextBox_Template_Simple_Print";

	private const string MultiLineTemplateName = "TextBox_Template_MultiLine";

	private const string MultiLinePrintTemplateName = "TextBox_Template_MultiLine_Print";

	internal static ControlManifest TextBoxControlManifest = ControlManifest.GetControlManifest("TextBox");

	private ControlField<MultiLineState> _multiLine;

	private ControlField<int> _maxLength;

	private ControlField<string> _autoCompleteKey;

	private ControlField<bool> _autoAdvance;

	private ControlField<bool> _isHeightSet;

	private static Regex FindOverflowStyle = new Regex("overflow-y\\s*:\\s*(\\w+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal override ControlManifest ControlManifest => TextBoxControlManifest;

	private MultiLineState MultiLine
	{
		get
		{
			return _multiLine.Get();
		}
		set
		{
			_multiLine.Set(value);
		}
	}

	private int MaxLength
	{
		get
		{
			return _maxLength.Get();
		}
		set
		{
			_maxLength.Set(value);
		}
	}

	private bool AutoAdvance
	{
		get
		{
			return _autoAdvance.Get();
		}
		set
		{
			_autoAdvance.Set(value);
		}
	}

	private string AutoCompleteKey
	{
		get
		{
			return _autoCompleteKey.Get();
		}
		set
		{
			_autoCompleteKey.Set(value);
		}
	}

	private bool IsHeightSet
	{
		get
		{
			return _isHeightSet.Get();
		}
		set
		{
			_isHeightSet.Set(value);
		}
	}

	internal override bool RequiresSPCssOverride => true;

	internal TextBox(Solution solution, XslElement element)
		: base(solution, element)
	{
		_multiLine = new ControlField<MultiLineState>(2);
		_maxLength = new ControlField<int>();
		_autoCompleteKey = new ControlField<string>(2);
		_autoAdvance = new ControlField<bool>(2);
		_isHeightSet = new ControlField<bool>();
		_maxLength.Initialize(-1);
		_multiLine.Initialize(MultiLineState.Off);
		_autoCompleteKey.DisableUpdatesControl();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((int)_multiLine.Serialize());
		writer.Write(_maxLength.Serialize());
		writer.WriteStringOrNull(_autoCompleteKey.Serialize());
		writer.Write(_autoAdvance.Serialize());
		writer.Write(_isHeightSet.Serialize());
	}

	public override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_multiLine.Deserialize((MultiLineState)reader.ReadInt32());
		_maxLength.Deserialize(reader.ReadInt32());
		_autoCompleteKey.Deserialize(reader.ReadStringOrNull());
		_autoAdvance.Deserialize(reader.ReadBoolean());
		_isHeightSet.Deserialize(reader.ReadBoolean());
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue((MultiLine == MultiLineState.On || MultiLine == MultiLineState.OverrideOn) ? 1 : 0);
		writer.WriteValue((MaxLength == -1) ? string.Empty : MaxLength.ToString(CultureInfo.InvariantCulture));
		writer.WriteValue(AutoCompleteKey);
		writer.WriteValue((AutoCompleteKey != null) ? string.Empty : "off");
		writer.WriteValue(AutoAdvance ? 1 : 0);
		writer.WriteValue(IsHeightSet ? 1 : 0);
		writer.WriteEndArray();
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		bool flag = ConverterUtils.CompareXctName(element, "plaintext");
		if (flag && element.Attributes.Contains("class", string.Empty) && element.Attributes["class", string.Empty].GetValue().Contains("xdBehavior_ComboBoxTextField"))
		{
			base.Solution.ConverterLog.Add(ConverterLogId.ConverterControlUnknownControlComboBoxTextField, ConverterLogLocation.Create(element));
			flag = false;
		}
		if (!flag)
		{
			return ControlMatchType.Unmatched;
		}
		return ControlMatchType.Matched;
	}

	private static void RecordSQMData(XslAttribute styleAttribute)
	{
		string text = string.Empty;
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLTEXTBOXTEMPLATE);
		if (styleAttribute != null)
		{
			string value = styleAttribute.GetValue();
			Match match = FindOverflowStyle.Match(value);
			if (match.Success && match.Groups.Count == 2)
			{
				text = match.Groups[1].Captures[0].Value;
			}
		}
		if (text.Length == 0 || text.Equals("hidden", StringComparison.OrdinalIgnoreCase))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTEXTBOXSCROLLINGAUTO);
		}
		else if (text.Equals("auto", StringComparison.OrdinalIgnoreCase))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTEXTBOXSCROLLBARSWHENNECESSARY);
		}
		else if (text.Equals("scroll", StringComparison.OrdinalIgnoreCase))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTEXTBOXSCROLLBARSALWAYS);
		}
		else if (text.Equals("visible", StringComparison.OrdinalIgnoreCase))
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTEXTBOXEXPANDWHENNECESSARY);
		}
		else
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTEXTBOXSCROLLINGAUTO);
		}
	}

	internal override void ProcessPostSnippetInitializations()
	{
		if (MultiLine != MultiLineState.Off && MultiLine != MultiLineState.OverrideOff)
		{
			return;
		}
		SchemaNavigator schemaType = base.SnippetElement.SchemaType;
		if (schemaType == null)
		{
			return;
		}
		string s = string.Concat(base.Solution.Information.Name, ":", schemaType.NamespaceURI, ":", schemaType.LocalName);
		byte[] array;
		using (SHA1Managed sHA1Managed = new SHA1Managed())
		{
			array = sHA1Managed.ComputeHash(Encoding.Unicode.GetBytes(s));
		}
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			string text = Convert.ToString(b, 16);
			if (text.Length == 1)
			{
				stringBuilder.Append("0");
			}
			stringBuilder.Append(text);
		}
		AutoCompleteKey = stringBuilder.ToString();
	}

	private void CopyStyleFromInherritanceIfNotDefined(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, string cssProperty)
	{
		string value = aspxInfoPathControl.GetStyleProperty(cssProperty, CssStyleSearchOptions.LocalOnly) as string;
		if (string.IsNullOrEmpty(value))
		{
			value = aspxInfoPathControl.GetStyleProperty(cssProperty, CssStyleSearchOptions.SearchAncestors) as string;
			if (!string.IsNullOrEmpty(value))
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, cssProperty, value);
			}
		}
	}

	internal override void ProcessXmlToEdit(XmlToEdit xmlToEdit)
	{
		if (xmlToEdit.MaxLength != -1)
		{
			MaxLength = xmlToEdit.MaxLength;
		}
		if (!xmlToEdit.AutoComplete)
		{
			AutoCompleteKey = null;
		}
	}

	protected override string ProcessXmlValueForControl(string xmlValue)
	{
		if (MultiLine == MultiLineState.Off || MultiLine == MultiLineState.OverrideOff)
		{
			StringBuilder stringBuilder = new StringBuilder(xmlValue);
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				if (char.IsWhiteSpace(stringBuilder[i]))
				{
					stringBuilder[i] = ' ';
				}
			}
			return stringBuilder.ToString();
		}
		return xmlValue;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		XslAttribute attribute = element.GetAttribute("style");
		TextBox textBox = new TextBox(solution, element);
		RecordSQMData(attribute);
		ConverterUtils.AddXPathBindingInformation(element, solution, textBox);
		LeafControl.ProcessLeafControlProperties(element, textBox);
		XslAttribute attribute2 = element.GetAttribute("datafmt", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute2 != null && attribute2.GetValue().IndexOf("plainMultiline", StringComparison.Ordinal) >= 0)
		{
			textBox.MultiLine = MultiLineState.OverrideOn;
		}
		XslAttribute attribute3 = element.GetAttribute("nowrap", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute3 != null && attribute3.GetValue() == "1")
		{
			textBox.MultiLine = MultiLineState.OverrideOff;
		}
		XslAttribute attribute4 = element.GetAttribute("autoAdvance", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute4 != null && attribute4.GetValue() == "yes")
		{
			textBox.AutoAdvance = true;
		}
		ConverterUtils.ProcessConditionalFormatting(element, solution, textBox, currentView);
		ConverterUtils.ProcessFilters(element, solution, textBox, currentView);
		return textBox;
	}

	internal override bool RenderDisabled()
	{
		return true;
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		if ((Formatting(appliedConditionalFormatting) != null && Formatting(appliedConditionalFormatting).Disable) || IsMobileReadOnly(context, controlViewData, renderContext))
		{
			TextView textView = new TextView();
			textView.Text = GetFormattedValue(context, controlViewData.UnformattedValue);
			control.Controls.Add(textView);
			return;
		}
		string formattedValue = controlViewData.FormattedValue;
		System.Web.UI.MobileControls.TextBox textBox = new System.Web.UI.MobileControls.TextBox();
		textBox.ID = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id);
		textBox.Text = formattedValue.Replace('\n', ' ').Replace('\r', ' ');
		if (base.SnippetElement.FormattingInfo != null && base.SnippetElement.FormattingInfo is NumberFormattingInfo)
		{
			textBox.Numeric = true;
		}
		textBox.TextChanged += hostingForm.OnTextBoxChanged;
		control.Controls.Add(textBox);
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		HtmlElement htmlElement;
		if (MultiLine == MultiLineState.On || MultiLine == MultiLineState.OverrideOn)
		{
			htmlElement = HtmlElement.TextArea;
			switch (templateType)
			{
			case TemplateType.Editing:
				variableName = "TextBox_Template_MultiLine";
				break;
			case TemplateType.Print:
				variableName = "TextBox_Template_MultiLine_Print";
				break;
			}
		}
		else
		{
			htmlElement = HtmlElement.Input;
			switch (templateType)
			{
			case TemplateType.Editing:
				variableName = "TextBox_Template_Simple";
				break;
			case TemplateType.Print:
				variableName = "TextBox_Template_Simple_Print";
				break;
			}
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(htmlElement);
		if (htmlElement == HtmlElement.Input)
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "text");
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Rows, "1");
		}
		if (browser.RootBrowserType == BrowserType.Netscape)
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.AutoComplete, "off");
		}
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			HtmlAttribute eventAttribute;
			string strEventHandler;
			if (browser.RootBrowserType == BrowserType.IE)
			{
				eventAttribute = HtmlAttribute.OnPropertyChange;
				strEventHandler = "OnPropertyChange";
			}
			else
			{
				eventAttribute = HtmlAttribute.OnInput;
				strEventHandler = "OnInput";
			}
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, eventAttribute, strEventHandler);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		}
		htmlTemplateWriter.WriteBreak();
		StringBuilder stringBuilder = new StringBuilder();
		if (browser.RootBrowserType == BrowserType.Safari)
		{
			stringBuilder.Append("position: relative;");
		}
		if (htmlElement == HtmlElement.TextArea)
		{
			if (browser.Type == BrowserType.IE7Strict)
			{
				stringBuilder.Append("white-space: pre;");
			}
			else if (browser.RootBrowserType == BrowserType.Safari)
			{
				stringBuilder.Append("resize: none;");
			}
		}
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, stringBuilder.ToString());
		if (htmlElement == HtmlElement.TextArea)
		{
			htmlTemplateWriter.WriteSpecialElementValue(10);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt", "datafmt");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt2", "datafmt2");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		visitBaseElement(element);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesQuirks(browser, wrappedClasses, controlClasses);
		if (browser.Type == BrowserType.IE7Strict)
		{
			FixupWrappingSpanStylesForIE7Standards(wrappedClasses, controlClasses);
			return;
		}
		CssBoxModelUtils.MovePadding(wrappedClasses, controlClasses);
		CssBoxModelUtils.MoveBorder(wrappedClasses, controlClasses);
	}

	private static void FixupWrappingSpanStylesForIE7Standards(AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			string value = null;
			string value2 = null;
			if (controlClasses.ClassReferences[cssClassType].Count > 0)
			{
				CssStyle effectiveCssStyle = controlClasses.GetEffectiveCssStyle(cssClassType, "font-size");
				if (effectiveCssStyle.Declarations.ContainsKey("font-size"))
				{
					value = effectiveCssStyle.Declarations["font-size"];
				}
				effectiveCssStyle = controlClasses.GetEffectiveCssStyle(cssClassType, "background-color");
				value2 = ((!effectiveCssStyle.Declarations.ContainsKey("background-color")) ? "window" : effectiveCssStyle.Declarations["background-color"]);
				foreach (RuleSet item in controlClasses.ClassReferences[cssClassType])
				{
					if (item.Style.Margin.Initialized)
					{
						item.Style.Margin.Left = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Margin.Right = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Margin.Top = new Length(-1.0, Length.LengthType.Pixel);
						item.Style.Margin.Bottom = new Length(-1.0, Length.LengthType.Pixel);
						item.Style.Margin.Initialized = true;
					}
					if (item.Style.Border.Initialized)
					{
						item.Style.Border.Width.Left = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Border.Width.Right = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Border.Width.Top = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Border.Width.Bottom = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Border.Width.Initialized = true;
					}
					if (item.Style.Padding.Initialized)
					{
						item.Style.Padding.Left = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Padding.Right = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Padding.Top = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Padding.Bottom = new Length(0.0, Length.LengthType.Pixel);
						item.Style.Padding.Initialized = true;
					}
				}
				effectiveCssStyle.Declarations["position"] = "static";
			}
			if (cssClassType != CssClassType.ConditionalFormatting && wrappedClasses.ClassReferences[cssClassType].Count > 0)
			{
				CssStyle style = wrappedClasses.ClassReferences[cssClassType][wrappedClasses.ClassReferences[cssClassType].Count - 1].Style;
				if (!string.IsNullOrEmpty(value))
				{
					style.Declarations["font-size"] = value;
				}
				if (!string.IsNullOrEmpty(value2))
				{
					style.Declarations["background-color"] = value2;
				}
				style.Declarations["position"] = "static";
			}
		}
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (browser.RootBrowserType == BrowserType.None)
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("white-space");
			if ((string.IsNullOrEmpty(styleProperty) || string.Equals(styleProperty, "nowrap", StringComparison.OrdinalIgnoreCase)) && MultiLine != MultiLineState.OverrideOn)
			{
				MultiLine = MultiLineState.Off;
			}
			else if (MultiLine != MultiLineState.OverrideOff)
			{
				MultiLine = MultiLineState.On;
			}
			if (aspxInfoPathControl.GetStyleProperty("height") != null)
			{
				IsHeightSet = true;
			}
			else
			{
				IsHeightSet = false;
			}
		}
		if (MultiLine == MultiLineState.Off || MultiLine == MultiLineState.OverrideOff)
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "white-space", "normal");
		}
		else
		{
			string styleProperty2 = aspxInfoPathControl.GetStyleProperty("white-space");
			if (styleProperty2 == "nowrap")
			{
				aspxInfoPathControl.Attributes.Add("wrap", "off");
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "white-space", "normal");
			}
			aspxInfoPathControl.RemoveStyleProperty("overflow-y");
			if (IsHeightSet)
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "overflow-y", "auto");
			}
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "overflow-x", "hidden");
		}
		CopyOverStylesThatShouldBeInherittedQuirks(aspxInfoPathControl, document, browser);
	}

	private void CopyOverStylesThatShouldBeInherittedQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser)
	{
		if (browser.Type == BrowserType.IE)
		{
			CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "text-autospace");
			CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "layout-grid");
		}
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-face");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-family");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-size");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-style");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-weight");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "text-decoration");
		if (aspxInfoPathControl.HasAncestorElementWithName("i") || aspxInfoPathControl.HasAncestorElementWithName("em"))
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "font-style", "italic");
		}
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		HtmlElement htmlElement;
		if (MultiLine == MultiLineState.On || MultiLine == MultiLineState.OverrideOn)
		{
			htmlElement = HtmlElement.TextArea;
			switch (templateType)
			{
			case TemplateType.Editing:
				variableName = "TextBox_Template_MultiLine";
				break;
			case TemplateType.Print:
				variableName = "TextBox_Template_MultiLine_Print";
				break;
			}
		}
		else
		{
			htmlElement = HtmlElement.Input;
			switch (templateType)
			{
			case TemplateType.Editing:
				variableName = "TextBox_Template_Simple";
				break;
			case TemplateType.Print:
				variableName = "TextBox_Template_Simple_Print";
				break;
			}
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(htmlElement);
		if (htmlElement == HtmlElement.Input)
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "text");
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Rows, "1");
		}
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			HtmlAttribute eventAttribute;
			string strEventHandler;
			if (browser.RootBrowserType == BrowserType.IE)
			{
				eventAttribute = HtmlAttribute.OnPropertyChange;
				strEventHandler = "OnPropertyChange";
			}
			else
			{
				eventAttribute = HtmlAttribute.OnInput;
				strEventHandler = "OnInput";
			}
			HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, ControlManifest.ScriptClass, eventAttribute, strEventHandler);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		}
		htmlTemplateWriter.WriteBreak();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("position: relative;");
		if (htmlElement == HtmlElement.TextArea)
		{
			stringBuilder.Append("white-space: pre;");
			stringBuilder.Append("resize: none;");
		}
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, stringBuilder.ToString());
		if (htmlElement == HtmlElement.TextArea)
		{
			htmlTemplateWriter.WriteSpecialElementValue(10);
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt", "datafmt");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "datafmt2", "datafmt2");
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		visitBaseElement(element);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			string value = null;
			if (controlClasses.ClassReferences[cssClassType].Count > 0)
			{
				CssStyle effectiveCssStyle = controlClasses.GetEffectiveCssStyle(cssClassType, "background-color");
				if (effectiveCssStyle.Declarations.ContainsKey("background-color"))
				{
					value = effectiveCssStyle.Declarations["background-color"];
				}
			}
			CssStyle cssStyle;
			if (wrappedClasses.ClassReferences[cssClassType].Count > 0)
			{
				cssStyle = wrappedClasses.ClassReferences[cssClassType][wrappedClasses.ClassReferences[cssClassType].Count - 1].Style;
			}
			else
			{
				cssStyle = new CssStyle();
				RuleSet ruleSet = new RuleSet();
				ruleSet.Style = cssStyle;
				wrappedClasses.ClassReferences[cssClassType].Add(ruleSet);
			}
			if (!string.IsNullOrEmpty(value))
			{
				cssStyle.Declarations["background-color"] = value;
			}
		}
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		List<RuleSet> ruleSets = controlClasses.ClassReferences[CssClassType.Normal];
		FixupStylesBrokenBySPCss(browser, ruleSets);
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (MultiLine == MultiLineState.Off || MultiLine == MultiLineState.OverrideOff)
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "white-space", "normal");
		}
		else
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("white-space");
			if (styleProperty == "nowrap")
			{
				aspxInfoPathControl.Attributes.Add("wrap", "off");
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "white-space", "normal");
			}
			aspxInfoPathControl.RemoveStyleProperty("overflow-y");
			if (IsHeightSet)
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "overflow-y", "auto");
			}
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "overflow-x", "hidden");
		}
		CopyOverStylesThatShouldBeInherittedStandards(aspxInfoPathControl, document);
	}

	private void CopyOverStylesThatShouldBeInherittedStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document)
	{
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "text-autospace");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "layout-grid");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-face");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-family");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-size");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-style");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "font-weight");
		CopyStyleFromInherritanceIfNotDefined(aspxInfoPathControl, document, "text-decoration");
		if (aspxInfoPathControl.HasAncestorElementWithName("i") || aspxInfoPathControl.HasAncestorElementWithName("em"))
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "font-style", "italic");
		}
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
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
}
