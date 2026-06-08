using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000116 RID: 278
	internal class DLPClassificationResultLog : BaseSlapiEvent
	{
		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00090FA8 File Offset: 0x0008F1A8
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x00090FB0 File Offset: 0x0008F1B0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SearchVersion { get; private set; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00090FB9 File Offset: 0x0008F1B9
		// (set) Token: 0x06000D1E RID: 3358 RVA: 0x00090FC1 File Offset: 0x0008F1C1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x00090FCA File Offset: 0x0008F1CA
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x00090FD2 File Offset: 0x0008F1D2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteCollectionId { get; private set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x00090FDB File Offset: 0x0008F1DB
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x00090FE3 File Offset: 0x0008F1E3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid DocumentUniqueId { get; private set; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x00090FEC File Offset: 0x0008F1EC
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x00090FF4 File Offset: 0x0008F1F4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DocumentFileExtension { get; private set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00090FFD File Offset: 0x0008F1FD
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00091005 File Offset: 0x0008F205
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime DocumentCreatedTime { get; private set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0009100E File Offset: 0x0008F20E
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x00091016 File Offset: 0x0008F216
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime DocumentLastModifiedTime { get; private set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0009101F File Offset: 0x0008F21F
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x00091027 File Offset: 0x0008F227
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsClassified { get; private set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00091030 File Offset: 0x0008F230
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x00091038 File Offset: 0x0008F238
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsProcessingAborted { get; private set; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00091041 File Offset: 0x0008F241
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x00091049 File Offset: 0x0008F249
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ProcessingTimeInMilliseconds { get; private set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00091052 File Offset: 0x0008F252
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x0009105A File Offset: 0x0008F25A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ContentLength { get; private set; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00091063 File Offset: 0x0008F263
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x0009106B File Offset: 0x0008F26B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CharactersProcessed { get; private set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00091074 File Offset: 0x0008F274
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x0009107C File Offset: 0x0008F27C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ResultCount { get; private set; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x00091085 File Offset: 0x0008F285
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x0009108D File Offset: 0x0008F28D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClassificationResults { get; private set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00091096 File Offset: 0x0008F296
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x0009109E File Offset: 0x0008F29E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string SerializedData { get; private set; }

		// Token: 0x06000D39 RID: 3385 RVA: 0x000910A8 File Offset: 0x0008F2A8
		public DLPClassificationResultLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SearchVersion", out obj))
			{
				this.SearchVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteCollectionId", out obj) && obj is Guid)
			{
				this.SiteCollectionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("DocumentUniqueId", out obj) && obj is Guid)
			{
				this.DocumentUniqueId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("DocumentFileExtension", out obj))
			{
				this.DocumentFileExtension = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DocumentCreatedTime", out obj) && obj is DateTime)
			{
				this.DocumentCreatedTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("DocumentLastModifiedTime", out obj) && obj is DateTime)
			{
				this.DocumentLastModifiedTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsClassified", out obj) && obj is bool)
			{
				this.IsClassified = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsProcessingAborted", out obj) && obj is bool)
			{
				this.IsProcessingAborted = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProcessingTimeInMilliseconds", out obj) && obj is long)
			{
				this.ProcessingTimeInMilliseconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ContentLength", out obj) && obj is long)
			{
				this.ContentLength = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CharactersProcessed", out obj) && obj is long)
			{
				this.CharactersProcessed = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ResultCount", out obj) && obj is int)
			{
				this.ResultCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ClassificationResults", out obj))
			{
				this.ClassificationResults = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SerializedData", out obj))
			{
				this.SerializedData = obj as string;
			}
		}
	}
}
