using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002940 RID: 10560
	internal sealed class HadrDbManagerLsnSyncMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BF7 RID: 31735
		// (get) Token: 0x06019301 RID: 103169 RVA: 0x00932650 File Offset: 0x00930850
		// (set) Token: 0x06019302 RID: 103170 RVA: 0x00932658 File Offset: 0x00930858
		public Guid MessageLogId { get; set; }

		// Token: 0x17007BF8 RID: 31736
		// (get) Token: 0x06019303 RID: 103171 RVA: 0x00932661 File Offset: 0x00930861
		// (set) Token: 0x06019304 RID: 103172 RVA: 0x00932669 File Offset: 0x00930869
		public string FlushedLog { get; set; }

		// Token: 0x17007BF9 RID: 31737
		// (get) Token: 0x06019305 RID: 103173 RVA: 0x00932672 File Offset: 0x00930872
		// (set) Token: 0x06019306 RID: 103174 RVA: 0x0093267A File Offset: 0x0093087A
		public string EndOfLog { get; set; }

		// Token: 0x17007BFA RID: 31738
		// (get) Token: 0x06019307 RID: 103175 RVA: 0x00932683 File Offset: 0x00930883
		// (set) Token: 0x06019308 RID: 103176 RVA: 0x0093268B File Offset: 0x0093088B
		public string RedoPoint { get; set; }

		// Token: 0x17007BFB RID: 31739
		// (get) Token: 0x06019309 RID: 103177 RVA: 0x00932694 File Offset: 0x00930894
		// (set) Token: 0x0601930A RID: 103178 RVA: 0x0093269C File Offset: 0x0093089C
		public string LogTruncationBlock { get; set; }

		// Token: 0x17007BFC RID: 31740
		// (get) Token: 0x0601930B RID: 103179 RVA: 0x009326A5 File Offset: 0x009308A5
		// (set) Token: 0x0601930C RID: 103180 RVA: 0x009326AD File Offset: 0x009308AD
		public string HadrTruncationBlock { get; set; }

		// Token: 0x17007BFD RID: 31741
		// (get) Token: 0x0601930D RID: 103181 RVA: 0x009326B6 File Offset: 0x009308B6
		// (set) Token: 0x0601930E RID: 103182 RVA: 0x009326BE File Offset: 0x009308BE
		public string RecoveryPoint { get; set; }

		// Token: 0x17007BFE RID: 31742
		// (get) Token: 0x0601930F RID: 103183 RVA: 0x009326C7 File Offset: 0x009308C7
		// (set) Token: 0x06019310 RID: 103184 RVA: 0x009326CF File Offset: 0x009308CF
		public string SyncHardenedPoint { get; set; }

		// Token: 0x17007BFF RID: 31743
		// (get) Token: 0x06019311 RID: 103185 RVA: 0x009326D8 File Offset: 0x009308D8
		// (set) Token: 0x06019312 RID: 103186 RVA: 0x009326E0 File Offset: 0x009308E0
		public string MinimumSkipLsn { get; set; }

		// Token: 0x17007C00 RID: 31744
		// (get) Token: 0x06019313 RID: 103187 RVA: 0x009326E9 File Offset: 0x009308E9
		// (set) Token: 0x06019314 RID: 103188 RVA: 0x009326F1 File Offset: 0x009308F1
		public string HardenedSkipLsn { get; set; }

		// Token: 0x17007C01 RID: 31745
		// (get) Token: 0x06019315 RID: 103189 RVA: 0x009326FA File Offset: 0x009308FA
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_lsn_sync_msg";
			}
		}

		// Token: 0x06019316 RID: 103190 RVA: 0x00932704 File Offset: 0x00930904
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageLogId = Guid.Parse(value);
				return;
			case 1:
				this.FlushedLog = value;
				return;
			case 2:
				this.EndOfLog = value;
				return;
			case 3:
				this.RedoPoint = value;
				return;
			case 4:
				this.LogTruncationBlock = value;
				return;
			case 5:
				this.HadrTruncationBlock = value;
				return;
			case 6:
				this.RecoveryPoint = value;
				return;
			case 7:
				this.SyncHardenedPoint = value;
				return;
			case 8:
				this.MinimumSkipLsn = value;
				return;
			case 9:
				this.HardenedSkipLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
