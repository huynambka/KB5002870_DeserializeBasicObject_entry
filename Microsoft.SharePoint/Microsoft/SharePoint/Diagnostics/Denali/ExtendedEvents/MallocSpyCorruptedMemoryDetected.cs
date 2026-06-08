using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002843 RID: 10307
	internal sealed class MallocSpyCorruptedMemoryDetected : SqlDenaliExtendedEvent
	{
		// Token: 0x1700760A RID: 30218
		// (get) Token: 0x0601862A RID: 99882 RVA: 0x00924C9B File Offset: 0x00922E9B
		public override string EventName
		{
			get
			{
				return "sqlos.malloc_spy_corrupted_memory_detected";
			}
		}

		// Token: 0x0601862B RID: 99883 RVA: 0x00924CA2 File Offset: 0x00922EA2
		public override void SetData(int id, string value)
		{
		}
	}
}
