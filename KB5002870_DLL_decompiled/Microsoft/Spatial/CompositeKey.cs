using System;

namespace Microsoft.Spatial;

internal class CompositeKey<T1, T2> : IEquatable<CompositeKey<T1, T2>>
{
	private readonly T1 first;

	private readonly T2 second;

	public CompositeKey(T1 first, T2 second)
	{
		this.first = first;
		this.second = second;
	}

	public static bool operator ==(CompositeKey<T1, T2> left, CompositeKey<T1, T2> right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(CompositeKey<T1, T2> left, CompositeKey<T1, T2> right)
	{
		return !object.Equals(left, right);
	}

	public bool Equals(CompositeKey<T1, T2> other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (object.Equals(other.first, first))
		{
			return object.Equals(other.second, second);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as CompositeKey<T1, T2>);
	}

	public override int GetHashCode()
	{
		return (first.GetHashCode() * 397) ^ second.GetHashCode();
	}
}
