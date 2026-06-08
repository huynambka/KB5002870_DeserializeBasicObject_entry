using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXCollectionInsertAfter : EventStructuralInsert
{
	internal override EventType Type => EventType.XCollectionInsertAfter;

	internal override bool ChangesDocument => true;

	internal EventXCollectionInsertAfter()
	{
	}

	internal EventXCollectionInsertAfter(string containerId, string beforeSiblingId, string newControlId)
		: base(containerId, beforeSiblingId, newControlId)
	{
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		EventStructuralInsert.InsertRelative(document, bindingServices, eventLogProcessor, ComponentType.Collection, InsertAction.InsertAfter, _containerId, _beforeSiblingId, _newControlId);
	}
}
