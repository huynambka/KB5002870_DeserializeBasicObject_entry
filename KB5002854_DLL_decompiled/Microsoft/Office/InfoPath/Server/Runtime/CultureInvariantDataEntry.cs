using System.IO;
using System.Text;
using Microsoft.Office.InfoPath.Server.Dialogs;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal sealed class CultureInvariantDataEntry : ServerScriptDataManagerEntry
{
	private BrowserType _browserType;

	internal BrowserType BrowserType => _browserType;

	internal CultureInvariantDataEntry(BrowserType browserType)
	{
		_encoding = Encoding.UTF8;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (StreamWriter outputText = new StreamWriter(memoryStream, _encoding, 8192))
			{
				GenerateData(browserType, outputText);
			}
			_scriptFileBuffer = memoryStream.ToArray();
		}
		_browserType = browserType;
	}

	public override int GetHashCode()
	{
		return (int)BrowserType;
	}

	private static void GenerateData(BrowserType browser, StreamWriter outputText)
	{
		using ScriptWriter scriptWriter = new ScriptWriter(outputText);
		foreach (DialogManifest dialogs in DialogsManifest.DialogsList)
		{
			BaseDialog dialog = DialogsManifest.CreateDialogByName(dialogs.DialogName);
			BaseDialog.RenderDialogInfoScript(scriptWriter, dialog);
			if (dialogs.Template == DialogManifest.TemplateType.Simple)
			{
				BaseDialog.RenderDialogTemplateScript(scriptWriter, dialog, browser, onDemandRendering: false);
				BaseDialog.RenderGetDialogDataFunctionScript(scriptWriter, dialog, onDemandRendering: false);
			}
		}
	}
}
