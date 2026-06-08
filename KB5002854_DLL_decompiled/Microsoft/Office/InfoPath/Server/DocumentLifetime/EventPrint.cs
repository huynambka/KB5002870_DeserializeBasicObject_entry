using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventPrint : Event
{
	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.Print;

	internal override bool ChangesDocument => false;

	internal EventPrint()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		document.UserMessages.AddPrintMessage();
	}
}
