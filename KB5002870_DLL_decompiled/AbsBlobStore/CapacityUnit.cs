using System;

namespace AbsBlobStore;

internal class CapacityUnit : IComparable<CapacityUnit>
{
	private readonly double _start;

	public int Index { get; private set; }

	public CapacityUnit(double start, int index)
	{
		if (double.IsInfinity(start) || double.IsNaN(start))
		{
			throw new ArgumentOutOfRangeException("start", start, "Invalid capacity unit starting point.");
		}
		_start = start;
		Index = index;
	}

	public int CompareTo(CapacityUnit other)
	{
		if (_start > other._start)
		{
			return 1;
		}
		if (_start < other._start)
		{
			return -1;
		}
		return 0;
	}
}
