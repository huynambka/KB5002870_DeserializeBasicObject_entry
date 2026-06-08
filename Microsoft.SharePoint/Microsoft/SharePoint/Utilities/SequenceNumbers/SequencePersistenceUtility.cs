using System;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021BC RID: 8636
	internal class SequencePersistenceUtility
	{
		// Token: 0x06015365 RID: 86885 RVA: 0x0082902D File Offset: 0x0082722D
		internal SequencePersistenceUtility(ISequenceDataReaderWriter readerWriter)
		{
			if (readerWriter == null)
			{
				throw new ArgumentNullException("readerWriter", "The Sequence Persistence Utility's ISequenceDataReaderWriter cannot be null.");
			}
			this.SequenceReaderWriter = readerWriter;
		}

		// Token: 0x06015366 RID: 86886 RVA: 0x0082904F File Offset: 0x0082724F
		internal void Initialize()
		{
			this.SequenceReaderWriter.Initialize();
		}

		// Token: 0x06015367 RID: 86887 RVA: 0x0082905C File Offset: 0x0082725C
		internal void PersistData(int sequenceCount, DateTime lastUpdateTime)
		{
			this.SequenceReaderWriter.WriteData(sequenceCount, lastUpdateTime);
		}

		// Token: 0x06015368 RID: 86888 RVA: 0x0082906C File Offset: 0x0082726C
		internal SequenceData GetPersistedData()
		{
			int num;
			DateTime dateTime;
			if (this.SequenceReaderWriter.TryGetPersistedData(out num, out dateTime))
			{
				return new SequenceData
				{
					sequenceCount = num,
					lastUpdateTime = dateTime
				};
			}
			return SequencePersistenceUtility.EmptySequenceData;
		}

		// Token: 0x06015369 RID: 86889 RVA: 0x008290A9 File Offset: 0x008272A9
		internal int IncrementPersistedNumber(DateTime eventTime)
		{
			return this.SequenceReaderWriter.IncrementPersistedData(eventTime);
		}

		// Token: 0x0400DC5A RID: 56410
		internal static readonly SequenceData EmptySequenceData = new SequenceData
		{
			sequenceCount = 0,
			lastUpdateTime = DateTime.MinValue
		};

		// Token: 0x0400DC5B RID: 56411
		private readonly ISequenceDataReaderWriter SequenceReaderWriter;
	}
}
