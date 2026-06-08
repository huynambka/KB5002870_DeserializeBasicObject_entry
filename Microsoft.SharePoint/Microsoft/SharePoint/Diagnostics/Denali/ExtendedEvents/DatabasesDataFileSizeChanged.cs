using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028EA RID: 10474
	internal sealed class DatabasesDataFileSizeChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A0C RID: 31244
		// (get) Token: 0x06018ED5 RID: 102101 RVA: 0x0092E07B File Offset: 0x0092C27B
		// (set) Token: 0x06018ED6 RID: 102102 RVA: 0x0092E083 File Offset: 0x0092C283
		public ulong Count { get; set; }

		// Token: 0x17007A0D RID: 31245
		// (get) Token: 0x06018ED7 RID: 102103 RVA: 0x0092E08C File Offset: 0x0092C28C
		// (set) Token: 0x06018ED8 RID: 102104 RVA: 0x0092E094 File Offset: 0x0092C294
		public ushort DatabaseId { get; set; }

		// Token: 0x17007A0E RID: 31246
		// (get) Token: 0x06018ED9 RID: 102105 RVA: 0x0092E09D File Offset: 0x0092C29D
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_data_file_size_changed";
			}
		}

		// Token: 0x06018EDA RID: 102106 RVA: 0x0092E0A4 File Offset: 0x0092C2A4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
