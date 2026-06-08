using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B5A RID: 11098
	internal sealed class CdcSession : SqlExtendedEvent
	{
		// Token: 0x17008788 RID: 34696
		// (get) Token: 0x0601ABFE RID: 109566 RVA: 0x0094D2B9 File Offset: 0x0094B4B9
		// (set) Token: 0x0601ABFF RID: 109567 RVA: 0x0094D2C1 File Offset: 0x0094B4C1
		public uint SessionId { get; set; }

		// Token: 0x17008789 RID: 34697
		// (get) Token: 0x0601AC00 RID: 109568 RVA: 0x0094D2CA File Offset: 0x0094B4CA
		// (set) Token: 0x0601AC01 RID: 109569 RVA: 0x0094D2D2 File Offset: 0x0094B4D2
		public long Duration { get; set; }

		// Token: 0x1700878A RID: 34698
		// (get) Token: 0x0601AC02 RID: 109570 RVA: 0x0094D2DB File Offset: 0x0094B4DB
		// (set) Token: 0x0601AC03 RID: 109571 RVA: 0x0094D2E3 File Offset: 0x0094B4E3
		public int ErrorCount { get; set; }

		// Token: 0x1700878B RID: 34699
		// (get) Token: 0x0601AC04 RID: 109572 RVA: 0x0094D2EC File Offset: 0x0094B4EC
		// (set) Token: 0x0601AC05 RID: 109573 RVA: 0x0094D2F4 File Offset: 0x0094B4F4
		public long TranCount { get; set; }

		// Token: 0x1700878C RID: 34700
		// (get) Token: 0x0601AC06 RID: 109574 RVA: 0x0094D2FD File Offset: 0x0094B4FD
		// (set) Token: 0x0601AC07 RID: 109575 RVA: 0x0094D305 File Offset: 0x0094B505
		public long LogRecordCount { get; set; }

		// Token: 0x1700878D RID: 34701
		// (get) Token: 0x0601AC08 RID: 109576 RVA: 0x0094D30E File Offset: 0x0094B50E
		// (set) Token: 0x0601AC09 RID: 109577 RVA: 0x0094D316 File Offset: 0x0094B516
		public long SchemaChangeCount { get; set; }

		// Token: 0x1700878E RID: 34702
		// (get) Token: 0x0601AC0A RID: 109578 RVA: 0x0094D31F File Offset: 0x0094B51F
		// (set) Token: 0x0601AC0B RID: 109579 RVA: 0x0094D327 File Offset: 0x0094B527
		public long CommandCount { get; set; }

		// Token: 0x1700878F RID: 34703
		// (get) Token: 0x0601AC0C RID: 109580 RVA: 0x0094D330 File Offset: 0x0094B530
		// (set) Token: 0x0601AC0D RID: 109581 RVA: 0x0094D338 File Offset: 0x0094B538
		public long Latency { get; set; }

		// Token: 0x17008790 RID: 34704
		// (get) Token: 0x0601AC0E RID: 109582 RVA: 0x0094D341 File Offset: 0x0094B541
		// (set) Token: 0x0601AC0F RID: 109583 RVA: 0x0094D349 File Offset: 0x0094B549
		public long EmptyScanCount { get; set; }

		// Token: 0x17008791 RID: 34705
		// (get) Token: 0x0601AC10 RID: 109584 RVA: 0x0094D352 File Offset: 0x0094B552
		// (set) Token: 0x0601AC11 RID: 109585 RVA: 0x0094D35A File Offset: 0x0094B55A
		public int FailedSessionsCount { get; set; }

		// Token: 0x17008792 RID: 34706
		// (get) Token: 0x0601AC12 RID: 109586 RVA: 0x0094D363 File Offset: 0x0094B563
		// (set) Token: 0x0601AC13 RID: 109587 RVA: 0x0094D36B File Offset: 0x0094B56B
		public DateTime StartTime { get; set; }

		// Token: 0x17008793 RID: 34707
		// (get) Token: 0x0601AC14 RID: 109588 RVA: 0x0094D374 File Offset: 0x0094B574
		// (set) Token: 0x0601AC15 RID: 109589 RVA: 0x0094D37C File Offset: 0x0094B57C
		public DateTime EndTime { get; set; }

		// Token: 0x17008794 RID: 34708
		// (get) Token: 0x0601AC16 RID: 109590 RVA: 0x0094D385 File Offset: 0x0094B585
		// (set) Token: 0x0601AC17 RID: 109591 RVA: 0x0094D38D File Offset: 0x0094B58D
		public DateTime LastCommitTime { get; set; }

		// Token: 0x17008795 RID: 34709
		// (get) Token: 0x0601AC18 RID: 109592 RVA: 0x0094D396 File Offset: 0x0094B596
		// (set) Token: 0x0601AC19 RID: 109593 RVA: 0x0094D39E File Offset: 0x0094B59E
		public DateTime LastCommitCdcTime { get; set; }

		// Token: 0x17008796 RID: 34710
		// (get) Token: 0x0601AC1A RID: 109594 RVA: 0x0094D3A7 File Offset: 0x0094B5A7
		// (set) Token: 0x0601AC1B RID: 109595 RVA: 0x0094D3AF File Offset: 0x0094B5AF
		public string StartLsn { get; set; }

		// Token: 0x17008797 RID: 34711
		// (get) Token: 0x0601AC1C RID: 109596 RVA: 0x0094D3B8 File Offset: 0x0094B5B8
		// (set) Token: 0x0601AC1D RID: 109597 RVA: 0x0094D3C0 File Offset: 0x0094B5C0
		public string CurrentLsn { get; set; }

		// Token: 0x17008798 RID: 34712
		// (get) Token: 0x0601AC1E RID: 109598 RVA: 0x0094D3C9 File Offset: 0x0094B5C9
		// (set) Token: 0x0601AC1F RID: 109599 RVA: 0x0094D3D1 File Offset: 0x0094B5D1
		public string EndLsn { get; set; }

		// Token: 0x17008799 RID: 34713
		// (get) Token: 0x0601AC20 RID: 109600 RVA: 0x0094D3DA File Offset: 0x0094B5DA
		// (set) Token: 0x0601AC21 RID: 109601 RVA: 0x0094D3E2 File Offset: 0x0094B5E2
		public string LastCommitLsn { get; set; }

		// Token: 0x1700879A RID: 34714
		// (get) Token: 0x0601AC22 RID: 109602 RVA: 0x0094D3EB File Offset: 0x0094B5EB
		// (set) Token: 0x0601AC23 RID: 109603 RVA: 0x0094D3F3 File Offset: 0x0094B5F3
		public string FirstBeginCdcLsn { get; set; }

		// Token: 0x1700879B RID: 34715
		// (get) Token: 0x0601AC24 RID: 109604 RVA: 0x0094D3FC File Offset: 0x0094B5FC
		// (set) Token: 0x0601AC25 RID: 109605 RVA: 0x0094D404 File Offset: 0x0094B604
		public string LastCommitCdcLsn { get; set; }

		// Token: 0x1700879C RID: 34716
		// (get) Token: 0x0601AC26 RID: 109606 RVA: 0x0094D40D File Offset: 0x0094B60D
		public override string EventName
		{
			get
			{
				return "sqlserver.cdc_session";
			}
		}

		// Token: 0x0601AC27 RID: 109607 RVA: 0x0094D414 File Offset: 0x0094B614
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TranCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LogRecordCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.SchemaChangeCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CommandCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Latency = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EmptyScanCount = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.FailedSessionsCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.StartTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.EndTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.LastCommitTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.LastCommitCdcTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.StartLsn = value;
				return;
			case 15:
				this.CurrentLsn = value;
				return;
			case 16:
				this.EndLsn = value;
				return;
			case 17:
				this.LastCommitLsn = value;
				return;
			case 18:
				this.FirstBeginCdcLsn = value;
				return;
			case 19:
				this.LastCommitCdcLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
