using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class ChoiceGroup : CollectionControl
{
	private sealed class HasChildSectionVisitor : XslDepthFirstWalkingVisitor
	{
		private bool _foundChildSection;

		internal bool FoundChildSection => _foundChildSection;

		internal HasChildSectionVisitor()
		{
		}

		internal override void VisitInstruction(XslInstruction instruction)
		{
			if (instruction is XslApplyTemplates)
			{
				_foundChildSection = true;
			}
			if (!_foundChildSection)
			{
				base.VisitInstruction(instruction);
			}
		}
	}

	private const string ChoiceGroupXctName = "choicegroup";

	private const string ChoiceGroupRefAttributeName = "ref";

	private const string TemplateName = "ChoiceGroup_Template";

	internal static ControlManifest ChoiceGroupControlManifest = ControlManifest.GetControlManifest("ChoiceGroup");

	private ControlField<ParsedXPath> _refXPath;

	internal override ControlManifest ControlManifest => ChoiceGroupControlManifest;

	private ParsedXPath RefXPath
	{
		get
		{
			return _refXPath.Get();
		}
		set
		{
			_refXPath.Set(value);
		}
	}

	internal ChoiceGroup(Solution solution, XslElement element)
		: base(solution, element, "ChoiceGroup_Template")
	{
		_refXPath = new ControlField<ParsedXPath>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		ParsedXPath.SerializationHelper.Serialize(writer, _refXPath.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_refXPath.Deserialize(new ParsedXPath.SerializationHelper(base.Solution.XPathManager).Deserialize(reader));
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "choicegroup"))
		{
			if (element.GetAttribute("ref", "http://schemas.microsoft.com/office/infopath/2003") == null)
			{
				return ControlMatchType.Ignored;
			}
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		ChoiceGroup choiceGroup = new ChoiceGroup(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, choiceGroup);
		AddXPathBindingInformation(element, solution, choiceGroup);
		return choiceGroup;
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new ChoiceGroupContainer(solution, element);
	}

	private static void AddXPathBindingInformation(XslElement element, Solution solution, ChoiceGroup control)
	{
		XslAttribute attribute = element.GetAttribute("ref", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			control.RefXPath = solution.XPathManager.CreateXPath(attribute.GetValue(), element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
		}
		ParsedXPath xPath = solution.XPathManager.CreateXPath(".", element.NamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsl, element.LogLocation);
		control.SnippetElement.SetBindingXPath(xPath, element.LogLocation);
	}

	private static void WriteEmptyGroup(XslToAspxVisitor visitor, AspxWriter writer, XslElement element)
	{
		writer.WriteStartElement(element.Name.Name, element.LogLocation);
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitChildInstructions(element);
		writer.WriteEndElement();
	}

	private static bool HasChildSection(XslElement element)
	{
		HasChildSectionVisitor hasChildSectionVisitor = new HasChildSectionVisitor();
		hasChildSectionVisitor.VisitElement(element);
		return hasChildSectionVisitor.FoundChildSection;
	}

	internal static bool AreVirtualCollectionsMultiplyBound(SnippetElement elem1, SnippetElement elem2)
	{
		ChoiceGroup choiceGroup = elem1.BaseControl as ChoiceGroup;
		ChoiceGroup choiceGroup2 = elem2.BaseControl as ChoiceGroup;
		if (choiceGroup != null && choiceGroup2 != null)
		{
			return object.Equals(choiceGroup.RefXPath, choiceGroup2.RefXPath);
		}
		return false;
	}

	internal override bool DescendantAlignBasedOnDirection()
	{
		return true;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		if (!HasChildSection(element))
		{
			WriteEmptyGroup(visitor, writer, element);
			return;
		}
		if (string.IsNullOrEmpty(element.LogLocation.ControlId))
		{
			element.LogLocation.ControlId = ControlManifest.ControlName;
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

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		if (!HasChildSection(element))
		{
			WriteEmptyGroup(visitor, writer, element);
			return;
		}
		if (string.IsNullOrEmpty(element.LogLocation.ControlId))
		{
			element.LogLocation.ControlId = ControlManifest.ControlName;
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
}
