using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public sealed class RevisionManifestNode : DataElementNodeWithOriginalSerialNumer
{
	private class RevisionObjectIterator : GraphIterator<ObjectPartition>
	{
		private Dictionary<ObjectId, List<ObjectPartition>> _objects;

		public RevisionObjectIterator(RevisionManifestNode revisionManifestNode)
			: base((Action<ObjectPartition, ObjectPartition>)null, iterateAllPaths: false, includeFirstCycleNode: false)
		{
			Dictionary<RootId, ObjectId> dictionary = new Dictionary<RootId, ObjectId>();
			Dictionary<ObjectId, List<ObjectPartition>> dictionary2 = new Dictionary<ObjectId, List<ObjectPartition>>();
			foreach (RevisionManifestNode item in revisionManifestNode.GetRevisionChain())
			{
				foreach (RootAndObjectId rootObjectId in item.RootObjectIds)
				{
					if (!dictionary.ContainsKey(rootObjectId.RootId))
					{
						dictionary.Add(rootObjectId.RootId, rootObjectId.ObjectId);
					}
				}
				foreach (ObjectGroupNode objectGroup in item.ObjectGroups)
				{
					foreach (ObjectPartition @object in objectGroup.Objects)
					{
						dictionary2.GetAddIfNot(@object.ObjectPartitionId.ObjectId).Add(@object);
					}
				}
			}
			Init(dictionary, dictionary2);
		}

		private void Init(Dictionary<RootId, ObjectId> roots, Dictionary<ObjectId, List<ObjectPartition>> inputObjects)
		{
			_objects = inputObjects;
			FinishInit((ObjectPartition node) => ((IEnumerable<ObjectId>)node.ObjectReferences).Where((ObjectId x) => !x.IsNil).SelectMany(TryGetObjectStates), null, roots.Where((KeyValuePair<RootId, ObjectId> x) => !x.Value.IsNil).SelectMany((KeyValuePair<RootId, ObjectId> x) => TryGetObjectStates(x.Value)));
		}

		private IEnumerable<ObjectPartition> TryGetObjectStates(ObjectId objectId)
		{
			if (!_objects.TryGetValue(objectId, out var value))
			{
				throw new ErrorExceptionTag(23659778u, ErrorValue.InvalidObject);
			}
			return value;
		}
	}

	private readonly ByTypeDelayLoadedChildren<RevisionNode> _baseRevision;

	private readonly DelayLoadedChildren<ObjectGroupNode> _objectGroupNodes;

	private readonly Dictionary<RootId, ObjectId> _roots;

	public RevisionId RevisionId => base.Parents.OfType<RevisionNode>().FirstOrDefault()?.RevisionId ?? RevisionId.Nil;

	public RevisionNode BaseRevisionNode
	{
		get
		{
			return _baseRevision.GetChild(onlyIfLoaded: false, nullIfNotExist: true);
		}
		set
		{
			_baseRevision.SetChild(value);
		}
	}

	public IEnumerable<RootAndObjectId> RootObjectIds => _roots.Select((KeyValuePair<RootId, ObjectId> x) => new RootAndObjectId(x.Key, x.Value));

	public IEnumerable<ObjectGroupNode> ObjectGroups => _objectGroupNodes.ChildrenForceLoad;

	public override int CountOfChildren => checked(_baseRevision.Count + _objectGroupNodes.Count);

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Unordered;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 14u);

	public override ulong SerializedSize
	{
		get
		{
			checked
			{
				ulong num = 10 + RevisionId.StandardSerializedSize + RevisionId.StandardSerializedSize + (ulong)_roots.Count * (RootId.StandardSerializedSize + ObjectId.StandardSerializedSize + 4) + (ulong)_objectGroupNodes.Count * (DataElementGraphNodeId.StandardSerializedSize + 4);
				return base.SerializedSize + num;
			}
		}
	}

	public RevisionManifestNode(NewArgs newArgs = null)
		: base(newArgs)
	{
		_baseRevision = new ByTypeDelayLoadedChildren<RevisionNode>(this);
		_objectGroupNodes = new DelayLoadedChildren<ObjectGroupNode>(this);
		_roots = new Dictionary<RootId, ObjectId>();
	}

	public RevisionManifestNode(RevisionManifest revisionManifest, int refCount)
		: base(revisionManifest, refCount)
	{
		_baseRevision = (revisionManifest.BaseRevisionId.IsNil ? new ByTypeDelayLoadedChildren<RevisionNode>(this) : new ByTypeDelayLoadedChildren<RevisionNode>(this, new DataElementGraphNodeId(revisionManifest.BaseRevisionId)));
		_objectGroupNodes = new DelayLoadedChildren<ObjectGroupNode>(this, ((IEnumerable<DataElementId>)revisionManifest.ObjectGroupIds).Select((DataElementId x) => new DataElementGraphNodeId(x)));
		_roots = revisionManifest.RootObjectIds.ToDictionary((RootAndObjectId x) => x.RootId, (RootAndObjectId x) => x.ObjectId);
		SetLoadedOriginalRevisionSerialNumber(revisionManifest.OriginalRevisionSerialNumber);
	}

	public RevisionManifestNode(DataElementGraphUpdate update, RevisionManifest revisionManifest)
		: base(update)
	{
		_objectGroupNodes = new DelayLoadedChildren<ObjectGroupNode>(this, ((IEnumerable<DataElementId>)revisionManifest.ObjectGroupIds).Select((DataElementId x) => new DataElementGraphNodeId(x)));
	}

	public IEnumerable<RevisionManifestNode> GetRevisionChain()
	{
		HashSet<DataElementGraphNode> cycleDetectionSet = new HashSet<DataElementGraphNode>();
		RevisionManifestNode next = this;
		while (next != null)
		{
			RevisionManifestNode current = next;
			next = ((next.BaseRevisionNode == null) ? null : next.BaseRevisionNode.ChildDataElement);
			if (cycleDetectionSet.Contains(current))
			{
				throw new ErrorExceptionTag(23659777u, ErrorValue.RevisionDependencyCycle);
			}
			cycleDetectionSet.Add(current);
			yield return current;
		}
	}

	public GraphIterator<ObjectPartition> GetRevisionObjectGraphIterator()
	{
		return new RevisionObjectIterator(this);
	}

	public DepthFirstTraverser<ObjectPartition> GetRevisionObjectGraphDepthFirstTraverser()
	{
		return new DepthFirstTraverser<ObjectPartition>(new RevisionObjectIterator(this));
	}

	public void AddObjectGroup(ObjectGroupNode objectGroupNode)
	{
		_objectGroupNodes.Add(objectGroupNode);
	}

	public void SetRoot(RootId rootId, ObjectId objectId)
	{
		MarkDirty(DirtyReason.NodeContent);
		_roots[rootId] = objectId;
	}

	public RevisionManifestNode WithRoot(RootId rootId, ObjectId objectId)
	{
		MarkDirty(DirtyReason.NodeContent);
		_roots[rootId] = objectId;
		return this;
	}

	public RevisionManifestNode WithRoot(ObjectId objectId)
	{
		MarkDirty(DirtyReason.NodeContent);
		_roots[RootId.Default] = objectId;
		return this;
	}

	public RevisionManifestNode WithObjectGroups(params ObjectGroupNode[] objectGroupNodes)
	{
		foreach (ObjectGroupNode objectGroupNode in objectGroupNodes)
		{
			AddObjectGroup(objectGroupNode);
		}
		return this;
	}

	public RevisionManifestNode WithBaseRevision(RevisionNode revisionNode)
	{
		BaseRevisionNode = revisionNode;
		return this;
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		if (index == 0 && _baseRevision.Count > 0)
		{
			return _baseRevision.GetChild(0, onlyIfLoaded);
		}
		return _objectGroupNodes.GetChild(checked(index - _baseRevision.Count), onlyIfLoaded);
	}

	protected override void OnBeforeChildConnect(DataElementGraphNode child)
	{
		if (child is RevisionNode revisionNode)
		{
			if ((base.TheGraph == null || !base.TheGraph.UnderLoadScope) && _baseRevision.Count > 0 && _baseRevision.GetChildId() != new DataElementGraphNodeId(revisionNode.RevisionId))
			{
				throw new ErrorExceptionTag(23659779u, ErrorValue.InvalidCellDataElementTopology_RevisionManifestWithMultipleBases);
			}
		}
		else if (!(child is ObjectGroupNode))
		{
			throw new ErrorExceptionTag(23659780u, ErrorValue.InvalidCellDataElementTopology_InvalidChildForCellManifest);
		}
		base.OnBeforeChildConnect(child);
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		if (index == 0 && _baseRevision.Count > 0)
		{
			return _baseRevision.GetChildId(index);
		}
		return _objectGroupNodes.GetChildId(checked(index - _baseRevision.Count));
	}

	public override int GetContentHash()
	{
		return 0;
	}

	protected override DataElement OnGetDataElement()
	{
		RevisionManifest.Builder builder = new RevisionManifest.Builder(Id, base.SerialNumber);
		builder.SetRevisionId(RevisionId);
		if (!base.OriginalRevisionSerialNumber.IsNil)
		{
			builder.SetOriginalRevisionSerialNumber(base.OriginalRevisionSerialNumber);
		}
		if (BaseRevisionNode != null)
		{
			builder.SetBaseRevisionId(BaseRevisionNode.RevisionId);
		}
		foreach (KeyValuePair<RootId, ObjectId> root in _roots)
		{
			builder.SetRoot(root.Key, root.Value);
		}
		foreach (ObjectGroupNode item in base.Children.OfType<ObjectGroupNode>())
		{
			builder.ObjectGroupIds.Add(item.Id.AsDataElementId);
		}
		return builder.FinishBuild();
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is RevisionManifestNode revisionManifestNode))
		{
			return false;
		}
		return _roots.Equals(revisionManifestNode._roots);
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		_baseRevision.ResolveDelayLoadedChildren(nodeGetter);
		_objectGroupNodes.ResolveDelayLoadedChildren(nodeGetter);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Base RevisionId", (BaseRevisionNode != null) ? BaseRevisionNode.RevisionId : RevisionId.Nil);
		table.AddRow("Root ObjectIds", RootObjectIds);
		table.AddRow("Object Group Ids", from x in base.Children.OfType<ObjectGroupNode>()
			select x.Id);
	}
}
