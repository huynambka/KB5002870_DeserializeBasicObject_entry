using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A3E RID: 10814
	internal sealed class SaveTranCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17008264 RID: 33380
		// (get) Token: 0x0601A0D9 RID: 106713 RVA: 0x00941434 File Offset: 0x0093F634
		// (set) Token: 0x0601A0DA RID: 106714 RVA: 0x0094143C File Offset: 0x0093F63C
		public int ErrorNumber { get; set; }

		// Token: 0x17008265 RID: 33381
		// (get) Token: 0x0601A0DB RID: 106715 RVA: 0x00941445 File Offset: 0x0093F645
		// (set) Token: 0x0601A0DC RID: 106716 RVA: 0x0094144D File Offset: 0x0093F64D
		public bool Success { get; set; }

		// Token: 0x17008266 RID: 33382
		// (get) Token: 0x0601A0DD RID: 106717 RVA: 0x00941456 File Offset: 0x0093F656
		// (set) Token: 0x0601A0DE RID: 106718 RVA: 0x0094145E File Offset: 0x0093F65E
		public string Statement { get; set; }

		// Token: 0x17008267 RID: 33383
		// (get) Token: 0x0601A0DF RID: 106719 RVA: 0x00941467 File Offset: 0x0093F667
		public override string EventName
		{
			get
			{
				return "sqlserver.save_tran_completed";
			}
		}

		// Token: 0x0601A0E0 RID: 106720 RVA: 0x00941470 File Offset: 0x0093F670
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
