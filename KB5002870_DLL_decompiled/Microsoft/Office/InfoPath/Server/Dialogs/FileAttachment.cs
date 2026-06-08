using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class FileAttachment : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 11
	}

	internal static DialogManifest FileAttachmentManifest = DialogManifest.GetDialogManifest("FileAttachment");

	internal override DialogManifest DialogManifest => FileAttachmentManifest;

	internal override uint Height => 220u;

	internal override uint Width => 500u;

	internal FileAttachment()
	{
		Initialize();
	}

	private void Initialize()
	{
		_title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentDialogTitle);
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentUploadButtonText), "Dialog.FileAttachmentServerRequest();", terminating: false, defaultButton: true));
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentCancelButtonText), "", terminating: true, defaultButton: false));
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
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueCodeDefinition(stringBuilder, 11, "IntlCoreStrings.k_strFileAttachmentDialogMessage");
	}
}
