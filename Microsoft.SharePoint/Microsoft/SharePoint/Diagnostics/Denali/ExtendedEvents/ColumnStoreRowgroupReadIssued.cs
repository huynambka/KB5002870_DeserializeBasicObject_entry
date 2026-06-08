using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C0 RID: 10432
	internal sealed class ColumnStoreRowgroupReadIssued : SqlDenaliExtendedEvent
	{
		// Token: 0x1700795D RID: 31069
		// (get) Token: 0x06018D4D RID: 101709 RVA: 0x0092C6FB File Offset: 0x0092A8FB
		// (set) Token: 0x06018D4E RID: 101710 RVA: 0x0092C703 File Offset: 0x0092A903
		public uint RowgroupId { get; set; }

		// Token: 0x1700795E RID: 31070
		// (get) Token: 0x06018D4F RID: 101711 RVA: 0x0092C70C File Offset: 0x0092A90C
		// (set) Token: 0x06018D50 RID: 101712 RVA: 0x0092C714 File Offset: 0x0092A914
		public ulong HobtId { get; set; }

		// Token: 0x1700795F RID: 31071
		// (get) Token: 0x06018D51 RID: 101713 RVA: 0x0092C71D File Offset: 0x0092A91D
		// (set) Token: 0x06018D52 RID: 101714 RVA: 0x0092C725 File Offset: 0x0092A925
		public ulong AccessorId { get; set; }

		// Token: 0x17007960 RID: 31072
		// (get) Token: 0x06018D53 RID: 101715 RVA: 0x0092C72E File Offset: 0x0092A92E
		public override string EventName
		{
			get
			{
				return "sqlserver.column_store_rowgroup_read_issued";
			}
		}

		// Token: 0x06018D54 RID: 101716 RVA: 0x0092C738 File Offset: 0x0092A938
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RowgroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AccessorId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
