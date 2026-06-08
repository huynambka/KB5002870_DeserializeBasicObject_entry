using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXOptionalRemove : EventStructuralRemove
{
	internal override EventType Type => EventType.XOptionalRemove;

	internal override bool ChangesDocument => true;

	internal EventXOptionalRemove()
	{
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		EventStructuralRemove.Remove(document, bindingServices, _controlId);
	}
}
