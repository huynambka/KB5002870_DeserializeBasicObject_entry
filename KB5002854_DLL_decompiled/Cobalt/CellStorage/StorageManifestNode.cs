using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class StorageManifestNode : DataElementNode
{
	private readonly DelayLoadedChildren<CellNodeX, RootId> _children;

	private ArrayGuid _schemaId;

	public ArrayGuid SchemaId
	{
		get
		{
			return _schemaId;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_schemaId = value;
		}
	}

	public IEnumerable<Tuple<RootId, CellNodeX>> RootCells => _children.ChildrenAndEdgesForceLoad.Select((ValueTuple<CellNodeX, RootId> x) => new Tuple<RootId, CellNodeX>(x.Item2, x.Item1));

	public IEnumerable<KeyValuePair<RootId, CellId>> RootCellIds => _children.ChildrenAndEdgesForceLoad.Select((ValueTuple<CellNodeX, RootId> x) => new KeyValuePair<RootId, CellId>(x.Item2, x.Item1.CellId));

	public override int CountOfChildren => _children.Count;

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Unordered;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 10u);

	public override ulong SerializedSize
	{
		get
		{
			checked
			{
				ulong num = 10 + SchemaId.StandardSerializedSize() + (ulong)CountOfChildren * (RootId.StandardSerializedSize + CellId.StandardSerializedSize + 10);
				return base.SerializedSize + num;
			}
		}
	}

	public StorageManifestNode(NewArgs newArgs = null)
		: base(newArgs)
	{
		_children = new DelayLoadedChildren<CellNodeX, RootId>(this);
	}

	public StorageManifestNode(StorageManifest storageManifest, int refCount)
		: base(storageManifest, refCount)
	{
		_schemaId = storageManifest.SchemaId;
		_children = new DelayLoadedChildren<CellNodeX, RootId>(this, storageManifest.RootCells.Select((KeyValuePair<RootId, CellId> kv) => new ValueTuple<DataElementGraphNodeId, RootId>(new DataElementGraphNodeId(kv.Value), kv.Key)));
	}

	public CellNodeX GetRootCell(RootId rootId)
	{
		for (int i = 0; i < _children.Count; i = checked(i + 1))
		{
			if (_children.GetEdgeData(i) == rootId)
			{
				return (CellNodeX)GetChild(i);
			}
		}
		return null;
	}

	public bool TryGetRootCell(RootId rootId, out CellNodeX cell)
	{
		cell = GetRootCell(rootId);
		return cell != null;
	}

	public void AddRootCell(RootId rootId, CellNodeX node)
	{
		_children.SetChildByEdgeData(rootId, node, okToAdd: true);
	}

	public StorageManifestNode WithSchemaId(ArrayGuid schemaId)
	{
		SchemaId = schemaId;
		return this;
	}

	public StorageManifestNode WithRootCell(RootId rootId, CellNodeX cellNode)
	{
		AddRootCell(rootId, cellNode);
		return this;
	}

	public StorageManifestNode WithRootCell(CellNodeX cellNode)
	{
		return WithRootCell(RootId.Default, cellNode);
	}

	public StorageManifestNode WithRootCell(RootId rootId, CellId cellId, CellManifestNode cellManifestNode)
	{
		return WithRootCell(rootId, new CellNodeX(cellId).WithCellManifest(cellManifestNode));
	}

	public StorageManifestNode WithRootCell(CellId cellId, CellManifestNode cellManifestNode)
	{
		return WithRootCell(RootId.Default, cellId, cellManifestNode);
	}

	public StorageManifestNode WithRootCell(CellManifestNode cellManifestNode)
	{
		return WithRootCell(RootId.Default, CellId.New(), cellManifestNode);
	}

	public override string ToString()
	{
		return $"[{GetType().Name}, Id:{Id}, Schema:{SchemaId}]";
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		return _children.GetChild(index, onlyIfLoaded);
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		return _children.GetChildId(index);
	}

	public override object GetEdgeDataForChild(int index)
	{
		return _children.GetEdgeData(index);
	}

	public override int GetContentHash()
	{
		return SchemaId.GetHashCode();
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is StorageManifestNode storageManifestNode))
		{
			return false;
		}
		return SchemaId == storageManifestNode.SchemaId;
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		_children.ResolveDelayLoadedChildren(nodeGetter);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("ScheamId", SchemaId);
	}

	protected override DataElement OnGetDataElement()
	{
		StorageManifest.Builder builder = new StorageManifest.Builder(Id, base.SerialNumber);
		builder.SchemaId = SchemaId;
		StorageManifest.Builder builder2 = builder;
		foreach (Tuple<RootId, CellNodeX> rootCell in RootCells)
		{
			builder2.RootCells[rootCell.Item1] = rootCell.Item2.CellId;
		}
		return builder2.FinishBuild();
	}
}
