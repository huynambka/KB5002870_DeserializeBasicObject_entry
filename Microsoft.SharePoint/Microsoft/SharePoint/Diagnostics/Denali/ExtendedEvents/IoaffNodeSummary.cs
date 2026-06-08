using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002981 RID: 10625
	internal sealed class IoaffNodeSummary : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D88 RID: 32136
		// (get) Token: 0x06019664 RID: 104036 RVA: 0x00935FB3 File Offset: 0x009341B3
		// (set) Token: 0x06019665 RID: 104037 RVA: 0x00935FBB File Offset: 0x009341BB
		public ulong Timestamp { get; set; }

		// Token: 0x17007D89 RID: 32137
		// (get) Token: 0x06019666 RID: 104038 RVA: 0x00935FC4 File Offset: 0x009341C4
		// (set) Token: 0x06019667 RID: 104039 RVA: 0x00935FCC File Offset: 0x009341CC
		public string RangeGenerator { get; set; }

		// Token: 0x17007D8A RID: 32138
		// (get) Token: 0x06019668 RID: 104040 RVA: 0x00935FD5 File Offset: 0x009341D5
		// (set) Token: 0x06019669 RID: 104041 RVA: 0x00935FDD File Offset: 0x009341DD
		public uint NodeId { get; set; }

		// Token: 0x17007D8B RID: 32139
		// (get) Token: 0x0601966A RID: 104042 RVA: 0x00935FE6 File Offset: 0x009341E6
		// (set) Token: 0x0601966B RID: 104043 RVA: 0x00935FEE File Offset: 0x009341EE
		public long TotalPagesRead { get; set; }

		// Token: 0x17007D8C RID: 32140
		// (get) Token: 0x0601966C RID: 104044 RVA: 0x00935FF7 File Offset: 0x009341F7
		// (set) Token: 0x0601966D RID: 104045 RVA: 0x00935FFF File Offset: 0x009341FF
		public long TotalPagesProcessed { get; set; }

		// Token: 0x17007D8D RID: 32141
		// (get) Token: 0x0601966E RID: 104046 RVA: 0x00936008 File Offset: 0x00934208
		// (set) Token: 0x0601966F RID: 104047 RVA: 0x00936010 File Offset: 0x00934210
		public long TotalRangesProcessed { get; set; }

		// Token: 0x17007D8E RID: 32142
		// (get) Token: 0x06019670 RID: 104048 RVA: 0x00936019 File Offset: 0x00934219
		// (set) Token: 0x06019671 RID: 104049 RVA: 0x00936021 File Offset: 0x00934221
		public long TotalRangesGeneratedForLocal { get; set; }

		// Token: 0x17007D8F RID: 32143
		// (get) Token: 0x06019672 RID: 104050 RVA: 0x0093602A File Offset: 0x0093422A
		// (set) Token: 0x06019673 RID: 104051 RVA: 0x00936032 File Offset: 0x00934232
		public long TotalRangesGeneratedForRemote { get; set; }

		// Token: 0x17007D90 RID: 32144
		// (get) Token: 0x06019674 RID: 104052 RVA: 0x0093603B File Offset: 0x0093423B
		// (set) Token: 0x06019675 RID: 104053 RVA: 0x00936043 File Offset: 0x00934243
		public long TotalRangesLocalRebalancedToThis { get; set; }

		// Token: 0x17007D91 RID: 32145
		// (get) Token: 0x06019676 RID: 104054 RVA: 0x0093604C File Offset: 0x0093424C
		// (set) Token: 0x06019677 RID: 104055 RVA: 0x00936054 File Offset: 0x00934254
		public long TotalRangesRemoteRebalancedToThis { get; set; }

		// Token: 0x17007D92 RID: 32146
		// (get) Token: 0x06019678 RID: 104056 RVA: 0x0093605D File Offset: 0x0093425D
		// (set) Token: 0x06019679 RID: 104057 RVA: 0x00936065 File Offset: 0x00934265
		public long TotalPagesLocalRebalancedToThis { get; set; }

		// Token: 0x17007D93 RID: 32147
		// (get) Token: 0x0601967A RID: 104058 RVA: 0x0093606E File Offset: 0x0093426E
		// (set) Token: 0x0601967B RID: 104059 RVA: 0x00936076 File Offset: 0x00934276
		public long TotalPagesRemoteRebalancedToThis { get; set; }

		// Token: 0x17007D94 RID: 32148
		// (get) Token: 0x0601967C RID: 104060 RVA: 0x0093607F File Offset: 0x0093427F
		// (set) Token: 0x0601967D RID: 104061 RVA: 0x00936087 File Offset: 0x00934287
		public long TotalRangesLocalRebalancedFromThis { get; set; }

		// Token: 0x17007D95 RID: 32149
		// (get) Token: 0x0601967E RID: 104062 RVA: 0x00936090 File Offset: 0x00934290
		// (set) Token: 0x0601967F RID: 104063 RVA: 0x00936098 File Offset: 0x00934298
		public long TotalRangesRemoteRebalancedFromThis { get; set; }

		// Token: 0x17007D96 RID: 32150
		// (get) Token: 0x06019680 RID: 104064 RVA: 0x009360A1 File Offset: 0x009342A1
		// (set) Token: 0x06019681 RID: 104065 RVA: 0x009360A9 File Offset: 0x009342A9
		public long TotalPagesLocalRebalancedFromThis { get; set; }

		// Token: 0x17007D97 RID: 32151
		// (get) Token: 0x06019682 RID: 104066 RVA: 0x009360B2 File Offset: 0x009342B2
		// (set) Token: 0x06019683 RID: 104067 RVA: 0x009360BA File Offset: 0x009342BA
		public long TotalPagesRemoteRebalancedFromThis { get; set; }

		// Token: 0x17007D98 RID: 32152
		// (get) Token: 0x06019684 RID: 104068 RVA: 0x009360C3 File Offset: 0x009342C3
		// (set) Token: 0x06019685 RID: 104069 RVA: 0x009360CB File Offset: 0x009342CB
		public ulong TotalTimeMs { get; set; }

		// Token: 0x17007D99 RID: 32153
		// (get) Token: 0x06019686 RID: 104070 RVA: 0x009360D4 File Offset: 0x009342D4
		public override string EventName
		{
			get
			{
				return "sqlserver.ioaff_node_summary";
			}
		}

		// Token: 0x06019687 RID: 104071 RVA: 0x009360DC File Offset: 0x009342DC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RangeGenerator = value;
				return;
			case 2:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TotalPagesRead = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TotalPagesProcessed = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalRangesProcessed = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.TotalRangesGeneratedForLocal = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TotalRangesGeneratedForRemote = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TotalRangesLocalRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.TotalRangesRemoteRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.TotalPagesLocalRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.TotalPagesRemoteRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.TotalRangesLocalRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.TotalRangesRemoteRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.TotalPagesLocalRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.TotalPagesRemoteRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.TotalTimeMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
