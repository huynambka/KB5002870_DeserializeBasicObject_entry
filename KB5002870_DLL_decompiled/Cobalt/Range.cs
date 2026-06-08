using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Cobalt.Base.IO;

namespace Cobalt;

[Serializable]
public struct Range : IEquatable<Range>, IBinaryPrimitive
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

	private static readonly Regex RangeRegex = new Regex("^Nil$|^\\d+$|^(\\d+)-(\\d+)$");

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

	public static Range Nil => new Range(0, 0);

	public static Range CreateFromMinMax(PositiveInt min, PositiveInt max)
	{
		return new Range(min, max);
	}

	public static Range CreateFromFirstLast(PositiveInt first, PositiveInt last)
	{
		return new Range(first, last + 1);
	}

	public static Range CreateFromFirstAndSize(PositiveInt first, PositiveInt size)
	{
		return new Range(first, first + size);
	}

	public static Range CreateFromSingleValue(PositiveInt value)
	{
		return new Range(value, value + 1);
	}

	public static Range CreateRelativeTo(Range outer, Range inner)
	{
		if (!outer.Contains(inner))
		{
			throw new ArgumentOutOfRangeException("inner");
		}
		return CreateFromFirstAndSize(checked(inner.First - outer.First), inner.Length);
	}

	private Range(PositiveInt min, PositiveInt max)
	{
		if ((ulong)min > (ulong)max)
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
		if (other == null)
		{
			return false;
		}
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

	public bool Contains_NormalNil(Range range)
	{
		if (range.Min >= Min)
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

	public bool Contains(PositiveInt value)
	{
		if (!IsNil && (ulong)value >= Min)
		{
			return (ulong)value < Max;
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

	public bool IsAdjacent(PositiveInt position)
	{
		if (!IsNil)
		{
			if ((ulong)(position + 1) != Min)
			{
				return (ulong)position == Max;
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

	public static bool AreContiguous(IEnumerable<Range> ranges)
	{
		ulong num = 0uL;
		foreach (Range range in ranges)
		{
			if (range.Min != num)
			{
				return false;
			}
			num = range.Max;
		}
		return true;
	}

	public IEnumerable<Range> AsChunks(ulong chunkSize)
	{
		checked
		{
			ulong sizeOfThisChunk;
			for (ulong position = Min; position < Max; position += sizeOfThisChunk)
			{
				sizeOfThisChunk = Math.Min(chunkSize, Max - position);
				yield return CreateFromFirstAndSize(position, sizeOfThisChunk);
			}
		}
	}

	public Range Grow(PositiveInt amount)
	{
		return new Range(Min, Max + amount);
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
		if (range1.IsNil)
		{
			return range2;
		}
		if (range2.IsNil)
		{
			return range1;
		}
		ulong num = Math.Min(range1.Min, range2.Min);
		ulong num2 = Math.Max(range1.Max, range2.Max);
		return new Range(num, num2);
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

	public static Range Parse(string rangeString)
	{
		if (string.IsNullOrWhiteSpace(rangeString))
		{
			throw new ArgumentNullException();
		}
		Match match = RangeRegex.Match(rangeString);
		if (!match.Success || match.Captures.Count != 1)
		{
			throw new FormatException();
		}
		if (match.Groups[0].Value.Equals("Nil", StringComparison.InvariantCulture))
		{
			return Nil;
		}
		ulong result = 0uL;
		ulong result2 = 0uL;
		if (string.IsNullOrEmpty(match.Groups[1].Value) && string.IsNullOrEmpty(match.Groups[2].Value))
		{
			if (!ulong.TryParse(match.Groups[0].Value, out result))
			{
				throw new FormatException($"Single value range {match.Groups[0].Value} cannot be parsed as UInt64");
			}
			return CreateFromSingleValue(result);
		}
		if (!ulong.TryParse(match.Groups[1].Value, out result))
		{
			throw new FormatException($"Range.First {match.Groups[1].Value} cannot be parsed as UInt64");
		}
		if (!ulong.TryParse(match.Groups[2].Value, out result2))
		{
			throw new FormatException($"Range.Last {match.Groups[2].Value} cannot be parsed as UInt64");
		}
		if (result > result2)
		{
			throw new FormatException($"Range.First greater than Range.Last in {rangeString}");
		}
		return CreateFromFirstLast(result, result2);
	}

	public static bool TryParse(string rangeString, out Range range)
	{
		try
		{
			range = Parse(rangeString);
		}
		catch (Exception)
		{
			range = default(Range);
			return false;
		}
		return true;
	}

	public static Range ReadFromBinary(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		ulong num2 = UInt64BinarySerializer.ReadFromBinary(reader);
		return CreateFromFirstAndSize(num, num2);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, Range value)
	{
		UInt64BinarySerializer.WriteToBinary(writer, value.Min);
		UInt64BinarySerializer.WriteToBinary(writer, value.Length);
	}

	public static ulong GetBinarySerializedSize(Range value)
	{
		return checked(UInt64BinarySerializer.GetBinarySerializedSize(value.Min) + UInt64BinarySerializer.GetBinarySerializedSize(value.Length));
	}
}
