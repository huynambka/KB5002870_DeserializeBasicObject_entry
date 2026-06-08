using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200291B RID: 10523
	internal sealed class FulltextQueryExecStats : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B24 RID: 31524
		// (get) Token: 0x06019136 RID: 102710 RVA: 0x00930825 File Offset: 0x0092EA25
		// (set) Token: 0x06019137 RID: 102711 RVA: 0x0093082D File Offset: 0x0092EA2D
		public string ExecutionStatsReport { get; set; }

		// Token: 0x17007B25 RID: 31525
		// (get) Token: 0x06019138 RID: 102712 RVA: 0x00930836 File Offset: 0x0092EA36
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_query_exec_stats";
			}
		}

		// Token: 0x06019139 RID: 102713 RVA: 0x00930840 File Offset: 0x0092EA40
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.ExecutionStatsReport = value;
		}
	}
}
