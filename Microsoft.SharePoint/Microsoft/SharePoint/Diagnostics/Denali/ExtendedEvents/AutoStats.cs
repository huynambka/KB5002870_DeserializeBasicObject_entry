using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002875 RID: 10357
	internal sealed class AutoStats : SqlDenaliExtendedEvent
	{
		// Token: 0x1700777A RID: 30586
		// (get) Token: 0x0601893C RID: 100668 RVA: 0x009281D9 File Offset: 0x009263D9
		// (set) Token: 0x0601893D RID: 100669 RVA: 0x009281E1 File Offset: 0x009263E1
		public uint DatabaseId { get; set; }

		// Token: 0x1700777B RID: 30587
		// (get) Token: 0x0601893E RID: 100670 RVA: 0x009281EA File Offset: 0x009263EA
		// (set) Token: 0x0601893F RID: 100671 RVA: 0x009281F2 File Offset: 0x009263F2
		public int ObjectId { get; set; }

		// Token: 0x1700777C RID: 30588
		// (get) Token: 0x06018940 RID: 100672 RVA: 0x009281FB File Offset: 0x009263FB
		// (set) Token: 0x06018941 RID: 100673 RVA: 0x00928203 File Offset: 0x00926403
		public uint IndexId { get; set; }

		// Token: 0x1700777D RID: 30589
		// (get) Token: 0x06018942 RID: 100674 RVA: 0x0092820C File Offset: 0x0092640C
		// (set) Token: 0x06018943 RID: 100675 RVA: 0x00928214 File Offset: 0x00926414
		public int JobId { get; set; }

		// Token: 0x1700777E RID: 30590
		// (get) Token: 0x06018944 RID: 100676 RVA: 0x0092821D File Offset: 0x0092641D
		// (set) Token: 0x06018945 RID: 100677 RVA: 0x00928225 File Offset: 0x00926425
		public SqlserverQpJobType JobType { get; set; }

		// Token: 0x1700777F RID: 30591
		// (get) Token: 0x06018946 RID: 100678 RVA: 0x0092822E File Offset: 0x0092642E
		// (set) Token: 0x06018947 RID: 100679 RVA: 0x00928236 File Offset: 0x00926436
		public SqlserverStatisticsUpdateStatus Status { get; set; }

		// Token: 0x17007780 RID: 30592
		// (get) Token: 0x06018948 RID: 100680 RVA: 0x0092823F File Offset: 0x0092643F
		// (set) Token: 0x06018949 RID: 100681 RVA: 0x00928247 File Offset: 0x00926447
		public ulong Duration { get; set; }

		// Token: 0x17007781 RID: 30593
		// (get) Token: 0x0601894A RID: 100682 RVA: 0x00928250 File Offset: 0x00926450
		// (set) Token: 0x0601894B RID: 100683 RVA: 0x00928258 File Offset: 0x00926458
		public ushort Retries { get; set; }

		// Token: 0x17007782 RID: 30594
		// (get) Token: 0x0601894C RID: 100684 RVA: 0x00928261 File Offset: 0x00926461
		// (set) Token: 0x0601894D RID: 100685 RVA: 0x00928269 File Offset: 0x00926469
		public bool Success { get; set; }

		// Token: 0x17007783 RID: 30595
		// (get) Token: 0x0601894E RID: 100686 RVA: 0x00928272 File Offset: 0x00926472
		// (set) Token: 0x0601894F RID: 100687 RVA: 0x0092827A File Offset: 0x0092647A
		public int LastError { get; set; }

		// Token: 0x17007784 RID: 30596
		// (get) Token: 0x06018950 RID: 100688 RVA: 0x00928283 File Offset: 0x00926483
		// (set) Token: 0x06018951 RID: 100689 RVA: 0x0092828B File Offset: 0x0092648B
		public uint Count { get; set; }

		// Token: 0x17007785 RID: 30597
		// (get) Token: 0x06018952 RID: 100690 RVA: 0x00928294 File Offset: 0x00926494
		// (set) Token: 0x06018953 RID: 100691 RVA: 0x0092829C File Offset: 0x0092649C
		public string StatisticsList { get; set; }

		// Token: 0x17007786 RID: 30598
		// (get) Token: 0x06018954 RID: 100692 RVA: 0x009282A5 File Offset: 0x009264A5
		// (set) Token: 0x06018955 RID: 100693 RVA: 0x009282AD File Offset: 0x009264AD
		public string DatabaseName { get; set; }

		// Token: 0x17007787 RID: 30599
		// (get) Token: 0x06018956 RID: 100694 RVA: 0x009282B6 File Offset: 0x009264B6
		public override string EventName
		{
			get
			{
				return "sqlserver.auto_stats";
			}
		}

		// Token: 0x06018957 RID: 100695 RVA: 0x009282C0 File Offset: 0x009264C0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.JobId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.JobType = (SqlserverQpJobType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Status = (SqlserverStatisticsUpdateStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Retries = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.LastError = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Count = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.StatisticsList = value;
				return;
			case 12:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
