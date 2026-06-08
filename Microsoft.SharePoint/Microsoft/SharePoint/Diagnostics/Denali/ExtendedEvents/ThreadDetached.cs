using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200286A RID: 10346
	internal sealed class ThreadDetached : SqlDenaliExtendedEvent
	{
		// Token: 0x1700773D RID: 30525
		// (get) Token: 0x060188B7 RID: 100535 RVA: 0x00927918 File Offset: 0x00925B18
		public override string EventName
		{
			get
			{
				return "sqlos.thread_detached";
			}
		}

		// Token: 0x060188B8 RID: 100536 RVA: 0x0092791F File Offset: 0x00925B1F
		public override void SetData(int id, string value)
		{
		}
	}
}
