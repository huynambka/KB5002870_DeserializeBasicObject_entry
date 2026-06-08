using System;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class CheckBox : LeafControl
{
	private const string OnValueHtmlAttributeName = "onvalue";

	private const string OffValueHtmlAttributeName = "offvalue";

	private const string CheckedHtmlAttributeName = "checked";

	private const string TemplateName = "CheckBox_Template";

	private const string PrintTemplateName = "CheckBox_PrintTemplate";

	private const char MobileOnOffDilimiter = '&';

	internal static ControlManifest CheckBoxControlManifest = ControlManifest.GetControlManifest("CheckBox");

	private ControlField<string> _onValue;

	private ControlField<string> _offValue;

	internal override ControlManifest ControlManifest => CheckBoxControlManifest;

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

	private string OffValue
	{
		get
		{
			return _offValue.Get();
		}
		set
		{
			_offValue.Set(value);
		}
	}

	internal CheckBox(Solution solution, XslElement element)
		: base(solution, element)
	{
		_onValue = new ControlField<string>();
		_offValue = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_onValue.Serialize());
		writer.WriteStringOrNull(_offValue.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_onValue.Deserialize(reader.ReadStringOrNull());
		_offValue.Deserialize(reader.ReadStringOrNull());
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(OnValue);
		writer.WriteValue(OffValue);
		writer.WriteEndArray();
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "checkbox"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		CheckBox checkBox = new CheckBox(solution, element);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLCHECKBOXTEMPLATE);
		ConverterUtils.AddXPathBindingInformation(element, solution, checkBox);
		LeafControl.ProcessLeafControlProperties(element, checkBox);
		XslAttribute attribute = element.GetAttribute("onvalue", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			checkBox.OnValue = attribute.GetValue();
		}
		XslAttribute attribute2 = element.GetAttribute("offvalue", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute2 != null)
		{
			checkBox.OffValue = attribute2.GetValue();
		}
		ConverterUtils.ProcessConditionalFormatting(element, solution, checkBox, currentView);
		ConverterUtils.ProcessFilters(element, solution, checkBox, currentView);
		return checkBox;
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
		if (!IsMobileReadOnly(context, controlViewData, renderContext))
		{
			SelectionList selectionList = new SelectionList();
			selectionList.SelectedIndexChanged += hostingForm.OnCheckBoxChanged;
			selectionList.ID = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id);
			MobileListItem mobileListItem = new MobileListItem(string.Empty, MobileGetCheckBoxItemValue());
			mobileListItem.ID = BaseControl.BuildMobileControlId(currentViewPosition, base.SnippetElement.Id, 1);
			selectionList.Items.Add(mobileListItem);
			selectionList.SelectType = ListSelectType.CheckBox;
			selectionList.BreakAfter = false;
			control.Controls.Add(selectionList);
			selectionList.Items[0].Selected = MobileIsChecked(OnValue, controlViewData.UnformattedValue);
		}
	}

	private static bool MobileIsChecked(string onValue, string controlData)
	{
		if (string.IsNullOrEmpty(onValue))
		{
			return string.IsNullOrEmpty(controlData);
		}
		return onValue.Equals(controlData, StringComparison.OrdinalIgnoreCase);
	}

	private string MobileGetCheckBoxItemValue()
	{
		return HttpEncodingUtility.UrlPathEncode(OnValue) + '&' + HttpEncodingUtility.UrlPathEncode(OffValue);
	}

	internal static string MobileGetCheckBoxItemOnValue(string onoffEncodedValue)
	{
		string[] array = onoffEncodedValue.Split('&');
		if (array == null || array.Length != 2)
		{
			return "true";
		}
		return HttpEncodingUtility.UrlPathDecode(array[0]);
	}

	internal static string MobileGetCheckBoxItemOffValue(string onoffEncodedValue)
	{
		string[] array = onoffEncodedValue.Split('&');
		if (array == null || array.Length != 2)
		{
			return "false";
		}
		return HttpEncodingUtility.UrlPathDecode(array[1]);
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "CheckBox_Template";
			break;
		case TemplateType.Print:
			variableName = "CheckBox_PrintTemplate";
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
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
		}
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "checkbox");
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
			variableName = "CheckBox_Template";
			break;
		case TemplateType.Print:
			variableName = "CheckBox_PrintTemplate";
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
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
		}
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "checkbox");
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
