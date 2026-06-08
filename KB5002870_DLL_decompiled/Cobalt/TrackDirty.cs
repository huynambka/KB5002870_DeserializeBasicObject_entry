using System;
using System.Collections.Generic;

namespace Cobalt;

public struct TrackDirty<TValue> : IEquatable<TrackDirty<TValue>>
{
	private readonly TValue _value;

	private readonly bool _dirty;

	public TValue Value => _value;

	public bool Dirty => _dirty;

	public TrackDirty(TValue value)
	{
		_value = value;
		_dirty = false;
	}

	public TrackDirty(TValue value, bool dirty)
	{
		_value = value;
		_dirty = dirty;
	}

	public static implicit operator TValue(TrackDirty<TValue> trackDirty)
	{
		return trackDirty.Value;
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
		return Equals((TrackDirty<TValue>)right);
	}

	public bool Equals(TrackDirty<TValue> other)
	{
		return EqualityComparer<TValue>.Default.Equals(Value, other.Value);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(TrackDirty<TValue> compare1, TrackDirty<TValue> compare2)
	{
		return EqualityComparer<TValue>.Default.Equals(compare1.Value, compare2.Value);
	}

	public static bool operator !=(TrackDirty<TValue> compare1, TrackDirty<TValue> compare2)
	{
		return !EqualityComparer<TValue>.Default.Equals(compare1.Value, compare2.Value);
	}

	public override string ToString()
	{
		return string.Format("{0}{1}", Value, Dirty ? "*" : "");
	}
}
