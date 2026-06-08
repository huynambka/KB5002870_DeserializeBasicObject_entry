using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002869 RID: 10345
	internal sealed class ThreadAttached : SqlDenaliExtendedEvent
	{
		// Token: 0x1700773C RID: 30524
		// (get) Token: 0x060188B4 RID: 100532 RVA: 0x00927907 File Offset: 0x00925B07
		public override string EventName
		{
			get
			{
				return "sqlos.thread_attached";
			}
		}

		// Token: 0x060188B5 RID: 100533 RVA: 0x0092790E File Offset: 0x00925B0E
		public override void SetData(int id, string value)
		{
		}
	}
}
