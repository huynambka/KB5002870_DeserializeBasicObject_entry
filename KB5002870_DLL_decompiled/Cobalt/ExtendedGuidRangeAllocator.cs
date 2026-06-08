using System;
using Cobalt.Base;

namespace Cobalt;

public struct ExtendedGuidRangeAllocator
{
	private readonly ArrayGuid _allocationGuid;

	private readonly uint _nextFreeInteger;

	public bool IsNil
	{
		get
		{
			if (!AllocationGuid.IsEmpty)
			{
				return NextFreeInteger == 0;
			}
			return true;
		}
	}

	public bool HaveAllocatedAnyIds => NextFreeInteger > 1;

	public ArrayGuid AllocationGuid => _allocationGuid;

	public uint NextFreeInteger => _nextFreeInteger;

	public ExtendedGuidRangeAllocator(ArrayGuid allocationGuid, uint nextFreeInteger)
	{
		if (allocationGuid.IsEmpty != (nextFreeInteger == 0))
		{
			throw new ArgumentOutOfRangeException("nextFreeInteger");
		}
		_allocationGuid = allocationGuid;
		_nextFreeInteger = nextFreeInteger;
	}

	public bool AllocateRange(uint requestedIdCount, uint minAllocationsPerAllocRequest, out ExtendedGuidRangeAllocator updatedAllocator, out ExtendedGuidRange allocatedRange)
	{
		updatedAllocator = GetNilAllocator();
		allocatedRange = ExtendedGuidRange.Nil;
		if (IsNil)
		{
			return false;
		}
		checked
		{
			uint val = uint.MaxValue - NextFreeInteger;
			uint num = Math.Min(requestedIdCount, val);
			if (num < minAllocationsPerAllocRequest)
			{
				return false;
			}
			updatedAllocator = new ExtendedGuidRangeAllocator(AllocationGuid, NextFreeInteger + num);
			allocatedRange = new ExtendedGuidRange(AllocationGuid, Range.CreateFromFirstAndSize(NextFreeInteger, num));
			return true;
		}
	}

	public ExtendedGuidRangeAllocator CommitOpportunisticExtendedGuidRange(ExtendedGuidRange extendedGuidRange)
	{
		checked
		{
			if (IsNil || !HaveAllocatedAnyIds)
			{
				return new ExtendedGuidRangeAllocator(extendedGuidRange.Guid, (uint)extendedGuidRange.IntegerRange.Max);
			}
			if (AllocationGuid != extendedGuidRange.Guid || NextFreeInteger != extendedGuidRange.IntegerRange.Min)
			{
				throw new ErrorExceptionTag(18944386u, ErrorValue.ExtendedGuidReservationCoherencyConflict);
			}
			return new ExtendedGuidRangeAllocator(AllocationGuid, (uint)extendedGuidRange.IntegerRange.Max);
		}
	}

	public static ExtendedGuidRangeAllocator GetNilAllocator()
	{
		return default(ExtendedGuidRangeAllocator);
	}

	public override string ToString()
	{
		if (!IsNil)
		{
			return $"{AllocationGuid}:{NextFreeInteger}";
		}
		return "Nil";
	}
}
