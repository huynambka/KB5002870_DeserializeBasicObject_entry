using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD6 RID: 10966
	internal sealed class MallocSpyCorruptedMemoryDetected : SqlExtendedEvent
	{
		// Token: 0x17008473 RID: 33907
		// (get) Token: 0x0601A550 RID: 107856 RVA: 0x00945F83 File Offset: 0x00944183
		public override string EventName
		{
			get
			{
				return "sqlos.malloc_spy_corrupted_memory_detected";
			}
		}

		// Token: 0x0601A551 RID: 107857 RVA: 0x00945F8A File Offset: 0x0094418A
		public override void SetData(int id, string value)
		{
		}
	}
}
