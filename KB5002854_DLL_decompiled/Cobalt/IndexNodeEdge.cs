using System;
using Cobalt.Base;

namespace Cobalt;

public struct IndexNodeEdge : IEquatable<IndexNodeEdge>, IDiagnosticDumpable
{
	private readonly DataElementGraphNodeId _sourceNodeId;

	private readonly DataElementGraphNodeId _targetNodeId;

	private readonly BinaryId _edgeId;

	private readonly SerialNumber _serialNumber;

	public bool IsRoot => _sourceNodeId.AsIndexNodeId.IsRoot;

	public DataElementGraphNodeId SourceNodeId => _sourceNodeId;

	public DataElementGraphNodeId TargetNodeId => _targetNodeId;

	public BinaryId EdgeId => _edgeId;

	public SerialNumber SerialNumber => _serialNumber;

	public FormattedString DiagnosticDumpName => "IndexNodeEdge";

	public ulong StandardSerializedSize => checked(SourceNodeId.Value.StandardSerializedSize + (TargetNodeId.IsNil ? 20 : TargetNodeId.Value.StandardSerializedSize) + EdgeId.StandardSerializedSize + SerialNumber.StandardSerializedSize);

	public IndexNodeEdge(DataElementGraphNodeId sourceNodeId, DataElementGraphNodeId targetNodeId, BinaryId edgeId, SerialNumber serialNumber)
	{
		if (sourceNodeId == DataElementGraphNodeId.Nil)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (sourceNodeId == DataElementGraphNodeId.Root && edgeId != BinaryId.Nil)
		{
			throw new ArgumentException("Invalid root/edge combination");
		}
		_sourceNodeId = sourceNodeId;
		_targetNodeId = targetNodeId;
		_edgeId = edgeId;
		_serialNumber = serialNumber;
	}

	public static IndexNodeEdge CreateRoot(DataElementGraphNodeId targetNodeId, SerialNumber serialNumber)
	{
		return new IndexNodeEdge(targetNodeId, serialNumber);
	}

	private IndexNodeEdge(DataElementGraphNodeId targetNodeId, SerialNumber serialNumber)
	{
		_sourceNodeId = DataElementGraphNodeId.Root;
		_targetNodeId = targetNodeId;
		_edgeId = BinaryId.Nil;
		_serialNumber = serialNumber;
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
		return Equals((IndexNodeEdge)right);
	}

	public bool Equals(IndexNodeEdge right)
	{
		if (_sourceNodeId == right._sourceNodeId && _targetNodeId == right._targetNodeId && _edgeId == right._edgeId)
		{
			return _serialNumber == right._serialNumber;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(_sourceNodeId.GetHashCode(), _targetNodeId.GetHashCode(), _edgeId.GetHashCode(), _serialNumber.GetHashCode());
	}

	public static bool operator ==(IndexNodeEdge compare1, IndexNodeEdge compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(IndexNodeEdge compare1, IndexNodeEdge compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return $"Edge:{SourceNodeId}({TargetNodeId}->{EdgeId})({SerialNumber})";
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("SourceNodeId", SourceNodeId);
		diagnosticDumpTable.AddRow("TargetNodeId", TargetNodeId);
		diagnosticDumpTable.AddRow("EdgeId", EdgeId);
		diagnosticDumpTable.AddRow("SerialNumber", SerialNumber);
		return diagnosticDumpTable;
	}
}
