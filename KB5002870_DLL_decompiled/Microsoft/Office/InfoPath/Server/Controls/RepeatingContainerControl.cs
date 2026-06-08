using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class RepeatingContainerControl : ContainerControl
{
	private const string TemplateName = "RepeatingContainer_Template";

	private const string PrintTemplateName = "RepeatingContainer_PrintTemplate";

	internal static ControlManifest RepeatingContainerControlManifest = ControlManifest.GetControlManifest("RepeatingContainerControl");

	internal override ControlManifest ControlManifest => RepeatingContainerControlManifest;

	internal RepeatingContainerControl(Solution solution, XslElement element)
		: base(solution, element, "RepeatingContainer_Template", "RepeatingContainer_PrintTemplate")
	{
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		if (!scriptRepository.ContainsKnownVariable(templateName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.LI);
			RenderInnerHtmlTemplatesQuirks(browser, view, templateType, htmlTemplateWriter);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		RegisterContent(scriptRepository, browser, solution, view);
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string templateName = GetTemplateName(templateType);
		if (!scriptRepository.ContainsKnownVariable(templateName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(templateName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.LI);
			RenderInnerHtmlTemplatesStandards(browser, view, templateType, htmlTemplateWriter);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		RegisterContent(scriptRepository, browser, solution, view);
	}
}
