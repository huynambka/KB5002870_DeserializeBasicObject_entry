using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA7 RID: 11175
	internal sealed class LogFlushRequested : SqlExtendedEvent
	{
		// Token: 0x17008937 RID: 35127
		// (get) Token: 0x0601AFA9 RID: 110505 RVA: 0x009511A1 File Offset: 0x0094F3A1
		// (set) Token: 0x0601AFAA RID: 110506 RVA: 0x009511A9 File Offset: 0x0094F3A9
		public SqlserverGroupCommitFlushReason Reason { get; set; }

		// Token: 0x17008938 RID: 35128
		// (get) Token: 0x0601AFAB RID: 110507 RVA: 0x009511B2 File Offset: 0x0094F3B2
		// (set) Token: 0x0601AFAC RID: 110508 RVA: 0x009511BA File Offset: 0x0094F3BA
		public uint Waiters { get; set; }

		// Token: 0x17008939 RID: 35129
		// (get) Token: 0x0601AFAD RID: 110509 RVA: 0x009511C3 File Offset: 0x0094F3C3
		// (set) Token: 0x0601AFAE RID: 110510 RVA: 0x009511CB File Offset: 0x0094F3CB
		public ulong LogBlockId { get; set; }

		// Token: 0x1700893A RID: 35130
		// (get) Token: 0x0601AFAF RID: 110511 RVA: 0x009511D4 File Offset: 0x0094F3D4
		public override string EventName
		{
			get
			{
				return "sqlserver.log_flush_requested";
			}
		}

		// Token: 0x0601AFB0 RID: 110512 RVA: 0x009511DC File Offset: 0x0094F3DC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Reason = (SqlserverGroupCommitFlushReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Waiters = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
