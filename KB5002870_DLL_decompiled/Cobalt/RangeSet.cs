using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Cobalt.Base.IO;

namespace Cobalt;

[Serializable]
public sealed class RangeSet : IEquatable<RangeSet>, IBinaryPrimitive
{
	public class Builder
	{
		private List<Range> _ranges;

		public Builder()
		{
			_ranges = new List<Range>();
		}

		public Builder(RangeSet rangeSet)
		{
			_ranges = new List<Range>(rangeSet._ranges);
		}

		public Builder(Range range)
		{
			_ranges = new List<Range> { range };
		}

		public Builder(Builder builder)
		{
			_ranges = new List<Range>(builder._ranges);
		}

		public RangeSet FinishBuild()
		{
			List<Range> list = _ranges;
			_ranges = null;
			int num = 0;
			bool flag = false;
			foreach (Range item in list)
			{
				if (!item.IsNil)
				{
					num = checked(num + 1);
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				List<Range> list2 = new List<Range>(num);
				list2.AddRange(list.Where((Range range) => !range.IsNil));
				list = list2;
			}
			return new RangeSet(list);
		}

		public void AddRange(RangeSet rangeSet)
		{
			foreach (Range range in rangeSet.Ranges)
			{
				AddRange(range);
			}
		}

		public void AddRange(Range range)
		{
			if (range.IsNil)
			{
				return;
			}
			Range range2 = range;
			int? num = null;
			checked
			{
				int num2;
				if ((num2 = BinarySearchRanges(Range.CreateFromSingleValue((range.Min != 0) ? (range.Min - 1) : range.Min), treatAdjacentAsEqual: false)) >= 0)
				{
					range2 = Range.Union(_ranges[num2], range2);
					_ranges[num2] = Range.Nil;
				}
				else
				{
					num2 = ~num2;
				}
				num = BinarySearchRanges(Range.CreateFromSingleValue(range.Max), treatAdjacentAsEqual: false);
				if (num >= 0)
				{
					range2 = Range.Union(_ranges[num.Value], range2);
					_ranges[num.Value] = Range.Nil;
				}
				else
				{
					num = ~num;
				}
				if (_ranges.Count > 0 && _ranges.Count > num2)
				{
					for (int i = num2; i < num; i++)
					{
						_ranges[i] = Range.Nil;
					}
				}
				int count = _ranges.Count;
				if (num2 < count && _ranges[num2].IsNil)
				{
					_ranges[num2] = range2;
				}
				else if (num2 > 1 && num2 <= count && _ranges[num2 - 1].IsNil)
				{
					_ranges[num2 - 1] = range2;
				}
				else
				{
					_ranges.Insert(num2, range2);
				}
			}
		}

		public void AddValue(ulong value)
		{
			AddRange(Range.CreateFromSingleValue(value));
		}

		public void RemoveRange(RangeSet rangeSet)
		{
			foreach (Range range in rangeSet.Ranges)
			{
				RemoveRange(range);
			}
		}

		public void RemoveRange(Range range)
		{
			if (!range.IsNil)
			{
				int index;
				while ((index = BinarySearchRanges(range, treatAdjacentAsEqual: false)) >= 0)
				{
					Range.Remove(_ranges[index], range, out var rangeLower, out var rangeUpper);
					_ranges[index] = Range.Nil;
					AddRange(rangeLower);
					AddRange(rangeUpper);
				}
			}
		}

		public void RemoveValue(ulong value)
		{
			RemoveRange(Range.CreateFromSingleValue(value));
		}

		public bool ContainsRange(Range range)
		{
			return BinarySearchRanges(range, treatAdjacentAsEqual: false) >= 0;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			checked
			{
				foreach (Range range in _ranges)
				{
					num++;
					if (num > 1)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(range.ToString());
					if (num > 24)
					{
						break;
					}
				}
				if (num < _ranges.Count)
				{
					stringBuilder.AppendFormat(".... truncated - {0} more contiguous ranges", _ranges.Count - num);
				}
				return stringBuilder.ToString();
			}
		}

		private int BinarySearchRanges(Range rangeToFind, bool treatAdjacentAsEqual)
		{
			if (_ranges.Count == 0)
			{
				return -1;
			}
			int num = 0;
			int num2 = checked(_ranges.Count - 1);
			while (num <= num2)
			{
				int num3 = checked(num + num2) / 2;
				checked
				{
					if (_ranges[num3].IsNil)
					{
						int num4 = num3;
						int num5 = num3;
						bool flag;
						do
						{
							flag = false;
							if (num4 >= num && _ranges[num4].IsNil)
							{
								flag = true;
								num4--;
							}
							if (num5 <= num2 && _ranges[num5].IsNil)
							{
								flag = true;
								num5++;
							}
						}
						while (flag);
						bool flag2 = false;
						if (num4 >= num)
						{
							int num6 = rangeToFind.CompareTo(_ranges[num4], treatAdjacentAsEqual);
							if (num6 == 0)
							{
								return num4;
							}
							if (num6 < 0)
							{
								num2 = num4 - 1;
								flag2 = true;
							}
						}
						if (num5 <= num2)
						{
							int num7 = rangeToFind.CompareTo(_ranges[num5], treatAdjacentAsEqual);
							if (num7 == 0)
							{
								return num5;
							}
							if (num7 > 0)
							{
								num = num5 + 1;
								flag2 = true;
							}
						}
						if (!flag2)
						{
							return ~num3;
						}
					}
					else
					{
						int num8 = rangeToFind.CompareTo(_ranges[num3], treatAdjacentAsEqual);
						if (num8 == 0)
						{
							return num3;
						}
						if (num8 > 0)
						{
							num = num3 + 1;
						}
						else
						{
							num2 = num3 - 1;
						}
					}
				}
			}
			return ~num;
		}

		[Conditional("DEBUG")]
		private void DebugCheckSorted()
		{
			_ = Range.Nil;
			foreach (Range range in _ranges)
			{
				_ = range.IsNil;
			}
		}
	}

