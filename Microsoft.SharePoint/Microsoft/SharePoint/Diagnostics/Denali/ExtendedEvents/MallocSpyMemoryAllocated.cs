using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002844 RID: 10308
	internal sealed class MallocSpyMemoryAllocated : SqlDenaliExtendedEvent
	{
		// Token: 0x1700760B RID: 30219
		// (get) Token: 0x0601862D RID: 99885 RVA: 0x00924CAC File Offset: 0x00922EAC
		// (set) Token: 0x0601862E RID: 99886 RVA: 0x00924CB4 File Offset: 0x00922EB4
		public string Address { get; set; }

		// Token: 0x1700760C RID: 30220
		// (get) Token: 0x0601862F RID: 99887 RVA: 0x00924CBD File Offset: 0x00922EBD
		// (set) Token: 0x06018630 RID: 99888 RVA: 0x00924CC5 File Offset: 0x00922EC5
		public ulong Size { get; set; }

		// Token: 0x1700760D RID: 30221
		// (get) Token: 0x06018631 RID: 99889 RVA: 0x00924CCE File Offset: 0x00922ECE
		// (set) Token: 0x06018632 RID: 99890 RVA: 0x00924CD6 File Offset: 0x00922ED6
		public byte Tag { get; set; }

		// Token: 0x1700760E RID: 30222
		// (get) Token: 0x06018633 RID: 99891 RVA: 0x00924CDF File Offset: 0x00922EDF
		// (set) Token: 0x06018634 RID: 99892 RVA: 0x00924CE7 File Offset: 0x00922EE7
		public uint AllocationStamp { get; set; }

		// Token: 0x1700760F RID: 30223
		// (get) Token: 0x06018635 RID: 99893 RVA: 0x00924CF0 File Offset: 0x00922EF0
		// (set) Token: 0x06018636 RID: 99894 RVA: 0x00924CF8 File Offset: 0x00922EF8
		public string PmoAddress { get; set; }

		// Token: 0x17007610 RID: 30224
		// (get) Token: 0x06018637 RID: 99895 RVA: 0x00924D01 File Offset: 0x00922F01
		// (set) Token: 0x06018638 RID: 99896 RVA: 0x00924D09 File Offset: 0x00922F09
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x17007611 RID: 30225
		// (get) Token: 0x06018639 RID: 99897 RVA: 0x00924D12 File Offset: 0x00922F12
		public override string EventName
		{
			get
			{
				return "sqlos.malloc_spy_memory_allocated";
			}
		}

		// Token: 0x0601863A RID: 99898 RVA: 0x00924D1C File Offset: 0x00922F1C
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
				this.Tag = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AllocationStamp = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PmoAddress = value;
				return;
			case 5:
				this.PmoType = (SqlosMemoryObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
