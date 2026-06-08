using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.BlobStorage;

namespace Cobalt;

public class RootCellGraphNode : CellGraphNodeWithRootIdChildren<CellNode>
{
	private bool _inRootLoad;

	public IEnumerable<Tuple<RootId, CellNode>> RootCells => base.RootIdChildren.Select((ValueTuple<RootId, CellNode> x) => new Tuple<RootId, CellNode>(x.Item1, x.Item2));

	public TCellNode GetRootCell<TCellNode>(RootId rootId, CellId? cellIdExpected, Func<CellGraph, CellId, TCellNode> createFunc, bool expectSingleRoot) where TCellNode : CellNode
	{
		Func<TCellNode> funcCreateNew = ((createFunc == null) ? null : ((Func<TCellNode>)(() => createFunc(base.TheCellGraph, cellIdExpected ?? CellId.New(base.TheDataElementGraph.ExtendedGuidAllocator)))));
		return GetChildByRootId(rootId, expectSingleRoot, funcCreateNew, cellIdExpected.HasValue ? ((Func<CellNode, bool>)delegate(CellNode x)
		{
			CellId cellId = x.CellId;
			CellId? cellId2 = cellIdExpected;
			return cellId == cellId2;
		}) : null);
	}

	public void SetRootObject(RootId rootId, CellNode cellNode)
	{
		AddChild(rootId, cellNode);
	}

	public void RemoveRoot(RootId rootId)
	{
		DisconnectChild(rootId);
	}

