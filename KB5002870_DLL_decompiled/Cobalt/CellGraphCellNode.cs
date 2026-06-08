using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public abstract class CellGraphCellNode : CellGraphNodeNew
{
	private bool _loadedPendingConnect;

	private int _cellChangeCount;

	private DelayLoadedChildren<CellGraphObjectNode, RootId> _children;

	public CellId CellId { get; private set; }

	public CellNodeX CellNodeX => base.TheGraph?.DataElementGraph.GetNode<CellNodeX>(new DataElementGraphNodeId(CellId));

	public RevisionNode CurrentRevision => CellNodeX?.RevisionNode;

	public RevisionId CurrentRevisionId
	{
		get
		{
			if (CurrentRevision == null)
			{
				return RevisionId.Nil;
			}
			return CurrentRevision.RevisionId;
		}
	}

	public int CountOfRoots => _children.Count;

	public IEnumerable<RootId> RootIds => _children.IdsAndEdges.Select((ValueTuple<BinaryId, RootId> x) => x.Item2);

	public IEnumerable<ValueTuple<CellGraphObjectNode, RootId>> RootObjects => _children.ChildrenAndEdgesForceLoad;

	public int CellChangeCount => _cellChangeCount;

	public override BinaryId Id => new IndexNodeId(CellId).ToBinaryId;

	protected override PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.IDelayLoadedChildren DerivedDelayLoadedChildrenX => _children;

	protected override bool IsDelayLoadedChildrenXImplemented => true;

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Unordered;

	protected CellGraphCellNode()
		: this(CellId.New())
	{
	}

	protected CellGraphCellNode(CellId id, bool isLoading = false)
		: base(isLoading ? 1073741823 : 0)
	{
		CellId = id;
		if (!isLoading)
		{
			_children = new DelayLoadedChildren<CellGraphObjectNode, RootId>(this);
		}
		_loadedPendingConnect = isLoading;
	}

	public CellGraphObjectNode GetRootObject(RootId rootId)
	{
		return _children.GetChildByEdgeData<CellGraphObjectNode>(rootId, expectSingleChild: false, null, null);
	}

	public TObjectNode GetRootObject<TObjectNode>(RootId rootId) where TObjectNode : CellGraphObjectNode
	{
		CellGraphObjectNode childByEdgeData = _children.GetChildByEdgeData<CellGraphObjectNode>(rootId, expectSingleChild: false, null, null);
		if (childByEdgeData == null)
		{
			return null;
		}
		if (!(childByEdgeData is TObjectNode result))
		{
			throw new ErrorExceptionTag(34939778u, ErrorValue.CellGraphSchemaInvalid);
		}
		return result;
	}

	public TObjectNode GetRootObjectCreateIfNotFound<TObjectNode>(RootId rootId, bool expectSingleRoot) where TObjectNode : CellGraphObjectNode, new()
	{
		TObjectNode val = GetRootObject<TObjectNode>(rootId);
		if (val == null)
		{
			if (expectSingleRoot && CountOfRoots > 0)
			{
				throw new ErrorExceptionTag(34939779u, base.TheGraph.SchemaError);
			}
			val = new TObjectNode();
			SetRootObject(rootId, val);
		}
		else if (expectSingleRoot & (CountOfRoots > 1))
		{
			throw new ErrorExceptionTag(34939780u, base.TheGraph.SchemaError);
		}
		return val;
	}

	public void SetRootObject(RootId rootId, CellGraphObjectNode objectNode)
	{
		_children.SetChildByEdgeData(rootId, objectNode, okToAdd: true);
	}

	public CellGraphCellNode WithRootObject(RootId rootId, CellGraphObjectNode objectNode)
	{
		_children.SetChildByEdgeData(rootId, objectNode, okToAdd: true);
		return this;
	}

	public void RemoveRoot(RootId rootId)
	{
		CellGraphObjectNode rootObject = GetRootObject(rootId);
		_children.Remove(rootObject);
	}

	internal void BumpChangeCount()
	{
		checked
		{
			_cellChangeCount++;
		}
	}

	public void SetObjectFetchBatches(IList<List<CellGraphObjectNode>> objectFetchBatches)
	{
	}

	public abstract CellGraphObjectNode LoadObject(CellId cellId, CellObject cellObject);

	protected override void OnBeforeConnect(NodeParent nodeParent)
	{
		if (_loadedPendingConnect)
		{
			RevisionObjectGraph revisionObjectGraph = nodeParent.ParentGraph.GetRevisionObjectGraph(CellId);
			if (revisionObjectGraph != null)
			{
				_children = new DelayLoadedChildren<CellGraphObjectNode, RootId>(this, ((IEnumerable<KeyValuePair<RootId, ObjectId>>)revisionObjectGraph.Roots).Select((KeyValuePair<RootId, ObjectId> kv) => new ValueTuple<BinaryId, RootId>(CellGraphNew.ObjectIdToBinaryId(CellId, kv.Value), kv.Key)));
			}
			else
			{
				_children = new DelayLoadedChildren<CellGraphObjectNode, RootId>(this);
			}
			_loadedPendingConnect = false;
		}
		base.OnBeforeConnect(nodeParent);
	}

	public override PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents GetContents()
	{
		return PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.NodeContents.Empty;
	}
}
