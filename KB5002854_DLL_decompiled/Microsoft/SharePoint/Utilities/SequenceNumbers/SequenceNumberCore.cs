using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal class SequenceNumberCore
{
	private int[] dailySequenceNumberCounts = new int[31];

	private readonly SequencePersistenceUtility SequencePersistenceUtility;

	internal bool IsInitialized { get; private set; }

	internal SequenceNumberCore(ISequenceDataReaderWriter sequenceReaderWriter)
	{
		SequencePersistenceUtility = new SequencePersistenceUtility(sequenceReaderWriter);
		Initialize();
	}

	internal int GetNextSequenceNumber(DateTime eventTimestamp, bool fromPersisted)
	{
		if (fromPersisted)
		{
			return GetNextSequenceNumberFromDisk(eventTimestamp);
		}
		return Interlocked.Increment(ref dailySequenceNumberCounts[eventTimestamp.Day - 1]);
	}

	internal int GetSequenceCount(DateTime date, bool fromPersisted)
	{
		if (fromPersisted)
		{
			return SequencePersistenceUtility.GetPersistedData().sequenceCount;
		}
		return dailySequenceNumberCounts[date.Day - 1];
	}

	internal bool Reinitialize()
	{
		Initialize();
		return IsInitialized;
	}

	internal void PersistCurrentValue()
	{
		if (IsInitialized)
		{
			ClearNextDaySequenceCount();
			DateTime utcNow = DateTime.UtcNow;
			int sequenceCount = GetSequenceCount(utcNow, fromPersisted: false);
			SequencePersistenceUtility.PersistData(sequenceCount, utcNow);
		}
	}

	private void ClearAllSequenceData()
	{
		for (int i = 0; i < dailySequenceNumberCounts.Length; i++)
		{
			Interlocked.Exchange(ref dailySequenceNumberCounts[i], 0);
		}
	}

	private void ClearSequenceCount(int day)
	{
		if (day > 0 && day <= dailySequenceNumberCounts.Length)
		{
			Interlocked.Exchange(ref dailySequenceNumberCounts[day - 1], 0);
			return;
		}
		ULS.SendTraceTag(23961730u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ResetSequenceNumberCount called with out of bounds day index of {0}", day);
	}

	private void ClearNextDaySequenceCount()
	{
		ClearSequenceCount(DateTime.UtcNow.AddDays(1.0).Day);
	}

	private void Initialize()
	{
		IsInitialized = false;
		ClearAllSequenceData();
		SequencePersistenceUtility.Initialize();
		SequenceData persistedData = SequencePersistenceUtility.GetPersistedData();
		SetSequenceCount(persistedData.lastUpdateTime, persistedData.sequenceCount);
		ClearNextDaySequenceCount();
		IsInitialized = true;
	}

	private void SetSequenceCount(DateTime date, int sequenceCount)
	{
		Interlocked.Exchange(ref dailySequenceNumberCounts[date.Day - 1], sequenceCount);
	}

	private int GetNextSequenceNumberFromDisk(DateTime eventTimestamp)
	{
		return SequencePersistenceUtility.IncrementPersistedNumber(eventTimestamp);
	}
}