	public void RemoveAllRoots()
	{
		ValueTuple<RootId, CellNode>[] array = base.RootIdChildren.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			ValueTuple<RootId, CellNode> valueTuple = array[i];
			RemoveRoot(valueTuple.Item1);
		}
	}

	public override bool NodeEquals(GraphNode<CellGraphNode, CellGraph> other)
	{
		return true;
	}

	protected override void SetTopologyDirty()
	{
		base.SetTopologyDirty();
		base.TheGraph.OnChangeEvent();
	}

	public void Load(bool overwriteWithNothing = false, CellGraphLoadMetrics metrics = null)
	{
		if (_inRootLoad)
		{
			return;
		}
		using (new Graph<CellGraphNode, CellGraph>.AutoLoadSuspender(base.TheGraph))
		{
			try
			{
				_inRootLoad = true;
				base.TheCellGraph.SetLoadInProgress();
				if (overwriteWithNothing)
				{
					RemoveAllRoots();
					return;
				}
				DataElementGraph.StorageManifestNode childStorageManifestNode = base.TheDataElementGraph.RootNode.ChildStorageManifestNode;
				IEnumerable<KeyValuePair<RootId, CellId>> enumerable = ((childStorageManifestNode != null) ? childStorageManifestNode.TheStorageManifest.RootCells : Enumerable.Empty<KeyValuePair<RootId, CellId>>());
				List<ValueTuple<CellNode, RootId>> list = new List<ValueTuple<CellNode, RootId>>();
				foreach (KeyValuePair<RootId, CellId> item in enumerable)
				{
					if (!item.Value.IsNil)
					{
						CellNode cellNode = base.TheCellGraph.FindCellNode<CellNode>(item.Value, nullIfNotExist: true);
						if (cellNode == null)
						{
							cellNode = base.TheCellGraph.OnInstantiateRootCellInternal(new RootAndCellId(item.Key, item.Value));
						}
						list.Add(new ValueTuple<CellNode, RootId>(cellNode, item.Key));
					}
				}
				SetChildren(list, setDirty: false);
				foreach (CellNode item2 in new CellGraphDepthFirst(this, onlyDirtyTopology: false, onlyLoaded: true))
				{
					item2.Load(metrics);
				}
			}
			finally
			{
				_inRootLoad = false;
				base.TheCellGraph.ClearLoadInProgress();
			}
		}
	}

	public void Save(RevisionBuildStrategy revisionBuildStrategy, ArrayGuid? schemaIdUpdate, ExtendedCoherencyMode extendedCoherencyMode, StoreUpdateOptions options)
	{
		using (new PushExtendedGuidAllocator(base.TheDataElementGraph.ExtendedGuidAllocator))
		{
			if (base.IsTopologyDirty)
			{
				base.TheDataElementGraph.StartUpdateTransaction(extendedCoherencyMode, options);
				SaveInternal(revisionBuildStrategy, schemaIdUpdate);
				Log.WriteTag(23659794u, ComponentId.CellGraph, Log.Level.VerboseEx, "Committing DEG");
				base.TheDataElementGraph.CommitChanges();
				ClearTopologyDirty();
			}
		}
	}

	internal void SaveInternal(RevisionBuildStrategy revisionBuildStrategy, ArrayGuid? schemaIdUpdate)
	{
		if (!base.IsTopologyDirty)
		{
			return;
		}
		StorageManifest storageManifest = ((base.TheDataElementGraph.RootNode.ChildStorageManifestNode != null) ? base.TheDataElementGraph.RootNode.ChildStorageManifestNode.TheStorageManifest : null);
		bool flag = false;
		StorageManifest.Builder builder = new StorageManifest.Builder(DataElementId.New(), SerialNumber.New());
		if (schemaIdUpdate.HasValue && builder.SchemaId != schemaIdUpdate.Value)
		{
			Log.WriteTag(23659795u, ComponentId.CellGraph, Log.Level.VerboseEx, "Updating schema id to {0}", schemaIdUpdate.Value);
			builder.SchemaId = schemaIdUpdate.Value;
			flag = true;
		}
		else
		{
			builder.SchemaId = storageManifest?.SchemaId ?? ArrayGuid.Empty;
		}
		bool flag2 = false;
		Dictionary<RootId, CellId> dictionary = new Dictionary<RootId, CellId>();
		foreach (ValueTuple<RootId, TrackDirty<CellNode>> rootIdChildrenWithTombstone in base.RootIdChildrenWithTombstones)
		{
			dictionary.Add(rootIdChildrenWithTombstone.Item1, (rootIdChildrenWithTombstone.Item2.Value != null) ? rootIdChildrenWithTombstone.Item2.Value.CellId : CellId.Nil);
			if (rootIdChildrenWithTombstone.Item2.Dirty)
			{
				flag2 = true;
				Log.WriteTag(23659796u, ComponentId.CellGraph, Log.Level.VerboseEx, "Updating root id {0} to {1}", rootIdChildrenWithTombstone.Item1, rootIdChildrenWithTombstone.Item2);
			}
		}
		if (!flag2 && storageManifest != null)
		{
			foreach (KeyValuePair<RootId, CellId> rootCell in storageManifest.RootCells)
			{
				if (!dictionary.TryGetValue(rootCell.Key, out var value) || value != rootCell.Value)
				{
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			foreach (KeyValuePair<RootId, CellId> item in dictionary)
			{
				builder.RootCells[item.Key] = item.Value;
			}
			flag = true;
		}
		StorageManifest dataElement = builder.FinishBuild();
		if (flag)
		{
			Log.WriteTag(23659797u, ComponentId.CellGraph, Log.Level.VerboseEx, "Updating storage manifest");
			DataElementGraph.DataElementNode child = base.TheDataElementGraph.AddDataElementNode(dataElement);
			base.TheDataElementGraph.RootNode.SetChild(child);
		}
		SimpleGraph<Tuple<CellId, CellNode>> simpleGraph = new SimpleGraph<Tuple<CellId, CellNode>>();
		Dictionary<CellId, SimpleGraph<Tuple<CellId, CellNode>>.Node> dictionary2 = new Dictionary<CellId, SimpleGraph<Tuple<CellId, CellNode>>.Node>();
		CellGraphDepthFirst cellGraphDepthFirst = new CellGraphDepthFirst(this, onlyDirtyTopology: true);
		foreach (CellNode item2 in cellGraphDepthFirst)
		{
			CellId parentCellId = cellGraphDepthFirst.Iterator.ParentCellId;
			SimpleGraph<Tuple<CellId, CellNode>>.Node node = (parentCellId.IsNil ? null : dictionary2[parentCellId]);
			SimpleGraph<Tuple<CellId, CellNode>>.Node node2 = new SimpleGraph<Tuple<CellId, CellNode>>.Node(new Tuple<CellId, CellNode>(cellGraphDepthFirst.Iterator.CurrentCellId, item2));
			dictionary2.Add(node2.Value.Item1, node2);
			if (node == null)
			{
				simpleGraph.AddRoot(node2);
			}
			else
			{
				node.AddChild(node2);
			}
		}
		IList<SimpleGraph<Tuple<CellId, CellNode>>.Node> source = simpleGraph.TopologicalSort();
		foreach (SimpleGraph<Tuple<CellId, CellNode>>.Node item3 in source.Reverse())
		{
			item3.Value.Item2.Save(revisionBuildStrategy);
		}
	}
}
