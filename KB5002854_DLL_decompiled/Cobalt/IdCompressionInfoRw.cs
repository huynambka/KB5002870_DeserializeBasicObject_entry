using System;
using Cobalt.Base;

namespace Cobalt;

public class IdCompressionInfoRw
{
	private GuidTable _guidTable;

	private ExtendedGuidRangeAllocator _primary;

	private ExtendedGuidRangeAllocator _secondary;

	public GuidTable GuidTable => _guidTable;

	public ExtendedGuidRangeAllocator Primary => _primary;

	public ExtendedGuidRangeAllocator Secondary => _secondary;

	public bool IsDirty { get; set; }

	public IdCompressionInfoRw()
	{
		_guidTable = GuidTable.Empty;
	}

	public IdCompressionInfoRw(IdCompressionInfo idCompressionInfo)
	{
		_guidTable = idCompressionInfo.GuidTable;
		_primary = idCompressionInfo.Primary;
		_secondary = idCompressionInfo.Secondary;
	}

	public void AllocateExtendedGuidRange(uint requestedIdCount, uint minAllocationsPerAllocRequest, int maxGuidAllocations, bool allowWrite, bool opportunisticallyReserve, out ExtendedGuidRange allocatedRange, out bool wroteToStore, bool primary = true)
	{
		wroteToStore = false;
		requestedIdCount = Math.Max(requestedIdCount, minAllocationsPerAllocRequest);
		if (!(primary ? _primary : _secondary).AllocateRange(requestedIdCount, minAllocationsPerAllocRequest, out var updatedAllocator, out var allocatedRange2))
		{
			if (!allowWrite)
			{
				if (opportunisticallyReserve)
				{
					allocatedRange = new ExtendedGuidRange(ArrayGuid.NewGuid(), Range.CreateFromFirstAndSize(1, requestedIdCount));
				}
				else
				{
					allocatedRange = ExtendedGuidRange.Nil;
				}
				return;
			}
			if (_guidTable.Count >= maxGuidAllocations)
			{
				throw new ErrorExceptionTag(18675464u, ErrorValue.UnableToAllocateId);
			}
			ExtendedGuidRangeAllocator extendedGuidRangeAllocator = new ExtendedGuidRangeAllocator(ArrayGuid.NewGuid(), 1u);
			EnsureGuidTableContainsAllocatorGuid(extendedGuidRangeAllocator);
			if (primary)
			{
				_primary = updatedAllocator;
			}
			else
			{
				_secondary = updatedAllocator;
			}
			wroteToStore = true;
			IsDirty = true;
			if (!extendedGuidRangeAllocator.AllocateRange(requestedIdCount, minAllocationsPerAllocRequest, out updatedAllocator, out allocatedRange2))
			{
				allocatedRange = ExtendedGuidRange.Nil;
				return;
			}
		}
		allocatedRange = allocatedRange2;
		if (!opportunisticallyReserve)
		{
			if (!allowWrite)
			{
				Log.WriteTag(7406722u, ComponentId.GuidTable, Log.Level.Verbose, "AllocateExtendedGuidRange: allowWrite false");
				allocatedRange = ExtendedGuidRange.Nil;
				return;
			}
			EnsureGuidTableContainsAllocatorGuid(updatedAllocator);
			if (primary)
			{
				_primary = updatedAllocator;
			}
			else
			{
				_secondary = updatedAllocator;
			}
			wroteToStore = true;
			IsDirty = true;
		}
		Log.WriteTag(7406723u, ComponentId.GuidTable, Log.Level.Verbose, "AllocateExtendedGuidRange requesting {0} ids opportunisticallyReserve = {1}.  Result:{2} wroteToStore = {3}", requestedIdCount, opportunisticallyReserve, allocatedRange, wroteToStore);
	}

	public void CommitOpportunisticExtendedGuidRange(ExtendedGuidRange extendedGuidRange, bool primary = true)
	{
		if (primary)
		{
			_primary = _primary.CommitOpportunisticExtendedGuidRange(extendedGuidRange);
			EnsureGuidTableContainsAllocatorGuid(_primary);
		}
		else
		{
			_secondary = _secondary.CommitOpportunisticExtendedGuidRange(extendedGuidRange);
			EnsureGuidTableContainsAllocatorGuid(_secondary);
		}
		IsDirty = true;
		Log.WriteTag(7406724u, ComponentId.GuidTable, Log.Level.Verbose, "CommitOpportunisticExtendedGuidRange: Success Range={0}", extendedGuidRange);
	}

	public void TryTransferExtendedGuidRange(ArrayGuid guidComponent, uint integerRangeStart, bool primary = true)
	{
		if (primary)
		{
			if (_primary.IsNil)
			{
				_primary = new ExtendedGuidRangeAllocator(guidComponent, integerRangeStart);
				EnsureGuidTableContainsAllocatorGuid(_primary);
			}
		}
		else if (_secondary.IsNil)
		{
			_secondary = new ExtendedGuidRangeAllocator(guidComponent, integerRangeStart);
			EnsureGuidTableContainsAllocatorGuid(_secondary);
		}
	}

	public void AddGuidToGuidTable(params ArrayGuid[] guids)
	{
		GuidTable.Builder builder = new GuidTable.Builder(_guidTable);
		foreach (ArrayGuid guid in guids)
		{
			builder.Add(guid);
		}
		_guidTable = builder.FinishBuild();
		IsDirty = true;
	}

	private void EnsureGuidTableContainsAllocatorGuid(ExtendedGuidRangeAllocator extendedGuidRangeAllocator)
	{
		if (!_guidTable.ContainsGuid(extendedGuidRangeAllocator.AllocationGuid))
		{
			AddGuidToGuidTable(extendedGuidRangeAllocator.AllocationGuid);
		}
	}
}
