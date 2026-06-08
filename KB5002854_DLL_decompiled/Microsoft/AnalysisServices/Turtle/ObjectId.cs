using System.Diagnostics;

namespace Microsoft.AnalysisServices.Turtle;

[DebuggerDisplay("{value}")]
public struct ObjectId
{
	public ulong value;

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

	public override string ToString()
	{
		return value.ToString();
	}

	public override bool Equals(object other)
	{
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
