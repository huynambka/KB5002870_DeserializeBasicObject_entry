using System;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal class SequencePersistenceUtility
{
	internal static readonly SequenceData EmptySequenceData = new SequenceData
	{
		sequenceCount = 0,
		lastUpdateTime = DateTime.MinValue
	};

	private readonly ISequenceDataReaderWriter SequenceReaderWriter;

	internal SequencePersistenceUtility(ISequenceDataReaderWriter readerWriter)
	{
		if (readerWriter == null)
		{
			throw new ArgumentNullException("readerWriter", "The Sequence Persistence Utility's ISequenceDataReaderWriter cannot be null.");
		}
		SequenceReaderWriter = readerWriter;
	}

	internal void Initialize()
	{
		SequenceReaderWriter.Initialize();
	}

	internal void PersistData(int sequenceCount, DateTime lastUpdateTime)
	{
		SequenceReaderWriter.WriteData(sequenceCount, lastUpdateTime);
	}

	internal SequenceData GetPersistedData()
	{
		if (SequenceReaderWriter.TryGetPersistedData(out var sequenceNumber, out var timestamp))
		{
			return new SequenceData
			{
				sequenceCount = sequenceNumber,
				lastUpdateTime = timestamp
			};
		}
		return EmptySequenceData;
	}

	internal int IncrementPersistedNumber(DateTime eventTime)
	{
		return SequenceReaderWriter.IncrementPersistedData(eventTime);
	}
}
