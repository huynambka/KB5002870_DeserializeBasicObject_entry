using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD7 RID: 10967
	internal sealed class MallocSpyMemoryAllocated : SqlExtendedEvent
	{
		// Token: 0x17008474 RID: 33908
		// (get) Token: 0x0601A553 RID: 107859 RVA: 0x00945F94 File Offset: 0x00944194
		// (set) Token: 0x0601A554 RID: 107860 RVA: 0x00945F9C File Offset: 0x0094419C
		public long Address { get; set; }

		// Token: 0x17008475 RID: 33909
		// (get) Token: 0x0601A555 RID: 107861 RVA: 0x00945FA5 File Offset: 0x009441A5
		// (set) Token: 0x0601A556 RID: 107862 RVA: 0x00945FAD File Offset: 0x009441AD
		public ulong Size { get; set; }

		// Token: 0x17008476 RID: 33910
		// (get) Token: 0x0601A557 RID: 107863 RVA: 0x00945FB6 File Offset: 0x009441B6
		// (set) Token: 0x0601A558 RID: 107864 RVA: 0x00945FBE File Offset: 0x009441BE
		public byte Tag { get; set; }

		// Token: 0x17008477 RID: 33911
		// (get) Token: 0x0601A559 RID: 107865 RVA: 0x00945FC7 File Offset: 0x009441C7
		// (set) Token: 0x0601A55A RID: 107866 RVA: 0x00945FCF File Offset: 0x009441CF
		public uint AllocationStamp { get; set; }

		// Token: 0x17008478 RID: 33912
		// (get) Token: 0x0601A55B RID: 107867 RVA: 0x00945FD8 File Offset: 0x009441D8
		// (set) Token: 0x0601A55C RID: 107868 RVA: 0x00945FE0 File Offset: 0x009441E0
		public long PmoAddress { get; set; }

		// Token: 0x17008479 RID: 33913
		// (get) Token: 0x0601A55D RID: 107869 RVA: 0x00945FE9 File Offset: 0x009441E9
		// (set) Token: 0x0601A55E RID: 107870 RVA: 0x00945FF1 File Offset: 0x009441F1
		public SqlosMemoryObjectType PmoType { get; set; }

		// Token: 0x1700847A RID: 33914
		// (get) Token: 0x0601A55F RID: 107871 RVA: 0x00945FFA File Offset: 0x009441FA
		public override string EventName
		{
			get
			{
				return "sqlos.malloc_spy_memory_allocated";
			}
		}

		// Token: 0x0601A560 RID: 107872 RVA: 0x00946004 File Offset: 0x00944204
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
