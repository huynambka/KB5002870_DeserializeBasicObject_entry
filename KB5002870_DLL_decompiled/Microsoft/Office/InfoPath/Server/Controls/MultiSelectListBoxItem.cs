using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class MultiSelectListBoxItem : LeafControl
{
	private const string ItemTemplateName = "MultiSelectListBoxItem_Template";

	private const string CustomTemplateName = "MultiSelectListBoxCustom_Template";

	private const string ItemPrintTemplateName = "MultiSelectListBoxItemPrint_Template";

	internal static ControlManifest MultiSelectListBoxItemControlManifest = ControlManifest.GetControlManifest("MultiSelectListBoxItem");

	internal override ControlManifest ControlManifest => MultiSelectListBoxItemControlManifest;

	internal MultiSelectListBoxItem(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		return new MultiSelectListBoxItem(solution, element);
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string text = null;
		string text2 = null;
		if (templateType == TemplateType.Editing)
		{
			text = "MultiSelectListBoxItem_Template";
			text2 = "MultiSelectListBoxCustom_Template";
		}
		else
		{
			text = "MultiSelectListBoxItemPrint_Template";
			text2 = "MultiSelectListBoxCustom_Template";
		}
		if (!scriptRepository.ContainsKnownVariable(text2))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(text2);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.CustomItem, "true");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "checkbox");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 14);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
			if (templateType == TemplateType.Editing)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return (MultiSelectListBoxItem.OnClick(this, event));");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return (MultiSelectListBoxItem.OnFocus(this, event));");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Checked, "true");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "textbox");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:inherit;");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 13);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "textbox");
			htmlTemplateWriter.WriteBreak();
			if (templateType == TemplateType.Editing)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return (LeafControl.OnClick(this, event));");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
			}
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Value, 12);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		if (scriptRepository.ContainsKnownVariable(text))
		{
			return;
		}
		using ScriptWriter scriptWriter2 = scriptRepository.RegisterKnownVariable(text);
		HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
		htmlTemplateWriter2.WriteStartTemplate();
		htmlTemplateWriter2.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter2.WriteAttribute(HtmlAttribute.CustomItem, "false");
		htmlTemplateWriter2.WriteBreak();
		htmlTemplateWriter2.WriteStartElement(HtmlElement.Input);
		htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Type, "checkbox");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Title, 11);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Tabindex, 6);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ViewDataNode, 4);
		if (templateType == TemplateType.Editing)
		{
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.OnClick, "return (MultiSelectListBoxItem.OnClick(this, event));");
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.OnFocus, "return (MultiSelectListBoxItem.OnFocus(this, event));");
		}
		else
		{
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.HideFocus, "true");
		}
		htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Checked, "true");
		htmlTemplateWriter2.WriteEndElement();
		htmlTemplateWriter2.WriteSpecialElementValue(10);
		htmlTemplateWriter2.WriteEndElement();
		htmlTemplateWriter2.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ConverterUtils.PropogateTextListStyles(aspxInfoPathControl, document, base.Solution);
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "background-color", "transparent");
		if (browser.RootBrowserType != BrowserType.IE)
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "font-style", "inherit");
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "font-weight", "inherit");
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "text-decoration", "inherit");
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "color", "inherit");
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string text = null;
		string text2 = null;
		if (templateType == TemplateType.Editing)
		{
			text = "MultiSelectListBoxItem_Template";
			text2 = "MultiSelectListBoxCustom_Template";
		}
		else
		{
			text = "MultiSelectListBoxItemPrint_Template";
			text2 = "MultiSelectListBoxCustom_Template";
		}
		if (!scriptRepository.ContainsKnownVariable(text2))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(text2);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.CustomItem, "true");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "checkbox");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 14);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
			if (templateType == TemplateType.Editing)
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return (MultiSelectListBoxItem.OnClick(this, event));");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnFocus, "return (MultiSelectListBoxItem.OnFocus(this, event));");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.HideFocus, "true");
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Checked, "true");
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Input);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "textbox");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 13);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Tabindex, 6);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			HtmlTemplateWriterUtilities.WriteSpecialAttributeIdWithExtender(htmlTemplateWriter, "textbox");
			htmlTemplateWriter.WriteBreak();
			if (templateType == TemplateType.Editing)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.OnClick, "return (LeafControl.OnClick(this, event));");
			}
			else
			{
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.ReadOnly, "true");
			}
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Value, 12);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		if (scriptRepository.ContainsKnownVariable(text))
		{
			return;
		}
		using ScriptWriter scriptWriter2 = scriptRepository.RegisterKnownVariable(text);
		HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
		htmlTemplateWriter2.WriteStartTemplate();
		htmlTemplateWriter2.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter2.WriteAttribute(HtmlAttribute.CustomItem, "false");
		htmlTemplateWriter2.WriteBreak();
		htmlTemplateWriter2.WriteStartElement(HtmlElement.Input);
		htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Type, "checkbox");
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Title, 11);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Tabindex, 6);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ScriptClass, 3);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.FormId, 103);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ViewDataNode, 4);
		if (templateType == TemplateType.Editing)
		{
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.OnClick, "return (MultiSelectListBoxItem.OnClick(this, event));");
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.OnFocus, "return (MultiSelectListBoxItem.OnFocus(this, event));");
		}
		else
		{
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.HideFocus, "true");
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.OnClick, "if(this.unchecked||this.attributes['unchecked'])this.checked=false;else this.checked=true;return false;");
		}
		htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Checked, "true");
		htmlTemplateWriter2.WriteEndElement();
		htmlTemplateWriter2.WriteSpecialElementValue(10);
		htmlTemplateWriter2.WriteEndElement();
		htmlTemplateWriter2.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ConverterUtils.PropogateTextListStyles(aspxInfoPathControl, document, base.Solution);
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "background-color", "transparent");
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "font-style", "inherit");
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "font-weight", "inherit");
		aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "color", "inherit");
		if (browser.RootBrowserType == BrowserType.IE)
		{
			aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "text-decoration", "inherit");
		}
	}
}
