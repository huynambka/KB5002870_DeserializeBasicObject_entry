using System;
using System.Collections.Immutable;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class RevisionManifestNodeFromDataElementCreator : TopologyCreator.NodeFromDataElementCreator
{
	private readonly RevisionManifest _revisionManifest;

	private readonly RevisionManifestNode _node;

	public override DataElementGraphNode Node => _node;

	public RevisionManifestNodeFromDataElementCreator(RevisionManifest revisionManifest)
		: base(revisionManifest)
	{
		_revisionManifest = revisionManifest;
		_node = new RevisionManifestNode(revisionManifest.DataElementGraphNodeId);
		foreach (RootAndObjectId rootObjectId in revisionManifest.RootObjectIds)
		{
			_node.SetRoot(rootObjectId.RootId, rootObjectId.ObjectId);
		}
	}

	protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_node.BaseRevisionNode = ((!_revisionManifest.BaseRevisionId.IsNil) ? nodeGetter.GetNode<RevisionNode>(new DataElementGraphNodeId(_revisionManifest.BaseRevisionId)) : null);
		Enumerator<DataElementId> enumerator = _revisionManifest.ObjectGroupIds.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DataElementId current = enumerator.Current;
				_node.AddObjectGroup(nodeGetter.GetNode<ObjectGroupNode>(new DataElementGraphNodeId(current)));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}
}
