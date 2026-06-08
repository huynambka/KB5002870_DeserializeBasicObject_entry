using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200012B RID: 299
	internal class TableIndexRowCount : BaseSlapiEvent
	{
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x00093E6C File Offset: 0x0009206C
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x00093E74 File Offset: 0x00092074
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerName { get; private set; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00093E7D File Offset: 0x0009207D
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x00093E85 File Offset: 0x00092085
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00093E8E File Offset: 0x0009208E
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00093E96 File Offset: 0x00092096
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TableName { get; private set; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00093E9F File Offset: 0x0009209F
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00093EA7 File Offset: 0x000920A7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IndexName { get; private set; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00093EB0 File Offset: 0x000920B0
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x00093EB8 File Offset: 0x000920B8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RowCount { get; private set; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00093EC1 File Offset: 0x000920C1
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x00093EC9 File Offset: 0x000920C9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long InRowDataPages { get; private set; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00093ED2 File Offset: 0x000920D2
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x00093EDA File Offset: 0x000920DA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long InRowUsedPages { get; private set; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x00093EE3 File Offset: 0x000920E3
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x00093EEB File Offset: 0x000920EB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long InRowReservedPages { get; private set; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00093EF4 File Offset: 0x000920F4
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x00093EFC File Offset: 0x000920FC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LobUsedPages { get; private set; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00093F05 File Offset: 0x00092105
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x00093F0D File Offset: 0x0009210D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LobReservedPages { get; private set; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00093F16 File Offset: 0x00092116
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x00093F1E File Offset: 0x0009211E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RowOverflowUsedPages { get; private set; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00093F27 File Offset: 0x00092127
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x00093F2F File Offset: 0x0009212F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RowOverflowReservedPages { get; private set; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00093F38 File Offset: 0x00092138
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x00093F40 File Offset: 0x00092140
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalUsedPageCount { get; private set; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00093F49 File Offset: 0x00092149
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00093F51 File Offset: 0x00092151
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalReservedPageCount { get; private set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00093F5A File Offset: 0x0009215A
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x00093F62 File Offset: 0x00092162
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Compression { get; private set; }

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00093F6C File Offset: 0x0009216C
		public TableIndexRowCount(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ServerName", out obj))
			{
				this.ServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TableName", out obj))
			{
				this.TableName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IndexName", out obj))
			{
				this.IndexName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RowCount", out obj) && obj is long)
			{
				this.RowCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("InRowDataPages", out obj) && obj is long)
			{
				this.InRowDataPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("InRowUsedPages", out obj) && obj is long)
			{
				this.InRowUsedPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("InRowReservedPages", out obj) && obj is long)
			{
				this.InRowReservedPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LobUsedPages", out obj) && obj is long)
			{
				this.LobUsedPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LobReservedPages", out obj) && obj is long)
			{
				this.LobReservedPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RowOverflowUsedPages", out obj) && obj is long)
			{
				this.RowOverflowUsedPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RowOverflowReservedPages", out obj) && obj is long)
			{
				this.RowOverflowReservedPages = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalUsedPageCount", out obj) && obj is long)
			{
				this.TotalUsedPageCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalReservedPageCount", out obj) && obj is long)
			{
				this.TotalReservedPageCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Compression", out obj))
			{
				this.Compression = obj as string;
			}
		}
	}
}
