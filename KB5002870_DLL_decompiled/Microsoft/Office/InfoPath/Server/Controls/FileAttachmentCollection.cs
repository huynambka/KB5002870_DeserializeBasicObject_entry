using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class FileAttachmentCollection : CollectionControl
{
	private const string TemplateName = "FileAttachmentCollection_Template";

	internal static ControlManifest FileAttachmentCollectionManifest = ControlManifest.GetControlManifest("FileAttachmentCollection");

	private Solution _solution;

	internal override ControlManifest ControlManifest => FileAttachmentCollectionManifest;

	internal override bool MapControl => false;

	internal FileAttachmentCollection(Solution solution, XslElement element)
		: base(solution, element, "FileAttachmentCollection_Template")
	{
		_solution = solution;
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
	}

	internal override bool GetIsWrappingHtmlElementBlock()
	{
		return false;
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new FileAttachmentContainerControl(solution, element);
	}

	internal override ControlViewData GetControlViewData(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData controlViewData = base.GetControlViewData(context, renderContext);
		controlViewData.UnformattedValue = "";
		controlViewData.FormattedValue = "";
		return controlViewData;
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "fileattachmentcollection"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override int CalculateConditionalFormattings(XPathNavigator context, IRenderContext renderContext)
	{
		return -1;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		FileAttachmentCollection fileAttachmentCollection = new FileAttachmentCollection(solution, element);
		CollectionControl.ParseCollectionControlAttributes(element, fileAttachmentCollection);
		ConverterUtils.AddXPathBindingInformation(element, solution, fileAttachmentCollection);
		ConverterUtils.ProcessConditionalFormatting(element, solution, fileAttachmentCollection, currentView);
		return fileAttachmentCollection;
	}

	internal override EditingMenuItem[] RenderControlSpecificMenuScript(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, ViewScriptVariableDispenser viewScriptVariableDispenser)
	{
		string text = viewScriptVariableDispenser.CreateVariable();
		XmlToEdit xmlToEdit = new XmlToEdit(text, XmlToEdit.ComponentType.Collection, _solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self), "", "");
		XmlToEdit[] xmlToEdit2 = new XmlToEdit[1] { xmlToEdit };
		base.SnippetElement.XmlToEdit = xmlToEdit2;
		if (!view.Editing.XmlToEditItems.ContainsKey(text))
		{
			view.Editing.XmlToEditItems.Add(text, xmlToEdit);
		}
		return new EditingMenuItem[3]
		{
			CreateEditingMenuItem("xFileAttachment::attach", text, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentWidgetAttach)),
			CreateEditingMenuItem("xFileAttachment::download", text, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentWidgetDownload)),
			CreateEditingMenuItem("xFileAttachment::remove", text, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentWidgetRemove))
		};
	}

	private static EditingMenuItem CreateEditingMenuItem(string xafAction, string xmlToEditName, string menuCaption)
	{
		return new EditingMenuItem(xafAction, xmlToEditName, menuCaption, "immediate");
	}

	internal override bool ExplicitlyAddXmlToEdits()
	{
		return true;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl mobileControl, int appliedConditionalFormatting)
	{
		return false;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslAttribute attribute = element.GetAttribute("style");
		writer.WriteAttributeString("style", "padding:0px;font-size:0pt;");
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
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
		CollectionControl.VerifyCollectionControlXslAttributes(element, solution);
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslAttribute attribute = element.GetAttribute("style");
		writer.WriteAttributeString("style", "padding:0px;");
		attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			writer.WriteAttributeString("class", attribute.GetValue());
		}
		writer.WriteInfoPathStartControl("ItemTemplate", element.LogLocation);
		HookupContainerControlStandards((AspxInfoPathControl)writer.CurrentControl, browser, (CollectionControl)control);
		writer.WriteStartElement(element.Name.Name, element.LogLocation);
		visitor.VisitChildInstructions(element);
		writer.WriteEndElement();
		writer.WriteInfoPathEndControl();
		writer.WriteInfoPathEndControl();
	}
}
