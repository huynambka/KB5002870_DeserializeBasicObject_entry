using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011B7 RID: 4535
	internal class IngestionTaskQueryFilter
	{
		// Token: 0x170036BF RID: 14015
		// (get) Token: 0x0600B596 RID: 46486 RVA: 0x0048F949 File Offset: 0x0048DB49
		// (set) Token: 0x0600B597 RID: 46487 RVA: 0x0048F951 File Offset: 0x0048DB51
		internal string TaskId { get; set; }

		// Token: 0x170036C0 RID: 14016
		// (get) Token: 0x0600B598 RID: 46488 RVA: 0x0048F95A File Offset: 0x0048DB5A
		// (set) Token: 0x0600B599 RID: 46489 RVA: 0x0048F962 File Offset: 0x0048DB62
		internal string JobId { get; set; }

		// Token: 0x170036C1 RID: 14017
		// (get) Token: 0x0600B59A RID: 46490 RVA: 0x0048F96B File Offset: 0x0048DB6B
		// (set) Token: 0x0600B59B RID: 46491 RVA: 0x0048F973 File Offset: 0x0048DB73
		internal DateTime? MinCreatedTime { get; set; }

		// Token: 0x170036C2 RID: 14018
		// (get) Token: 0x0600B59C RID: 46492 RVA: 0x0048F97C File Offset: 0x0048DB7C
		// (set) Token: 0x0600B59D RID: 46493 RVA: 0x0048F984 File Offset: 0x0048DB84
		internal DateTime? MaxCreatedTime { get; set; }

		// Token: 0x170036C3 RID: 14019
		// (get) Token: 0x0600B59E RID: 46494 RVA: 0x0048F98D File Offset: 0x0048DB8D
		// (set) Token: 0x0600B59F RID: 46495 RVA: 0x0048F995 File Offset: 0x0048DB95
		internal DateTime? MinLastModifiedTime { get; set; }

		// Token: 0x170036C4 RID: 14020
		// (get) Token: 0x0600B5A0 RID: 46496 RVA: 0x0048F99E File Offset: 0x0048DB9E
		// (set) Token: 0x0600B5A1 RID: 46497 RVA: 0x0048F9A6 File Offset: 0x0048DBA6
		internal DateTime? MaxLastModifiedTime { get; set; }

		// Token: 0x170036C5 RID: 14021
		// (get) Token: 0x0600B5A2 RID: 46498 RVA: 0x0048F9AF File Offset: 0x0048DBAF
		// (set) Token: 0x0600B5A3 RID: 46499 RVA: 0x0048F9B7 File Offset: 0x0048DBB7
		internal int? Priority { get; set; }

		// Token: 0x170036C6 RID: 14022
		// (get) Token: 0x0600B5A4 RID: 46500 RVA: 0x0048F9C0 File Offset: 0x0048DBC0
		// (set) Token: 0x0600B5A5 RID: 46501 RVA: 0x0048F9C8 File Offset: 0x0048DBC8
		internal string TargetId { get; set; }

		// Token: 0x170036C7 RID: 14023
		// (get) Token: 0x0600B5A6 RID: 46502 RVA: 0x0048F9D1 File Offset: 0x0048DBD1
		// (set) Token: 0x0600B5A7 RID: 46503 RVA: 0x0048F9D9 File Offset: 0x0048DBD9
		internal string BlobName { get; set; }

		// Token: 0x170036C8 RID: 14024
		// (get) Token: 0x0600B5A8 RID: 46504 RVA: 0x0048F9E2 File Offset: 0x0048DBE2
		// (set) Token: 0x0600B5A9 RID: 46505 RVA: 0x0048F9EA File Offset: 0x0048DBEA
		internal string BlobUri { get; set; }

		// Token: 0x170036C9 RID: 14025
		// (get) Token: 0x0600B5AA RID: 46506 RVA: 0x0048F9F3 File Offset: 0x0048DBF3
		// (set) Token: 0x0600B5AB RID: 46507 RVA: 0x0048F9FB File Offset: 0x0048DBFB
		internal int? SkippedItemCount { get; set; }

		// Token: 0x170036CA RID: 14026
		// (get) Token: 0x0600B5AC RID: 46508 RVA: 0x0048FA04 File Offset: 0x0048DC04
		// (set) Token: 0x0600B5AD RID: 46509 RVA: 0x0048FA0C File Offset: 0x0048DC0C
		internal string WorkloadJobId { get; set; }

		// Token: 0x170036CB RID: 14027
		// (get) Token: 0x0600B5AE RID: 46510 RVA: 0x0048FA15 File Offset: 0x0048DC15
		// (set) Token: 0x0600B5AF RID: 46511 RVA: 0x0048FA1D File Offset: 0x0048DC1D
		internal IngestionTaskStatus[] Status { get; set; }

		// Token: 0x170036CC RID: 14028
		// (get) Token: 0x0600B5B0 RID: 46512 RVA: 0x0048FA26 File Offset: 0x0048DC26
		// (set) Token: 0x0600B5B1 RID: 46513 RVA: 0x0048FA2E File Offset: 0x0048DC2E
		internal IngestionTaskErrorCode? ErrorCode { get; set; }

		// Token: 0x170036CD RID: 14029
		// (get) Token: 0x0600B5B2 RID: 46514 RVA: 0x0048FA37 File Offset: 0x0048DC37
		// (set) Token: 0x0600B5B3 RID: 46515 RVA: 0x0048FA3F File Offset: 0x0048DC3F
		internal DateTime? MinScheduledTime { get; set; }
	}
}
