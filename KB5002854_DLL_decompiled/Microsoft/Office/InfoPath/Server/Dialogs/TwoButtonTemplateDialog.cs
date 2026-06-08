using System.Text;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class TwoButtonTemplateDialog : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 11,
		MessageValue,
		Example,
		MessageDisplay,
		MessageDisplayEnabled,
		MessageDisplayValue,
		AdditionalMessage
	}

	internal static DialogManifest TwoButtonTemplateDialogManifest = DialogManifest.GetDialogManifest("TwoButtonTemplateDialog");

	internal override DialogManifest DialogManifest => TwoButtonTemplateDialogManifest;

	internal override uint Height => 220u;

	internal override uint Width => 500u;

	internal TwoButtonTemplateDialog()
	{
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
	}

	internal override void RenderDialogBody(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Id, "errorDiv");
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;color:#FF0000;");
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;");
		writer.WriteSpecialElementValue(11);
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteStartElement(HtmlElement.Input);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;width:390px;");
		writer.WriteAttribute(HtmlAttribute.Type, "text");
		writer.WriteAttribute(HtmlAttribute.Id, "textBox");
		writer.WriteAttribute(HtmlAttribute.OnKeyPress, "Dialog.TwoButtonTemplateDialog_OnKeyPress(this, event);");
		writer.WriteStartAttribute(HtmlAttribute.Title);
		writer.WriteSpecialAttributeValue(11);
		writer.WriteEndAttribute();
		writer.WriteStartAttribute(HtmlAttribute.Value);
		writer.WriteSpecialAttributeValue(12);
		writer.WriteEndAttribute();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:8pt;color:#878787;");
		writer.WriteSpecialElementValue(13);
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.BR);
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteStartAttribute(HtmlAttribute.Style);
		writer.WriteSpecialAttributeValue(15);
		writer.WriteEndAttribute();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;");
		writer.WriteSpecialElementValue(14);
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteStartElement(HtmlElement.Input);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;width:390px;");
		writer.WriteAttribute(HtmlAttribute.Type, "text");
		writer.WriteAttribute(HtmlAttribute.Id, "textBox-display");
		writer.WriteAttribute(HtmlAttribute.OnKeyPress, "Dialog.TwoButtonTemplateDialog_OnKeyPress(this, event);");
		writer.WriteStartAttribute(HtmlAttribute.Title);
		writer.WriteSpecialAttributeValue(14);
		writer.WriteEndAttribute();
		writer.WriteStartAttribute(HtmlAttribute.Value);
		writer.WriteSpecialAttributeValue(16);
		writer.WriteEndAttribute();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.BR);
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;");
		writer.WriteSpecialElementValue(17);
		writer.WriteEndElement();
	}
}
