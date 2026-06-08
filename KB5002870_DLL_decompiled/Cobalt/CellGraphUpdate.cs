using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public class CellGraphUpdate : PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>.PersistedGraphUpdateUsingLoadRevert
{
	public class CellUpdateInfo
	{
		private readonly CellGraphCellNode _cellNode;

		private readonly List<CellGraphObjectNode> _objectNodes;

		public CellUpdateInfo(CellGraphCellNode cellNode)
		{
			_cellNode = cellNode;
			_objectNodes = new List<CellGraphObjectNode>();
		}

		public void Add(CellGraphObjectNode objectNode)
		{
			_objectNodes.Add(objectNode);
		}

		public CellManifestNode Commit(DataElementGraphUpdate update, CellGraphNew.UpdateOptions updateOptions)
		{
			RevisionBuilder revisionBuilder = new RevisionBuilder(update, RevisionId.New(), updateOptions.Chain ? _cellNode.CurrentRevision : null, null, SerialNumber.Nil, updateOptions.RevisionBuildStrategy);
			foreach (CellGraphObjectNode objectNode in _objectNodes)
			{
				foreach (ObjectPartition item in objectNode.SaveToObjectPartitions())
				{
					revisionBuilder.UpdateObject(item);
				}
			}
			foreach (ValueTuple<CellGraphObjectNode, RootId> rootObject in _cellNode.RootObjects)
			{
				revisionBuilder.SetRoot(rootObject.Item2, rootObject.Item1.ObjectId);
			}
			RevisionNode revision = revisionBuilder.FinishBuild();
			CellManifestNode cellManifestNode = new CellManifestNode();
			cellManifestNode.Revision = revision;
			return cellManifestNode;
		}
	}

	private ArrayGuid? _schemaId;

	private readonly Dictionary<CellGraphNodeNew, object> _nodeUpdateData;

	private readonly Dictionary<CellGraphCellNode, CellUpdateInfo> _cellUpdateInfos = new Dictionary<CellGraphCellNode, CellUpdateInfo>();

	private readonly Dictionary<CellGraphCellNode, CellNodeX> _newCellNodes;

	private readonly CellGraphNew _graph;

	private readonly DataElementGraphUpdate _update;

	private readonly CellGraphNew.UpdateOptions _updateOptions;

	public CellGraphUpdate(CellGraphNew graph, CellGraphNew.UpdateOptions updateOptions)
		: base((PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>)graph)
	{
		_graph = graph;
		_update = graph.DataElementGraph.CreateUpdateTransaction();
		_updateOptions = updateOptions;
		_newCellNodes = new Dictionary<CellGraphCellNode, CellNodeX>();
		_cellUpdateInfos = new Dictionary<CellGraphCellNode, CellUpdateInfo>();
		_nodeUpdateData = new Dictionary<CellGraphNodeNew, object>();
		if (graph.SchemaId.IsEmpty && graph._requiredSchemaId.HasValue)
		{
			SetSchemaId(graph._requiredSchemaId.Value);
		}
	}

	public void SetSchemaId(ArrayGuid schemaId)
	{
		_schemaId = schemaId;
	}

	public CellNodeX GetCellNodeCreateIfNotExist(CellGraphCellNode cell)
	{
		if (_newCellNodes.TryGetValue(cell, out var value))
		{
			if (cell.CellNodeX != null && !object.ReferenceEquals(cell.CellNodeX, value))
			{
				throw new ShipAssertFailedException();
			}
		}
		else
		{
			value = cell.CellNodeX;
			if (value == null)
			{
				value = new CellNodeX(cell.CellId);
				_newCellNodes.Add(cell, value);
			}
		}
		return value;
	}

	public T GetNodeData<T>(CellGraphNodeNew node) where T : class, new()
	{
		if (!_nodeUpdateData.TryGetValue(node, out var value))
		{
			value = new T();
			_nodeUpdateData.Add(node, value);
		}
		if (!(value is T result))
		{
			throw new ShipAssertFailedException("Node data is of incorrect type");
		}
		return result;
	}

	protected override void OnPerformCommit(object commitArgs, IEnumerable<ValueTuple<CellGraphNodeNew, DirtyReason>> nodes, IDictionary<RootId, CellGraphCellNode> updatedRoots)
	{
		if (updatedRoots.Any() || _schemaId.HasValue)
		{
			StorageManifestNode storageManifestNode = new StorageManifestNode();
			storageManifestNode.SchemaId = (_schemaId.HasValue ? _schemaId.Value : _graph.SchemaId);
			StorageManifestNode storageManifestNode2 = storageManifestNode;
			foreach (KeyValuePair<RootId, CellGraphCellNode> root in _graph.GetRoots())
			{
				storageManifestNode2.AddRootCell(root.Key, GetCellNodeCreateIfNotExist(root.Value));
			}
			_graph.DataElementGraph.StorageManifest = storageManifestNode2;
		}
		foreach (CellGraphNodeNew item in nodes.Select((ValueTuple<CellGraphNodeNew, DirtyReason> x) => x.Item1))
		{
			if (item.Parents.Count == 0)
			{
				continue;
			}
			CellGraphCellNode cellGraphCellNode = item as CellGraphCellNode;
			CellGraphObjectNode cellGraphObjectNode = item as CellGraphObjectNode;
			if (cellGraphCellNode != null)
			{
				GetCellUpdateInfo(cellGraphCellNode);
				continue;
			}
			if (cellGraphObjectNode != null)
			{
				CellGraphCellNode containingCell = cellGraphObjectNode.GetContainingCell();
				if (containingCell == null)
				{
					throw new ShipAssertFailedException();
				}
				GetCellUpdateInfo(containingCell).Add(cellGraphObjectNode);
				continue;
			}
			throw new ShipAssertFailedException();
		}
		foreach (KeyValuePair<CellGraphCellNode, CellUpdateInfo> cellUpdateInfo in _cellUpdateInfos)
		{
			CellGraphCellNode key = cellUpdateInfo.Key;
			CellUpdateInfo value = cellUpdateInfo.Value;
			CellManifestNode cellManifest = value.Commit(_update, _updateOptions);
			CellNodeX cellNodeCreateIfNotExist = GetCellNodeCreateIfNotExist(key);
			cellNodeCreateIfNotExist.CellManifest = cellManifest;
		}
		_update.Commit();
	}

	protected override void OnRecordRevertState(CellGraphNodeNew node)
	{
	}

	public CellUpdateInfo GetCellUpdateInfo(CellGraphCellNode containingCell)
	{
		return ((IDictionary<CellGraphCellNode, CellUpdateInfo>)_cellUpdateInfos).GetAddIfNot(containingCell, (Func<CellUpdateInfo>)(() => new CellUpdateInfo(containingCell)));
	}
}
