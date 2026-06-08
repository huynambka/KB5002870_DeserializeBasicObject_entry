using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Ceres.Evaluation.Operators;

[AttributeUsage(AttributeTargets.Property)]
public sealed class TupleAttribute : Attribute, IComparable<TupleAttribute>
{
	public int TuplePosition { get; set; }

	public int CompareTo(TupleAttribute other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return 1;
		}
		return TuplePosition.CompareTo(other.TuplePosition);
	}

	public static bool operator ==(TupleAttribute leftAttribute, TupleAttribute rightAttribute)
	{
		return leftAttribute.Equals(rightAttribute);
	}

	public static bool operator !=(TupleAttribute left, TupleAttribute right)
	{
		return !(left == right);
	}

	public static bool operator <(TupleAttribute left, TupleAttribute right)
	{
		if (object.ReferenceEquals(left, right))
		{
			return false;
		}
		if (object.ReferenceEquals(null, left))
		{
			return true;
		}
		return left.CompareTo(right) < 0;
	}

	public static bool operator >(TupleAttribute left, TupleAttribute right)
	{
		if (object.ReferenceEquals(left, right))
		{
			return false;
		}
		if (object.ReferenceEquals(null, left))
		{
			return false;
		}
		return left.CompareTo(right) > 0;
	}

	public bool Equals(TupleAttribute value)
	{
		if (object.ReferenceEquals(null, value))
		{
			return false;
		}
		if (object.ReferenceEquals(this, value))
		{
			return true;
		}
		if (base.Equals((object)value))
		{
			return value.TuplePosition == TuplePosition;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		return Equals(obj as TupleAttribute);
	}

	public override int GetHashCode()
	{
		return (base.GetHashCode() * 397) ^ TuplePosition;
	}

	public static void CheckLegalProperties(Type tupleType, SortedDictionary<TupleAttribute, PropertyInfo> members)
	{
		if (members.Count <= 0)
		{
			throw new ArgumentException("Tuple " + tupleType.FullName + " contains no properties with the attribute " + typeof(TupleAttribute).FullName);
		}
		int num = -1;
		foreach (TupleAttribute key in members.Keys)
		{
			if (key.TuplePosition != num + 1)
			{
				throw new ArgumentException("Tuple " + tupleType.FullName + " contains " + ((key.TuplePosition == num) ? (" multiple properties with position " + num) : (" holes in between " + num + " and " + key.TuplePosition)));
			}
			num++;
		}
	}
}
