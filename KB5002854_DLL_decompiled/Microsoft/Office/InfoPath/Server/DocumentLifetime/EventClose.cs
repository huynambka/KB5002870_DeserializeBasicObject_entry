using System.Globalization;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Dialogs;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventClose : Event
{
	internal enum SaveStatus
	{
		AskUser,
		Save,
		DoNotSave
	}

	private enum Arguments
	{
		SaveStatus,
		Unused2,
		Unused3,
		ArgumentCount
	}

	private SaveStatus _saveStatus;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Close;

	internal override bool ChangesDocument => false;

	internal EventClose()
	{
	}

	internal EventClose(SaveStatus status)
	{
		_saveStatus = status;
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 0)
		{
			int result = 0;
			if (!int.TryParse(argument, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
			{
				return false;
			}
			_saveStatus = (SaveStatus)result;
		}
		return true;
	}

	private static void DisplayNoSaveAlertOnClose(Document document)
	{
		Alert alert = new Alert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CloseNoSaveDialogPrompt), InfoPathResourceManager.Ids.CloseDialogTitle);
		string code = "Dialog.DisableButtons();\r\n\t\t\t\t\t\t\t   EventLog.Add(\r\n\t\t\t\t\t\t\t\t\t\t\t'" + document.HostInformation.FormID + "',\r\n\t\t\t\t\t\t\t\t\t\t\tEventLog.k_intEventIDClose, \r\n\t\t\t\t\t\t\t\t\t\t\tnull, \r\n\t\t\t\t\t\t\t\t\t\t\t2 /*SaveStatus.DoNotSave*/,\r\n\t\t\t\t\t\t\t\t\t\t\t'',\r\n\t\t\t\t\t\t\t\t\t\t\t'', \r\n\t\t\t\t\t\t\t\t\t\t\ttrue /*boolMustRoundtrip*/, \r\n\t\t\t\t\t\t\t\t\t\t\ttrue /*boolAllowAddDuringPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tfalse /*boolForceFullPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackReasonDefault,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackTypeOther);";
		alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonYes), code, terminating: false, defaultButton: false));
		string code2 = "Dialog.DisableButtons();\r\n\t\t\t\t\t\t\t  EventLog.Add(\r\n\t\t\t\t\t\t\t\t\t\t\t'" + document.HostInformation.FormID + "',\r\n\t\t\t\t\t\t\t\t\t\t\tEventLog.k_intEventIDCancelClose, \r\n\t\t\t\t\t\t\t\t\t\t\tnull, \r\n\t\t\t\t\t\t\t\t\t\t\t'',\r\n\t\t\t\t\t\t\t\t\t\t\t'',\r\n\t\t\t\t\t\t\t\t\t\t\t'', \r\n\t\t\t\t\t\t\t\t\t\t\tfalse /*boolMustRoundtrip*/, \r\n\t\t\t\t\t\t\t\t\t\t\ttrue /*boolAllowAddDuringPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tfalse /*boolForceFullPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackReasonNoButton,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackTypeOther);";
		alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonNo), code2, terminating: true, defaultButton: false));
		document.UserMessages.AddShowDialogServerMessage(alert, sendData: true);
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		if (!document.Dirty || _saveStatus == SaveStatus.DoNotSave)
		{
			document.Close();
			return;
		}
		document.Closing = true;
		if (string.IsNullOrEmpty(document.SaveLocation) || document.SaveFeature == Document.SaveType.Disabled || (document != null && document.Solution != null && document.Solution.Toolbar != null && document.Solution.Toolbar.SaveDisabled))
		{
			DisplayNoSaveAlertOnClose(document);
		}
		else if (_saveStatus == SaveStatus.AskUser)
		{
			Alert alert = new Alert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CloseDialogPrompt), InfoPathResourceManager.Ids.CloseDialogTitle);
			alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonYes), "Dialog.DisableButtons();Dialog.Save('' /*strFileName*/, false /*boolForceSaveAs*/, false /*boolOverwrite*/);", terminating: false, defaultButton: true));
			string code = "Dialog.DisableButtons();\r\n\t\t\t\t\t\t\t\t\t  EventLog.Add(\r\n\t\t\t\t\t\t\t\t\t\t\t'" + document.HostInformation.FormID + "',\r\n\t\t\t\t\t\t\t\t\t\t\tEventLog.k_intEventIDClose, \r\n\t\t\t\t\t\t\t\t\t\t\tnull, \r\n\t\t\t\t\t\t\t\t\t\t\t2 /*SaveStatus.DoNotSave*/,\r\n\t\t\t\t\t\t\t\t\t\t\t'',\r\n\t\t\t\t\t\t\t\t\t\t\t'', \r\n\t\t\t\t\t\t\t\t\t\t\ttrue /*boolMustRoundtrip*/, \r\n\t\t\t\t\t\t\t\t\t\t\ttrue /*boolAllowAddDuringPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tfalse /*boolForceFullPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackReasonNoButton,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackTypeOther);";
			alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonNo), code, terminating: false, defaultButton: false));
			string code2 = "Dialog.DisableButtons();\r\n\t\t\t\t\t\t\t\t\t\t  EventLog.Add(\r\n\t\t\t\t\t\t\t\t\t\t\t'" + document.HostInformation.FormID + "',\r\n\t\t\t\t\t\t\t\t\t\t\tEventLog.k_intEventIDCancelClose, \r\n\t\t\t\t\t\t\t\t\t\t\tnull, \r\n\t\t\t\t\t\t\t\t\t\t\t'',\r\n\t\t\t\t\t\t\t\t\t\t\t'',\r\n\t\t\t\t\t\t\t\t\t\t\t'', \r\n\t\t\t\t\t\t\t\t\t\t\tfalse /*boolMustRoundtrip*/, \r\n\t\t\t\t\t\t\t\t\t\t\ttrue /*boolAllowAddDuringPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tfalse /*boolForceFullPostback*/,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackReasonDefault,\r\n\t\t\t\t\t\t\t\t\t\t\tView.k_nPostbackTypeOther);";
			alert.Buttons.Add(new DialogButton(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AlertButtonCancel), code2, terminating: true, defaultButton: false));
			document.UserMessages.AddShowDialogServerMessage(alert, sendData: true);
		}
		else
		{
			document.Save(string.Empty, forceSaveAs: false, overwrite: false);
		}
	}
}
