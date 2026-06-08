using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventSave : Event
{
	private enum Arguments
	{
		fileName,
		forceSaveAs,
		overwrite,
		ArgumentCount
	}

	private string _fileName;

	private bool _forceSaveAs;

	private bool _overwrite;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Save;

	internal override bool ChangesDocument => false;

	internal EventSave()
	{
		_fileName = string.Empty;
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.fileName:
			_fileName = argument;
			break;
		case Arguments.forceSaveAs:
			_forceSaveAs = argument == "true";
			break;
		case Arguments.overwrite:
			_overwrite = argument == "true";
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		document.Save(_fileName, _forceSaveAs, _overwrite);
	}
}
