using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE2 RID: 10978
	internal sealed class PageHeapMemoryAllocated : SqlExtendedEvent
	{
		// Token: 0x170084C5 RID: 33989
		// (get) Token: 0x0601A600 RID: 108032 RVA: 0x00946BC1 File Offset: 0x00944DC1
		// (set) Token: 0x0601A601 RID: 108033 RVA: 0x00946BC9 File Offset: 0x00944DC9
		public long Address { get; set; }

		// Token: 0x170084C6 RID: 33990
		// (get) Token: 0x0601A602 RID: 108034 RVA: 0x00946BD2 File Offset: 0x00944DD2
		// (set) Token: 0x0601A603 RID: 108035 RVA: 0x00946BDA File Offset: 0x00944DDA
		public ulong Size { get; set; }

		// Token: 0x170084C7 RID: 33991
		// (get) Token: 0x0601A604 RID: 108036 RVA: 0x00946BE3 File Offset: 0x00944DE3
		// (set) Token: 0x0601A605 RID: 108037 RVA: 0x00946BEB File Offset: 0x00944DEB
		public long PmoAddress { get; set; }

		// Token: 0x170084C8 RID: 33992
		// (get) Token: 0x0601A606 RID: 108038 RVA: 0x00946BF4 File Offset: 0x00944DF4
		// (set) Token: 0x0601A607 RID: 108039 RVA: 0x00946BFC File Offset: 0x00944DFC
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x170084C9 RID: 33993
		// (get) Token: 0x0601A608 RID: 108040 RVA: 0x00946C05 File Offset: 0x00944E05
		public override string EventName
		{
			get
			{
				return "sqlos.page_heap_memory_allocated";
			}
		}

		// Token: 0x0601A609 RID: 108041 RVA: 0x00946C0C File Offset: 0x00944E0C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PmoAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
