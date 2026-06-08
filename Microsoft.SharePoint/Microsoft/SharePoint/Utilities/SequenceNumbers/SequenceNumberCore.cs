using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021B9 RID: 8633
	internal class SequenceNumberCore
	{
		// Token: 0x170064EE RID: 25838
		// (get) Token: 0x06015358 RID: 86872 RVA: 0x00828E22 File Offset: 0x00827022
		// (set) Token: 0x06015359 RID: 86873 RVA: 0x00828E2A File Offset: 0x0082702A
		internal bool IsInitialized { get; private set; }

		// Token: 0x0601535A RID: 86874 RVA: 0x00828E33 File Offset: 0x00827033
		internal SequenceNumberCore(ISequenceDataReaderWriter sequenceReaderWriter)
		{
			this.SequencePersistenceUtility = new SequencePersistenceUtility(sequenceReaderWriter);
			this.Initialize();
		}

		// Token: 0x0601535B RID: 86875 RVA: 0x00828E5A File Offset: 0x0082705A
		internal int GetNextSequenceNumber(DateTime eventTimestamp, bool fromPersisted)
		{
			if (fromPersisted)
			{
				return this.GetNextSequenceNumberFromDisk(eventTimestamp);
			}
			return Interlocked.Increment(ref this.dailySequenceNumberCounts[eventTimestamp.Day - 1]);
		}

		// Token: 0x0601535C RID: 86876 RVA: 0x00828E80 File Offset: 0x00827080
		internal int GetSequenceCount(DateTime date, bool fromPersisted)
		{
			if (fromPersisted)
			{
				return this.SequencePersistenceUtility.GetPersistedData().sequenceCount;
			}
			return this.dailySequenceNumberCounts[date.Day - 1];
		}

		// Token: 0x0601535D RID: 86877 RVA: 0x00828EA6 File Offset: 0x008270A6
		internal bool Reinitialize()
		{
			this.Initialize();
			return this.IsInitialized;
		}

		// Token: 0x0601535E RID: 86878 RVA: 0x00828EB4 File Offset: 0x008270B4
		internal void PersistCurrentValue()
		{
			if (!this.IsInitialized)
			{
				return;
			}
			this.ClearNextDaySequenceCount();
			DateTime utcNow = DateTime.UtcNow;
			int sequenceCount = this.GetSequenceCount(utcNow, false);
			this.SequencePersistenceUtility.PersistData(sequenceCount, utcNow);
		}

		// Token: 0x0601535F RID: 86879 RVA: 0x00828EEC File Offset: 0x008270EC
		private void ClearAllSequenceData()
		{
			for (int i = 0; i < this.dailySequenceNumberCounts.Length; i++)
			{
				Interlocked.Exchange(ref this.dailySequenceNumberCounts[i], 0);
			}
		}

		// Token: 0x06015360 RID: 86880 RVA: 0x00828F20 File Offset: 0x00827120
		private void ClearSequenceCount(int day)
		{
			if (day > 0 && day <= this.dailySequenceNumberCounts.Length)
			{
				Interlocked.Exchange(ref this.dailySequenceNumberCounts[day - 1], 0);
				return;
			}
			ULS.SendTraceTag(23961730U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "ResetSequenceNumberCount called with out of bounds day index of {0}", new object[] { day });
		}

		// Token: 0x06015361 RID: 86881 RVA: 0x00828F7C File Offset: 0x0082717C
		private void ClearNextDaySequenceCount()
		{
			this.ClearSequenceCount(DateTime.UtcNow.AddDays(1.0).Day);
		}

		// Token: 0x06015362 RID: 86882 RVA: 0x00828FB0 File Offset: 0x008271B0
		private void Initialize()
		{
			this.IsInitialized = false;
			this.ClearAllSequenceData();
			this.SequencePersistenceUtility.Initialize();
			SequenceData persistedData = this.SequencePersistenceUtility.GetPersistedData();
			this.SetSequenceCount(persistedData.lastUpdateTime, persistedData.sequenceCount);
			this.ClearNextDaySequenceCount();
			this.IsInitialized = true;
		}

		// Token: 0x06015363 RID: 86883 RVA: 0x00829002 File Offset: 0x00827202
		private void SetSequenceCount(DateTime date, int sequenceCount)
		{
			Interlocked.Exchange(ref this.dailySequenceNumberCounts[date.Day - 1], sequenceCount);
		}

		// Token: 0x06015364 RID: 86884 RVA: 0x0082901F File Offset: 0x0082721F
		private int GetNextSequenceNumberFromDisk(DateTime eventTimestamp)
		{
			return this.SequencePersistenceUtility.IncrementPersistedNumber(eventTimestamp);
		}

		// Token: 0x0400DC4C RID: 56396
		private int[] dailySequenceNumberCounts = new int[31];

		// Token: 0x0400DC4D RID: 56397
		private readonly SequencePersistenceUtility SequencePersistenceUtility;
	}
}
