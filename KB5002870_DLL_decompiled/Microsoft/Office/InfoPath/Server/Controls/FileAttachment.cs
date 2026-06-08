using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class FileAttachment : LeafControl
{
	private enum RenderMode
	{
		None,
		Normal,
		ReadOnly,
		Disabled
	}

	internal enum FileAttachmentTemplateMarker
	{
		ImageSpanStyle = 10,
		FileNameInformation,
		IconDivStyle,
		IconImageSrc,
		AriaInvalid,
		Style,
		BackgroundColor
	}

	private const string TemplateName = "FileAttachment_Template";

	private const string PrintTemplateName = "FileAttachment_PrintTemplate";

	internal static ControlManifest FileAttachmentControlManifest = ControlManifest.GetControlManifest("FileAttachment");

	private ControlField<string> _style;

	private ControlField<string> _backgroundColor;

	private ControlField<string> _border;

	internal override ControlManifest ControlManifest => FileAttachmentControlManifest;

	private string Style
	{
		get
		{
			return _style.Get();
		}
		set
		{
			_style.Set(value);
		}
	}

	private string BackgroundColor
	{
		get
		{
			return _backgroundColor.Get();
		}
		set
		{
			_backgroundColor.Set(value);
		}
	}

	internal FileAttachment(Solution solution, XslElement element)
		: base(solution, element)
	{
		_style = new ControlField<string>(2);
		_backgroundColor = new ControlField<string>();
		_border = new ControlField<string>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(Style);
		writer.WriteValue(BackgroundColor);
		writer.WriteEndArray();
	}

	protected override string GenerateValueForProcessing(ControlViewData controlViewData)
	{
		if (GetAttachmentInfo(controlViewData.SelectedValue, out var _, out var _, out var _))
		{
			return "FileData";
		}
		return string.Empty;
	}

	internal override ControlViewData GetControlViewData(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData controlViewData = base.GetControlViewData(context, renderContext);
		controlViewData.FormattedValue = (controlViewData.UnformattedValue = ((!string.IsNullOrEmpty(controlViewData.UnformattedValue)) ? GenerateValueForProcessing(controlViewData) : ""));
		return controlViewData;
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		RenderMode renderMode = RenderMode.None;
		bool value = false;
		int fileSize = 0;
		string value2 = string.Empty;
		bool value3 = true;
		Document document = renderContext as Document;
		string value4 = string.Empty;
		renderMode = ((!ReadOnly(renderContext)) ? RenderMode.Normal : RenderMode.ReadOnly);
		XPathNodeIterator xPathNodeIterator = context.Select(base.SnippetElement.BindingXPath.ExpressionClone);
		if (xPathNodeIterator != null && xPathNodeIterator.MoveNext() && GetAttachmentInfo(xPathNodeIterator.Current, out var fileSize2, out var fileName, out var fileId))
		{
			if (!EventFileAttachment.IsInvalidExtension(fileName, out var _))
			{
				DocumentChildState.StateInfo stateInfo = DocumentChildState.GetStateInfo(document, fileId.AsString());
				if (stateInfo != null)
				{
					Base64DataStorage.Base64DataItem item = document.Base64DataStorage.GetItem(fileId);
					value4 = StreamUtils.SerializeObjectsToString(delegate(EnhancedBinaryWriter binaryWriter)
					{
						binaryWriter.Write(item);
						binaryWriter.Write(stateInfo);
					});
					value3 = false;
					value = true;
					fileSize = fileSize2;
					value2 = fileName;
				}
			}
			else
			{
				renderMode = RenderMode.Disabled;
			}
		}
		writer.WriteStartArray();
		XmlToEdit.FileAttachmentAction fileAttachmentAction = XmlToEdit.FileAttachmentAction.None;
		if (base.SnippetElement.XmlToEdit.Length == 1)
		{
			fileAttachmentAction = base.SnippetElement.XmlToEdit[0].FileAttachmentActions;
		}
		bool value5 = renderMode != RenderMode.Disabled && (fileAttachmentAction & XmlToEdit.FileAttachmentAction.AllowDownload) == 0;
		writer.WriteValue(renderMode.ToString());
		writer.WriteValue(renderMode != RenderMode.Disabled && (fileAttachmentAction & XmlToEdit.FileAttachmentAction.AllowAttach) == 0 && !base.DisableEditing);
		writer.WriteValue(value5);
		writer.WriteValue(renderMode != RenderMode.Disabled && (fileAttachmentAction & XmlToEdit.FileAttachmentAction.AllowRemove) == 0 && !base.DisableEditing);
		writer.WriteValue(value);
		writer.WriteValue(value2);
		writer.WriteValue(GetFileSizeInformationText(fileSize));
		writer.WriteValue(value3);
		writer.WriteValue(value4);
		writer.WriteEndArray();
	}

	private static string GetFileSizeInformationText(int fileSize)
	{
		if (fileSize <= 0)
		{
			return string.Empty;
		}
		float num = fileSize;
		float num2 = fileSize;
		string empty = string.Empty;
		num2 = num / 1024f;
		if ((double)num2 > 1.0)
		{
			num = num2;
			num2 = num / 1024f;
			if ((double)num2 > 1.0)
			{
				num = num2;
				empty = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentFileInformationSizeUnitMB);
			}
			else
			{
				empty = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentFileInformationSizeUnitKB);
			}
		}
		else
		{
			empty = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentFileInformationSizeUnitByte);
		}
		return string.Format(CultureInfo.CurrentCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentFileSizeInformationFormat), new object[2] { num, empty });
	}

	internal static bool HasFileAttachmentData(XPathNavigator navigator)
	{
		XPathNodeIterator xPathNodeIterator = navigator.Select("node()[starts-with(text(), 'x0lGQ')]");
		return xPathNodeIterator.Count > 0;
	}

	internal static bool GetAttachmentInfo(XPathNavigator node, out int fileSize, out string fileName, out Base64SerializationId fileId)
	{
		InfoPathNodeMetadata infoPathNodeMetadata = ((!(node is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
		fileSize = 0;
		fileName = string.Empty;
		fileId = null;
		if (infoPathNodeMetadata != null && infoPathNodeMetadata.HasBase64DataId && infoPathNodeMetadata.TryGetAttachmentInfo(out fileSize, out fileName))
		{
			fileId = infoPathNodeMetadata.Base64DataId;
			return true;
		}
		return false;
	}

	internal static bool GetAttachmentInfoUncached(XPathNavigator node, BinaryWriter fileDataStream, out int fileSize, out string fileName)
	{
		string value = node.Value;
		if (string.IsNullOrEmpty(value))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		using Stream stream = new Base64Stream(value);
		return ReadInfoFromStream(fileDataStream, out fileSize, out fileName, stream);
	}

	internal static bool ReadInfoFromStream(BinaryWriter fileDataStream, out int fileSize, out string fileName, Stream stream)
	{
		try
		{
			using BinaryReader binaryReader = new BinaryReader(stream);
			if (ReadFileAttachmentHeader(binaryReader, out fileSize, out fileName))
			{
				if (fileDataStream != null)
				{
					StreamUtils.ReadToStream(binaryReader.BaseStream, fileDataStream.BaseStream, fileSize);
				}
				return true;
			}
		}
		catch (EndOfStreamException)
		{
			ULS.ShipAssertTag(1819962416u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected EndOfStream exception while reading file attachment");
		}
		catch (FormatException)
		{
			ULS.ShipAssertTag(1819962417u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected FormatException while reading file attachment");
		}
		catch (InvalidDataException)
		{
			ULS.ShipAssertTag(1819962418u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected InvalidDataException while reading file attachment");
		}
		fileSize = 0;
		fileName = string.Empty;
		return false;
	}

	internal override bool SetAttachment(byte[] fileBuffer, string fileName, XPathNavigator node)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write((byte)199);
				binaryWriter.Write((byte)73);
				binaryWriter.Write((byte)70);
				binaryWriter.Write((byte)65);
				binaryWriter.Write(20);
				binaryWriter.Write(1);
				binaryWriter.Write(0);
				binaryWriter.Write(fileBuffer.Length);
				binaryWriter.Write(fileName.Length + 1);
				binaryWriter.Write(Encoding.Unicode.GetBytes(fileName));
				binaryWriter.Write((byte)0);
				binaryWriter.Write((byte)0);
				binaryWriter.Write(fileBuffer, 0, fileBuffer.Length);
			}
			string value = Convert.ToBase64String(memoryStream.ToArray());
			node.SetValue(value);
		}
		return true;
	}

	internal static bool ReadFileAttachmentHeader(BinaryReader reader, out int fileSize, out string fileName)
	{
		int num = 0;
		fileSize = 0;
		fileName = string.Empty;
		int num2 = 0;
		bool result = true;
		try
		{
			int num3 = reader.ReadInt32();
			num2 += 4;
			if (num3 != 1095125447)
			{
				result = false;
			}
			else
			{
				num = reader.ReadInt32();
				num2 += 4;
				reader.ReadInt32();
				num2 += 4;
				reader.ReadInt32();
				num2 += 4;
				fileSize = reader.ReadInt32();
				num2 += 4;
				int num4 = reader.ReadInt32();
				int num5 = num - num2;
				if (num5 < 0)
				{
					return false;
				}
				for (int i = 0; i < num5; i++)
				{
					reader.ReadByte();
				}
				if (num4 > 1)
				{
					int count = (num4 - 1) * 2;
					byte[] bytes = reader.ReadBytes(count);
					reader.ReadInt16();
					fileName = Encoding.Unicode.GetString(bytes);
					fileName = Path.GetFileName(fileName);
				}
				else
				{
					result = false;
				}
			}
		}
		catch (ArgumentException)
		{
			ULS.ShipAssertTag(1819962419u, ULSCat.msoulscat_formservices_runtime, false, "Invalid file name in file attachment header");
			result = false;
		}
		catch (OverflowException)
		{
			ULS.ShipAssertTag(1819962420u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected OverflowException reading file attachment header");
			result = false;
		}
		return result;
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (!ConverterUtils.CompareXctName(element, "fileattachment"))
		{
			return ControlMatchType.Unmatched;
		}
		return ControlMatchType.Matched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		FileAttachment fileAttachment = new FileAttachment(solution, element);
		ConverterUtils.AddXPathBindingInformation(element, solution, fileAttachment);
		LeafControl.ProcessLeafControlProperties(element, fileAttachment);
		XslAttribute attribute = element.GetAttribute(HtmlAttribute.Style);
		if (attribute != null)
		{
			CssScanner scanner = new CssScanner(solution.ConverterLog, element.LogLocation, attribute.GetValue());
			CssStyle cssStyle = new CssStyle();
			cssStyle.Parse(scanner);
			Dictionary<string, string> declarations = cssStyle.Declarations;
			declarations.Remove("height");
			declarations.Remove("width");
			if (declarations.TryGetValue("background-color", out var value))
			{
				fileAttachment.BackgroundColor = "background-color:" + value;
				declarations.Remove("background-color");
			}
			if (!declarations.TryGetValue("color", out var _))
			{
				declarations.Add("color", "black");
			}
			cssStyle.Border = new Border();
			fileAttachment.Style = cssStyle.StyleToString();
		}
		ConverterUtils.ProcessConditionalFormatting(element, solution, fileAttachment, currentView);
		return fileAttachment;
	}

	internal override void RegisterPredownloadImages(PredownloadImages images, AspxInfoPathControl aspxControl)
	{
		images.AddImage(ServerFile.FileAttachment);
		images.AddImage(ServerFile.FileAttachmentA);
		base.RegisterPredownloadImages(images, aspxControl);
	}

	internal override bool HasBase64Data()
	{
		return true;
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
			variableName = "FileAttachment_Template";
			break;
		case TemplateType.Print:
			variableName = "FileAttachment_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		RenderControlTemplateLeafStartQuirks(htmlTemplateWriter, browser, templateType, HtmlElement.Span);
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("display:inline-block; text-decoration:none;cursor:default;font-size:0pt;text-align:");
		htmlTemplateWriter.WriteSpecialAttributeValue(101);
		htmlTemplateWriter.WriteAttributeValue(";");
		htmlTemplateWriter.WriteEndAttribute();
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.AriaInvalid, 14);
		RenderControlTemplateAttributesQuirks(htmlTemplateWriter, browser, templateType);
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.Table);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellspacing, "0px");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellpadding, "0px");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("font-family:Tahoma;font-size:8pt;");
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteAttributeValue(";display:inline-block;margin:0px;padding:0px;border:0 none");
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
		htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding:5px;");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 12);
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 10);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Src, 13);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding:5px;");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		if (browser.Type == BrowserType.Netscape)
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
			htmlTemplateWriter.WriteSpecialAttributeValue(15);
			htmlTemplateWriter.WriteAttributeValue(";margin:0px;padding:0px;border:0 none;");
			htmlTemplateWriter.WriteEndAttribute();
		}
		htmlTemplateWriter.WriteSpecialElementValue(11, HtmlEncodingType.NoEncoding);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: true);
		RenderControlTemplateLeafEnd(htmlTemplateWriter);
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		if (browser.Type == BrowserType.None)
		{
			XslAttribute attribute = element.GetAttribute("class");
			if (attribute != null)
			{
				element.Attributes.Remove(attribute);
			}
			FileAttachment fileAttachment = control as FileAttachment;
			if (fileAttachment.Style != null)
			{
				CssStyle cssStyle = new CssStyle();
				CssScanner scanner = new CssScanner(solution.ConverterLog, element.LogLocation, fileAttachment.Style);
				cssStyle.Parse(scanner);
				if (cssStyle.Declarations.TryGetValue("font-size", out var value))
				{
					cssStyle.Declarations.Remove("font-size");
					cssStyle.Declarations.Add("font-size", CssBoxModelUtils.ConvertRelativeFontSizeUnit(value));
					fileAttachment.Style = cssStyle.StyleToString();
				}
			}
			XslAttribute attribute2 = element.GetAttribute("style");
			if (attribute2 != null)
			{
				CssScanner scanner2 = new CssScanner(solution.ConverterLog, element.LogLocation, attribute2.GetValue());
				CssStyle cssStyle2 = new CssStyle();
				cssStyle2.Parse(scanner2);
				Border border = cssStyle2.Border;
				if (!border.Width.LeftInitialized)
				{
					cssStyle2.Declarations.Add("border-left", "#dcdcdc 1px solid");
				}
				if (!border.Width.RightInitialized)
				{
					cssStyle2.Declarations.Add("border-right", "#dcdcdc 1px solid");
				}
				if (!border.Width.TopInitialized)
				{
					cssStyle2.Declarations.Add("border-top", "#dcdcdc 1px solid");
				}
				if (!border.Width.BottomInitialized)
				{
					cssStyle2.Declarations.Add("border-bottom", "#dcdcdc 1px solid");
				}
				if (cssStyle2.Declarations.ContainsKey("height"))
				{
					cssStyle2.Declarations.Remove("height");
				}
				if (cssStyle2.Declarations.ContainsKey("width"))
				{
					cssStyle2.Declarations.Remove("width");
				}
				attribute2.SetValue(cssStyle2.StyleToString());
			}
		}
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override bool RequiresWrappingSpanQuirks(Browser browser)
	{
		return true;
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "FileAttachment_Template";
			break;
		case TemplateType.Print:
			variableName = "FileAttachment_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		RenderControlTemplateLeafStartStandards(htmlTemplateWriter, templateType, HtmlElement.Span);
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
		}
		else
		{
			htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		}
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("display:inline-block; text-decoration:none; cursor:default;font-size:0pt;text-align:");
		htmlTemplateWriter.WriteSpecialAttributeValue(101);
		htmlTemplateWriter.WriteAttributeValue(";");
		htmlTemplateWriter.WriteSpecialAttributeValue(16);
		htmlTemplateWriter.WriteAttributeValue(";");
		htmlTemplateWriter.WriteEndAttribute();
		HtmlTemplateWriterUtilities.WriteConditionalAttribute(htmlTemplateWriter, HtmlAttribute.AriaInvalid, 14);
		RenderControlTemplateAttributesStandards(htmlTemplateWriter, templateType);
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		htmlTemplateWriter.WriteStartElement(HtmlElement.Table);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellspacing, "0px");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Cellpadding, "0px");
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Role, "button");
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteAttributeValue("font-family:Tahoma;font-size:8pt;");
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteAttributeValue(";display:inline-block;margin:0px;padding:0px;border:0 none");
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartElement(HtmlElement.TR);
		htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding:5px;");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 12);
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Style, 10);
		HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Src, 13);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteStartElement(HtmlElement.TD);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "padding:5px;");
		htmlTemplateWriter.WriteStartElement(HtmlElement.Span);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteSpecialAttributeValue(15);
		htmlTemplateWriter.WriteAttributeValue(";margin:0px;padding:0px;border:0 none;");
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteSpecialElementValue(11, HtmlEncodingType.NoEncoding);
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		LeafControl.WriteVisuals(htmlTemplateWriter, "Asterisk", SetDisplayInlineBlockSpan: true);
		RenderControlTemplateLeafEnd(htmlTemplateWriter);
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
		AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
		aspxInfoPathControl.RegisterControl(browser, control);
		XslAttribute attribute = element.GetAttribute("class");
		if (attribute != null)
		{
			element.Attributes.Remove(attribute);
		}
		ConverterUtils.AddStyleInformation(element, writer);
		visitor.VisitAttributes(element.Attributes);
		writer.WriteInfoPathEndControl();
	}

	internal override bool RequiresWrappingSpanStandards()
	{
		return true;
	}
}
