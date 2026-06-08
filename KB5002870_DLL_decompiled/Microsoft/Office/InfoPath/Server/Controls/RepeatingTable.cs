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

internal sealed class RepeatingTable : CollectionControl
{
	private const string TemplateName = "RepeatingTable_Template";

	internal static ControlManifest RepeatingTableManifest = ControlManifest.GetControlManifest("RepeatingTable");

	internal override ControlManifest ControlManifest => RepeatingTableManifest;

	internal RepeatingTable(Solution solution, XslElement element)
		: base(solution, element, "RepeatingTable_Template")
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

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLREPEATINGTABLETEMPLATE);
		return new RepeatingTableRow(solution, element);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (element.Name.Name == "table")
		{
			foreach (XslInstruction childInstruction in element.ChildInstructions)
			{
				if (childInstruction is XslElement element2 && ConverterUtils.CompareXctName(element2, "repeatingtable"))
				{
					bool foundFilter;
					XslForEach forEachFromTBody = RepeatingTableXslVisitor.GetForEachFromTBody(childInstruction, out foundFilter);
					if (forEachFromTBody == null && !foundFilter)
					{
						return ControlMatchType.Ignored;
					}
					return ControlMatchType.Matched;
				}
			}
			XslAttribute attribute = element.GetAttribute(HtmlAttribute.Class);
			if (attribute != null)
			{
				string value = attribute.GetValue();
				if (value != null && value.Contains("xdRepeatingTable"))
				{
					return ControlMatchType.Ignored;
				}
			}
		}
		else if (element.Name.Name == "tbody" && ConverterUtils.CompareXctName(element, "repeatingtable"))
		{
			return ControlMatchType.Ignored;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		RepeatingTable repeatingTable = new RepeatingTable(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, repeatingTable);
		ConverterUtils.ProcessConditionalFormatting(element, solution, repeatingTable, currentView);
		ConverterUtils.ProcessFilters(element, solution, repeatingTable, currentView);
		return repeatingTable;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override bool DescendantAlignBasedOnDirection()
	{
		return true;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("RepeatingTable_Template"))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("RepeatingTable_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.TBody);
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
				HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
				htmlTemplateWriter.WriteAttributeValue("direction:");
				htmlTemplateWriter.WriteSpecialAttributeValue(100);
				htmlTemplateWriter.WriteAttributeValue(";");
				htmlTemplateWriter.WriteEndAttribute();
				htmlTemplateWriter.WriteControlPlaceHolder(5);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		RepeatingTableXslVisitor repeatingTableXslVisitor = new RepeatingTableXslVisitor(visitor, writer, solution, browser, (RepeatingTable)control, "ItemTemplate");
		repeatingTableXslVisitor.VisitElement(element);
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (browser.RootBrowserType != BrowserType.IE)
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("min-height");
			if (!string.IsNullOrEmpty(styleProperty))
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "height", styleProperty);
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "min-height", styleProperty);
			}
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		if (!scriptRepository.ContainsKnownVariable("RepeatingTable_Template"))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable("RepeatingTable_Template"))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.TBody);
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ScriptClass, 3);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Id, 1);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.FormId, 103);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.OriginalId, 104);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ViewDataNode, 4);
				HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.Title, 6);
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
				htmlTemplateWriter.WriteAttributeValue("direction:");
				htmlTemplateWriter.WriteSpecialAttributeValue(100);
				htmlTemplateWriter.WriteAttributeValue(";");
				htmlTemplateWriter.WriteEndAttribute();
				htmlTemplateWriter.WriteControlPlaceHolder(5);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		RepeatingTableXslVisitor repeatingTableXslVisitor = new RepeatingTableXslVisitor(visitor, writer, solution, browser, (RepeatingTable)control, "ItemTemplate");
		repeatingTableXslVisitor.VisitElement(element);
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		if (browser.RootBrowserType != BrowserType.IE)
		{
			string styleProperty = aspxInfoPathControl.GetStyleProperty("min-height");
			if (!string.IsNullOrEmpty(styleProperty))
			{
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "height", styleProperty);
				aspxInfoPathControl.AddStyleDeclaration(document.CssStyleSheet, base.Solution.ConverterLog, "min-height", styleProperty);
			}
		}
	}
}
