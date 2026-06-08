using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E8 RID: 10472
	internal sealed class DatabasesBulkInsertRows : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A04 RID: 31236
		// (get) Token: 0x06018EC3 RID: 102083 RVA: 0x0092DF43 File Offset: 0x0092C143
		// (set) Token: 0x06018EC4 RID: 102084 RVA: 0x0092DF4B File Offset: 0x0092C14B
		public ulong Count { get; set; }

		// Token: 0x17007A05 RID: 31237
		// (get) Token: 0x06018EC5 RID: 102085 RVA: 0x0092DF54 File Offset: 0x0092C154
		// (set) Token: 0x06018EC6 RID: 102086 RVA: 0x0092DF5C File Offset: 0x0092C15C
		public long Increment { get; set; }

		// Token: 0x17007A06 RID: 31238
		// (get) Token: 0x06018EC7 RID: 102087 RVA: 0x0092DF65 File Offset: 0x0092C165
		// (set) Token: 0x06018EC8 RID: 102088 RVA: 0x0092DF6D File Offset: 0x0092C16D
		public uint DatabaseId { get; set; }

		// Token: 0x17007A07 RID: 31239
		// (get) Token: 0x06018EC9 RID: 102089 RVA: 0x0092DF76 File Offset: 0x0092C176
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_bulk_insert_rows";
			}
		}

		// Token: 0x06018ECA RID: 102090 RVA: 0x0092DF80 File Offset: 0x0092C180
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
