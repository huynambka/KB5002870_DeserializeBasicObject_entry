using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A3B RID: 10811
	internal sealed class RollbackTranStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x1700824F RID: 33359
		// (get) Token: 0x0601A0AC RID: 106668 RVA: 0x0094114B File Offset: 0x0093F34B
		// (set) Token: 0x0601A0AD RID: 106669 RVA: 0x00941153 File Offset: 0x0093F353
		public bool NewTransactionStarted { get; set; }

		// Token: 0x17008250 RID: 33360
		// (get) Token: 0x0601A0AE RID: 106670 RVA: 0x0094115C File Offset: 0x0093F35C
		// (set) Token: 0x0601A0AF RID: 106671 RVA: 0x00941164 File Offset: 0x0093F364
		public string Statement { get; set; }

		// Token: 0x17008251 RID: 33361
		// (get) Token: 0x0601A0B0 RID: 106672 RVA: 0x0094116D File Offset: 0x0093F36D
		public override string EventName
		{
			get
			{
				return "sqlserver.rollback_tran_starting";
			}
		}

		// Token: 0x0601A0B1 RID: 106673 RVA: 0x00941174 File Offset: 0x0093F374
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NewTransactionStarted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
