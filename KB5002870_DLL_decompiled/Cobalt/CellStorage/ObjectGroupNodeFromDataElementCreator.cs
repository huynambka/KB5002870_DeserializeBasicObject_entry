using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class ObjectGroupNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly ObjectGroup _objectGroup;

	private readonly ObjectGroupNode _node;

	public override DataElementGraphNode Node => _node;

	public ObjectGroupNodeFromDataElementCreator(ObjectGroup objectGroup)
		: base(objectGroup)
	{
		if (((IEnumerable<ObjectStateInObjectGroup>)objectGroup.ObjectStates).Any((ObjectStateInObjectGroup x) => !x.IsCompleteState))
		{
			throw new ArgumentException("ObjectGroup must contain complete data");
		}
		_objectGroup = objectGroup;
		_node = new ObjectGroupNode(new DataElementGraphNodeId(objectGroup.Id))
		{
			OriginalRevisionSerialNumber = _objectGroup.OriginalRevisionSerialNumber
		};
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<ObjectStateInObjectGroup> enumerator = _objectGroup.ObjectStates.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ObjectStateInObjectGroup current = enumerator.Current;
				_node.AddObject(current, nodeGetter);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}
}
