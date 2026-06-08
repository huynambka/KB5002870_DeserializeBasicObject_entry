using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE3 RID: 10979
	internal sealed class PageHeapMemoryFreed : SqlExtendedEvent
	{
		// Token: 0x170084CA RID: 33994
		// (get) Token: 0x0601A60B RID: 108043 RVA: 0x00946C81 File Offset: 0x00944E81
		// (set) Token: 0x0601A60C RID: 108044 RVA: 0x00946C89 File Offset: 0x00944E89
		public long Address { get; set; }

		// Token: 0x170084CB RID: 33995
		// (get) Token: 0x0601A60D RID: 108045 RVA: 0x00946C92 File Offset: 0x00944E92
		// (set) Token: 0x0601A60E RID: 108046 RVA: 0x00946C9A File Offset: 0x00944E9A
		public long PmoAddress { get; set; }

		// Token: 0x170084CC RID: 33996
		// (get) Token: 0x0601A60F RID: 108047 RVA: 0x00946CA3 File Offset: 0x00944EA3
		// (set) Token: 0x0601A610 RID: 108048 RVA: 0x00946CAB File Offset: 0x00944EAB
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x170084CD RID: 33997
		// (get) Token: 0x0601A611 RID: 108049 RVA: 0x00946CB4 File Offset: 0x00944EB4
		public override string EventName
		{
			get
			{
				return "sqlos.page_heap_memory_freed";
			}
		}

		// Token: 0x0601A612 RID: 108050 RVA: 0x00946CBC File Offset: 0x00944EBC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PmoAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
