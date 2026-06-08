using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200287F RID: 10367
	internal sealed class BeginTranCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x170077B6 RID: 30646
		// (get) Token: 0x060189BE RID: 100798 RVA: 0x00928A6D File Offset: 0x00926C6D
		// (set) Token: 0x060189BF RID: 100799 RVA: 0x00928A75 File Offset: 0x00926C75
		public int ErrorNumber { get; set; }

		// Token: 0x170077B7 RID: 30647
		// (get) Token: 0x060189C0 RID: 100800 RVA: 0x00928A7E File Offset: 0x00926C7E
		// (set) Token: 0x060189C1 RID: 100801 RVA: 0x00928A86 File Offset: 0x00926C86
		public bool Success { get; set; }

		// Token: 0x170077B8 RID: 30648
		// (get) Token: 0x060189C2 RID: 100802 RVA: 0x00928A8F File Offset: 0x00926C8F
		// (set) Token: 0x060189C3 RID: 100803 RVA: 0x00928A97 File Offset: 0x00926C97
		public string Statement { get; set; }

		// Token: 0x170077B9 RID: 30649
		// (get) Token: 0x060189C4 RID: 100804 RVA: 0x00928AA0 File Offset: 0x00926CA0
		public override string EventName
		{
			get
			{
				return "sqlserver.begin_tran_completed";
			}
		}

		// Token: 0x060189C5 RID: 100805 RVA: 0x00928AA8 File Offset: 0x00926CA8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
