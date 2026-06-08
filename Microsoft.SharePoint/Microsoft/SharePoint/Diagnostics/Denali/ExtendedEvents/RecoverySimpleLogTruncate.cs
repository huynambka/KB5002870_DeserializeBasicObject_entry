using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A2E RID: 10798
	internal sealed class RecoverySimpleLogTruncate : SqlDenaliExtendedEvent
	{
		// Token: 0x1700821A RID: 33306
		// (get) Token: 0x0601A035 RID: 106549 RVA: 0x0094098B File Offset: 0x0093EB8B
		// (set) Token: 0x0601A036 RID: 106550 RVA: 0x00940993 File Offset: 0x0093EB93
		public uint DatabaseId { get; set; }

		// Token: 0x1700821B RID: 33307
		// (get) Token: 0x0601A037 RID: 106551 RVA: 0x0094099C File Offset: 0x0093EB9C
		// (set) Token: 0x0601A038 RID: 106552 RVA: 0x009409A4 File Offset: 0x0093EBA4
		public ushort FileId { get; set; }

		// Token: 0x1700821C RID: 33308
		// (get) Token: 0x0601A039 RID: 106553 RVA: 0x009409AD File Offset: 0x0093EBAD
		// (set) Token: 0x0601A03A RID: 106554 RVA: 0x009409B5 File Offset: 0x0093EBB5
		public uint PageId { get; set; }

		// Token: 0x1700821D RID: 33309
		// (get) Token: 0x0601A03B RID: 106555 RVA: 0x009409BE File Offset: 0x0093EBBE
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_simple_log_truncate";
			}
		}

		// Token: 0x0601A03C RID: 106556 RVA: 0x009409C8 File Offset: 0x0093EBC8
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
			default:
				return;
			}
		}
	}
}
