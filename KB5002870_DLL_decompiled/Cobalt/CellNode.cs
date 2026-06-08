using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class CellNode : CellGraphNodeWithRootIdChildren<ObjectNode>
{
	private bool _inCellLoad;

	private readonly CellId _cellId;

	private DataElementGraph.RevisionIndexNode _revisionLoaded;

	private int _cellChangeCount;

	private readonly Dictionary<ObjectId, ObjectNode> _objectNodes;

	public CellId CellId => _cellId;

	public RevisionId CurrentRevisionId
	{
		get
		{
			if (_revisionLoaded == null)
			{
				return RevisionId.Nil;
			}
			return _revisionLoaded.RevisionId;
		}
	}

	public IEnumerable<Tuple<RootId, ObjectNode>> RootObjects => base.RootIdChildren.Select((ValueTuple<RootId, ObjectNode> x) => new Tuple<RootId, ObjectNode>(x.Item1, x.Item2));

	public int CellChangeCount => _cellChangeCount;

	public bool IsLoaded => _revisionLoaded != null;

	protected virtual bool DoNotLoadObjectTopology => false;

	public virtual ClassIdTable OnDefineClassIdTable
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected CellNode()
		: this(CellId.New())
	{
	}

	protected CellNode(CellId cellId)
	{
		_cellId = cellId;
		_objectNodes = new Dictionary<ObjectId, ObjectNode>();
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((CellNode)right);
	}

	public bool Equals(CellNode other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return CellId == other.CellId;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public TObjectNode GetRootObject<TObjectNode>(RootId rootId, bool expectSingleRoot) where TObjectNode : ObjectNode
	{
		return GetChildByRootId<TObjectNode>(rootId, expectSingleRoot, null, null);
	}

	public TObjectNode GetRootObjectCreateIfNotFound<TObjectNode>(RootId rootId, bool expectSingleRoot) where TObjectNode : ObjectNode
	{
		return GetChildByRootId(rootId, expectSingleRoot, base.TheCellGraph.CreateObject<TObjectNode>, null);
	}

	public void SetRootObject(RootId rootId, ObjectNode objectNode)
	{
		if (objectNode == null)
		{
			throw new ArgumentNullException("objectNode");
		}
		AddChild(rootId, objectNode);
	}

	public void RemoveRoot(RootId rootId)
	{
		DisconnectChild(rootId);
	}

	public void Remove()
	{
		CellGraphNode[] array = base.Parents.ToArray();
		CellGraphNode[] array2 = array;
		foreach (CellGraphNode cellGraphNode in array2)
		{
			cellGraphNode.DisconnectChild(this);
		}
	}

	public ObjectNode FindObjectNode(ObjectId objectId, bool nullIfNotExist = false)
	{
		if (!_objectNodes.TryGetValue(objectId, out var value) && !nullIfNotExist)
		{
			throw new ErrorExceptionTag(23659798u, ErrorValue.InvalidObject);
		}
		return value;
	}

	internal void BumpChangeCount()
	{
		checked
		{
			_cellChangeCount++;
		}
	}

	public void EnsureLoaded()
	{
		if (!_inCellLoad && _revisionLoaded == null && !base.TheGraph.IsAutoLoadSuspended)
		{
			Load();
		}
	}

	public void Load(CellGraphLoadMetrics metrics = null)
	{
		if (_inCellLoad)
		{
			return;
		}
		using (new Graph<CellGraphNode, CellGraph>.AutoLoadSuspender(base.TheGraph))
		{
			using (new LogScope(ComponentId.CellGraph, Log.Level.VerboseEx, Log.LogFlags.LogElapsedTime, "Loading CellId {0}", CellId))
			{
				try
				{
					_inCellLoad = true;
					base.TheCellGraph.SetLoadInProgress();
					DataElementGraph theDataElementGraph = base.TheCellGraph.TheDataElementGraph;
					DataElementGraph.CellIndexNode cellIndexNode = theDataElementGraph.FindIndexNode<DataElementGraph.CellIndexNode>(new IndexNodeId(_cellId));
					DataElementGraph.CellManifestNode childCellManifestNode = cellIndexNode.ChildCellManifestNode;
					DataElementGraph.RevisionIndexNode revisionIndexNode = null;
					if (childCellManifestNode != null)
					{
						revisionIndexNode = (childCellManifestNode.TheCellManifest.CurrentRevisionId.IsNil ? null : theDataElementGraph.FindIndexNode<DataElementGraph.RevisionIndexNode>(new IndexNodeId(childCellManifestNode.TheCellManifest.CurrentRevisionId)));
					}
					LoadObjectTopology(revisionIndexNode, metrics);
				}
				finally
				{
					_inCellLoad = false;
					base.TheCellGraph.ClearLoadInProgress();
				}
			}
		}
	}

	private void LoadObjectTopology(DataElementGraph.RevisionIndexNode revisionIndexNode, CellGraphLoadMetrics metrics = null)
	{
		if (revisionIndexNode == _revisionLoaded || DoNotLoadObjectTopology)
		{
			return;
		}
		checked
		{
			_cellChangeCount++;
			Log.WriteTag(23659799u, ComponentId.CellGraph, Log.Level.VerboseEx, "Loading revision id {0}", revisionIndexNode?.RevisionId ?? RevisionId.Nil);
			if (revisionIndexNode == null)
			{
				DisconnectChildren();
				_revisionLoaded = null;
				return;
			}
			DataElementGraph.RevisionDiff revisionDiff = new DataElementGraph.RevisionDiff(_revisionLoaded, revisionIndexNode);
			HashSet<ObjectId> hashSet = new HashSet<ObjectId>();
			Dictionary<ObjectId, ObjectLoadStateInternal> newObjectStates = new Dictionary<ObjectId, ObjectLoadStateInternal>();
			foreach (ValueTuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> objectState2 in revisionDiff.ObjectStates)
			{
				ObjectStateInObjectGroup objectState = objectState2.Item1;
				DataElementGraph.ObjectGroupNode item = objectState2.Item2;
				bool flag = false;
				ObjectLoadStateInternal objectLoadStateInternal = null;
				ObjectNode objectNode = FindObjectNode(objectState.ObjectId, nullIfNotExist: true);
				if (objectNode != null)
				{
					DataElementId[] array = objectNode.PersistedObjectLoadState.ObjectGroupsContainingThisObject.ToArray();
					if (array.Length == 1 && array[0] == item.Id)
					{
						flag = true;
					}
					else
					{
						objectLoadStateInternal = objectNode.PersistedObjectLoadState;
						if (objectLoadStateInternal == null || !hashSet.Contains(objectState.ObjectId))
						{
							objectLoadStateInternal = new ObjectLoadStateInternal(objectNode.ObjectId);
							objectNode.PersistedObjectLoadState = objectLoadStateInternal;
						}
						objectLoadStateInternal = objectNode.PersistedObjectLoadState;
					}
				}
				else
				{
					objectLoadStateInternal = ((IDictionary<ObjectId, ObjectLoadStateInternal>)newObjectStates).GetAddIfNot(objectState.ObjectId, (Func<ObjectLoadStateInternal>)(() => new ObjectLoadStateInternal(objectState.ObjectId)));
				}
				if (!flag)
				{
					objectLoadStateInternal.AddObjectState(objectState, item);
					if (metrics != null)
					{
						metrics.ObjectNodesLoaded++;
					}
					hashSet.Add(objectState.ObjectId);
				}
			}
			Func<ObjectNode, ObjectId, int, ObjectNode> findObject = delegate(ObjectNode parent, ObjectId childObjectId, int iChild)
			{
				if (childObjectId.IsNil)
				{
					return (ObjectNode)null;
				}
				if (_objectNodes.TryGetValue(childObjectId, out var value))
				{
					return value;
				}
				if (!newObjectStates.TryGetValue(childObjectId, out var value2))
				{
					throw new ErrorExceptionTag(23659800u, ErrorValue.InvalidObject);
				}
				value = ((parent == null) ? OnCreateRootObjectForLoad(RootId.Nil, childObjectId, value2) : parent.OnCreateChildObjectForLoad(childObjectId, value2, iChild));
				value.PersistedObjectLoadState = value2;
				_objectNodes.Add(childObjectId, value);
				return value;
			};
			UpdateChildren(revisionDiff.Roots.ToDictionary((RootAndObjectId rootAndObjectId) => rootAndObjectId.RootId, (RootAndObjectId rootAndObjectId) => findObject(null, rootAndObjectId.ObjectId, -1)), setDirty: false);
			ObjectNode[] array2 = _objectNodes.Values.Where((ObjectNode objectNode3) => objectNode3.ParentCell == null).ToArray();
			foreach (ObjectNode objectNode2 in array2)
			{
				_objectNodes.Remove(objectNode2.ObjectId);
			}
			ObjectGraphDepthFirst objectGraphDepthFirst = new ObjectGraphDepthFirst(this);
			foreach (ObjectNode node in objectGraphDepthFirst)
			{
				if (!hashSet.Contains(node.ObjectId))
				{
					continue;
				}
				IEnumerable<ObjectId> enumerable = node.PersistedObjectLoadState.ObjectStates.SelectMany((Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> tuple) => (IEnumerable<ObjectId>)tuple.Item1.ObjectRefs);
				IEnumerable<CellId> source = node.PersistedObjectLoadState.ObjectStates.SelectMany((Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> tuple) => (IEnumerable<CellId>)tuple.Item1.CellRefs);
				ObjectNode[] array3 = new ObjectNode[enumerable.Count()];
				int num2 = 0;
				foreach (ObjectId item2 in enumerable)
				{
					array3[num2] = findObject(node, item2, num2);
					num2++;
				}
				CellNode[] childCells = source.Select((CellId cellId) => base.TheCellGraph.FindChildCellNodeCreateIfNotExist(node, cellId)).ToArray();
				node.OnLoadChildEdges(array3, childCells);
			}
			_revisionLoaded = revisionIndexNode;
		}
	}

	public void SetObjectFetchBatches(IList<List<ObjectNode>> objectFetchBatches)
	{
		List<HashSet<DataElementId>> list = new List<HashSet<DataElementId>>();
		foreach (List<ObjectNode> objectFetchBatch in objectFetchBatches)
		{
			HashSet<DataElementId> item = new HashSet<DataElementId>(objectFetchBatch.SelectMany((ObjectNode node) => node.PersistedObjectLoadState.ObjectGroupsContainingThisObject));
			list.Add(item);
		}
		base.TheDataElementGraph.SetDataElementFetchBatches(list);
	}

	public virtual void Save(RevisionBuildStrategy revisionBuildStrategy)
	{
		using (new LogScope(ComponentId.CellGraph, Log.Level.VerboseEx, Log.LogFlags.LogElapsedTime, "Saving changes for CellId {0}", CellId))
		{
			bool flag = revisionBuildStrategy.HasFlag(RevisionBuildStrategy.Chain);
			DataElementGraph.RevisionBuilder revisionBuilder = new DataElementGraph.RevisionBuilder(base.TheDataElementGraph, RevisionId.New(), flag ? _revisionLoaded : null, SerialNumber.Nil, revisionBuildStrategy);
			Log.WriteTag(23659801u, ComponentId.CellGraph, Log.Level.VerboseEx, "Building revision id {0} ({1}, chain:{2})", revisionBuilder.RevisionId, revisionBuildStrategy, flag);
			foreach (ValueTuple<RootId, TrackDirty<ObjectNode>> rootIdChildrenWithTombstone in base.RootIdChildrenWithTombstones)
			{
				if (!flag || rootIdChildrenWithTombstone.Item2.Dirty)
				{
					revisionBuilder.AddRoot(rootIdChildrenWithTombstone.Item1, (rootIdChildrenWithTombstone.Item2.Value != null) ? rootIdChildrenWithTombstone.Item2.Value.ObjectId : ObjectId.Nil);
				}
			}
			foreach (ObjectNode item in new ObjectGraphDepthFirst(this, flag))
			{
				if (item.IsDirty)
				{
					Log.WriteTag(23659802u, ComponentId.CellGraph, Log.Level.VerboseEx, "Adding object {0}", item.ObjectId);
					ObjectSaveStateInternal objectSaveStateInternal = new ObjectSaveStateInternal(item.ObjectId, item.ChangeFrequency, item.PersistedObjectLoadState);
					item.OnSaveObject(objectSaveStateInternal);
					ImmutableList<ObjectId> objectRefs = ImmutableList.CreateRange<ObjectId>(item.ChildObjects.Select((ObjectNode node) => node.ObjectId));
					ImmutableList<CellId> cellRefs = ImmutableList.CreateRange<CellId>(item.ChildCells.Select((CellNode node) => node.CellId));
					objectSaveStateInternal.SetReferencesForPartition(PartitionId.Default, objectRefs, cellRefs);
					foreach (KeyValuePair<DataElementId, Atom> dataForOdb in objectSaveStateInternal.GetDataForOdbs())
					{
						base.TheDataElementGraph.AddDataElementNode(new ObjectDataBlob(dataForOdb.Key, SerialNumber.New(), dataForOdb.Value));
					}
					item.PersistedObjectLoadState = objectSaveStateInternal.BuildLoadState();
				}
				item.PersistedObjectLoadState.AddToRevisionBuilder(revisionBuilder, !flag);
			}
			if (revisionBuilder.PendingObjects.Count == 0 && revisionBuilder.PendingRoots.Count == 0 && _revisionLoaded != null)
			{
				return;
			}
			DataElementGraph.RevisionIndexNode revisionIndexNode = revisionBuilder.FinishBuild();
			foreach (ObjectNode item2 in new ObjectGraphDepthFirst(this))
			{
				item2.PersistedObjectLoadState.UpdateObjectGroupsFromRevisionBuilder(base.TheDataElementGraph, revisionBuilder);
			}
			CellManifest.Builder builder = new CellManifest.Builder();
			builder.CurrrentRevisionId = revisionIndexNode.RevisionId;
			CellManifest dataElement = builder.FinishBuild();
			DataElementGraph.DataElementNode child = base.TheDataElementGraph.AddDataElementNode(dataElement);
			base.TheDataElementGraph.FindIndexNode(new IndexNodeId(CellId)).SetChild(child);
			_revisionLoaded = revisionIndexNode;
		}
	}

	protected virtual ObjectNode OnCreateRootObjectForLoad(RootId rootId, ObjectId objectId, ObjectLoadState objectLoadState)
	{
		return OnCreateChildNodeForLoad(null, objectId, objectLoadState);
	}

	public virtual ObjectNode OnCreateChildNodeForLoad(ObjectNode parent, ObjectId childObjectId, ObjectLoadState objectLoadState)
	{
		if (!OnDefineClassIdTable.LookupByItem2(AdvancedObjectNode.GetClassIdFromLoadState(objectLoadState), out var item))
		{
			throw new ErrorExceptionTag(23659803u, base.TheGraph.SchemaError);
		}
		return (ObjectNode)Activator.CreateInstance(item, childObjectId);
	}

	public virtual bool OnVerifyValidRoot(RootId rootId, ObjectNode objNode)
	{
		return true;
	}

	protected override void OnAfterConnect(NodeParent nodeParent)
	{
		base.OnAfterConnect(nodeParent);
		if (nodeParent.TheKind != NodeParent.Kind.Node)
		{
			throw new CatastrophicBugException();
		}
		CellGraphNode node = nodeParent.Node;
		if (!(node is ObjectNode) && !(node is RootCellGraphNode))
		{
			throw new CatastrophicBugException();
		}
		base.TheCellGraph.OnChildCellConnect(this);
	}

	protected override void OnBeforeDisconnect(NodeParent nodeParent)
	{
		base.OnBeforeDisconnect(nodeParent);
		if (base.Parents.Count == 1)
		{
			base.TheCellGraph.OnChildCellDisconnect(this);
		}
	}

	protected override void SetTopologyDirty()
	{
		checked
		{
			_cellChangeCount++;
			base.SetTopologyDirty();
		}
	}

	protected override void OnEnsureLoaded()
	{
		EnsureLoaded();
	}

	internal void OnChildObjectConnect(ObjectNode objectNode)
	{
		_objectNodes[objectNode.ObjectId] = objectNode;
	}

	internal void OnChildObjectDisconnect(ObjectNode objectNode)
	{
		_objectNodes.Remove(objectNode.ObjectId);
	}
}
