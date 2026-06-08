using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF4 RID: 10996
	internal sealed class ThreadAttached : SqlExtendedEvent
	{
		// Token: 0x1700856C RID: 34156
		// (get) Token: 0x0601A760 RID: 108384 RVA: 0x009484D3 File Offset: 0x009466D3
		public override string EventName
		{
			get
			{
				return "sqlos.thread_attached";
			}
		}

		// Token: 0x0601A761 RID: 108385 RVA: 0x009484DA File Offset: 0x009466DA
		public override void SetData(int id, string value)
		{
		}
	}
}
