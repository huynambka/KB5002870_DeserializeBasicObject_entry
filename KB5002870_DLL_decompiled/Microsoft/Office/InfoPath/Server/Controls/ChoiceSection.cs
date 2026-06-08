using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class ChoiceSection : CollectionControl
{
	private const string TemplateName = "ChoiceSection_Template";

	internal static ControlManifest ChoiceSectionManifest = ControlManifest.GetControlManifest("ChoiceSection");

	private ControlField<string> _replaceXmlToEdit;

	internal override ControlManifest ControlManifest => ChoiceSectionManifest;

	internal string ReplaceXmlToEdit
	{
		get
		{
			return _replaceXmlToEdit.Get();
		}
		set
		{
			_replaceXmlToEdit.Set(value);
		}
	}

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

	internal ChoiceSection(Solution solution, XslElement element)
		: base(solution, element, "ChoiceSection_Template")
	{
		_replaceXmlToEdit = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_replaceXmlToEdit.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_replaceXmlToEdit.Deserialize(reader.ReadStringOrNull());
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new ChoiceContainer(solution, element);
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "choiceterm") && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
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
		ChoiceSection choiceSection = new ChoiceSection(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, choiceSection);
		ConverterUtils.AddXPathBindingInformation(element, solution, choiceSection);
		ConverterUtils.ProcessConditionalFormatting(element, solution, choiceSection, currentView);
		return choiceSection;
	}

	protected override void RenderClientSnippetCollectionContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(ReplaceXmlToEdit);
		writer.WriteEndArray();
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		images.AddImage(ServerFile.xReplaceSelected);
		images.AddImage(ServerFile.xReplaceUnselected);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	private static bool IsInsideChoiceGroup(AspxControl aspxControl)
	{
		AspxInfoPathControl aspxInfoPathControl = ConverterUtils.FindParentInfoPathControl(aspxControl);
		return aspxInfoPathControl.Control is ChoiceGroupContainer;
	}

	internal override bool DescendantAlignBasedOnDirection()
	{
		return true;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		if (!IsInsideChoiceGroup(writer.CurrentControl))
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlChoiceSectionNotInsideGroup, element.LogLocation);
		}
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
		if (!IsInsideChoiceGroup(writer.CurrentControl))
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlChoiceSectionNotInsideGroup, element.LogLocation);
		}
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
