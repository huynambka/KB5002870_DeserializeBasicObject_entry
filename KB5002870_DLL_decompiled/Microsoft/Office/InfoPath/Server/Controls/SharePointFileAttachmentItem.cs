using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class SharePointFileAttachmentItem : LeafControl
{
	private const string TemplateName = "SharePointFileAttachmentItem_Template";

	private const string PrintTemplateName = "SharePointFileAttachmentItemPrint_Template";

	internal static ControlManifest SharePointFileAttachmentItemManifest = ControlManifest.GetControlManifest("SharePointFileAttachmentItem");

	internal override ControlManifest ControlManifest => SharePointFileAttachmentItemManifest;

	internal SharePointFileAttachmentItem(Solution solution, XslElement element)
		: base(solution, element)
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

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "SharePointAttachItem") && base.Solution.Information.MinimalClientToOpen >= ClientVersion.InfoPath14)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		SharePointFileAttachmentItem sharePointFileAttachmentItem = new SharePointFileAttachmentItem(solution, element);
		if (element.ChildInstructions.Count > 0)
		{
			XslElement xslElement = (XslElement)element.ChildInstructions[0];
			if (xslElement != null)
			{
				ConverterUtils.AddXPathBindingInformation(xslElement, solution, sharePointFileAttachmentItem);
			}
		}
		XslAttribute attribute = element.GetAttribute("disableEditing", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			element.Attributes.Remove(attribute);
		}
		LeafControl.ProcessLeafControlProperties(element, sharePointFileAttachmentItem);
		return sharePointFileAttachmentItem;
	}

	protected override XslAttribute GetTabIndexAttribute(XslElement formattingElement)
	{
		if (formattingElement != null && formattingElement.ChildInstructions.Count > 0 && formattingElement.ChildInstructions[0] is XslElement xslElement)
		{
			return xslElement.GetAttribute(HtmlAttribute.Tabindex);
		}
		return null;
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		string value = context.Value;
		string fileName = Path.GetFileName(value);
		writer.WriteStartArray();
		writer.WriteValue(fileName);
		InfoPathNodeMetadata infoPathNodeMetadata = ((!(context is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
		bool flag = false;
		if (infoPathNodeMetadata != null)
		{
			flag = infoPathNodeMetadata.SPFileAttachmentIsServerUrl;
		}
		if (flag)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<a href=");
			stringBuilder.Append("\"" + HttpEncodingUtility.UrlPathEncode(value) + "\"");
			stringBuilder.Append(" target=\"_blank\"");
			stringBuilder.Append(">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(fileName));
			stringBuilder.Append("</a>");
			writer.WriteValue(stringBuilder.ToString());
		}
		else
		{
			writer.WriteValue(value);
		}
		writer.WriteValue(flag);
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "SharePointFileAttachmentItem_Template";
			break;
		case TemplateType.Print:
			variableName = "SharePointFileAttachmentItemPrint_Template";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "margin:0px; width: 100%; display:inline-block;");
		if (templateType == TemplateType.Editing)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:none; border:none;");
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 12);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Alt, 11);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "cursor: hand;border:none;vertical-align:middle;margin-right:1px;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.FileAttachmentDelete, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteSpecialElementValue(10, HtmlEncodingType.NoEncoding);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesQuirks(Browser browser, AspxControlCssClasses controlClasses)
	{
		base.FixupStylesQuirks(browser, controlClasses);
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			CssStyle style = item.Style;
			if (style.Declarations.ContainsKey("height"))
			{
				style.Declarations.Remove("height");
			}
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "SharePointFileAttachmentItem_Template";
			break;
		case TemplateType.Print:
			variableName = "SharePointFileAttachmentItemPrint_Template";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "margin:0px; width: 100%; display:inline-block;");
		if (templateType == TemplateType.Editing)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "text-decoration:none; border:none;");
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Title, 12);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Alt, 11);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "cursor: hand;border:none;vertical-align:middle;margin-right:1px;");
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteSpecialAttributeValue(105);
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.FileAttachmentDelete, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteSpecialElementValue(10, HtmlEncodingType.NoEncoding);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathEndControl();
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		base.FixupStylesStandards(browser, controlClasses);
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		foreach (RuleSet item in list)
		{
			CssStyle style = item.Style;
			if (style.Declarations.ContainsKey("height"))
			{
				style.Declarations.Remove("height");
			}
		}
	}
}
