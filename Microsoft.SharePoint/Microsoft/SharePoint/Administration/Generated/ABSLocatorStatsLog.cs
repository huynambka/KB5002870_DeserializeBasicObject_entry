using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000134 RID: 308
	internal class ABSLocatorStatsLog : BaseSlapiEvent
	{
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00094B48 File Offset: 0x00092D48
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x00094B50 File Offset: 0x00092D50
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerName { get; private set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x00094B59 File Offset: 0x00092D59
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x00094B61 File Offset: 0x00092D61
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x00094B6A File Offset: 0x00092D6A
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x00094B72 File Offset: 0x00092D72
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ABSLocatorId { get; private set; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00094B7B File Offset: 0x00092D7B
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x00094B83 File Offset: 0x00092D83
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Count { get; private set; }

		// Token: 0x06000F57 RID: 3927 RVA: 0x00094B8C File Offset: 0x00092D8C
		public ABSLocatorStatsLog(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("ABSLocatorId", out obj))
			{
				this.ABSLocatorId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Count", out obj) && obj is int)
			{
				this.Count = (int)obj;
			}
		}
	}
}
