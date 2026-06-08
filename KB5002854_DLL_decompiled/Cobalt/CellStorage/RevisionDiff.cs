using System.Collections.Generic;
using System.Linq;

namespace Cobalt.CellStorage;

public class RevisionDiff
{
	private readonly Dictionary<RootId, ObjectId> _roots;

	private readonly Dictionary<ObjectPartitionId, ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>> _objects;

	public IEnumerable<RootAndObjectId> Roots => _roots.Select((KeyValuePair<RootId, ObjectId> kv) => new RootAndObjectId(kv.Key, kv.Value));

	public IEnumerable<ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>> ObjectStates => _objects.Values;

	public RevisionDiff(RevisionNode previous, RevisionNode latest)
	{
		_roots = new Dictionary<RootId, ObjectId>();
		_objects = new Dictionary<ObjectPartitionId, ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>>();
		foreach (RevisionManifestNode item in latest.RevisionManifestNode.GetRevisionChain())
		{
			if (previous != null && item == previous.RevisionManifestNode)
			{
				break;
			}
			foreach (RootAndObjectId rootObjectId in item.RootObjectIds)
			{
				if ((latest.TheGraph.TheSchemaType != DataElementGraphNew.SchemaType.OneNoteSection || !(rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId) || item.BaseRevisionNode == null) && !_roots.ContainsKey(rootObjectId.RootId))
				{
					_roots.Add(rootObjectId.RootId, rootObjectId.ObjectId);
				}
			}
			foreach (ObjectGroupNode objectGroup in item.ObjectGroups)
			{
				foreach (ObjectStateInObjectGroup objectState in objectGroup.GetObjectStates())
				{
					if (!_objects.ContainsKey(objectState.ObjectPartitionId))
					{
						_objects.Add(objectState.ObjectPartitionId, new ValueTuple<ObjectStateInObjectGroup, ObjectGroupNode>(objectState, objectGroup));
					}
				}
			}
		}
	}
}
