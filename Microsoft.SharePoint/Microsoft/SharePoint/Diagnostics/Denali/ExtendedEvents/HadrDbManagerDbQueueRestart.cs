using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200293A RID: 10554
	internal sealed class HadrDbManagerDbQueueRestart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BC5 RID: 31685
		// (get) Token: 0x06019297 RID: 103063 RVA: 0x00931F5A File Offset: 0x0093015A
		// (set) Token: 0x06019298 RID: 103064 RVA: 0x00931F62 File Offset: 0x00930162
		public uint DatabaseId { get; set; }

		// Token: 0x17007BC6 RID: 31686
		// (get) Token: 0x06019299 RID: 103065 RVA: 0x00931F6B File Offset: 0x0093016B
		// (set) Token: 0x0601929A RID: 103066 RVA: 0x00931F73 File Offset: 0x00930173
		public ulong FlushedLog { get; set; }

		// Token: 0x17007BC7 RID: 31687
		// (get) Token: 0x0601929B RID: 103067 RVA: 0x00931F7C File Offset: 0x0093017C
		// (set) Token: 0x0601929C RID: 103068 RVA: 0x00931F84 File Offset: 0x00930184
		public ulong EndOfLog { get; set; }

		// Token: 0x17007BC8 RID: 31688
		// (get) Token: 0x0601929D RID: 103069 RVA: 0x00931F8D File Offset: 0x0093018D
		// (set) Token: 0x0601929E RID: 103070 RVA: 0x00931F95 File Offset: 0x00930195
		public SqlserverHadrDbMgrShutdown CleanShutdown { get; set; }

		// Token: 0x17007BC9 RID: 31689
		// (get) Token: 0x0601929F RID: 103071 RVA: 0x00931F9E File Offset: 0x0093019E
		// (set) Token: 0x060192A0 RID: 103072 RVA: 0x00931FA6 File Offset: 0x009301A6
		public SqlserverHadrDbMgrEnableDisable LogAccept { get; set; }

		// Token: 0x17007BCA RID: 31690
		// (get) Token: 0x060192A1 RID: 103073 RVA: 0x00931FAF File Offset: 0x009301AF
		// (set) Token: 0x060192A2 RID: 103074 RVA: 0x00931FB7 File Offset: 0x009301B7
		public Guid GroupId { get; set; }

		// Token: 0x17007BCB RID: 31691
		// (get) Token: 0x060192A3 RID: 103075 RVA: 0x00931FC0 File Offset: 0x009301C0
		// (set) Token: 0x060192A4 RID: 103076 RVA: 0x00931FC8 File Offset: 0x009301C8
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BCC RID: 31692
		// (get) Token: 0x060192A5 RID: 103077 RVA: 0x00931FD1 File Offset: 0x009301D1
		// (set) Token: 0x060192A6 RID: 103078 RVA: 0x00931FD9 File Offset: 0x009301D9
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BCD RID: 31693
		// (get) Token: 0x060192A7 RID: 103079 RVA: 0x00931FE2 File Offset: 0x009301E2
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_db_queue_restart";
			}
		}

		// Token: 0x060192A8 RID: 103080 RVA: 0x00931FEC File Offset: 0x009301EC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FlushedLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EndOfLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CleanShutdown = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LogAccept = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.GroupId = Guid.Parse(value);
				return;
			case 6:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 7:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
