using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002853 RID: 10323
	internal sealed class PageHeapMemoryFreed : SqlDenaliExtendedEvent
	{
		// Token: 0x17007682 RID: 30338
		// (get) Token: 0x0601872A RID: 100138 RVA: 0x00925DF1 File Offset: 0x00923FF1
		// (set) Token: 0x0601872B RID: 100139 RVA: 0x00925DF9 File Offset: 0x00923FF9
		public string Address { get; set; }

		// Token: 0x17007683 RID: 30339
		// (get) Token: 0x0601872C RID: 100140 RVA: 0x00925E02 File Offset: 0x00924002
		// (set) Token: 0x0601872D RID: 100141 RVA: 0x00925E0A File Offset: 0x0092400A
		public string PmoAddress { get; set; }

		// Token: 0x17007684 RID: 30340
		// (get) Token: 0x0601872E RID: 100142 RVA: 0x00925E13 File Offset: 0x00924013
		// (set) Token: 0x0601872F RID: 100143 RVA: 0x00925E1B File Offset: 0x0092401B
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x17007685 RID: 30341
		// (get) Token: 0x06018730 RID: 100144 RVA: 0x00925E24 File Offset: 0x00924024
		public override string EventName
		{
			get
			{
				return "sqlos.page_heap_memory_freed";
			}
		}

		// Token: 0x06018731 RID: 100145 RVA: 0x00925E2C File Offset: 0x0092402C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.PmoAddress = value;
				return;
			case 2:
				this.PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
