using System;
using System.Collections.Generic;
using System.Globalization;

namespace AbsBlobStore;

[Serializable]
public struct Range : IEquatable<Range>
{
	private class CompareRangeIntersectEqual : IComparer<Range>
	{
		private readonly bool _treatAdjacentAsEqual;

		public CompareRangeIntersectEqual(bool treatAdjacentAsEqual)
		{
			_treatAdjacentAsEqual = treatAdjacentAsEqual;
		}

		public int Compare(Range range1, Range range2)
		{
			return range1.CompareTo(range2, _treatAdjacentAsEqual);
		}
	}

	public static readonly IComparer<Range> DefaultCompareRangeIntersectEqual = new CompareRangeIntersectEqual(treatAdjacentAsEqual: false);

	public static readonly IComparer<Range> AdjacentCompareRangeIntersectEqual = new CompareRangeIntersectEqual(treatAdjacentAsEqual: true);

	private readonly ulong _min;

	private readonly ulong _max;

	public ulong Min => _min;

	public ulong Max => _max;

	public ulong First => _min;

	public ulong Last => checked(_max - 1);

	public ulong Length => checked(_max - _min);

	public bool IsNil => _min == _max;

	public bool IsSingleValue => checked(_min + 1) == _max;

	public ulong SingleValue
	{
		get
		{
			if (!IsSingleValue)
			{
				throw new ArgumentException("SingleValue only valid when IsSingleValue == true");
			}
			return _min;
		}
	}

	public static Range Nil => new Range(0uL, 0uL);

	public static Range CreateFromMinMax(ulong min, ulong max)
	{
		return new Range(min, max);
	}

	public static Range CreateFromFirstLast(ulong first, ulong last)
	{
		return new Range(first, checked(last + 1));
	}

	public static Range CreateFromFirstAndSize(ulong first, ulong size)
	{
		return new Range(first, checked(first + size));
	}

	public static Range CreateFromSingleValue(ulong value)
	{
		return new Range(value, checked(value + 1));
	}

	private Range(ulong min, ulong max)
	{
		if (min > max)
		{
			throw new ArgumentException("min cannot be > max");
		}
		_min = min;
		_max = max;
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
		return (Range)right == this;
	}

	public override int GetHashCode()
	{
		return checked((int)_min ^ (int)(_min >> 32) ^ ((int)_max ^ (int)(_max >> 32)));
	}

	public override string ToString()
	{
		if (IsNil)
		{
			return "Nil";
		}
		if (checked(_min + 1) == _max)
		{
			return _min.ToString(CultureInfo.InvariantCulture);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { First, Last });
	}

	public bool Equals(Range other)
	{
		if (Min == other.Min)
		{
			return Max == other.Max;
		}
		return false;
	}

	public static bool operator ==(Range compare1, Range compare2)
	{
		if (compare1.Min == compare2.Min)
		{
			return compare1.Max == compare2.Max;
		}
		return false;
	}

	public static bool operator ==(Range compare1, RangeSet compare2)
	{
		return compare2 == compare1;
	}

	public static bool operator !=(Range compare1, Range compare2)
	{
		if (compare1.Min == compare2.Min)
		{
			return compare1.Max != compare2.Max;
		}
		return true;
	}

	public static bool operator !=(Range compare1, RangeSet compare2)
	{
		return compare2 != compare1;
	}

	public bool Contains(Range range)
	{
		if (IsNil && range.IsNil)
		{
			return true;
		}
		if (!IsNil && !range.IsNil && range.Min >= Min)
		{
			return range.Max <= Max;
		}
		return false;
	}

	public bool Contains(RangeSet rangeSet)
	{
		Range boundingRange = rangeSet.BoundingRange;
		return Contains(boundingRange);
	}

	public bool Contains(ulong value)
	{
		if (!IsNil && value >= Min)
		{
			return value < Max;
		}
		return false;
	}

	public bool Intersects(Range range)
	{
		if (IsNil && range.IsNil)
		{
			return true;
		}
		if (Min < range.Max)
		{
			return Max > range.Min;
		}
		return false;
	}

	public bool Intersects(RangeSet rangeSet)
	{
		return rangeSet.Intersects(this);
	}

	public bool IntersectsOrAdjacent(Range range)
	{
		if (IsNil && range.IsNil)
		{
			return true;
		}
		if (!IsNil && !range.IsNil && Min <= range.Max)
		{
			return Max >= range.Min;
		}
		return false;
	}

	public bool IsAdjacent(Range range)
	{
		if (!IsNil && !range.IsNil)
		{
			if (Min != range.Max)
			{
				return Max == range.Min;
			}
			return true;
		}
		return false;
	}

	public int CompareTo(Range range, bool treatAdjacentAsEqual)
	{
		if (Intersects(range) || (treatAdjacentAsEqual && IsAdjacent(range)))
		{
			return 0;
		}
		if (Min < range.Min)
		{
			return -1;
		}
		return 1;
	}

	public bool IsBefore(Range range)
	{
		return Max <= range.Min;
	}

	public bool IsAfter(Range range)
	{
		return Min >= range.Max;
	}

	public static Range Intersection(Range range1, Range range2)
	{
		ulong num = Math.Max(range1.Min, range2.Min);
		ulong num2 = Math.Min(range1.Max, range2.Max);
		if (num2 > num)
		{
			return new Range(num, num2);
		}
		return Nil;
	}

	public static Range Union(Range range1, Range range2)
	{
		ulong min = Math.Min(range1.Min, range2.Min);
		ulong max = Math.Max(range1.Max, range2.Max);
		return new Range(min, max);
	}

	public static void Remove(Range range, Range rangeToRemove, out Range rangeLower, out Range rangeUpper)
	{
		if (rangeToRemove.IsNil)
		{
			rangeLower = range;
			rangeUpper = Nil;
		}
		else if (range.IsNil)
		{
			rangeLower = Nil;
			rangeUpper = Nil;
		}
		else
		{
			rangeLower = ((rangeToRemove.Min > range.Min) ? new Range(range.Min, Math.Min(rangeToRemove.Min, range.Max)) : Nil);
			rangeUpper = ((rangeToRemove.Max < range.Max) ? new Range(Math.Max(rangeToRemove.Max, range.Min), range.Max) : Nil);
		}
	}
}
