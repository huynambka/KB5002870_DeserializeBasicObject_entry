using Microsoft.Office.InfoPath.Server.Binding;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXOptionalInsert : EventStructuralInsert
{
	internal override EventType Type => EventType.XOptionalInsert;

	internal override bool ChangesDocument => true;

	internal EventXOptionalInsert()
	{
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		EventStructuralInsert.InsertRelative(document, bindingServices, eventLogProcessor, ComponentType.Optional, InsertAction.Insert, _containerId, _beforeSiblingId, _newControlId);
	}
}
