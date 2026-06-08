using System;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class RepeatingTableRow : ContainerControl
{
	private const string RowTemplateName = "RepeatingTableRow_Template";

	private const string RowPrintTemplateName = "RepeatingTableRow_PrintTemplate";

	internal static ControlManifest RepeatingTableRowManifest = ControlManifest.GetControlManifest("RepeatingTableRow");

	internal override ControlManifest ControlManifest => RepeatingTableRowManifest;

	internal override JavaScriptMenuGenerator.RenderStyle RenderStyle => JavaScriptMenuGenerator.RenderStyle.RepeatingTable;

	internal RepeatingTableRow(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override bool TryGetWidgetTabIndexFromSnippet(out int tabIndex)
	{
		SnippetElement parent = base.SnippetElement.Parent;
		SnippetElement parent2 = parent.Parent;
		if (parent2 != null)
		{
			for (int i = parent.SiblingIndex + 1; i < parent2.ChildSnippetElements.Count; i++)
			{
				InDocUI inDocUI = parent2.ChildSnippetElements[i].BaseControl as InDocUI;
				if (VerifyInDocUI(inDocUI) && inDocUI.TabIndex.HasValue)
				{
					tabIndex = inDocUI.TabIndex.Value;
					return true;
				}
			}
		}
		tabIndex = 0;
		return false;
	}

	private bool VerifyInDocUI(InDocUI inDocUI)
	{
		SnippetElement parent = base.SnippetElement.Parent;
		if (inDocUI != null && inDocUI.XmlToEdit != null && parent.XmlToEdit != null)
		{
			XmlToEdit[] xmlToEdit = parent.XmlToEdit;
			foreach (XmlToEdit xmlToEdit2 in xmlToEdit)
			{
				if (inDocUI.XmlToEdit.Equals(xmlToEdit2.Name, StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "RepeatingTableRow_Template";
			break;
		case TemplateType.Print:
			variableName = "RepeatingTableRow_PrintTemplate";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			}
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "vertical-align:top;");
			if (!view.ReadOnly && templateType != TemplateType.Print)
			{
				JavaScriptMenuGenerator.Render(htmlTemplateWriter, browser, JavaScriptMenuGenerator.RenderStyle.RepeatingTable);
			}
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		string variableName2;
		using (ScriptWriter scriptWriter2 = scriptRepository.RegisterVariable(out variableName2))
		{
			HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
			htmlTemplateWriter2.WriteStartTemplate();
			HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter2);
			htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
			htmlTemplateWriter2.WriteEndTemplate();
		}
		SetHtmlTemplateVariable(variableName2, browser.Type);
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "RepeatingTableRow_Template";
			break;
		case TemplateType.Print:
			variableName = "RepeatingTableRow_PrintTemplate";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			}
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Class, 2);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
			htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "vertical-align:top;");
			if (!view.ReadOnly && templateType != TemplateType.Print)
			{
				JavaScriptMenuGenerator.Render(htmlTemplateWriter, browser, JavaScriptMenuGenerator.RenderStyle.RepeatingTable);
			}
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteControlPlaceHolder(5);
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndTemplate();
		}
		string variableName2;
		using (ScriptWriter scriptWriter2 = scriptRepository.RegisterVariable(out variableName2))
		{
			HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
			htmlTemplateWriter2.WriteStartTemplate();
			HtmlTemplateGenerationVisitor htmlTemplateGenerationVisitor = new HtmlTemplateGenerationVisitor(solution.ConverterLog, htmlTemplateWriter2);
			htmlTemplateGenerationVisitor.VisitControl(GetAspxControl(browser.Type));
			htmlTemplateWriter2.WriteEndTemplate();
		}
		SetHtmlTemplateVariable(variableName2, browser.Type);
	}
}