	private readonly List<Range> _ranges;

	public bool IsNil => _ranges.Count == 0;

	public static RangeSet Nil => new RangeSet(new List<Range>());

	public bool IsSingleRange => _ranges.Count <= 1;

	public Range SingleRange
	{
		get
		{
			if (_ranges.Count == 0)
			{
				return Range.Nil;
			}
			if (_ranges.Count > 1)
			{
				throw new ArgumentException("SingleRange only valid when IsSingleRange == true");
			}
			return _ranges[0];
		}
	}

	public bool IsSingleValue
	{
		get
		{
			if (IsSingleRange)
			{
				return SingleRange.IsSingleValue;
			}
			return false;
		}
	}

	public ulong SingleValue
	{
		get
		{
			if (!IsSingleValue)
			{
				throw new ArgumentException("SingleValue only valid when IsSingleValue == true");
			}
			return SingleRange.SingleValue;
		}
	}

	public IList<Range> Ranges => _ranges.AsReadOnly();

	public ulong Min
	{
		get
		{
			if (_ranges.Count <= 0)
			{
				return 0uL;
			}
			return _ranges[0].Min;
		}
	}

	public ulong Max
	{
		get
		{
			if (_ranges.Count <= 0)
			{
				return 0uL;
			}
			return _ranges[checked(_ranges.Count - 1)].Max;
		}
	}

	public ulong First
	{
		get
		{
			if (_ranges.Count == 0 || _ranges[0].IsNil)
			{
				throw new InvalidOperationException("Cannot be called on Nil Range");
			}
			return _ranges[0].First;
		}
	}

	public ulong Last
	{
		get
		{
			if (_ranges.Count == 0 || _ranges[0].IsNil)
			{
				throw new InvalidOperationException("Cannot be called on Nil Range");
			}
			return _ranges[checked(_ranges.Count - 1)].Last;
		}
	}

	public Range BoundingRange
	{
		get
		{
			if (_ranges.Count > 0)
			{
				return Range.CreateFromMinMax(_ranges[0].Min, _ranges[checked(_ranges.Count - 1)].Max);
			}
			return Range.Nil;
		}
	}

	public static RangeSet CreateFromMinMax(ulong min, ulong max)
	{
		return new RangeSet(min, max);
	}

	public static RangeSet CreateFromFirstLast(ulong first, ulong last)
	{
		return new RangeSet(first, checked(last + 1));
	}

	public static RangeSet CreateFromFirstAndSize(ulong first, ulong size)
	{
		return new RangeSet(first, checked(first + size));
	}

	public static RangeSet CreateFromSingleValue(ulong value)
	{
		return new RangeSet(value, checked(value + 1));
	}

	public static RangeSet CreateFromRanges(IEnumerable<Range> ranges)
	{
		Builder builder = new Builder();
		foreach (Range range in ranges)
		{
			builder.AddRange(range);
		}
		return builder.FinishBuild();
	}

	public static RangeSet CreateFromRanges(params Range[] ranges)
	{
		Builder builder = new Builder();
		foreach (Range range in ranges)
		{
			builder.AddRange(range);
		}
		return builder.FinishBuild();
	}

	public static RangeSet CreateFromRanges(RangeSet rangeSet, params Range[] ranges)
	{
		Builder builder = new Builder();
		builder.AddRange(rangeSet);
		foreach (Range range in ranges)
		{
			builder.AddRange(range);
		}
		return builder.FinishBuild();
	}

	public RangeSet(RangeSet rangeSet)
	{
		_ranges = new List<Range>();
		_ranges.AddRange(rangeSet.Ranges);
	}

	public RangeSet(Range range)
	{
		_ranges = new List<Range> { range };
	}

	private RangeSet(List<Range> ranges)
	{
		_ranges = ranges;
	}

	private RangeSet(ulong min, ulong max)
	{
		_ranges = new List<Range>(1);
		if (min != max)
		{
			_ranges.Add(Range.CreateFromMinMax(min, max));
		}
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
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((RangeSet)right);
	}

	public override int GetHashCode()
	{
		return _ranges.GetHashCode();
	}

