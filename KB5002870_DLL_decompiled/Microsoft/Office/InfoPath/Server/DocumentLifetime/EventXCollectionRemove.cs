using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXCollectionRemove : EventStructuralRemove
{
	internal override EventType Type => EventType.XCollectionRemove;

	internal override bool ChangesDocument => true;

	internal EventXCollectionRemove()
	{
	}

	internal EventXCollectionRemove(string controlId)
		: base(controlId)
	{
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		EventStructuralRemove.Remove(document, bindingServices, _controlId);
	}
}
