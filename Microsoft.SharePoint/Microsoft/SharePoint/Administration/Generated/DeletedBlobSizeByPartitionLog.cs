using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000136 RID: 310
	internal class DeletedBlobSizeByPartitionLog : BaseSlapiEvent
	{
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00094E60 File Offset: 0x00093060
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x00094E68 File Offset: 0x00093068
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerName { get; private set; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00094E71 File Offset: 0x00093071
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x00094E79 File Offset: 0x00093079
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00094E82 File Offset: 0x00093082
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x00094E8A File Offset: 0x0009308A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Partition { get; private set; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x00094E93 File Offset: 0x00093093
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x00094E9B File Offset: 0x0009309B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int count { get; private set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x00094EA4 File Offset: 0x000930A4
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x00094EAC File Offset: 0x000930AC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Size { get; private set; }

		// Token: 0x06000F77 RID: 3959 RVA: 0x00094EB8 File Offset: 0x000930B8
		public DeletedBlobSizeByPartitionLog(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("Partition", out obj) && obj is int)
			{
				this.Partition = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("count", out obj) && obj is int)
			{
				this.count = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Size", out obj) && obj is long)
			{
				this.Size = (long)obj;
			}
		}
	}
}
