using System;
using System.Text;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

[Serializable]
internal class FinalMessage : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 10,
		AltText
	}

	internal static DialogManifest FinalMessageManifest = DialogManifest.GetDialogManifest("FinalMessage");

	internal override DialogManifest DialogManifest => FinalMessageManifest;

	internal FinalMessage()
	{
	}

	internal override void RenderHtmlTemplate(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartTemplate();
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Id, "Dialog" + DialogManifest.DialogName);
		writer.WriteAttribute(HtmlAttribute.Role, "alert");
		writer.WriteAttribute(HtmlAttribute.Class, "FinalMessageDialog");
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteSpecialElementValue(10);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndTemplate();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueCodeDefinition(stringBuilder, 10, "Dialog.strCurrentMessageText");
	}
}
