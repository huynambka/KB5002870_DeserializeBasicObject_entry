using System.Diagnostics;

namespace Microsoft.AnalysisServices.Tabular;

[DebuggerDisplay("{value}")]
internal struct ObjectId
{
	private ulong value;

	public static ObjectId Null = 0uL;

	public static ObjectId Model = 1uL;

	public bool IsNull => value == 0;

	public ObjectId(ulong value)
	{
		this.value = value;
	}

	public static implicit operator ObjectId(ulong value)
	{
		return new ObjectId(value);
	}

	public static explicit operator ulong(ObjectId id)
	{
		return id.value;
	}

	public override string ToString()
	{
		return value.ToString();
	}

	public static ObjectId FromString(string value)
	{
		if (!ulong.TryParse(value, out var result))
		{
			throw Utils.CreateOopsException("Can't convert value '{0}' to ObjectId", value);
		}
		return new ObjectId(result);
	}

	public static ObjectId FromUInt64(ulong idValue)
	{
		return new ObjectId(idValue);
	}

	public static ObjectId FromInt32(int idValue)
	{
		return new ObjectId((ulong)idValue);
	}

	public override bool Equals(object other)
	{
		if (!(other is ObjectId))
		{
			return false;
		}
		return Equals((ObjectId)other);
	}

	public override int GetHashCode()
	{
		return value.GetHashCode();
	}

	public bool Equals(ObjectId other)
	{
		return value == other.value;
	}

	public static bool operator ==(ObjectId lhs, ObjectId rhs)
	{
		return lhs.value == rhs.value;
	}

	public static bool operator !=(ObjectId lhs, ObjectId rhs)
	{
		return lhs.value != rhs.value;
	}

	public static bool operator ==(ObjectId lhs, ulong rhs)
	{
		return lhs.value == rhs;
	}

	public static bool operator !=(ObjectId lhs, ulong rhs)
	{
		return lhs.value != rhs;
	}
}
