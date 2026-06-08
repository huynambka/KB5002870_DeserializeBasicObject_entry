using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXCollectionInsertBefore : EventStructuralInsert
{
	internal override EventType Type => EventType.XCollectionInsertBefore;

	internal override bool ChangesDocument => true;

	internal EventXCollectionInsertBefore()
	{
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		EventStructuralInsert.InsertRelative(document, bindingServices, eventLogProcessor, ComponentType.Collection, InsertAction.InsertBefore, _containerId, _beforeSiblingId, _newControlId);
	}
}
