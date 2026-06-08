using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A3A RID: 10810
	internal sealed class RollbackTranCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700824A RID: 33354
		// (get) Token: 0x0601A0A1 RID: 106657 RVA: 0x00941094 File Offset: 0x0093F294
		// (set) Token: 0x0601A0A2 RID: 106658 RVA: 0x0094109C File Offset: 0x0093F29C
		public int ErrorNumber { get; set; }

		// Token: 0x1700824B RID: 33355
		// (get) Token: 0x0601A0A3 RID: 106659 RVA: 0x009410A5 File Offset: 0x0093F2A5
		// (set) Token: 0x0601A0A4 RID: 106660 RVA: 0x009410AD File Offset: 0x0093F2AD
		public bool Success { get; set; }

		// Token: 0x1700824C RID: 33356
		// (get) Token: 0x0601A0A5 RID: 106661 RVA: 0x009410B6 File Offset: 0x0093F2B6
		// (set) Token: 0x0601A0A6 RID: 106662 RVA: 0x009410BE File Offset: 0x0093F2BE
		public bool NewTransactionStarted { get; set; }

		// Token: 0x1700824D RID: 33357
		// (get) Token: 0x0601A0A7 RID: 106663 RVA: 0x009410C7 File Offset: 0x0093F2C7
		// (set) Token: 0x0601A0A8 RID: 106664 RVA: 0x009410CF File Offset: 0x0093F2CF
		public string Statement { get; set; }

		// Token: 0x1700824E RID: 33358
		// (get) Token: 0x0601A0A9 RID: 106665 RVA: 0x009410D8 File Offset: 0x0093F2D8
		public override string EventName
		{
			get
			{
				return "sqlserver.rollback_tran_completed";
			}
		}

		// Token: 0x0601A0AA RID: 106666 RVA: 0x009410E0 File Offset: 0x0093F2E0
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
				this.NewTransactionStarted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