	public override string ToString()
	{
		if (IsNil)
		{
			return "Nil";
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		checked
		{
			foreach (Range range in _ranges)
			{
				num++;
				if (num > 1)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(range.ToString());
				if (num > 24)
				{
					break;
				}
			}
			if (num < _ranges.Count)
			{
				stringBuilder.AppendFormat(".... truncated - {0} more contiguous ranges", _ranges.Count - num);
			}
			return stringBuilder.ToString();
		}
	}

	public bool Equals(RangeSet other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return _ranges.SequenceEqual(other._ranges);
	}

	public bool IsEqual(RangeSet rangeSet)
	{
		return _ranges.SequenceEqual(rangeSet._ranges);
	}

	public static bool operator ==(RangeSet compare1, RangeSet compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1._ranges.SequenceEqual(compare2._ranges);
	}

	public static bool operator ==(RangeSet compare1, Range compare2)
	{
		if (compare1 == null)
		{
			return false;
		}
		if (compare1._ranges.Count == 1)
		{
			return compare1._ranges[0] == compare2;
		}
		return false;
	}

	public static bool operator !=(RangeSet compare1, RangeSet compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1._ranges.SequenceEqual(compare2._ranges);
	}

	public static bool operator !=(RangeSet compare1, Range compare2)
	{
		if (compare1 == null)
		{
			return true;
		}
		if (compare1._ranges.Count == 1)
		{
			return compare1._ranges[0] != compare2;
		}
		return true;
	}

	public bool Contains(RangeSet rangeSet)
	{
		if (IsNil && rangeSet.IsNil)
		{
			return true;
		}
		if (rangeSet.IsNil)
		{
			return false;
		}
		foreach (Range range in rangeSet.Ranges)
		{
			if (!Contains(range))
			{
				return false;
			}
		}
		return true;
	}

	public bool Contains(Range range)
	{
		if (IsNil && range.IsNil)
		{
			return true;
		}
		int num = _ranges.BinarySearch(range, Range.DefaultCompareRangeIntersectEqual);
		if (num >= 0)
		{
			return _ranges[num].Contains(range);
		}
		return false;
	}

	public bool Contains(ulong value)
	{
		return Contains(Range.CreateFromSingleValue(value));
	}

	public bool Intersects(RangeSet rangeSet)
	{
		if (IsNil && rangeSet.IsNil)
		{
			return true;
		}
		foreach (Range range in rangeSet.Ranges)
		{
			if (Intersects(range))
			{
				return true;
			}
		}
		return false;
	}

	public Range FindAdjacentToLeft(Range range)
	{
		Range range2 = Range.CreateFromSingleValue(range.First);
		int num = _ranges.BinarySearch(range2, Range.AdjacentCompareRangeIntersectEqual);
		if (num < 0)
		{
			return Range.Nil;
		}
		if (_ranges[num].Intersects(range2))
		{
			return Range.Nil;
		}
		if (_ranges[num].Max == range.First)
		{
			return _ranges[num];
		}
		return Range.Nil;
	}

	public bool Intersects(Range range, bool treatAdjacentAsEqual = false)
	{
		if (IsNil && range.IsNil)
		{
			return true;
		}
		int num = _ranges.BinarySearch(range, treatAdjacentAsEqual ? Range.AdjacentCompareRangeIntersectEqual : Range.DefaultCompareRangeIntersectEqual);
		return num >= 0;
	}

	public static RangeSet Intersection(RangeSet range1, RangeSet range2)
	{
		Builder builder = new Builder();
		foreach (Range range3 in range1.Ranges)
		{
			foreach (Range range4 in range2.Ranges)
			{
				builder.AddRange(Range.Intersection(range3, range4));
			}
		}
		return builder.FinishBuild();
	}

	public static RangeSet Union(RangeSet range1, RangeSet range2)
	{
		Builder builder = new Builder();
		foreach (Range range3 in range1.Ranges)
		{
			builder.AddRange(range3);
		}
		foreach (Range range4 in range2.Ranges)
		{
			builder.AddRange(range4);
		}
		return builder.FinishBuild();
	}

	public static RangeSet Union(RangeSet range1, Range range2)
	{
		range1 = range1 ?? Nil;
		Builder builder = new Builder();
		foreach (Range range3 in range1.Ranges)
		{
			builder.AddRange(range3);
		}
		builder.AddRange(range2);
		return builder.FinishBuild();
	}

	public static RangeSet ReadFromBinary(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		if (num == 0)
		{
			return Nil;
		}
		Builder builder = new Builder();
		for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
		{
			builder.AddRange(Range.ReadFromBinary(reader));
		}
		return builder.FinishBuild();
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, RangeSet value)
	{
		if (value != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)value.Ranges.Count));
			{
				foreach (Range range in value.Ranges)
				{
					Range.WriteToBinary(writer, range);
				}
				return;
			}
		}
		UInt64BinarySerializer.WriteToBinary(writer, 0uL);
	}

	public static ulong GetBinarySerializedSize(RangeSet value)
	{
		ulong num = 0uL;
		checked
		{
			if (value != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.Ranges.Count);
				foreach (Range range in value.Ranges)
				{
					num += Range.GetBinarySerializedSize(range);
				}
			}
			else
			{
				num = UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			return num;
		}
	}
}
