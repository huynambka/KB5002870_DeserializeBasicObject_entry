using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF5 RID: 10997
	internal sealed class ThreadDetached : SqlExtendedEvent
	{
		// Token: 0x1700856D RID: 34157
		// (get) Token: 0x0601A763 RID: 108387 RVA: 0x009484E4 File Offset: 0x009466E4
		public override string EventName
		{
			get
			{
				return "sqlos.thread_detached";
			}
		}

		// Token: 0x0601A764 RID: 108388 RVA: 0x009484EB File Offset: 0x009466EB
		public override void SetData(int id, string value)
		{
		}
	}
}
