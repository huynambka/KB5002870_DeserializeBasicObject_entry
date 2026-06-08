using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class InlinePictureDialog : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 11,
		Example
	}

	internal static DialogManifest InlinePictureManifest = DialogManifest.GetDialogManifest("InlinePictureDialog");

	internal override DialogManifest DialogManifest => InlinePictureManifest;

	internal override uint Height => 220u;

	internal override uint Width => 500u;

	internal InlinePictureDialog()
	{
		Initialize();
	}

	private void Initialize()
	{
		_title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InlinePictureDialogTitle);
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InlinePictureButtonUploadText), "Dialog.InlinePictureServerRequest();", terminating: false, defaultButton: true));
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InlinePictureButtonCancelText), "", terminating: true, defaultButton: false));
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
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;width:100%;");
		writer.WriteAttribute(HtmlAttribute.Type, "file");
		writer.WriteAttribute(HtmlAttribute.Id, "FileAttachmentUpload");
		writer.WriteAttribute(HtmlAttribute.Name, "FileAttachmentUpload");
		writer.WriteStartAttribute(HtmlAttribute.Title);
		writer.WriteSpecialAttributeValue(11);
		writer.WriteEndAttribute();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:8pt;color:#878787;");
		writer.WriteSpecialElementValue(12);
		writer.WriteEndElement();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueCodeDefinition(stringBuilder, 11, "IntlCoreStrings.k_strInlinePictureDialogMessage");
		BaseDialog.RenderSpecialValueCodeDefinition(stringBuilder, 12, "IntlCoreStrings.k_strInlinePictureDialogExample");
	}
}
