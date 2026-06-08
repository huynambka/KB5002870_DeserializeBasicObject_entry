using System;
using System.Collections.Generic;

namespace Cobalt;

public struct ValueTuple<T1, T2> : IEquatable<ValueTuple<T1, T2>>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public ValueTuple(T1 item1, T2 item2)
	{
		Item1 = item1;
		Item2 = item2;
	}

	public bool Equals(ValueTuple<T1, T2> other)
	{
		if (EqualityComparer<T1>.Default.Equals(Item1, other.Item1))
		{
			return EqualityComparer<T2>.Default.Equals(Item2, other.Item2);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is ValueTuple<T1, T2>)
		{
			return Equals((ValueTuple<T1, T2>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (EqualityComparer<T1>.Default.GetHashCode(Item1) * 397) ^ EqualityComparer<T2>.Default.GetHashCode(Item2);
	}

	public static bool operator ==(ValueTuple<T1, T2> compare1, ValueTuple<T1, T2> compare2)
	{
		if (EqualityComparer<T1>.Default.Equals(compare1.Item1, compare2.Item1))
		{
			return EqualityComparer<T2>.Default.Equals(compare1.Item2, compare2.Item2);
		}
		return false;
	}

	public static bool operator !=(ValueTuple<T1, T2> compare1, ValueTuple<T1, T2> compare2)
	{
		if (EqualityComparer<T1>.Default.Equals(compare1.Item1, compare2.Item1))
		{
			return !EqualityComparer<T2>.Default.Equals(compare1.Item2, compare2.Item2);
		}
		return true;
	}

	public override string ToString()
	{
		return $"({Item1},{Item2})";
	}
}
public struct ValueTuple<T1, T2, T3> : IEquatable<ValueTuple<T1, T2, T3>>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public readonly T3 Item3;

	public ValueTuple(T1 item1, T2 item2, T3 item3)
	{
		Item1 = item1;
		Item2 = item2;
		Item3 = item3;
	}

	public bool Equals(ValueTuple<T1, T2, T3> other)
	{
		if (EqualityComparer<T1>.Default.Equals(Item1, other.Item1) && EqualityComparer<T2>.Default.Equals(Item2, other.Item2))
		{
			return EqualityComparer<T3>.Default.Equals(Item3, other.Item3);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is ValueTuple<T1, T2, T3>)
		{
			return Equals((ValueTuple<T1, T2, T3>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = EqualityComparer<T1>.Default.GetHashCode(Item1);
		hashCode = (hashCode * 397) ^ EqualityComparer<T2>.Default.GetHashCode(Item2);
		return (hashCode * 397) ^ EqualityComparer<T3>.Default.GetHashCode(Item3);
	}

	public static bool operator ==(ValueTuple<T1, T2, T3> compare1, ValueTuple<T1, T2, T3> compare2)
	{
		if (EqualityComparer<T1>.Default.Equals(compare1.Item1, compare2.Item1) && EqualityComparer<T2>.Default.Equals(compare1.Item2, compare2.Item2))
		{
			return EqualityComparer<T3>.Default.Equals(compare1.Item3, compare2.Item3);
		}
		return false;
	}

	public static bool operator !=(ValueTuple<T1, T2, T3> compare1, ValueTuple<T1, T2, T3> compare2)
	{
		if (EqualityComparer<T1>.Default.Equals(compare1.Item1, compare2.Item1) && EqualityComparer<T2>.Default.Equals(compare1.Item2, compare2.Item2))
		{
			return !EqualityComparer<T3>.Default.Equals(compare1.Item3, compare2.Item3);
		}
		return true;
	}

	public override string ToString()
	{
		return $"({Item1},{Item2},{Item3})";
	}
}
