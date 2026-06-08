using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C1 RID: 10433
	internal sealed class ColumnStoreRowgroupReadaheadIssued : SqlDenaliExtendedEvent
	{
		// Token: 0x17007961 RID: 31073
		// (get) Token: 0x06018D56 RID: 101718 RVA: 0x0092C797 File Offset: 0x0092A997
		// (set) Token: 0x06018D57 RID: 101719 RVA: 0x0092C79F File Offset: 0x0092A99F
		public uint RowgroupId { get; set; }

		// Token: 0x17007962 RID: 31074
		// (get) Token: 0x06018D58 RID: 101720 RVA: 0x0092C7A8 File Offset: 0x0092A9A8
		// (set) Token: 0x06018D59 RID: 101721 RVA: 0x0092C7B0 File Offset: 0x0092A9B0
		public ulong HobtId { get; set; }

		// Token: 0x17007963 RID: 31075
		// (get) Token: 0x06018D5A RID: 101722 RVA: 0x0092C7B9 File Offset: 0x0092A9B9
		// (set) Token: 0x06018D5B RID: 101723 RVA: 0x0092C7C1 File Offset: 0x0092A9C1
		public ulong AccessorId { get; set; }

		// Token: 0x17007964 RID: 31076
		// (get) Token: 0x06018D5C RID: 101724 RVA: 0x0092C7CA File Offset: 0x0092A9CA
		public override string EventName
		{
			get
			{
				return "sqlserver.column_store_rowgroup_readahead_issued";
			}
		}

		// Token: 0x06018D5D RID: 101725 RVA: 0x0092C7D4 File Offset: 0x0092A9D4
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
