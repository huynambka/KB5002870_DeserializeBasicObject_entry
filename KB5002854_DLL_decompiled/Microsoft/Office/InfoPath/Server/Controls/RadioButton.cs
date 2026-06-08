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

internal sealed class RadioButton : LeafControl
{
	private const string OnValueXslAttributeName = "onvalue";

	private const string BindingAttributeName = "binding";

	private const string CheckedXslAttributeName = "checked";

	private const string TemplateName = "RadioButton_Template";

	private const string PrintTemplateName = "RadioButton_PrintTemplate";

	internal static ControlManifest RadioButtonControlManifest = ControlManifest.GetControlManifest("RadioButton");

	private ControlField<string> _onValue;

	private ControlField<string> _name;

	internal override ControlManifest ControlManifest => RadioButtonControlManifest;

	private string OnValue
	{
		get
		{
			return _onValue.Get();
		}
		set
		{
			_onValue.Set(value);
		}
	}

	private string Name
	{
		get
		{
			return _name.Get();
		}
		set
		{
			_name.Set(value);
		}
	}

	internal RadioButton(Solution solution, XslElement element)
		: base(solution, element)
	{
		_onValue = new ControlField<string>();
		_name = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_onValue.Serialize());
		writer.WriteStringOrNull(_name.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_onValue.Deserialize(reader.ReadStringOrNull());
		_name.Deserialize(reader.ReadStringOrNull());
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(OnValue);
		writer.WriteValue(Name);
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "optionbutton"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		RadioButton radioButton = new RadioButton(solution, element);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLOPTIONBUTTONTEMPLATE);
		ConverterUtils.AddXPathBindingInformation(element, solution, radioButton);
		LeafControl.ProcessLeafControlProperties(element, radioButton);
		XslAttribute attribute = element.GetAttribute("onvalue", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			radioButton.OnValue = attribute.GetValue();
		}
		radioButton.Name = CreateName(element);
		ConverterUtils.ProcessConditionalFormatting(element, solution, radioButton, currentView);
		ConverterUtils.ProcessFilters(element, solution, radioButton, currentView);
		return radioButton;
	}

	private static string CreateName(XslElement element)
	{
		XslAttribute attribute = element.GetAttribute("binding", "http://schemas.microsoft.com/office/infopath/2003");
		string result = "";
		if (attribute != null)
		{
			string value = attribute.GetValue();
			int num = value.LastIndexOf('/');
			result = ((num == -1) ? value : value.Substring(num + 1));
		}
		return result;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "RadioButton_Template";
			break;
		case TemplateType.Print:
			variableName = "RadioButton_PrintTemplate";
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
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;return false;");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
		}
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "radio");
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		XslAttribute attribute = element.GetAttribute("checked", null);
		if (attribute != null)
		{
			writer.WriteAttributeString("checked", "true");
			element.Attributes.Remove(attribute);
		}
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	internal override void FixupWrappingSpanStylesQuirks(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesQuirks(browser, wrappedClasses, controlClasses);
		if (browser.Type == BrowserType.Netscape || browser.Type == BrowserType.Safari)
		{
			CssBoxModelUtils.PreserveDefaultBrowserMargins(controlClasses);
			CssBoxModelUtils.TransformBordersToOutlines(wrappedClasses, controlClasses);
			CssBoxModelUtils.FixMarginsAfterTransformationOfBordersToOutline(wrappedClasses);
			controlClasses.CopyStyleTo(wrappedClasses, "background-color");
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "RadioButton_Template";
			break;
		case TemplateType.Print:
			variableName = "RadioButton_PrintTemplate";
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
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;return false;");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
		}
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "radio");
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		XslAttribute attribute = element.GetAttribute("checked", null);
		if (attribute != null)
		{
			writer.WriteAttributeString("checked", "true");
			element.Attributes.Remove(attribute);
		}
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		if (browser.Type == BrowserType.Netscape || browser.Type == BrowserType.Safari)
		{
			CssBoxModelUtils.PreserveDefaultBrowserMargins(controlClasses);
			CssBoxModelUtils.TransformBordersToOutlines(controlClasses, controlClasses);
			CssBoxModelUtils.FixMarginsAfterTransformationOfBordersToOutline(wrappedClasses);
			controlClasses.CopyStyleTo(wrappedClasses, "background-color");
		}
	}
}
