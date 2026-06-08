using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class InlineImage : LeafControl
{
	private const string SimpleTemplateName = "InlineImage_Template";

	internal static ControlManifest InlineImageControlManifest = ControlManifest.GetControlManifest("InlineImage");

	private ControlField<string> _imageName;

	private ControlField<string> _altText;

	internal override ControlManifest ControlManifest => InlineImageControlManifest;

	internal string ImageName
	{
		get
		{
			return _imageName.Get();
		}
		private set
		{
			_imageName.Set(value);
		}
	}

	private string AltText
	{
		get
		{
			return _altText.Get();
		}
		set
		{
			_altText.Set(value);
		}
	}

	internal InlineImage(Solution solution, XslElement element)
		: base(solution, element)
	{
		_imageName = new ControlField<string>();
		_altText = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_imageName.Serialize());
		writer.WriteStringOrNull(_altText.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_imageName.Deserialize(reader.ReadStringOrNull());
		_altText.Deserialize(reader.ReadStringOrNull());
	}

	protected override void RenderClientSnippetDataInformationContent(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(ImageName);
		writer.WriteValue(AltText);
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (element.IsHtmlControl("img"))
		{
			XslAttribute attribute = element.GetAttribute("xctname", "http://schemas.microsoft.com/office/infopath/2003");
			if (attribute == null)
			{
				return ControlMatchType.Matched;
			}
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		InlineImage inlineImage = new InlineImage(solution, element);
		XslAttribute attribute = element.GetAttribute(HtmlAttribute.Src);
		if (attribute == null)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterImageNoSource, ConverterLogLocation.Create(element));
		}
		string value = attribute.GetValue();
		if (CheckImageSafety(value, solution, currentView, ConverterLogLocation.Create(element)))
		{
			LeafControl.ProcessLeafControlProperties(element, inlineImage);
			inlineImage.ImageName = value;
		}
		else
		{
			inlineImage.ImageName = string.Empty;
		}
		XslAttribute attribute2 = element.GetAttribute("alt");
		if (attribute2 != null)
		{
			inlineImage.AltText = attribute2.GetValue();
		}
		else
		{
			attribute2 = element.GetAttribute("title");
			if (attribute2 != null)
			{
				inlineImage.AltText = attribute2.GetValue();
			}
			else
			{
				inlineImage.AltText = string.Empty;
			}
		}
		return inlineImage;
	}

	internal static bool CheckImageSafety(string imageName, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, ConverterLogLocation converterLogLocation)
	{
		if (string.IsNullOrEmpty(imageName))
		{
			return true;
		}
		Files files = solution.Files;
		if (!files.ContainsKey(imageName))
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterImageNonLocalSource, converterLogLocation, currentView.Name, imageName);
			return false;
		}
		if (!FormsServiceHelper.AllowedResourceFileExtensions.ContainsKey(files[imageName].Extension))
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterImageUnsupportedType, converterLogLocation);
			return false;
		}
		return true;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = "InlineImage_Template";
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
				RenderControlTemplateAttributesQuirks(htmlTemplateWriter, browser, templateType);
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
				htmlTemplateWriter.WriteSpecialAttributeValue(10);
				htmlTemplateWriter.WriteEndAttribute();
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Alt);
				htmlTemplateWriter.WriteSpecialAttributeValue(11);
				htmlTemplateWriter.WriteEndAttribute();
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathEndControl();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = "InlineImage_Template";
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using (ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName))
			{
				HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
				htmlTemplateWriter.WriteStartTemplate();
				htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
				RenderControlTemplateAttributesStandards(htmlTemplateWriter, templateType);
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
				htmlTemplateWriter.WriteSpecialAttributeValue(10);
				htmlTemplateWriter.WriteEndAttribute();
				htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Alt);
				htmlTemplateWriter.WriteSpecialAttributeValue(11);
				htmlTemplateWriter.WriteEndAttribute();
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndTemplate();
			}
		}
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		ConverterUtils.AddStyleInformation(element, writer);
		writer.WriteInfoPathEndControl();
	}
}
