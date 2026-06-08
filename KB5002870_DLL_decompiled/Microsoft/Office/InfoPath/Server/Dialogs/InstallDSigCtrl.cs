using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class InstallDSigCtrl : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 10
	}

	internal static DialogManifest InstallDSigCtrlManifest = DialogManifest.GetDialogManifest("InstallDSigCtrl");

	internal override DialogManifest DialogManifest => InstallDSigCtrlManifest;

	internal override uint Height => 0u;

	internal override uint Width => 500u;

	internal InstallDSigCtrl()
	{
		_title = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InstallDSigCtrlDialogTitle);
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonYes), "InDocSign.InstallAXControls();", terminating: false, defaultButton: true));
		base.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonNo), "InDocSign.InstallAXControlsDone();", terminating: true, defaultButton: false));
	}

	internal override void RenderDialogBody(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Id, "Dialog" + DialogManifest.DialogName + "Message");
		writer.WriteAttribute(HtmlAttribute.Role, "alertdialog");
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;");
		writer.WriteSpecialElementValue(10);
		writer.WriteEndElement();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 10, "IntlCoreStrings.k_strPromptInstallAXControls");
	}
}
