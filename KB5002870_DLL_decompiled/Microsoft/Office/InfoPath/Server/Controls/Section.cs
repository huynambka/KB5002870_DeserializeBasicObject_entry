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

internal sealed class Section : CollectionControl
{
	private const string TemplateName = "Section_Template";

	internal static ControlManifest SectionManifest = ControlManifest.GetControlManifest("Section");

	internal override ControlManifest ControlManifest => SectionManifest;

	internal override bool CanBeMarkedForPostback
	{
		get
		{
			if (base.SnippetElement.XmlToEdit != null)
			{
				return base.SnippetElement.XmlToEdit.Length > 0;
			}
			return false;
		}
	}

	internal Section(Solution solution, XslElement element)
		: base(solution, element, "Section_Template")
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
		return new OptionalContainer(solution, element);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "section"))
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
		Section section = new Section(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, section);
		ConverterUtils.AddXPathBindingInformation(element, solution, section);
		ConverterUtils.ProcessConditionalFormatting(element, solution, section, currentView);
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCONTROLSECTIONTEMPLATE);
		return section;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override bool DescendantAlignBasedOnDirection()
	{
		return true;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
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
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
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
