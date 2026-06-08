using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000119 RID: 281
	internal class PJContentDatabaseVersionLog : BaseSlapiEvent
	{
		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00091534 File Offset: 0x0008F734
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0009153C File Offset: 0x0008F73C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ContentDatabaseId { get; private set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00091545 File Offset: 0x0008F745
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0009154D File Offset: 0x0008F74D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ContentDatabaseName { get; private set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00091556 File Offset: 0x0008F756
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x0009155E File Offset: 0x0008F75E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string NormalizedDataSource { get; private set; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00091567 File Offset: 0x0008F767
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0009156F File Offset: 0x0008F76F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BuildVersion { get; private set; }

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00091578 File Offset: 0x0008F778
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00091580 File Offset: 0x0008F780
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseVersion { get; private set; }

		// Token: 0x06000D5A RID: 3418 RVA: 0x0009158C File Offset: 0x0008F78C
		public PJContentDatabaseVersionLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ContentDatabaseId", out obj) && obj is Guid)
			{
				this.ContentDatabaseId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ContentDatabaseName", out obj))
			{
				this.ContentDatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NormalizedDataSource", out obj))
			{
				this.NormalizedDataSource = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BuildVersion", out obj))
			{
				this.BuildVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseVersion", out obj))
			{
				this.DatabaseVersion = obj as string;
			}
		}
	}
}
