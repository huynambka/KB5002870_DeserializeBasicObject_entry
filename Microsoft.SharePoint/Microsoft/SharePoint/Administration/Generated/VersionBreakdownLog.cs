using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000135 RID: 309
	internal class VersionBreakdownLog : BaseSlapiEvent
	{
		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00094C28 File Offset: 0x00092E28
		// (set) Token: 0x06000F59 RID: 3929 RVA: 0x00094C30 File Offset: 0x00092E30
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerName { get; private set; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00094C39 File Offset: 0x00092E39
		// (set) Token: 0x06000F5B RID: 3931 RVA: 0x00094C41 File Offset: 0x00092E41
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00094C4A File Offset: 0x00092E4A
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x00094C52 File Offset: 0x00092E52
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string extension { get; private set; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x00094C5B File Offset: 0x00092E5B
		// (set) Token: 0x06000F5F RID: 3935 RVA: 0x00094C63 File Offset: 0x00092E63
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int partition { get; private set; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x00094C6C File Offset: 0x00092E6C
		// (set) Token: 0x06000F61 RID: 3937 RVA: 0x00094C74 File Offset: 0x00092E74
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalSizeOfCurrentVersion { get; private set; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000F62 RID: 3938 RVA: 0x00094C7D File Offset: 0x00092E7D
		// (set) Token: 0x06000F63 RID: 3939 RVA: 0x00094C85 File Offset: 0x00092E85
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CountOfCurrentVersion { get; private set; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000F64 RID: 3940 RVA: 0x00094C8E File Offset: 0x00092E8E
		// (set) Token: 0x06000F65 RID: 3941 RVA: 0x00094C96 File Offset: 0x00092E96
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalSize { get; private set; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x00094C9F File Offset: 0x00092E9F
		// (set) Token: 0x06000F67 RID: 3943 RVA: 0x00094CA7 File Offset: 0x00092EA7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalBlobs { get; private set; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00094CB0 File Offset: 0x00092EB0
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x00094CB8 File Offset: 0x00092EB8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalCompressedSize { get; private set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00094CC1 File Offset: 0x00092EC1
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x00094CC9 File Offset: 0x00092EC9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CurrentVersionCompressedSize { get; private set; }

		// Token: 0x06000F6C RID: 3948 RVA: 0x00094CD4 File Offset: 0x00092ED4
		public VersionBreakdownLog(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("extension", out obj))
			{
				this.extension = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("partition", out obj) && obj is int)
			{
				this.partition = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalSizeOfCurrentVersion", out obj) && obj is long)
			{
				this.TotalSizeOfCurrentVersion = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CountOfCurrentVersion", out obj) && obj is long)
			{
				this.CountOfCurrentVersion = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalSize", out obj) && obj is long)
			{
				this.TotalSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalBlobs", out obj) && obj is long)
			{
				this.TotalBlobs = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalCompressedSize", out obj) && obj is long)
			{
				this.TotalCompressedSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CurrentVersionCompressedSize", out obj) && obj is long)
			{
				this.CurrentVersionCompressedSize = (long)obj;
			}
		}
	}
}
