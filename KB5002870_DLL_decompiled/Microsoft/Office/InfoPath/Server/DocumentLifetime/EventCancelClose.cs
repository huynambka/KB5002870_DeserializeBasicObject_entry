using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventCancelClose : Event
{
	private enum Arguments
	{
		Unused1,
		Unused2,
		Unused3,
		ArgumentCount
	}

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.CancelClose;

	internal override bool ChangesDocument => false;

	internal EventCancelClose()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		document.Closing = false;
	}
}
