using System.Collections.Generic;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ListItem : LeafControl
{
	private const string TemplateName = "ListItem_Template";

	private const string PrintTemplateName = "ListItemPrint_Template";

	internal static ControlManifest ListItemManifest = ControlManifest.GetControlManifest("ListItem");

	internal override ControlManifest ControlManifest => ListItemManifest;

	internal ListItem(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "ListItem_Plain") && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		ListItem listItem = new ListItem(solution, element);
		ConverterUtils.AddXPathBindingInformation(element, solution, listItem);
		LeafControl.ProcessLeafControlProperties(element, listItem);
		ConverterUtils.ProcessConditionalFormatting(element, solution, listItem, currentView);
		return listItem;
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
			variableName = "ListItem_Template";
			break;
		case TemplateType.Print:
			variableName = "ListItemPrint_Template";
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
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "PADDING:1px;");
		LeafControl.WriteVisuals(htmlTemplateWriter, "ErrorTip", SetDisplayInlineBlockSpan: true);
		htmlTemplateWriter.WriteStartElement(HtmlElement.TextArea);
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Rows, "1");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 7);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PADDING:0px;WIDTH:100%;margin:0px;");
		stringBuilder.Append("RESIZE: none;");
		if (browser.Type != BrowserType.IE7Strict)
		{
			stringBuilder.Append("OVERFLOW: visible;");
		}
		else
		{
			stringBuilder.Append(browser.OverflowX + ":visible;" + browser.OverflowY + ":hidden;");
		}
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, stringBuilder.ToString());
		if (templateType == TemplateType.Editing)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		}
		htmlTemplateWriter.WriteSpecialElementValue(10);
		htmlTemplateWriter.WriteEndElement();
		LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: true);
		LeafControl.WriteVisuals(htmlTemplateWriter, "SignIcon", SetDisplayInlineBlockSpan: true);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesQuirks(Browser browser, AspxControlCssClasses controlClasses)
	{
		base.FixupStylesQuirks(browser, controlClasses);
		if (browser.Type != BrowserType.IE7Strict)
		{
			return;
		}
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			if (item.Style.Border.Initialized)
			{
				BorderStyle borderStyle = new BorderStyle();
				borderStyle.Type = BorderStyle.StyleType.None;
				item.Style.Border.Style.AllSides = borderStyle;
			}
		}
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ConverterUtils.PropogateTextListStyles(aspxInfoPathControl, document, base.Solution);
		string styleProperty = aspxInfoPathControl.GetStyleProperty("white-space");
		if (!string.IsNullOrEmpty(styleProperty) && styleProperty.Equals("normal"))
		{
			aspxInfoPathControl.RemoveStyleProperty("white-space");
		}
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		if (browser.Type == BrowserType.Safari)
		{
			return true;
		}
		return false;
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "ListItem_Template";
			break;
		case TemplateType.Print:
			variableName = "ListItemPrint_Template";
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
		LeafControl.WriteVisuals(htmlTemplateWriter, "ErrorTip", SetDisplayInlineBlockSpan: false);
		htmlTemplateWriter.WriteStartElement(HtmlElement.TextArea);
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Rows, "1");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 7);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PADDING:0px;WIDTH:100%;margin:0px;vertical-align:top;");
		stringBuilder.Append("RESIZE: none;DISPLAY:inline-block;");
		stringBuilder.Append(browser.OverflowX + ":visible;" + browser.OverflowY + ":hidden;");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, stringBuilder.ToString());
		if (templateType == TemplateType.Editing)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		else
		{
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		}
		htmlTemplateWriter.WriteSpecialElementValue(10);
		htmlTemplateWriter.WriteEndElement();
		LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: false);
		LeafControl.WriteVisuals(htmlTemplateWriter, "SignIcon", SetDisplayInlineBlockSpan: false);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		ConverterUtils.CopyInfoPathAttributeToProperty(element, writer, "disableEditing", "readonly");
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupWrappingSpanStylesStandards(Browser browser, AspxControlCssClasses wrappedClasses, AspxControlCssClasses controlClasses)
	{
		base.FixupWrappingSpanStylesStandards(browser, wrappedClasses, controlClasses);
		foreach (RuleSet item in wrappedClasses.ClassReferences[CssClassType.Normal])
		{
			CssBoxModelUtils.EnsureThickness(item.Style.Margin, 2);
		}
		CssBoxModelUtils.TransformBordersToOutlines(controlClasses, controlClasses);
		CssBoxModelUtils.FixMarginsAfterTransformationOfBordersToOutline(wrappedClasses);
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ConverterUtils.PropogateTextListStyles(aspxInfoPathControl, document, base.Solution);
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}
}
