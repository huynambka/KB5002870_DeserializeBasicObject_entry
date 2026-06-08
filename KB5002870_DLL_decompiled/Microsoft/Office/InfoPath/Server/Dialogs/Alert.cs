using System;
using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

[Serializable]
internal class Alert : BaseDialog
{
	internal enum SpecialValueDerived
	{
		Message = 10
	}

	private string _message;

	internal static DialogManifest AlertManifest = DialogManifest.GetDialogManifest("Alert");

	internal override DialogManifest DialogManifest => AlertManifest;

	internal override uint Height => 0u;

	internal override uint Width => 500u;

	internal Alert()
	{
		Initialize(string.Empty, InfoPathResourceManager.Ids.AlertDialogTitle);
	}

	internal Alert(string message)
	{
		Initialize(message, InfoPathResourceManager.Ids.AlertDialogTitle);
	}

	internal Alert(string message, InfoPathResourceManager.Ids titleIds)
	{
		Initialize(message, titleIds);
	}

	internal void Initialize(string message, InfoPathResourceManager.Ids titleIds)
	{
		_message = message;
		_title = InfoPathResourceManager.GetString(titleIds);
	}

	internal override void RenderDialogBody(DialogTemplateWriter writer, BrowserType browserType)
	{
		writer.WriteStartElement(HtmlElement.Div);
		writer.WriteAttribute(HtmlAttribute.Id, "Dialog" + DialogManifest.DialogName + "Message");
		writer.WriteAttribute(HtmlAttribute.Style, "font-size:10pt;");
		writer.WriteSpecialElementValue(10, HtmlEncodingType.NoEncoding);
		writer.WriteEndElement();
	}

	protected override void RenderGetDialogDataFunctionBodyContents(StringBuilder stringBuilder)
	{
		BaseDialog.RenderSpecialValueStringDefinition(stringBuilder, 10, _message);
	}
}
