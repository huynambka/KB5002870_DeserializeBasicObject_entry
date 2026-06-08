using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200013C RID: 316
	internal class ABPendingDrainsByTypeStats : BaseSlapiEvent
	{
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x000964E0 File Offset: 0x000946E0
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x000964E8 File Offset: 0x000946E8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DBName { get; private set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x000964F1 File Offset: 0x000946F1
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x000964F9 File Offset: 0x000946F9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Classification { get; private set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x00096502 File Offset: 0x00094702
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0009650A File Offset: 0x0009470A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BlobCount { get; private set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x00096513 File Offset: 0x00094713
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0009651B File Offset: 0x0009471B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long BlobSize { get; private set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00096524 File Offset: 0x00094724
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x0009652C File Offset: 0x0009472C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DeadBlobCount { get; private set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00096535 File Offset: 0x00094735
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x0009653D File Offset: 0x0009473D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DeadBlobSize { get; private set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x00096546 File Offset: 0x00094746
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x0009654E File Offset: 0x0009474E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsAzure { get; private set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x00096557 File Offset: 0x00094757
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x0009655F File Offset: 0x0009475F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SizeReservedMB { get; private set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x00096568 File Offset: 0x00094768
		// (set) Token: 0x06001054 RID: 4180 RVA: 0x00096570 File Offset: 0x00094770
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SizeUsedMB { get; private set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x00096579 File Offset: 0x00094779
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x00096581 File Offset: 0x00094781
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DeletedSiteCount { get; private set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0009658A File Offset: 0x0009478A
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x00096592 File Offset: 0x00094792
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SiteCount { get; private set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x0009659B File Offset: 0x0009479B
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x000965A3 File Offset: 0x000947A3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int UsedPagesMB { get; private set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x000965AC File Offset: 0x000947AC
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x000965B4 File Offset: 0x000947B4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime OldestDeletedBlob { get; private set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x000965BD File Offset: 0x000947BD
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x000965C5 File Offset: 0x000947C5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime OldestDeadBlob { get; private set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x000965CE File Offset: 0x000947CE
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x000965D6 File Offset: 0x000947D6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long EventCacheRowCount { get; private set; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x000965DF File Offset: 0x000947DF
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x000965E7 File Offset: 0x000947E7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SqlServerName { get; private set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x000965F0 File Offset: 0x000947F0
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x000965F8 File Offset: 0x000947F8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AzureEdition { get; private set; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00096601 File Offset: 0x00094801
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x00096609 File Offset: 0x00094809
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AzureServiceObjective { get; private set; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x00096612 File Offset: 0x00094812
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x0009661A File Offset: 0x0009481A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AzureElasticPoolName { get; private set; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x00096623 File Offset: 0x00094823
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x0009662B File Offset: 0x0009482B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int AzureElasticPoolDTUs { get; private set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00096634 File Offset: 0x00094834
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x0009663C File Offset: 0x0009483C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int AzureDBMaxDTUs { get; private set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x00096645 File Offset: 0x00094845
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x0009664D File Offset: 0x0009484D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int AzureAuditEnabled { get; private set; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x00096656 File Offset: 0x00094856
		// (set) Token: 0x06001070 RID: 4208 RVA: 0x0009665E File Offset: 0x0009485E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TotalPagesMB { get; private set; }

		// Token: 0x06001071 RID: 4209 RVA: 0x00096668 File Offset: 0x00094868
		public ABPendingDrainsByTypeStats(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DBName", out obj))
			{
				this.DBName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Classification", out obj))
			{
				this.Classification = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BlobCount", out obj) && obj is int)
			{
				this.BlobCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlobSize", out obj) && obj is long)
			{
				this.BlobSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeadBlobCount", out obj) && obj is int)
			{
				this.DeadBlobCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeadBlobSize", out obj) && obj is long)
			{
				this.DeadBlobSize = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsAzure", out obj) && obj is bool)
			{
				this.IsAzure = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SizeReservedMB", out obj) && obj is int)
			{
				this.SizeReservedMB = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SizeUsedMB", out obj) && obj is int)
			{
				this.SizeUsedMB = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeletedSiteCount", out obj) && obj is int)
			{
				this.DeletedSiteCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteCount", out obj) && obj is int)
			{
				this.SiteCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("UsedPagesMB", out obj) && obj is int)
			{
				this.UsedPagesMB = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("OldestDeletedBlob", out obj) && obj is DateTime)
			{
				this.OldestDeletedBlob = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("OldestDeadBlob", out obj) && obj is DateTime)
			{
				this.OldestDeadBlob = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("EventCacheRowCount", out obj) && obj is long)
			{
				this.EventCacheRowCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SqlServerName", out obj))
			{
				this.SqlServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AzureEdition", out obj))
			{
				this.AzureEdition = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AzureServiceObjective", out obj))
			{
				this.AzureServiceObjective = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AzureElasticPoolName", out obj))
			{
				this.AzureElasticPoolName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AzureElasticPoolDTUs", out obj) && obj is int)
			{
				this.AzureElasticPoolDTUs = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("AzureDBMaxDTUs", out obj) && obj is int)
			{
				this.AzureDBMaxDTUs = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("AzureAuditEnabled", out obj) && obj is int)
			{
				this.AzureAuditEnabled = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalPagesMB", out obj) && obj is int)
			{
				this.TotalPagesMB = (int)obj;
			}
		}
	}
}
