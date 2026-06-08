using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD8 RID: 10968
	internal sealed class MallocSpyMemoryFreed : SqlExtendedEvent
	{
		// Token: 0x1700847B RID: 33915
		// (get) Token: 0x0601A562 RID: 107874 RVA: 0x009460A5 File Offset: 0x009442A5
		// (set) Token: 0x0601A563 RID: 107875 RVA: 0x009460AD File Offset: 0x009442AD
		public long Address { get; set; }

		// Token: 0x1700847C RID: 33916
		// (get) Token: 0x0601A564 RID: 107876 RVA: 0x009460B6 File Offset: 0x009442B6
		// (set) Token: 0x0601A565 RID: 107877 RVA: 0x009460BE File Offset: 0x009442BE
		public ulong Size { get; set; }

		// Token: 0x1700847D RID: 33917
		// (get) Token: 0x0601A566 RID: 107878 RVA: 0x009460C7 File Offset: 0x009442C7
		// (set) Token: 0x0601A567 RID: 107879 RVA: 0x009460CF File Offset: 0x009442CF
		public byte Tag { get; set; }

		// Token: 0x1700847E RID: 33918
		// (get) Token: 0x0601A568 RID: 107880 RVA: 0x009460D8 File Offset: 0x009442D8
		// (set) Token: 0x0601A569 RID: 107881 RVA: 0x009460E0 File Offset: 0x009442E0
		public uint AllocationStamp { get; set; }

		// Token: 0x1700847F RID: 33919
		// (get) Token: 0x0601A56A RID: 107882 RVA: 0x009460E9 File Offset: 0x009442E9
		// (set) Token: 0x0601A56B RID: 107883 RVA: 0x009460F1 File Offset: 0x009442F1
		public long PmoAddress { get; set; }

		// Token: 0x17008480 RID: 33920
		// (get) Token: 0x0601A56C RID: 107884 RVA: 0x009460FA File Offset: 0x009442FA
		// (set) Token: 0x0601A56D RID: 107885 RVA: 0x00946102 File Offset: 0x00944302
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x17008481 RID: 33921
		// (get) Token: 0x0601A56E RID: 107886 RVA: 0x0094610B File Offset: 0x0094430B
		public override string EventName
		{
			get
			{
				return "sqlos.malloc_spy_memory_freed";
			}
		}

		// Token: 0x0601A56F RID: 107887 RVA: 0x00946114 File Offset: 0x00944314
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
				this.Tag = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AllocationStamp = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PmoAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
