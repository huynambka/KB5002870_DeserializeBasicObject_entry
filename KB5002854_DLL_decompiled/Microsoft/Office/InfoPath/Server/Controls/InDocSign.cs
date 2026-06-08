using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class InDocSign : LeafControl
{
	private static class NativeMethods
	{
		private const string _nativeDll = "normaliz.dll";

		[DllImport("normaliz.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int IdnToUnicode(uint flags, string strAsciiChars, int cchAsciiChar, StringBuilder strUnicodeChars, int cchUnicodeChar);
	}

	private const string InDocSignIdHtmlAttributeName = "InDocSignId";

	private const string SignTemplateName = "InDocSign_Template_Sign";

	private const string SignPrintTemplateName = "InDocSign_PrintTemplate_Sign";

	private const string VerifyTemplateName = "InDocSign_Template_Verify";

	private const string VerifyPrintTemplateName = "InDocSign_PrintTemplate_Verify";

	internal static ControlManifest InDocSignControlManifest = ControlManifest.GetControlManifest("InDocSign");

	private ControlField<string> _dataDefinitionName;

	private ControlField<string> _text;

	private ControlField<string> _serverMajorVersion;

	private ControlField<string> _currentViewName;

	private bool _isSigned;

	private ControlField<bool> _showSignatures;

	internal readonly string ActiveXControlVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString().Replace(".", ",");

	internal override ControlManifest ControlManifest => InDocSignControlManifest;

	private string SignedDataBlock
	{
		get
		{
			return _dataDefinitionName.Get();
		}
		set
		{
			_dataDefinitionName.Set(value);
		}
	}

	private string Text
	{
		get
		{
			return _text.Get();
		}
		set
		{
			_text.Set(value);
		}
	}

	private string CurrentViewName
	{
		get
		{
			return _currentViewName.Get();
		}
		set
		{
			_currentViewName.Set(value);
		}
	}

	private bool ShowSignatures
	{
		get
		{
			return _showSignatures.Get();
		}
		set
		{
			_showSignatures.Set(value);
		}
	}

	private string ServerVersion
	{
		get
		{
			return _serverMajorVersion.Get();
		}
		set
		{
			_serverMajorVersion.Set(value);
		}
	}

	private bool IsSigned
	{
		get
		{
			return _isSigned;
		}
		set
		{
			_isSigned = value;
		}
	}

	internal InDocSign(Solution solution, XslElement element)
		: base(solution, element)
	{
		_dataDefinitionName = new ControlField<string>();
		_text = new ControlField<string>();
		_serverMajorVersion = new ControlField<string>();
		_currentViewName = new ControlField<string>();
		_showSignatures = new ControlField<bool>();
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_dataDefinitionName.Serialize());
		writer.WriteStringOrNull(_text.Serialize());
		writer.WriteStringOrNull(_serverMajorVersion.Serialize());
		writer.WriteStringOrNull(_currentViewName.Serialize());
		writer.Write(_isSigned);
		writer.Write(_showSignatures.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		_dataDefinitionName.Deserialize(reader.ReadStringOrNull());
		_text.Deserialize(reader.ReadStringOrNull());
		_serverMajorVersion.Deserialize(reader.ReadStringOrNull());
		_currentViewName.Deserialize(reader.ReadStringOrNull());
		_isSigned = reader.ReadBoolean();
		_showSignatures.Deserialize(reader.ReadBoolean());
	}

	protected override void RenderClientSnippetDataInformationContent(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteEndArray();
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(SignedDataBlock);
		SignedDataDefinition signedDataDefinition = base.Solution.SignatureDefinitions[SignedDataBlock];
		writer.WriteValue(signedDataDefinition.Message);
		writer.WriteValue(CurrentViewName);
		writer.WriteValue(Text);
		writer.WriteValue(base.Solution.TemplateFingerprint);
		writer.WriteValue(ServerVersion);
		string text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.LocalizedLayoutsSubfolderName);
		if (text == "1033")
		{
			writer.WriteValue(string.Empty);
		}
		else
		{
			writer.WriteValue("/" + text);
		}
		writer.WriteValue(ActiveXControlVersion);
		writer.WriteEndArray();
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		List<Signature> list = null;
		SignedDataDefinition signedDataDefinition = base.Solution.SignatureDefinitions[SignedDataBlock];
		list = renderContext.GetSignatures(signedDataDefinition.Name);
		IsSigned = ((list != null && list.Count > 0) ? true : false);
		writer.WriteStartArray();
		writer.WriteValue(IsSigned ? "1" : "0");
		if (IsSigned)
		{
			string value = string.Empty;
			bool flag = false;
			foreach (Signature item in list)
			{
				if (item.Status != SignatureStatus.Valid)
				{
					flag = true;
					break;
				}
			}
			writer.WriteValue(signedDataDefinition.CanAddSignature(list) ? "1" : "0");
			writer.WriteValue(flag ? "1" : "0");
			if (ShowSignatures)
			{
				value = BuildSignatureListHtml(list, renderContext);
			}
			writer.WriteValue(value);
		}
		else
		{
			writer.WriteValue("1");
		}
		writer.WriteEndArray();
	}

	protected override void RenderMobileClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, string currentViewPosition, ControlViewData controlViewData, MobileXmlFormView hostingForm, MobileControl control, int appliedConditionalFormatting)
	{
	}

	protected override bool ReadOnly(IRenderContext renderContext)
	{
		return false;
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (element.GetAttribute("SignatureBlock", "http://schemas.microsoft.com/office/infopath/2003") != null)
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		InDocSign inDocSign = new InDocSign(solution, element);
		XslAttribute attribute = element.GetAttribute("disableEditing", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			element.Attributes.Remove("disableEditing", "http://schemas.microsoft.com/office/infopath/2003");
		}
		LeafControl.ProcessLeafControlProperties(element, inDocSign);
		XslAttribute attribute2 = element.GetAttribute("SignatureBlock", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute2 != null)
		{
			inDocSign.SignedDataBlock = attribute2.GetValue();
		}
		if (GetControlParamsFromXsl(element, out var textValue, out var showSignatures))
		{
			inDocSign.Text = textValue;
			inDocSign.ShowSignatures = showSignatures;
		}
		else
		{
			inDocSign.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DefaultInDocSignText);
		}
		inDocSign.ServerVersion = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { FormServer.GetVersion().Major });
		inDocSign.CurrentViewName = currentView.Name;
		return inDocSign;
	}

	private string BuildSignatureListHtml(List<Signature> groupSignatures, IRenderContext renderContext)
	{
		int num = 0;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Align, (renderContext.CurrentView.ViewControl.Direction == Direction.LTR) ? "left" : "right");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tbody);
		foreach (Signature groupSignature in groupSignatures)
		{
			bool flag = false;
			Signature.GetSignatureDisplayData(groupSignature, details: false, out var imageUrl, out var imageAltText, out var displayMessage);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			if (base.Solution.SignatureDefinitions[SignedDataBlock].Mode == SignedDataDefinition.SignatureMode.CounterSign)
			{
				flag = true;
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, (renderContext.CurrentView.ViewControl.Direction == Direction.LTR) ? string.Format(CultureInfo.InvariantCulture, "padding-left: {0}px", new object[1] { num * 12 }) : string.Format(CultureInfo.InvariantCulture, "padding-right: {0}px", new object[1] { num * 12 }));
			}
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			if (renderContext.TemplateType != TemplateType.Print)
			{
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, (renderContext.CurrentView.ViewControl.Direction == Direction.LTR) ? "font-size: 7.5pt; font-family:verdana; width: 100%; text-align: left; padding: 2px;" : "font-size: 7.5pt; font-family:verdana; width: 100%; text-align: right; padding: 2px;");
			}
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tbody);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "15px");
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Rowspan, "2");
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "margin-right: 2px");
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Alt, HttpEncodingUtility.HtmlAttributeEncode(imageAltText));
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Src, imageUrl);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Img);
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
			if (groupSignature.Status != SignatureStatus.Valid)
			{
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "color: red;");
			}
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.B);
			htmlTextWriter.Write(SPHttpUtility.HtmlEncode(displayMessage));
			htmlTextWriter.RenderEndTag();
			if (renderContext.TemplateType != TemplateType.Print)
			{
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "width: 20pt; display: inline-block;");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
				htmlTextWriter.RenderEndTag();
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "StandardAnchor");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Href, "#");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.A);
				htmlTextWriter.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ViewDetailsButton));
				htmlTextWriter.RenderEndTag();
				htmlTextWriter.RenderEndTag();
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "width: 10pt; cursor: default; display: inline-block;");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
				htmlTextWriter.RenderEndTag();
			}
			bool flag2 = !flag || (flag && num == groupSignatures.Count - 1);
			string filePath;
			if (flag2)
			{
				htmlTextWriter.AddAttribute("canremovesignature", "true");
				filePath = UrlManager.GetFilePath(ServerFile.SignatureDeleteActiveImage);
			}
			else
			{
				htmlTextWriter.AddAttribute("canremovesignature", "false");
				filePath = UrlManager.GetFilePath(ServerFile.SignatureDeleteInactiveImage);
			}
			if (renderContext.TemplateType != TemplateType.Print)
			{
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "StandardAnchor");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Span);
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Href, "#");
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, flag2 ? "display: inline;" : "display: inline;color: gray;");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.A);
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Src, filePath);
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Alt, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureRemoveAltText));
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "border-style:none;");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Img);
				htmlTextWriter.RenderEndTag();
				htmlTextWriter.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RemoveButton));
				htmlTextWriter.RenderEndTag();
				htmlTextWriter.RenderEndTag();
			}
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "cursor: default;");
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			if (groupSignature.Status == SignatureStatus.Valid)
			{
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				htmlTextWriter.Write(Signature.FormatXmlSignatureDateTime(groupSignature.SignedDate));
				htmlTextWriter.RenderEndTag();
			}
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			num++;
		}
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Flush();
		return stringWriter.ToString();
	}

	private static bool GetControlParamsFromXsl(XslElement element, out string textValue, out bool showSignatures)
	{
		bool result = false;
		textValue = string.Empty;
		showSignatures = false;
		if (element.ChildInstructions.Count > 0 && element.ChildInstructions[0].InstructionType == XslInstructionType.If)
		{
			XslInstruction xslInstruction = element.ChildInstructions[0];
			if (xslInstruction.ChildInstructions.Count > 0 && xslInstruction.ChildInstructions[0].InstructionType == XslInstructionType.If)
			{
				if (xslInstruction.ChildInstructions.Count > 1 && xslInstruction.ChildInstructions[1].InstructionType == XslInstructionType.ForEach)
				{
					showSignatures = true;
				}
				xslInstruction = xslInstruction.ChildInstructions[0];
				if (xslInstruction.ChildInstructions[0] is XslLiteralElement xslLiteralElement)
				{
					XslInstruction xslInstruction2 = xslLiteralElement.ChildInstructions[0];
					XslInstruction xslInstruction3 = xslInstruction2.ChildInstructions[0].ChildInstructions[0];
					XslLiteralElement xslLiteralElement2 = xslInstruction3.ChildInstructions[1] as XslLiteralElement;
					textValue = xslLiteralElement2.GetValue();
					result = true;
				}
			}
		}
		return result;
	}

	internal static string GetUnicodeIdnDomain(Document currentDocument)
	{
		string result = string.Empty;
		Uri uri = new Uri(currentDocument.WebUrl);
		int num = NativeMethods.IdnToUnicode(0u, uri.Host, uri.Host.Length, null, 0);
		if (num > 0)
		{
			StringBuilder stringBuilder = new StringBuilder(num);
			NativeMethods.IdnToUnicode(0u, uri.Host, uri.Host.Length, stringBuilder, stringBuilder.Capacity);
			result = stringBuilder.ToString(0, num);
		}
		return result;
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		string variableName2 = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "InDocSign_Template_Verify";
			variableName2 = "InDocSign_Template_Sign";
			break;
		case TemplateType.Print:
			variableName = "InDocSign_PrintTemplate_Verify";
			variableName2 = "InDocSign_PrintTemplate_Sign";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			RenderControlTemplateLeafStartQuirks(htmlTemplateWriter, browser, templateType);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			}
			RenderControlTemplateAttributesQuirks(htmlTemplateWriter, browser, templateType);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Lcid, 19);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Fingerprint, 17);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ServerVersion, 18);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ControlVersion, 20);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.SignedDataBlock, 10);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.CurrentViewName, 12);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.VerifyMessage, 11);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Signed, 14);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.CanAddSignature, 15);
			if (templateType != TemplateType.Print)
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Class, "StandardAnchor");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "font-size: 7.5pt; font-family:verdana; text-align: left; padding: 2px; cursor: pointer; cursor: hand; display: none");
				htmlTemplateWriter.WriteStartElement(HtmlElement.A);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
				htmlTemplateWriter.WriteSpecialElementValue(13);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndElement();
			}
			htmlTemplateWriter.WriteSpecialElementValue(16, HtmlEncodingType.NoEncoding);
			htmlTemplateWriter.WriteEndElement();
			RenderControlTemplateLeafEnd(htmlTemplateWriter);
			htmlTemplateWriter.WriteEndTemplate();
		}
		if (scriptRepository.ContainsKnownVariable(variableName2))
		{
			return;
		}
		using ScriptWriter scriptWriter2 = scriptRepository.RegisterKnownVariable(variableName2);
		HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
		htmlTemplateWriter2.WriteStartTemplate();
		if (templateType != TemplateType.Print)
		{
			RenderControlTemplateLeafStartQuirks(htmlTemplateWriter2, browser, templateType);
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Div);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter2, ControlManifest);
			RenderControlTemplateAttributesQuirks(htmlTemplateWriter2, browser, templateType);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Lcid, 19);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Fingerprint, 17);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ServerVersion, 18);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ControlVersion, 20);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.SignedDataBlock, 10);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.CurrentViewName, 12);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.VerifyMessage, 11);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Signed, 14);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.CanAddSignature, 15);
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Style, "font-size: 7.5pt; font-family:verdana; width: 100%; text-align: left; padding: 2px; cursor: pointer; cursor: hand;");
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Class, "StandardAnchor");
			htmlTemplateWriter2.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter2.WriteSpecialElementValue(13);
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndElement();
			RenderControlTemplateLeafEnd(htmlTemplateWriter2);
		}
		htmlTemplateWriter2.WriteEndTemplate();
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		if (solution.SignatureDefinitions.Count > 0)
		{
			writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
			AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
			aspxInfoPathControl.RegisterControl(browser, control);
			ConverterUtils.AddStyleInformation(element, writer);
			writer.WriteInfoPathEndControl();
		}
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		string variableName2 = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "InDocSign_Template_Verify";
			variableName2 = "InDocSign_Template_Sign";
			break;
		case TemplateType.Print:
			variableName = "InDocSign_PrintTemplate_Verify";
			variableName2 = "InDocSign_PrintTemplate_Sign";
			break;
		}
		if (!scriptRepository.ContainsKnownVariable(variableName))
		{
			using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
			HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
			htmlTemplateWriter.WriteStartTemplate();
			RenderControlTemplateLeafStartStandards(htmlTemplateWriter, templateType);
			htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
			if (templateType != TemplateType.Print)
			{
				HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
			}
			RenderControlTemplateAttributesStandards(htmlTemplateWriter, templateType);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Lcid, 19);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Fingerprint, 17);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ServerVersion, 18);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.ControlVersion, 20);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.SignedDataBlock, 10);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.CurrentViewName, 12);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.VerifyMessage, 11);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.Signed, 14);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter, HtmlAttribute.CanAddSignature, 15);
			if (templateType != TemplateType.Print)
			{
				htmlTemplateWriter.WriteStartElement(HtmlElement.Div);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Class, "StandardAnchor");
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Style, "font-size: 7.5pt; font-family:verdana; text-align: left; padding: 2px; cursor: pointer; cursor: hand; display: none");
				htmlTemplateWriter.WriteStartElement(HtmlElement.A);
				htmlTemplateWriter.WriteAttribute(HtmlAttribute.Href, "#");
				htmlTemplateWriter.WriteSpecialElementValue(13);
				htmlTemplateWriter.WriteEndElement();
				htmlTemplateWriter.WriteEndElement();
			}
			htmlTemplateWriter.WriteSpecialElementValue(16, HtmlEncodingType.NoEncoding);
			htmlTemplateWriter.WriteEndElement();
			RenderControlTemplateLeafEnd(htmlTemplateWriter);
			htmlTemplateWriter.WriteEndTemplate();
		}
		if (scriptRepository.ContainsKnownVariable(variableName2))
		{
			return;
		}
		using ScriptWriter scriptWriter2 = scriptRepository.RegisterKnownVariable(variableName2);
		HtmlTemplateWriter htmlTemplateWriter2 = new HtmlTemplateWriter(scriptWriter2);
		htmlTemplateWriter2.WriteStartTemplate();
		if (templateType != TemplateType.Print)
		{
			RenderControlTemplateLeafStartStandards(htmlTemplateWriter2, templateType);
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Div);
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter2, ControlManifest);
			RenderControlTemplateAttributesStandards(htmlTemplateWriter2, templateType);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Lcid, 19);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Fingerprint, 17);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ServerVersion, 18);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.ControlVersion, 20);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.SignedDataBlock, 10);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.CurrentViewName, 12);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.VerifyMessage, 11);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.Signed, 14);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(htmlTemplateWriter2, HtmlAttribute.CanAddSignature, 15);
			htmlTemplateWriter2.WriteStartElement(HtmlElement.Div);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Style, "font-size: 7.5pt; font-family:verdana; width: 100%; text-align: left; padding: 2px; cursor: pointer; cursor: hand;");
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Class, "StandardAnchor");
			htmlTemplateWriter2.WriteStartElement(HtmlElement.A);
			htmlTemplateWriter2.WriteAttribute(HtmlAttribute.Href, "#");
			htmlTemplateWriter2.WriteSpecialElementValue(13);
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndElement();
			htmlTemplateWriter2.WriteEndElement();
			RenderControlTemplateLeafEnd(htmlTemplateWriter2);
		}
		htmlTemplateWriter2.WriteEndTemplate();
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
		if (solution.SignatureDefinitions.Count > 0)
		{
			writer.WriteInfoPathStartControl(ControlManifest.ControlName, element.LogLocation);
			AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)writer.CurrentControl;
			aspxInfoPathControl.RegisterControl(browser, control);
			ConverterUtils.AddStyleInformation(element, writer);
			writer.WriteInfoPathEndControl();
		}
	}
}
