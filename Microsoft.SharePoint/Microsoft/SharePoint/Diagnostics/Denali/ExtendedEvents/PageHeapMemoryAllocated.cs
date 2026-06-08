using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002852 RID: 10322
	internal sealed class PageHeapMemoryAllocated : SqlDenaliExtendedEvent
	{
		// Token: 0x1700767D RID: 30333
		// (get) Token: 0x0601871F RID: 100127 RVA: 0x00925D43 File Offset: 0x00923F43
		// (set) Token: 0x06018720 RID: 100128 RVA: 0x00925D4B File Offset: 0x00923F4B
		public string Address { get; set; }

		// Token: 0x1700767E RID: 30334
		// (get) Token: 0x06018721 RID: 100129 RVA: 0x00925D54 File Offset: 0x00923F54
		// (set) Token: 0x06018722 RID: 100130 RVA: 0x00925D5C File Offset: 0x00923F5C
		public ulong Size { get; set; }

		// Token: 0x1700767F RID: 30335
		// (get) Token: 0x06018723 RID: 100131 RVA: 0x00925D65 File Offset: 0x00923F65
		// (set) Token: 0x06018724 RID: 100132 RVA: 0x00925D6D File Offset: 0x00923F6D
		public string PmoAddress { get; set; }

		// Token: 0x17007680 RID: 30336
		// (get) Token: 0x06018725 RID: 100133 RVA: 0x00925D76 File Offset: 0x00923F76
		// (set) Token: 0x06018726 RID: 100134 RVA: 0x00925D7E File Offset: 0x00923F7E
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x17007681 RID: 30337
		// (get) Token: 0x06018727 RID: 100135 RVA: 0x00925D87 File Offset: 0x00923F87
		public override string EventName
		{
			get
			{
				return "sqlos.page_heap_memory_allocated";
			}
		}

		// Token: 0x06018728 RID: 100136 RVA: 0x00925D90 File Offset: 0x00923F90
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PmoAddress = value;
				return;
			case 3:
				this.PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
