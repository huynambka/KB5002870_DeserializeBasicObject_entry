using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.Base;

[BinarySerializerForThisType(typeof(BinarySerializer))]
public struct LockId : IEquatable<LockId>, IComparable<LockId>, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<LockId>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, LockId value)
		{
			LockId.WriteToBinary(writer, value);
		}

		public LockId ReadFromBinary(CobaltBinaryReader reader)
		{
			return LockId.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(LockId value)
		{
			return LockId.GetBinarySerializedSize(value);
		}
	}

	public static readonly LockId Empty = new LockId(string.Empty);

	public static readonly LockId EmptyGuid = new LockId(Guid.Empty.ToString());

	private readonly string _lockId;

	public LockId(string value)
	{
		if (Guid.TryParse(value, out var result))
		{
			_lockId = result.ToString();
		}
		else
		{
			_lockId = value;
		}
	}

	public LockId(ArrayGuid guid)
		: this(guid.ToString())
	{
	}

	[RandomFactory]
	public static LockId CreateRandom(Random random)
	{
		if (random.Next(0, 9) <= 0)
		{
			return EmptyGuid;
		}
		return CreateFromNewGuid();
	}

	public static LockId CreateFromNewGuid()
	{
		return new LockId(Guid.NewGuid());
	}

	public static implicit operator LockId(Guid guid)
	{
		return new LockId(guid);
	}

	public bool IsEmpty()
	{
		if (!string.IsNullOrWhiteSpace(_lockId))
		{
			return this == EmptyGuid;
		}
		return true;
	}

	public Guid? ToGuid()
	{
		if (!Guid.TryParse(_lockId, out var result))
		{
			return null;
		}
		return result;
	}

	public override string ToString()
	{
		return _lockId;
	}

	public string ToString(IFormatProvider provider)
	{
		return _lockId.ToString(provider);
	}

	public int CompareTo(LockId other)
	{
		if (_lockId == null)
		{
			if (other._lockId != null)
			{
				return -1;
			}
			return 0;
		}
		if (other._lockId == null)
		{
			return 1;
		}
		return string.Compare(_lockId, other._lockId, StringComparison.OrdinalIgnoreCase);
	}

	public bool Equals(LockId other)
	{
		return string.Equals(_lockId, other._lockId, StringComparison.OrdinalIgnoreCase);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is LockId)
		{
			return Equals((LockId)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _lockId.GetHashCode();
	}

	public static bool operator ==(LockId left, LockId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(LockId left, LockId right)
	{
		return !left.Equals(right);
	}

	public static LockId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new LockId(StringBinarySerializer.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, LockId value)
	{
		StringBinarySerializer.WriteToBinary(writer, value._lockId);
	}

	public static ulong GetBinarySerializedSize(LockId value)
	{
		return StringBinarySerializer.GetBinarySerializedSize(value._lockId);
	}
}
