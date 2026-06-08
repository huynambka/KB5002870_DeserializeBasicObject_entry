using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B59 RID: 11097
	internal sealed class CdcError : SqlExtendedEvent
	{
		// Token: 0x1700877D RID: 34685
		// (get) Token: 0x0601ABE7 RID: 109543 RVA: 0x0094D135 File Offset: 0x0094B335
		// (set) Token: 0x0601ABE8 RID: 109544 RVA: 0x0094D13D File Offset: 0x0094B33D
		public uint SessionId { get; set; }

		// Token: 0x1700877E RID: 34686
		// (get) Token: 0x0601ABE9 RID: 109545 RVA: 0x0094D146 File Offset: 0x0094B346
		// (set) Token: 0x0601ABEA RID: 109546 RVA: 0x0094D14E File Offset: 0x0094B34E
		public int PhaseNumber { get; set; }

		// Token: 0x1700877F RID: 34687
		// (get) Token: 0x0601ABEB RID: 109547 RVA: 0x0094D157 File Offset: 0x0094B357
		// (set) Token: 0x0601ABEC RID: 109548 RVA: 0x0094D15F File Offset: 0x0094B35F
		public int ErrorNumber { get; set; }

		// Token: 0x17008780 RID: 34688
		// (get) Token: 0x0601ABED RID: 109549 RVA: 0x0094D168 File Offset: 0x0094B368
		// (set) Token: 0x0601ABEE RID: 109550 RVA: 0x0094D170 File Offset: 0x0094B370
		public int ErrorSeverity { get; set; }

		// Token: 0x17008781 RID: 34689
		// (get) Token: 0x0601ABEF RID: 109551 RVA: 0x0094D179 File Offset: 0x0094B379
		// (set) Token: 0x0601ABF0 RID: 109552 RVA: 0x0094D181 File Offset: 0x0094B381
		public int ErrorState { get; set; }

		// Token: 0x17008782 RID: 34690
		// (get) Token: 0x0601ABF1 RID: 109553 RVA: 0x0094D18A File Offset: 0x0094B38A
		// (set) Token: 0x0601ABF2 RID: 109554 RVA: 0x0094D192 File Offset: 0x0094B392
		public DateTime EntryTime { get; set; }

		// Token: 0x17008783 RID: 34691
		// (get) Token: 0x0601ABF3 RID: 109555 RVA: 0x0094D19B File Offset: 0x0094B39B
		// (set) Token: 0x0601ABF4 RID: 109556 RVA: 0x0094D1A3 File Offset: 0x0094B3A3
		public string ErrorMessage { get; set; }

		// Token: 0x17008784 RID: 34692
		// (get) Token: 0x0601ABF5 RID: 109557 RVA: 0x0094D1AC File Offset: 0x0094B3AC
		// (set) Token: 0x0601ABF6 RID: 109558 RVA: 0x0094D1B4 File Offset: 0x0094B3B4
		public string StartLsn { get; set; }

		// Token: 0x17008785 RID: 34693
		// (get) Token: 0x0601ABF7 RID: 109559 RVA: 0x0094D1BD File Offset: 0x0094B3BD
		// (set) Token: 0x0601ABF8 RID: 109560 RVA: 0x0094D1C5 File Offset: 0x0094B3C5
		public string BeginLsn { get; set; }

		// Token: 0x17008786 RID: 34694
		// (get) Token: 0x0601ABF9 RID: 109561 RVA: 0x0094D1CE File Offset: 0x0094B3CE
		// (set) Token: 0x0601ABFA RID: 109562 RVA: 0x0094D1D6 File Offset: 0x0094B3D6
		public string SequenceValue { get; set; }

		// Token: 0x17008787 RID: 34695
		// (get) Token: 0x0601ABFB RID: 109563 RVA: 0x0094D1DF File Offset: 0x0094B3DF
		public override string EventName
		{
			get
			{
				return "sqlserver.cdc_error";
			}
		}

		// Token: 0x0601ABFC RID: 109564 RVA: 0x0094D1E8 File Offset: 0x0094B3E8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PhaseNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.EntryTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ErrorMessage = value;
				return;
			case 7:
				this.StartLsn = value;
				return;
			case 8:
				this.BeginLsn = value;
				return;
			case 9:
				this.SequenceValue = value;
				return;
			default:
				return;
			}
		}
	}
}
