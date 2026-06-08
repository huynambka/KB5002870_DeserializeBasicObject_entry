using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ViewContainer : ContainerControl
{
	private const string ViewContainerTemplateName = "ViewContainer_Template";

	private const string ViewContainerPrintTemplateName = "ViewContainer_PrintTemplate";

	internal static ControlManifest ViewContainerManifest = ControlManifest.GetControlManifest("ViewContainer");

	internal override ControlManifest ControlManifest => ViewContainerManifest;

	internal new Direction Direction => base.Direction;

	internal ViewContainer(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		return new ViewContainer(solution, element);
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "ViewContainer_Template";
			break;
		case TemplateType.Print:
			variableName = "ViewContainer_PrintTemplate";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("direction:");
			htmlTemplateWriter.WriteSpecialAttributeValue(100);
			htmlTemplateWriter.WriteAttributeValue(";text-align:");
			htmlTemplateWriter.WriteSpecialAttributeValue(101);
			htmlTemplateWriter.WriteAttributeValue((browser.RootBrowserType == BrowserType.Netscape) ? ";outline:none;" : ";");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Title, "");
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			if (templateType == TemplateType.Print)
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "height:15");
				htmlTemplateWriter.WriteEndElement();
			}
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("direction:");
			htmlTemplateWriter.WriteSpecialAttributeValue(100);
			htmlTemplateWriter.WriteAttributeValue(";text-align:default");
			htmlTemplateWriter.WriteAttributeValue((browser.RootBrowserType == BrowserType.Netscape) ? ";outline:none;" : ";");
			htmlTemplateWriter.WriteEndAttribute();
			if (browser.RootBrowserType == BrowserType.IE && templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "ViewContainer", HtmlAttribute.OnDrop, "OnDrop");
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Title, "");
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		base.RenderHtmlTemplatesQuirks(scriptRepository, browser, solution, view, templateType);
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "ViewContainer_Template";
			break;
		case TemplateType.Print:
			variableName = "ViewContainer_PrintTemplate";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("direction:");
			htmlTemplateWriter.WriteSpecialAttributeValue(100);
			htmlTemplateWriter.WriteAttributeValue(";text-align:");
			htmlTemplateWriter.WriteSpecialAttributeValue(101);
			htmlTemplateWriter.WriteAttributeValue(";outline:none;");
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Title, "");
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			if (templateType == TemplateType.Print)
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "height:15");
				htmlTemplateWriter.WriteEndElement();
			}
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteAttributeValue("direction:");
			htmlTemplateWriter.WriteSpecialAttributeValue(100);
			htmlTemplateWriter.WriteAttributeValue(";text-align:default");
			htmlTemplateWriter.WriteAttributeValue(";outline:none;");
			htmlTemplateWriter.WriteEndAttribute();
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandler(htmlTemplateWriter, "ViewContainer", HtmlAttribute.OnDrop, "OnDrop");
			}
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Tabindex, "-1");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Title, "");
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		base.RenderHtmlTemplatesStandards(scriptRepository, browser, solution, view, templateType);
	}
}
