using System.Globalization;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class DatePickerButton : LeafControl
{
	private const string TemplateName = "DatePickerButton_Template";

	private const string PrintTemplateName = "DatePickerButton_PrintTemplate";

	internal static ControlManifest DatePickerButtonControlManifest = ControlManifest.GetControlManifest("DatePickerButton");

	internal override ControlManifest ControlManifest => DatePickerButtonControlManifest;

	internal DatePickerButton(Solution solution, XslElement element)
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

	internal void PropagetPropertiesFromDatePicker(XslElement datePickerButtonElement, XslElement datePickerFormattingElement)
	{
		XslElement xslElement = FindElementForFormatting(datePickerButtonElement);
		XslAttribute attribute = datePickerFormattingElement.GetAttribute(HtmlAttribute.Tabindex);
		if (xslElement != null)
		{
			int result;
			if (attribute == null)
			{
				base.TabIndex = null;
			}
			else if (int.TryParse(attribute.GetValue(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				base.TabIndex = result;
			}
			else
			{
				base.TabIndex = null;
			}
		}
	}

	protected override void RenderClientSnippetDataInformation(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		DatePickerButton datePickerButton = new DatePickerButton(solution, element);
		LeafControl.ProcessLeafControlProperties(element, datePickerButton);
		return datePickerButton;
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		images.AddImage(ServerFile.DatepickerImage);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	protected override void RenderClientSnippetContentQuirks(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		if (base.TabIndex.HasValue)
		{
			writer.WriteValue(base.TabIndex.Value);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "DatePickerButton_Template";
			break;
		case TemplateType.Print:
			variableName = "DatePickerButton_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		if (templateType != TemplateType.Print && browser.RootBrowserType == BrowserType.IE)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "white-space:nowrap;border:0px;padding:0px 0px 0px 0px;margin:0px 0px 0px 0px;");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.DatepickerImage, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "white-space:nowrap;border:0px;padding:0px 0px 0px 0px;margin:0px 0px 0px 0px;");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		writer.WriteInfoPathEndControl();
	}

	protected override void RenderClientSnippetContentStandards(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		if (base.TabIndex.HasValue)
		{
			writer.WriteValue(base.TabIndex.Value);
		}
		else
		{
			writer.WriteLiteralValue(ScriptWriter.Literal.Null);
		}
		writer.WriteEndArray();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "DatePickerButton_Template";
			break;
		case TemplateType.Print:
			variableName = "DatePickerButton_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "white-space:nowrap;border:0px;padding:0px 0px 0px 0px;margin:0px 0px 0px 0px;");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteAttributeValue(UrlManager.GetFilePath(ServerFile.DatepickerImage, includeLayouts: false));
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "white-space:nowrap;border:0px;padding:0px 0px 0px 0px;margin:0px 0px 0px 0px;vertical-align:middle;");
			htmlTemplateWriter.WriteBreak();
			htmlTemplateWriter.WriteEndElement();
			htmlTemplateWriter.WriteEndElement();
		}
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		writer.WriteInfoPathEndControl();
	}
}
