using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200292F RID: 10543
	internal sealed class HadrCaptureCompressedLogCache : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B77 RID: 31607
		// (get) Token: 0x060191F0 RID: 102896 RVA: 0x0093142D File Offset: 0x0092F62D
		// (set) Token: 0x060191F1 RID: 102897 RVA: 0x00931435 File Offset: 0x0092F635
		public uint DatabaseId { get; set; }

		// Token: 0x17007B78 RID: 31608
		// (get) Token: 0x060191F2 RID: 102898 RVA: 0x0093143E File Offset: 0x0092F63E
		// (set) Token: 0x060191F3 RID: 102899 RVA: 0x00931446 File Offset: 0x0092F646
		public uint Hits { get; set; }

		// Token: 0x17007B79 RID: 31609
		// (get) Token: 0x060191F4 RID: 102900 RVA: 0x0093144F File Offset: 0x0092F64F
		// (set) Token: 0x060191F5 RID: 102901 RVA: 0x00931457 File Offset: 0x0092F657
		public uint Misses { get; set; }

		// Token: 0x17007B7A RID: 31610
		// (get) Token: 0x060191F6 RID: 102902 RVA: 0x00931460 File Offset: 0x0092F660
		// (set) Token: 0x060191F7 RID: 102903 RVA: 0x00931468 File Offset: 0x0092F668
		public uint InsertMisses { get; set; }

		// Token: 0x17007B7B RID: 31611
		// (get) Token: 0x060191F8 RID: 102904 RVA: 0x00931471 File Offset: 0x0092F671
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_capture_compressed_log_cache";
			}
		}

		// Token: 0x060191F9 RID: 102905 RVA: 0x00931478 File Offset: 0x0092F678
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Hits = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Misses = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.InsertMisses = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
