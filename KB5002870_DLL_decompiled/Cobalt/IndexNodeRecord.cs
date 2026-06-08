using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class IndexNodeRecord : IDiagnosticDumpable
{
	public class RecordBuilder
	{
		private readonly DataElementGraphNodeId _sourceNodeId;

		private readonly List<IndexNodeEdge> _edges;

		private IndexNodeType _type;

		public RecordBuilder(DataElementGraphNodeId sourceNodeId)
		{
			_sourceNodeId = sourceNodeId;
			_edges = new List<IndexNodeEdge>();
		}

		public void AddEdge(IndexNodeEdge edge, bool okToReplaceExisting)
		{
			if (edge.SourceNodeId != _sourceNodeId)
			{
				throw new ArgumentException();
			}
			if (_edges.TryFindFirst((IndexNodeEdge x) => x.EdgeId == edge.EdgeId, out var found, out var foundIndex))
			{
				if (found.TargetNodeId != edge.TargetNodeId && !okToReplaceExisting)
				{
					throw new InvalidOperationException();
				}
				_edges[foundIndex] = edge;
			}
			else
			{
				_edges.Add(edge);
			}
		}

		public void SetType(IndexNodeType type)
		{
			if (_type != type && _type != IndexNodeType.Nil)
			{
				throw new InvalidOperationException();
			}
			_type = type;
		}

		public bool HasEdge(BinaryId edgeId)
		{
			return _edges.Any((IndexNodeEdge x) => x.EdgeId == edgeId);
		}

		public IndexNodeRecord ToRecord()
		{
			if (_type == IndexNodeType.Nil)
			{
				throw new InvalidOperationException("Type has not been set");
			}
			if (_edges.Count == 0)
			{
				return new EmptyEdgeIndexNodeRecord(_type, _sourceNodeId);
			}
			if (_edges.Count == 1)
			{
				return new SingleEdgeIndexNodeRecord(_type, _edges[0]);
			}
			return new MultiEdgeIndexNodeRecord(_type, _edges);
		}
	}

	private class EmptyEdgeIndexNodeRecord : IndexNodeRecord
	{
		private readonly DataElementGraphNodeId _sourceNodeId;

		public override DataElementGraphNodeId NodeId => _sourceNodeId;

		public EmptyEdgeIndexNodeRecord(IndexNodeType type, DataElementGraphNodeId sourceNodeId)
			: base(type)
		{
			_sourceNodeId = sourceNodeId;
		}

		public override bool TryGetEdge(BinaryId edgeId, out IndexNodeEdge edge)
		{
			edge = default(IndexNodeEdge);
			return false;
		}

		public override IndexNodeEdge GetSingleEdge(BinaryId requiredEdgeId)
		{
			throw new ErrorExceptionTag(25294815u, ErrorValue.IndexNodeMustOnlyHaveSingleChild);
		}

		public override IndexNodeEdges GetEdges()
		{
			return IndexNodeEdges.GetEmpty(_sourceNodeId);
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetEdgesAsDictionary()
		{
			return EmptyReadOnlySortedDictionary<BinaryId, DataElementGraphNodeId>.Singleton;
		}
	}

	private class SingleEdgeIndexNodeRecord : IndexNodeRecord
	{
		private readonly IndexNodeEdge _edge;

		public override DataElementGraphNodeId NodeId => _edge.SourceNodeId;

		public SingleEdgeIndexNodeRecord(IndexNodeType type, IndexNodeEdge edge)
			: base(type)
		{
			_edge = edge;
		}

		public override bool TryGetEdge(BinaryId edgeId, out IndexNodeEdge edge)
		{
			if (edgeId != _edge.EdgeId)
			{
				edge = default(IndexNodeEdge);
				return false;
			}
			edge = _edge;
			return true;
		}

		public override IndexNodeEdge GetSingleEdge(BinaryId requiredEdgeId)
		{
			if (requiredEdgeId != _edge.EdgeId)
			{
				throw new ErrorExceptionTag(25294816u, ErrorValue.IndexNodeMustOnlyHaveSingleChild);
			}
			return _edge;
		}

		public override IndexNodeEdges GetEdges()
		{
			return new IndexNodeEdges(_edge);
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetEdgesAsDictionary()
		{
			return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(new KeyValuePair<BinaryId, DataElementGraphNodeId>(_edge.EdgeId, _edge.TargetNodeId).AsEnumerable());
		}
	}

	private class MultiEdgeIndexNodeRecord : IndexNodeRecord
	{
		private readonly Dictionary<BinaryId, IndexNodeEdge> _edges;

		public override DataElementGraphNodeId NodeId => _edges.First().Value.SourceNodeId;

		public MultiEdgeIndexNodeRecord(IndexNodeType type, IEnumerable<IndexNodeEdge> edges)
			: base(type)
		{
			_edges = edges.ToDictionary((IndexNodeEdge x) => x.EdgeId, (IndexNodeEdge x) => x);
		}

		public override bool TryGetEdge(BinaryId edgeId, out IndexNodeEdge edge)
		{
			return _edges.TryGetValue(edgeId, out edge);
		}

		public override IndexNodeEdge GetSingleEdge(BinaryId requiredEdgeId)
		{
			throw new ErrorExceptionTag(25294817u, ErrorValue.IndexNodeMustOnlyHaveSingleChild);
		}

		public override IndexNodeEdges GetEdges()
		{
			return new IndexNodeEdges(NodeId, _edges.Values);
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetEdgesAsDictionary()
		{
			return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(_edges.Select((KeyValuePair<BinaryId, IndexNodeEdge> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Key, kv.Value.TargetNodeId)));
		}
	}

	public abstract DataElementGraphNodeId NodeId { get; }

	public IndexNodeType Type { get; private set; }

	public FormattedString DiagnosticDumpName => "IndexNodeRecord";

	public abstract bool TryGetEdge(BinaryId edgeId, out IndexNodeEdge edge);

	public abstract IndexNodeEdge GetSingleEdge(BinaryId requiredEdgeId);

	public abstract IndexNodeEdges GetEdges();

	public abstract ISortedDictionary<BinaryId, DataElementGraphNodeId> GetEdgesAsDictionary();

	public uint ComputeCrc32Checksum(uint seed = 0u)
	{
		uint num = seed;
		foreach (IndexNodeEdge value in GetEdges().Values)
		{
			num = Crc32.ComputeChecksum(value.SourceNodeId.Value.ToByteArray(), num);
			num = Crc32.ComputeChecksum(value.EdgeId.ToByteArray(), num);
			num = Crc32.ComputeChecksum(value.TargetNodeId.Value.ToByteArray(), num);
		}
		return num;
	}

	public ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		ulong num = seed;
		foreach (IndexNodeEdge value in GetEdges().Values)
		{
			num = Crc64.ComputeChecksum(value.SourceNodeId.Value.ToByteArray(), num);
			num = Crc64.ComputeChecksum(value.EdgeId.ToByteArray(), num);
			num = Crc64.ComputeChecksum(value.TargetNodeId.Value.ToByteArray(), num);
		}
		return num;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Id", NodeId);
		diagnosticDumpTable.AddRow("Type", Type);
		diagnosticDumpTable.AddRow("Edges", GetEdges());
		return diagnosticDumpTable;
	}

	protected IndexNodeRecord(IndexNodeType type)
	{
		Type = type;
	}
}
