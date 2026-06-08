using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Dialogs;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventShowDialog : Event
{
	private enum Arguments
	{
		DialogId = 0,
		SendData = 1,
		ArgumentCount = 3
	}

	private string _dialogName;

	private bool _sendData;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.ShowDialog;

	internal override bool ChangesDocument => false;

	internal EventShowDialog()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.DialogId:
			_dialogName = argument;
			break;
		case Arguments.SendData:
			return bool.TryParse(argument, out _sendData);
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		BaseDialog dialog = DialogsManifest.CreateDialogByName(_dialogName);
		document.UserMessages.AddShowDialogServerMessage(dialog, _sendData);
	}
}
