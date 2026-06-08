using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028BA RID: 10426
	internal sealed class CdcSession : SqlDenaliExtendedEvent
	{
		// Token: 0x17007932 RID: 31026
		// (get) Token: 0x06018CF1 RID: 101617 RVA: 0x0092C0C5 File Offset: 0x0092A2C5
		// (set) Token: 0x06018CF2 RID: 101618 RVA: 0x0092C0CD File Offset: 0x0092A2CD
		public uint SessionId { get; set; }

		// Token: 0x17007933 RID: 31027
		// (get) Token: 0x06018CF3 RID: 101619 RVA: 0x0092C0D6 File Offset: 0x0092A2D6
		// (set) Token: 0x06018CF4 RID: 101620 RVA: 0x0092C0DE File Offset: 0x0092A2DE
		public long Duration { get; set; }

		// Token: 0x17007934 RID: 31028
		// (get) Token: 0x06018CF5 RID: 101621 RVA: 0x0092C0E7 File Offset: 0x0092A2E7
		// (set) Token: 0x06018CF6 RID: 101622 RVA: 0x0092C0EF File Offset: 0x0092A2EF
		public int ErrorCount { get; set; }

		// Token: 0x17007935 RID: 31029
		// (get) Token: 0x06018CF7 RID: 101623 RVA: 0x0092C0F8 File Offset: 0x0092A2F8
		// (set) Token: 0x06018CF8 RID: 101624 RVA: 0x0092C100 File Offset: 0x0092A300
		public long TranCount { get; set; }

		// Token: 0x17007936 RID: 31030
		// (get) Token: 0x06018CF9 RID: 101625 RVA: 0x0092C109 File Offset: 0x0092A309
		// (set) Token: 0x06018CFA RID: 101626 RVA: 0x0092C111 File Offset: 0x0092A311
		public long LogRecordCount { get; set; }

		// Token: 0x17007937 RID: 31031
		// (get) Token: 0x06018CFB RID: 101627 RVA: 0x0092C11A File Offset: 0x0092A31A
		// (set) Token: 0x06018CFC RID: 101628 RVA: 0x0092C122 File Offset: 0x0092A322
		public long SchemaChangeCount { get; set; }

		// Token: 0x17007938 RID: 31032
		// (get) Token: 0x06018CFD RID: 101629 RVA: 0x0092C12B File Offset: 0x0092A32B
		// (set) Token: 0x06018CFE RID: 101630 RVA: 0x0092C133 File Offset: 0x0092A333
		public long CommandCount { get; set; }

		// Token: 0x17007939 RID: 31033
		// (get) Token: 0x06018CFF RID: 101631 RVA: 0x0092C13C File Offset: 0x0092A33C
		// (set) Token: 0x06018D00 RID: 101632 RVA: 0x0092C144 File Offset: 0x0092A344
		public long Latency { get; set; }

		// Token: 0x1700793A RID: 31034
		// (get) Token: 0x06018D01 RID: 101633 RVA: 0x0092C14D File Offset: 0x0092A34D
		// (set) Token: 0x06018D02 RID: 101634 RVA: 0x0092C155 File Offset: 0x0092A355
		public long EmptyScanCount { get; set; }

		// Token: 0x1700793B RID: 31035
		// (get) Token: 0x06018D03 RID: 101635 RVA: 0x0092C15E File Offset: 0x0092A35E
		// (set) Token: 0x06018D04 RID: 101636 RVA: 0x0092C166 File Offset: 0x0092A366
		public int FailedSessionsCount { get; set; }

		// Token: 0x1700793C RID: 31036
		// (get) Token: 0x06018D05 RID: 101637 RVA: 0x0092C16F File Offset: 0x0092A36F
		// (set) Token: 0x06018D06 RID: 101638 RVA: 0x0092C177 File Offset: 0x0092A377
		public DateTime StartTime { get; set; }

		// Token: 0x1700793D RID: 31037
		// (get) Token: 0x06018D07 RID: 101639 RVA: 0x0092C180 File Offset: 0x0092A380
		// (set) Token: 0x06018D08 RID: 101640 RVA: 0x0092C188 File Offset: 0x0092A388
		public DateTime EndTime { get; set; }

		// Token: 0x1700793E RID: 31038
		// (get) Token: 0x06018D09 RID: 101641 RVA: 0x0092C191 File Offset: 0x0092A391
		// (set) Token: 0x06018D0A RID: 101642 RVA: 0x0092C199 File Offset: 0x0092A399
		public DateTime LastCommitTime { get; set; }

		// Token: 0x1700793F RID: 31039
		// (get) Token: 0x06018D0B RID: 101643 RVA: 0x0092C1A2 File Offset: 0x0092A3A2
		// (set) Token: 0x06018D0C RID: 101644 RVA: 0x0092C1AA File Offset: 0x0092A3AA
		public DateTime LastCommitCdcTime { get; set; }

		// Token: 0x17007940 RID: 31040
		// (get) Token: 0x06018D0D RID: 101645 RVA: 0x0092C1B3 File Offset: 0x0092A3B3
		// (set) Token: 0x06018D0E RID: 101646 RVA: 0x0092C1BB File Offset: 0x0092A3BB
		public string StartLsn { get; set; }

		// Token: 0x17007941 RID: 31041
		// (get) Token: 0x06018D0F RID: 101647 RVA: 0x0092C1C4 File Offset: 0x0092A3C4
		// (set) Token: 0x06018D10 RID: 101648 RVA: 0x0092C1CC File Offset: 0x0092A3CC
		public string CurrentLsn { get; set; }

		// Token: 0x17007942 RID: 31042
		// (get) Token: 0x06018D11 RID: 101649 RVA: 0x0092C1D5 File Offset: 0x0092A3D5
		// (set) Token: 0x06018D12 RID: 101650 RVA: 0x0092C1DD File Offset: 0x0092A3DD
		public string EndLsn { get; set; }

		// Token: 0x17007943 RID: 31043
		// (get) Token: 0x06018D13 RID: 101651 RVA: 0x0092C1E6 File Offset: 0x0092A3E6
		// (set) Token: 0x06018D14 RID: 101652 RVA: 0x0092C1EE File Offset: 0x0092A3EE
		public string LastCommitLsn { get; set; }

		// Token: 0x17007944 RID: 31044
		// (get) Token: 0x06018D15 RID: 101653 RVA: 0x0092C1F7 File Offset: 0x0092A3F7
		// (set) Token: 0x06018D16 RID: 101654 RVA: 0x0092C1FF File Offset: 0x0092A3FF
		public string FirstBeginCdcLsn { get; set; }

		// Token: 0x17007945 RID: 31045
		// (get) Token: 0x06018D17 RID: 101655 RVA: 0x0092C208 File Offset: 0x0092A408
		// (set) Token: 0x06018D18 RID: 101656 RVA: 0x0092C210 File Offset: 0x0092A410
		public string LastCommitCdcLsn { get; set; }

		// Token: 0x17007946 RID: 31046
		// (get) Token: 0x06018D19 RID: 101657 RVA: 0x0092C219 File Offset: 0x0092A419
		public override string EventName
		{
			get
			{
				return "sqlserver.cdc_session";
			}
		}

		// Token: 0x06018D1A RID: 101658 RVA: 0x0092C220 File Offset: 0x0092A420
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
