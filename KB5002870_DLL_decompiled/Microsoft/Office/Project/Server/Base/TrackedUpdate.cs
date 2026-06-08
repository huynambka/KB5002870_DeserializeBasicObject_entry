using System;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
public abstract class TrackedUpdate : IComparable
{
	private static ulong _index;

	private ulong _orderIndex;

	protected TrackedUpdate()
	{
		_orderIndex = _index++;
	}

	public int CompareTo(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			throw new ArgumentNullException("obj");
		}
		TrackedUpdate trackedUpdate = obj as TrackedUpdate;
		if (object.ReferenceEquals(null, trackedUpdate))
		{
			throw new ArgumentException("Object must be a TrackedUpdate or type that derives from it.", "obj");
		}
		return _orderIndex.CompareTo(trackedUpdate._orderIndex);
	}

	public override bool Equals(object obj)
	{
		return this == obj as TrackedUpdate;
	}

	public override int GetHashCode()
	{
		return _orderIndex.GetHashCode();
	}

	public static bool operator ==(TrackedUpdate update1, TrackedUpdate update2)
	{
		if (object.ReferenceEquals(null, update1))
		{
			return object.ReferenceEquals(null, update2);
		}
		if (object.ReferenceEquals(null, update2))
		{
			return false;
		}
		return update1.CompareTo(update2) == 0;
	}

	public static bool operator !=(TrackedUpdate update1, TrackedUpdate update2)
	{
		return !(update1 == update2);
	}

	public static bool operator <(TrackedUpdate left, TrackedUpdate right)
	{
		if (object.ReferenceEquals(null, left))
		{
			throw new ArgumentNullException("left");
		}
		return left.CompareTo(right) < 0;
	}

	public static bool operator >(TrackedUpdate left, TrackedUpdate right)
	{
		if (object.ReferenceEquals(null, left))
		{
			throw new ArgumentNullException("left");
		}
		return left.CompareTo(right) > 0;
	}
}
