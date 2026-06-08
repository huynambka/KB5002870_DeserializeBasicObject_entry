using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class RepeatingSection : CollectionControl
{
	private const string TemplateName = "RepeatingSection_Template";

	internal static ControlManifest RepeatingSectionManifest = ControlManifest.GetControlManifest("RepeatingSection");

	internal override ControlManifest ControlManifest => RepeatingSectionManifest;

	internal RepeatingSection(Solution solution, XslElement element)
		: base(solution, element, "RepeatingSection_Template")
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
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLREPEATINGSECTIONTEMPLATE);
		return new RepeatingContainerControl(solution, element);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "repeatingsection"))
		{
			if (element.GetAttribute("binding", "http://schemas.microsoft.com/office/infopath/2003") == null)
			{
				return ControlMatchType.Ignored;
			}
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, base.Solution);
		RepeatingSection repeatingSection = new RepeatingSection(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, repeatingSection);
		ConverterUtils.AddXPathBindingInformation(element, solution, repeatingSection);
		ConverterUtils.ProcessConditionalFormatting(element, solution, repeatingSection, currentView);
		ConverterUtils.ProcessFilters(element, solution, repeatingSection, currentView);
		return repeatingSection;
	}

	internal override bool DescendantAlignBasedOnDirection()
	{
		return true;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		if (element.Name.Name == "span")
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlUnsupportedHorizontalRepeating, ConverterLogLocation.Create(element));
		}
		if (control.SnippetElement.BindingXPath != null && control.SnippetElement.BindingXPath.HasFilters)
		{
			solution.ConverterLog.Add(ConverterLogId.FiltersOnRepeatingSectionsNotSupportedYet, ConverterLogLocation.Create(element));
		}
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		aspxInfoPathControl.LogLocation.ControlId = base.CtrlId;
		CollectionControl.CheckIfTopLevelSectionQuirks(browser, solution, aspxInfoPathControl);
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlQuirks((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control, solution, element);
		writer.WriteStartElement(element.Name.Name, element.LogLocation);
		visitor.VisitChildInstructions(element);
		writer.WriteEndElement();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssQuirks(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		PostCssNormalizationVisitor.ReplaceHeightWithMinHeightQuirks(aspxInfoPathControl, base.Solution.ConverterLog, document, browser);
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		if (element.Name.Name == "span")
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlUnsupportedHorizontalRepeating, ConverterLogLocation.Create(element));
		}
		if (control.SnippetElement.BindingXPath != null && control.SnippetElement.BindingXPath.HasFilters)
		{
			solution.ConverterLog.Add(ConverterLogId.FiltersOnRepeatingSectionsNotSupportedYet, ConverterLogLocation.Create(element));
		}
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		aspxInfoPathControl.LogLocation.ControlId = base.CtrlId;
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlStandards((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control);
		writer.WriteStartElement(element.Name.Name, element.LogLocation);
		visitor.VisitChildInstructions(element);
		writer.WriteEndElement();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
	}

	internal override void ProcessNormalizedCssStandards(AspxInfoPathControl aspxInfoPathControl, AspxDocument document, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		PostCssNormalizationVisitor.ReplaceHeightWithMinHeightStandards(aspxInfoPathControl, base.Solution.ConverterLog, document);
	}
}
