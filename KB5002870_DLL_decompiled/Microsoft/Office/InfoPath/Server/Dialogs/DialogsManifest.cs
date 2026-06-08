using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Dialogs;

internal class DialogsManifest
{
	internal static List<DialogManifest> DialogsList = BuildDialogsList();

	private DialogsManifest()
	{
	}

	internal static List<DialogManifest> BuildDialogsList()
	{
		List<DialogManifest> list = new List<DialogManifest>();
		list.Add(new DialogManifest("Progress", "Transparent", "Simple", "Client"));
		list.Add(new DialogManifest("SaveAs", "SemiTransparentBlue", "Complex", "Server"));
		list.Add(new DialogManifest("Alert", "SemiTransparentBlue", "Simple", "Client"));
		list.Add(new DialogManifest("FileAttachment", "SemiTransparentBlue", "Simple", "Client"));
		list.Add(new DialogManifest("FinalMessage", "SolidWhite", "Simple", "Client"));
		list.Add(new DialogManifest("InstallDSigCtrl", "SemiTransparentBlue", "Simple", "Client"));
		list.Add(new DialogManifest("ErrorDialog", "SemiTransparentBlue", "Simple", "Client"));
		list.Add(new DialogManifest("TwoButtonTemplateDialog", "SemiTransparentBlue", "Simple", "Client"));
		list.Add(new DialogManifest("InlinePictureDialog", "SemiTransparentBlue", "Simple", "Client"));
		return list;
	}

	internal static BaseDialog CreateDialogByName(string typeName)
	{
		return typeName switch
		{
			"Progress" => new Progress(), 
			"SaveAs" => new SaveAs(), 
			"Alert" => new Alert(), 
			"FileAttachment" => new FileAttachment(), 
			"FinalMessage" => new FinalMessage(), 
			"InstallDSigCtrl" => new InstallDSigCtrl(), 
			"ErrorDialog" => new ErrorDialog(), 
			"TwoButtonTemplateDialog" => new TwoButtonTemplateDialog(), 
			"InlinePictureDialog" => new InlinePictureDialog(), 
			_ => throw new InfoPathException("Unsupported dialog \"" + typeName + "\" requested"), 
		};
	}
}
