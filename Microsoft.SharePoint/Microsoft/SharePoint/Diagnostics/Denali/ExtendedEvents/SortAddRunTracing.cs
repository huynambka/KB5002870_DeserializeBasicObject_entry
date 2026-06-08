using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A51 RID: 10833
	internal sealed class SortAddRunTracing : SqlDenaliExtendedEvent
	{
		// Token: 0x170082B2 RID: 33458
		// (get) Token: 0x0601A188 RID: 106888 RVA: 0x00941F97 File Offset: 0x00940197
		// (set) Token: 0x0601A189 RID: 106889 RVA: 0x00941F9F File Offset: 0x0094019F
		public ulong RowsetId { get; set; }

		// Token: 0x170082B3 RID: 33459
		// (get) Token: 0x0601A18A RID: 106890 RVA: 0x00941FA8 File Offset: 0x009401A8
		// (set) Token: 0x0601A18B RID: 106891 RVA: 0x00941FB0 File Offset: 0x009401B0
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170082B4 RID: 33460
		// (get) Token: 0x0601A18C RID: 106892 RVA: 0x00941FB9 File Offset: 0x009401B9
		// (set) Token: 0x0601A18D RID: 106893 RVA: 0x00941FC1 File Offset: 0x009401C1
		public uint DatabaseId { get; set; }

		// Token: 0x170082B5 RID: 33461
		// (get) Token: 0x0601A18E RID: 106894 RVA: 0x00941FCA File Offset: 0x009401CA
		// (set) Token: 0x0601A18F RID: 106895 RVA: 0x00941FD2 File Offset: 0x009401D2
		public ushort FilegroupId { get; set; }

		// Token: 0x170082B6 RID: 33462
		// (get) Token: 0x0601A190 RID: 106896 RVA: 0x00941FDB File Offset: 0x009401DB
		// (set) Token: 0x0601A191 RID: 106897 RVA: 0x00941FE3 File Offset: 0x009401E3
		public uint RunId { get; set; }

		// Token: 0x170082B7 RID: 33463
		// (get) Token: 0x0601A192 RID: 106898 RVA: 0x00941FEC File Offset: 0x009401EC
		// (set) Token: 0x0601A193 RID: 106899 RVA: 0x00941FF4 File Offset: 0x009401F4
		public uint RunLengthInPages { get; set; }

		// Token: 0x170082B8 RID: 33464
		// (get) Token: 0x0601A194 RID: 106900 RVA: 0x00941FFD File Offset: 0x009401FD
		// (set) Token: 0x0601A195 RID: 106901 RVA: 0x00942005 File Offset: 0x00940205
		public ushort RunFirstPageFileId { get; set; }

		// Token: 0x170082B9 RID: 33465
		// (get) Token: 0x0601A196 RID: 106902 RVA: 0x0094200E File Offset: 0x0094020E
		// (set) Token: 0x0601A197 RID: 106903 RVA: 0x00942016 File Offset: 0x00940216
		public uint RunFirstPagePageId { get; set; }

		// Token: 0x170082BA RID: 33466
		// (get) Token: 0x0601A198 RID: 106904 RVA: 0x0094201F File Offset: 0x0094021F
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_add_run_tracing";
			}
		}

		// Token: 0x0601A199 RID: 106905 RVA: 0x00942028 File Offset: 0x00940228
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RunId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RunLengthInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.RunFirstPageFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.RunFirstPagePageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
