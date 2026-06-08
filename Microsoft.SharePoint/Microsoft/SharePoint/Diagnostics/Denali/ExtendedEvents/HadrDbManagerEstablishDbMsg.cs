using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200293E RID: 10558
	internal sealed class HadrDbManagerEstablishDbMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BE4 RID: 31716
		// (get) Token: 0x060192D9 RID: 103129 RVA: 0x009323D0 File Offset: 0x009305D0
		// (set) Token: 0x060192DA RID: 103130 RVA: 0x009323D8 File Offset: 0x009305D8
		public SqlserverHadrDbMgrRoles MsgSource { get; set; }

		// Token: 0x17007BE5 RID: 31717
		// (get) Token: 0x060192DB RID: 103131 RVA: 0x009323E1 File Offset: 0x009305E1
		// (set) Token: 0x060192DC RID: 103132 RVA: 0x009323E9 File Offset: 0x009305E9
		public Guid MessageLogId { get; set; }

		// Token: 0x17007BE6 RID: 31718
		// (get) Token: 0x060192DD RID: 103133 RVA: 0x009323F2 File Offset: 0x009305F2
		// (set) Token: 0x060192DE RID: 103134 RVA: 0x009323FA File Offset: 0x009305FA
		public string FlushedLog { get; set; }

		// Token: 0x17007BE7 RID: 31719
		// (get) Token: 0x060192DF RID: 103135 RVA: 0x00932403 File Offset: 0x00930603
		// (set) Token: 0x060192E0 RID: 103136 RVA: 0x0093240B File Offset: 0x0093060B
		public string EndOfLog { get; set; }

		// Token: 0x17007BE8 RID: 31720
		// (get) Token: 0x060192E1 RID: 103137 RVA: 0x00932414 File Offset: 0x00930614
		// (set) Token: 0x060192E2 RID: 103138 RVA: 0x0093241C File Offset: 0x0093061C
		public string RecoveryPoint { get; set; }

		// Token: 0x17007BE9 RID: 31721
		// (get) Token: 0x060192E3 RID: 103139 RVA: 0x00932425 File Offset: 0x00930625
		// (set) Token: 0x060192E4 RID: 103140 RVA: 0x0093242D File Offset: 0x0093062D
		public string LogTruncationBlock { get; set; }

		// Token: 0x17007BEA RID: 31722
		// (get) Token: 0x060192E5 RID: 103141 RVA: 0x00932436 File Offset: 0x00930636
		// (set) Token: 0x060192E6 RID: 103142 RVA: 0x0093243E File Offset: 0x0093063E
		public string HadrTruncationBlock { get; set; }

		// Token: 0x17007BEB RID: 31723
		// (get) Token: 0x060192E7 RID: 103143 RVA: 0x00932447 File Offset: 0x00930647
		// (set) Token: 0x060192E8 RID: 103144 RVA: 0x0093244F File Offset: 0x0093064F
		public string LogBackupLsn { get; set; }

		// Token: 0x17007BEC RID: 31724
		// (get) Token: 0x060192E9 RID: 103145 RVA: 0x00932458 File Offset: 0x00930658
		// (set) Token: 0x060192EA RID: 103146 RVA: 0x00932460 File Offset: 0x00930660
		public string MinimumSkipLsn { get; set; }

		// Token: 0x17007BED RID: 31725
		// (get) Token: 0x060192EB RID: 103147 RVA: 0x00932469 File Offset: 0x00930669
		// (set) Token: 0x060192EC RID: 103148 RVA: 0x00932471 File Offset: 0x00930671
		public string RedoPoint { get; set; }

		// Token: 0x17007BEE RID: 31726
		// (get) Token: 0x060192ED RID: 103149 RVA: 0x0093247A File Offset: 0x0093067A
		// (set) Token: 0x060192EE RID: 103150 RVA: 0x00932482 File Offset: 0x00930682
		public string RedoTime { get; set; }

		// Token: 0x17007BEF RID: 31727
		// (get) Token: 0x060192EF RID: 103151 RVA: 0x0093248B File Offset: 0x0093068B
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_establish_db_msg";
			}
		}

		// Token: 0x060192F0 RID: 103152 RVA: 0x00932494 File Offset: 0x00930694
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MsgSource = (SqlserverHadrDbMgrRoles)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageLogId = Guid.Parse(value);
				return;
			case 2:
				this.FlushedLog = value;
				return;
			case 3:
				this.EndOfLog = value;
				return;
			case 4:
				this.RecoveryPoint = value;
				return;
			case 5:
				this.LogTruncationBlock = value;
				return;
			case 6:
				this.HadrTruncationBlock = value;
				return;
			case 7:
				this.LogBackupLsn = value;
				return;
			case 8:
				this.MinimumSkipLsn = value;
				return;
			case 9:
				this.RedoPoint = value;
				return;
			case 10:
				this.RedoTime = value;
				return;
			default:
				return;
			}
		}
	}
}
