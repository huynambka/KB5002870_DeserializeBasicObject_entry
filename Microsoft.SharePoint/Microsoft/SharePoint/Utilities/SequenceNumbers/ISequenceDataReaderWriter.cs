using System;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021B3 RID: 8627
	internal interface ISequenceDataReaderWriter
	{
		// Token: 0x06015341 RID: 86849
		int IncrementPersistedData(DateTime timestamp);

		// Token: 0x06015342 RID: 86850
		void Initialize();

		// Token: 0x06015343 RID: 86851
		bool TryGetPersistedData(out int sequenceNumber, out DateTime timestamp);

		// Token: 0x06015344 RID: 86852
		void WriteData(int sequenceNumber, DateTime timestamp);
	}
}
