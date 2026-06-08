using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A2C RID: 10796
	internal sealed class RecoveryForceOldestPage : SqlDenaliExtendedEvent
	{
		// Token: 0x1700820C RID: 33292
		// (get) Token: 0x0601A017 RID: 106519 RVA: 0x0094076B File Offset: 0x0093E96B
		// (set) Token: 0x0601A018 RID: 106520 RVA: 0x00940773 File Offset: 0x0093E973
		public uint DatabaseId { get; set; }

		// Token: 0x1700820D RID: 33293
		// (get) Token: 0x0601A019 RID: 106521 RVA: 0x0094077C File Offset: 0x0093E97C
		// (set) Token: 0x0601A01A RID: 106522 RVA: 0x00940784 File Offset: 0x0093E984
		public ushort FileId { get; set; }

		// Token: 0x1700820E RID: 33294
		// (get) Token: 0x0601A01B RID: 106523 RVA: 0x0094078D File Offset: 0x0093E98D
		// (set) Token: 0x0601A01C RID: 106524 RVA: 0x00940795 File Offset: 0x0093E995
		public uint PageId { get; set; }

		// Token: 0x1700820F RID: 33295
		// (get) Token: 0x0601A01D RID: 106525 RVA: 0x0094079E File Offset: 0x0093E99E
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_force_oldest_page";
			}
		}

		// Token: 0x0601A01E RID: 106526 RVA: 0x009407A8 File Offset: 0x0093E9A8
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
