using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ListContainer : ContainerControl
{
	private const string ListContainerTemplateName = "ListContainer_Template";

	internal static ControlManifest ListContainerControlManifest = ControlManifest.GetControlManifest("ListContainer");

	internal override ControlManifest ControlManifest => ListContainerControlManifest;

	internal ListContainer(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	protected override bool SpecialCaseStyles()
	{
		return true;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("ListContainer_Template"))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("ListContainer_Template");
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.LI);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		string variableName;
		using (ScriptWriter scriptWriter2 = scriptRepository.RegisterVariable(out variableName))
		{
			HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2, useSafeHtml: true, solution.ConverterLog, view);
			htmlTemplateWriter2.WriteStartTemplate();
			HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter2);
			htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
			htmlTemplateWriter2.WriteEndTemplate();
		}
		SetHtmlTemplateVariable(variableName, browser.Type);
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("ListContainer_Template"))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("ListContainer_Template");
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.LI);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		string variableName;
		using (ScriptWriter scriptWriter2 = scriptRepository.RegisterVariable(out variableName))
		{
			HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2, useSafeHtml: true, solution.ConverterLog, view);
			htmlTemplateWriter2.WriteStartTemplate();
			HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter2);
			htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
			htmlTemplateWriter2.WriteEndTemplate();
		}
		SetHtmlTemplateVariable(variableName, browser.Type);
	}
}
