using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Serializable]
public struct IndexNodeId : IEquatable<IndexNodeId>, IComparable<IndexNodeId>, IBinaryPrimitive
{
	public static readonly IndexNodeId Nil = default(IndexNodeId);

	private readonly IndexNodeType _indexNodeType;

	private readonly BinaryId _binaryId;

	public static IndexNodeId Root => new IndexNodeId(IndexNodeType.Root, DataElementGraphNodeId.Root.Value);

	public bool IsRoot => _indexNodeType == IndexNodeType.Root;

	public IndexNodeType IndexNodeType => _indexNodeType;

	public ulong StandardSerializedSize => _binaryId.StandardSerializedSize;

	public byte[] ToByteArray => _binaryId.ToLegacyByteArray();

	public BinaryId ToBinaryId => _binaryId;

	public bool IsNil => IndexNodeType == IndexNodeType.Nil;

	public static BinaryId RootKeyExtendedGuid => new BinaryId(new ExtendedGuid("{{4d9eb530-4da4-4f43-b859-b31cc0700665}, 1}"));

	public static IndexNodeId Create(BinaryId binaryId)
	{
		if (binaryId == DataElementGraphNodeId.Root.Value)
		{
			return new IndexNodeId(IndexNodeType.Root, binaryId);
		}
		if (binaryId.IsExtendedGuid)
		{
			return new IndexNodeId(IndexNodeType.RevisionId, binaryId);
		}
		if (binaryId.IsExtendedGuidPair)
		{
			return new IndexNodeId(IndexNodeType.CellId, binaryId);
		}
		return new IndexNodeId(IndexNodeType.Generic, binaryId);
	}

	public static IndexNodeId Create(BinaryId binaryId, IndexNodeType type)
	{
		return new IndexNodeId(type, binaryId);
	}

	[AutoRandomConstructor]
	public IndexNodeId(RevisionId revisionId)
	{
		_indexNodeType = IndexNodeType.RevisionId;
		_binaryId = new BinaryId(revisionId.Value);
	}

	[AutoRandomConstructor]
	public IndexNodeId(CellId cellId)
	{
		_indexNodeType = IndexNodeType.CellId;
		_binaryId = new BinaryId(cellId.Context, cellId.Value);
	}

	public IndexNodeId(ExtendedGuid extendedGuid)
	{
		_indexNodeType = IndexNodeType.Generic;
		_binaryId = new BinaryId(extendedGuid);
	}

	public RevisionId AsRevisionId()
	{
		if (_indexNodeType != IndexNodeType.RevisionId)
		{
			throw new InvalidOperationException("Key is not of type RevisionId");
		}
		return new RevisionId(_binaryId.AsExtendedGuid);
	}

	public CellId AsCellId()
	{
		if (_indexNodeType != IndexNodeType.CellId)
		{
			throw new InvalidOperationException("Key is not of type CellId");
		}
		Tuple<ExtendedGuid, ExtendedGuid> tuple = _binaryId.AsExtendedGuidPair();
		return new CellId(tuple.Item1, tuple.Item2);
	}

	public ExtendedGuid AsExtendedGuid()
	{
		if (_indexNodeType != IndexNodeType.Generic)
		{
			throw new InvalidOperationException("Key is not of type Generic");
		}
		return _binaryId.AsExtendedGuid;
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
		return Equals((IndexNodeId)right);
	}

	public bool Equals(IndexNodeId right)
	{
		if (IndexNodeType == right.IndexNodeType)
		{
			return _binaryId == right._binaryId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _binaryId.GetHashCode();
	}

	public static bool operator ==(IndexNodeId compare1, IndexNodeId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(IndexNodeId compare1, IndexNodeId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public int CompareTo(IndexNodeId other)
	{
		if (IndexNodeType != other.IndexNodeType)
		{
			return IndexNodeType.CompareTo(other.IndexNodeType);
		}
		return _binaryId.CompareTo(other._binaryId);
	}

	public override string ToString()
	{
		if (_indexNodeType == IndexNodeType.Nil)
		{
			return "Nil";
		}
		if (_indexNodeType == IndexNodeType.Root)
		{
			return "Root";
		}
		if (_indexNodeType == IndexNodeType.CellId)
		{
			return "CellId:" + AsCellId();
		}
		if (_indexNodeType == IndexNodeType.RevisionId)
		{
			return "RevisionId:" + AsRevisionId();
		}
		if (_indexNodeType == IndexNodeType.Generic)
		{
			return "Generic:" + AsExtendedGuid();
		}
		return "Unknown";
	}

	public void ThrowNotFoundError()
	{
		switch (IndexNodeType)
		{
		case IndexNodeType.Root:
			throw new ErrorExceptionTag(24524444u, ErrorValue.ReferencedRootNotFound);
		case IndexNodeType.CellId:
			throw new ErrorExceptionTag(24524445u, ErrorValue.ReferencedCellNotFound);
		case IndexNodeType.RevisionId:
			throw new ErrorExceptionTag(24524446u, ErrorValue.ReferencedRevisionNotFound);
		default:
			throw new ErrorExceptionTag(24524447u, ErrorValue.ReferencedIndexNodeNotFound);
		}
	}

	public byte[] BinarySerialize()
	{
		if ((_indexNodeType == IndexNodeType.Generic || _indexNodeType == IndexNodeType.RevisionId) && _binaryId.IsNil)
		{
			return ExtendedGuid.Nil.ToByteArray();
		}
		return _binaryId.ToLegacyByteArray();
	}

	public static IndexNodeId BinaryDeserialize(byte[] keyData)
	{
		if (keyData.Length == 20)
		{
			return Create(BinaryId.FromGuidFollowedByUInt32Postfix(keyData));
		}
		return Create(new BinaryId(keyData));
	}

	public static IndexNodeId ReadFromBinary(CobaltBinaryReader reader)
	{
		return BinaryDeserialize(ByteArrayBinarySerializer.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, IndexNodeId value)
	{
		ByteArrayBinarySerializer.WriteToBinary(writer, value.BinarySerialize());
	}

	public static ulong GetBinarySerializedSize(IndexNodeId value)
	{
		return ByteArrayBinarySerializer.GetBinarySerializedSize(value.BinarySerialize());
	}

	private IndexNodeId(IndexNodeType indexNodeType, BinaryId binaryId)
	{
		_indexNodeType = indexNodeType;
		_binaryId = binaryId;
	}
}
