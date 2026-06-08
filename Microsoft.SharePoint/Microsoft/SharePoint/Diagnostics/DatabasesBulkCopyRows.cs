using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B71 RID: 11121
	internal sealed class DatabasesBulkCopyRows : SqlExtendedEvent
	{
		// Token: 0x170087DE RID: 34782
		// (get) Token: 0x0601ACC1 RID: 109761 RVA: 0x0094DF3B File Offset: 0x0094C13B
		// (set) Token: 0x0601ACC2 RID: 109762 RVA: 0x0094DF43 File Offset: 0x0094C143
		public ulong Count { get; set; }

		// Token: 0x170087DF RID: 34783
		// (get) Token: 0x0601ACC3 RID: 109763 RVA: 0x0094DF4C File Offset: 0x0094C14C
		// (set) Token: 0x0601ACC4 RID: 109764 RVA: 0x0094DF54 File Offset: 0x0094C154
		public long Increment { get; set; }

		// Token: 0x170087E0 RID: 34784
		// (get) Token: 0x0601ACC5 RID: 109765 RVA: 0x0094DF5D File Offset: 0x0094C15D
		// (set) Token: 0x0601ACC6 RID: 109766 RVA: 0x0094DF65 File Offset: 0x0094C165
		public ushort DatabaseId { get; set; }

		// Token: 0x170087E1 RID: 34785
		// (get) Token: 0x0601ACC7 RID: 109767 RVA: 0x0094DF6E File Offset: 0x0094C16E
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_bulk_copy_rows";
			}
		}

		// Token: 0x0601ACC8 RID: 109768 RVA: 0x0094DF78 File Offset: 0x0094C178
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
