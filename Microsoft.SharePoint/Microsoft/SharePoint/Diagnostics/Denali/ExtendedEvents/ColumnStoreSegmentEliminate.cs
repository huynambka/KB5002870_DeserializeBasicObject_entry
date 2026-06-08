using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C2 RID: 10434
	internal sealed class ColumnStoreSegmentEliminate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007965 RID: 31077
		// (get) Token: 0x06018D5F RID: 101727 RVA: 0x0092C833 File Offset: 0x0092AA33
		// (set) Token: 0x06018D60 RID: 101728 RVA: 0x0092C83B File Offset: 0x0092AA3B
		public ushort TransactionIdHigh { get; set; }

		// Token: 0x17007966 RID: 31078
		// (get) Token: 0x06018D61 RID: 101729 RVA: 0x0092C844 File Offset: 0x0092AA44
		// (set) Token: 0x06018D62 RID: 101730 RVA: 0x0092C84C File Offset: 0x0092AA4C
		public uint TransactionIdLow { get; set; }

		// Token: 0x17007967 RID: 31079
		// (get) Token: 0x06018D63 RID: 101731 RVA: 0x0092C855 File Offset: 0x0092AA55
		// (set) Token: 0x06018D64 RID: 101732 RVA: 0x0092C85D File Offset: 0x0092AA5D
		public ulong RowsetId { get; set; }

		// Token: 0x17007968 RID: 31080
		// (get) Token: 0x06018D65 RID: 101733 RVA: 0x0092C866 File Offset: 0x0092AA66
		// (set) Token: 0x06018D66 RID: 101734 RVA: 0x0092C86E File Offset: 0x0092AA6E
		public uint RowgroupId { get; set; }

		// Token: 0x17007969 RID: 31081
		// (get) Token: 0x06018D67 RID: 101735 RVA: 0x0092C877 File Offset: 0x0092AA77
		public override string EventName
		{
			get
			{
				return "sqlserver.column_store_segment_eliminate";
			}
		}

		// Token: 0x06018D68 RID: 101736 RVA: 0x0092C880 File Offset: 0x0092AA80
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TransactionIdHigh = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TransactionIdLow = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RowgroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
