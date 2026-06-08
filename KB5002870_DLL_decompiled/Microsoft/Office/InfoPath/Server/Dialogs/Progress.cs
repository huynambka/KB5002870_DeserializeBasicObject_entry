using System.Text;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class Progress : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 10
	}

	internal static DialogManifest ProgressManifest = DialogManifest.GetDialogManifest("Progress");

	internal override DialogManifest DialogManifest => ProgressManifest;

	internal Progress()
	{
	}

	internal override void RenderHtmlTemplate(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartTemplate();
		writer.WriteStartElement(HtmlElement.Table);
		writer.WriteAttribute(HtmlAttribute.Role, "alert");
		writer.WriteAttribute(HtmlAttribute.Class, "ProgressDialogBorder");
		writer.WriteStartElement(HtmlElement.TR);
		writer.WriteAttribute(HtmlAttribute.Id, "Dialog" + DialogManifest.DialogName);
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "ProgressDialogTableCell");
		writer.WriteStartElement(HtmlElement.Img);
		writer.WriteAttribute(HtmlAttribute.Src, UrlManager.GetFilePath(ServerFile.ActivityImage));
		writer.WriteAttribute(HtmlAttribute.Alt, string.Empty);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement(HtmlElement.TD);
		writer.WriteAttribute(HtmlAttribute.Class, "ProgressDialogTableCell");
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Id, "ProgressDialogMessage");
		writer.WriteSpecialElementValue(10);
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndTemplate();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueCodeDefinition(stringBuilder, 10, "IntlCoreStrings.k_strWaitUIMainText");
	}
}
