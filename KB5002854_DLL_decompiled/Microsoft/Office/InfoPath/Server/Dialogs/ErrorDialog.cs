using System;
using System.Text;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

[Serializable]
internal class ErrorDialog : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 10,
		ContinueDescription,
		StartAgainDescription,
		DetailsVisibilityStyle,
		DetailsAccessKey,
		DetailsLinkLabel,
		DetailsHtml
	}

	internal static DialogManifest ErrorDialogManifest = DialogManifest.GetDialogManifest("ErrorDialog");

	internal override DialogManifest DialogManifest => ErrorDialogManifest;

	internal override uint Height => 0u;

	internal override uint Width => 447u;

	internal override void RenderDialogBodyStyles(DialogTemplateWriter writer, BrowserType browserType)
	{
	}

	internal override void RenderDialogBody(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Id, "Dialog" + DialogManifest.DialogName + "Message");
		writer.WriteStartElement(HtmlElement.Table);
		writer.WriteAttribute(HtmlAttribute.Style, "table-layout:fixed");
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "ErrorPageNormalText");
		writer.WriteAttribute(HtmlAttribute.Id, "ErrorDialogShortMessage");
		writer.WriteSpecialElementValue(10, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "ErrorPageNormalText");
		writer.WriteSpecialElementValue(11, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "ErrorPageNormalText");
		writer.WriteSpecialElementValue(12, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	internal override void RenderDialogBelowButtonsSection(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartElement(HtmlElement.Table);
		writer.WriteStartAttribute(HtmlAttribute.Style);
		writer.WriteAttributeValue("margin:0px;");
		writer.WriteSpecialAttributeValue(13);
		writer.WriteEndAttribute();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteStartElement(HtmlElement.A);
		writer.WriteAttribute(HtmlAttribute.OnClick, "UserMessageError.ToggleDetails();Util.StopEventProprogation(event);");
		writer.WriteAttribute(HtmlAttribute.Href, "#");
		writer.WriteAttribute(HtmlAttribute.Id, "ErrorDialogDetailsLink");
		writer.WriteAttribute(HtmlAttribute.Class, "ErrorPageHyperlinkText");
		writer.WriteStartAttribute(HtmlAttribute.Accesskey);
		writer.WriteSpecialAttributeValue(14);
		writer.WriteEndAttribute();
		writer.WriteSpecialElementValue(15);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteStartElement(HtmlElement.Span);
		writer.WriteAttribute(HtmlAttribute.Style, "display:none;");
		writer.WriteAttribute(HtmlAttribute.Id, "ErrorDialogDetailsSection");
		writer.WriteAttribute(HtmlAttribute.Role, "alert");
		writer.WriteAttribute(HtmlAttribute.AriaHidden, "true");
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.ReadOnly, "true");
		writer.WriteAttribute(HtmlAttribute.Class, "ErrorPageDetailsText");
		writer.WriteSpecialElementValue(16, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
	}
}
