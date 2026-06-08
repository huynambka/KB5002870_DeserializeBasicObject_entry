using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E1 RID: 10465
	internal sealed class DatabaseSuspectDataPage : SqlDenaliExtendedEvent
	{
		// Token: 0x170079E5 RID: 31205
		// (get) Token: 0x06018E7E RID: 102014 RVA: 0x0092DAD5 File Offset: 0x0092BCD5
		// (set) Token: 0x06018E7F RID: 102015 RVA: 0x0092DADD File Offset: 0x0092BCDD
		public uint DatabaseId { get; set; }

		// Token: 0x170079E6 RID: 31206
		// (get) Token: 0x06018E80 RID: 102016 RVA: 0x0092DAE6 File Offset: 0x0092BCE6
		// (set) Token: 0x06018E81 RID: 102017 RVA: 0x0092DAEE File Offset: 0x0092BCEE
		public ushort FileId { get; set; }

		// Token: 0x170079E7 RID: 31207
		// (get) Token: 0x06018E82 RID: 102018 RVA: 0x0092DAF7 File Offset: 0x0092BCF7
		// (set) Token: 0x06018E83 RID: 102019 RVA: 0x0092DAFF File Offset: 0x0092BCFF
		public uint PageId { get; set; }

		// Token: 0x170079E8 RID: 31208
		// (get) Token: 0x06018E84 RID: 102020 RVA: 0x0092DB08 File Offset: 0x0092BD08
		// (set) Token: 0x06018E85 RID: 102021 RVA: 0x0092DB10 File Offset: 0x0092BD10
		public SqlserverPageError PageError { get; set; }

		// Token: 0x170079E9 RID: 31209
		// (get) Token: 0x06018E86 RID: 102022 RVA: 0x0092DB19 File Offset: 0x0092BD19
		// (set) Token: 0x06018E87 RID: 102023 RVA: 0x0092DB21 File Offset: 0x0092BD21
		public string DatabaseName { get; set; }

		// Token: 0x170079EA RID: 31210
		// (get) Token: 0x06018E88 RID: 102024 RVA: 0x0092DB2A File Offset: 0x0092BD2A
		public override string EventName
		{
			get
			{
				return "sqlserver.database_suspect_data_page";
			}
		}

		// Token: 0x06018E89 RID: 102025 RVA: 0x0092DB34 File Offset: 0x0092BD34
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageError = (SqlserverPageError)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
