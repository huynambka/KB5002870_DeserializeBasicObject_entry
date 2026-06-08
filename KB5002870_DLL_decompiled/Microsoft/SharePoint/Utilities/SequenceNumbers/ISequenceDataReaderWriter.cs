using System;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal interface ISequenceDataReaderWriter
{
	int IncrementPersistedData(DateTime timestamp);

	void Initialize();

	bool TryGetPersistedData(out int sequenceNumber, out DateTime timestamp);

	void WriteData(int sequenceNumber, DateTime timestamp);
}
