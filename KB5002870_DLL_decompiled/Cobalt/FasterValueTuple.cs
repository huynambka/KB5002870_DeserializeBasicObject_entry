using System;

namespace Cobalt;

public struct FasterValueTuple<T1, T2> : IEquatable<FasterValueTuple<T1, T2>> where T1 : IEquatable<T1> where T2 : IEquatable<T2>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public FasterValueTuple(T1 item1, T2 item2)
	{
		Item1 = item1;
		Item2 = item2;
	}

	public bool Equals(FasterValueTuple<T1, T2> other)
	{
		if (Item1.Equals(other.Item1))
		{
			return Item2.Equals(other.Item2);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is FasterValueTuple<T1, T2>)
		{
			return Equals((FasterValueTuple<T1, T2>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Item1.GetHashCode() * 397) ^ Item2.GetHashCode();
	}

	public static bool operator ==(FasterValueTuple<T1, T2> compare1, FasterValueTuple<T1, T2> compare2)
	{
		if (compare1.Item1.Equals(compare2.Item1))
		{
			return compare1.Item2.Equals(compare2.Item2);
		}
		return false;
	}

	public static bool operator !=(FasterValueTuple<T1, T2> compare1, FasterValueTuple<T1, T2> compare2)
	{
		if (compare1.Item1.Equals(compare2.Item1))
		{
			return !compare1.Item2.Equals(compare2.Item2);
		}
		return true;
	}

	public override string ToString()
	{
		return $"({Item1},{Item2})";
	}
}
public struct FasterValueTuple<T1, T2, T3> : IEquatable<FasterValueTuple<T1, T2, T3>> where T1 : IEquatable<T1> where T2 : IEquatable<T2> where T3 : IEquatable<T3>
{
	public readonly T1 Item1;

	public readonly T2 Item2;

	public readonly T3 Item3;

	public FasterValueTuple(T1 item1, T2 item2, T3 item3)
	{
		Item1 = item1;
		Item2 = item2;
		Item3 = item3;
	}

	public bool Equals(FasterValueTuple<T1, T2, T3> other)
	{
		if (Item1.Equals(other.Item1) && Item2.Equals(other.Item2))
		{
			return Item3.Equals(other.Item3);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is FasterValueTuple<T1, T2, T3>)
		{
			return Equals((FasterValueTuple<T1, T2, T3>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = Item1.GetHashCode();
		hashCode = (hashCode * 397) ^ Item2.GetHashCode();
		return (hashCode * 397) ^ Item3.GetHashCode();
	}

	public static bool operator ==(FasterValueTuple<T1, T2, T3> compare1, FasterValueTuple<T1, T2, T3> compare2)
	{
		if (compare1.Item1.Equals(compare2.Item1) && compare1.Item2.Equals(compare2.Item2))
		{
			return compare1.Item3.Equals(compare2.Item3);
		}
		return false;
	}

	public static bool operator !=(FasterValueTuple<T1, T2, T3> compare1, FasterValueTuple<T1, T2, T3> compare2)
	{
		if (compare1.Item1.Equals(compare2.Item1) && compare1.Item2.Equals(compare2.Item2))
		{
			return !compare1.Item3.Equals(compare2.Item3);
		}
		return true;
	}

	public override string ToString()
	{
		return $"({Item1},{Item2},{Item3})";
	}
}
