using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B8 RID: 184
	internal class SearchSettingsPortabilityUsage : BaseSlapiEvent
	{
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00084918 File Offset: 0x00082B18
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00084920 File Offset: 0x00082B20
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsExport { get; private set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00084929 File Offset: 0x00082B29
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00084931 File Offset: 0x00082B31
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProductVersion { get; private set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0008493A File Offset: 0x00082B3A
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00084942 File Offset: 0x00082B42
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid WebId { get; private set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0008494B File Offset: 0x00082B4B
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00084953 File Offset: 0x00082B53
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebTemplate { get; private set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0008495C File Offset: 0x00082B5C
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00084964 File Offset: 0x00082B64
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0008496D File Offset: 0x00082B6D
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00084975 File Offset: 0x00082B75
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool DefaultSourceIsChanged { get; private set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0008497E File Offset: 0x00082B7E
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00084986 File Offset: 0x00082B86
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool QueryRulesIsChanged { get; private set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0008498F File Offset: 0x00082B8F
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00084997 File Offset: 0x00082B97
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SearchSourcesIsChanged { get; private set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x000849A0 File Offset: 0x00082BA0
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x000849A8 File Offset: 0x00082BA8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool RankingModelIsChanged { get; private set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x000849B1 File Offset: 0x00082BB1
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x000849B9 File Offset: 0x00082BB9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ResultTypesIsChanged { get; private set; }

		// Token: 0x060005B7 RID: 1463 RVA: 0x000849C4 File Offset: 0x00082BC4
		public SearchSettingsPortabilityUsage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("IsExport", out obj) && obj is bool)
			{
				this.IsExport = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProductVersion", out obj))
			{
				this.ProductVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj) && obj is Guid)
			{
				this.WebId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("WebTemplate", out obj))
			{
				this.WebTemplate = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("DefaultSourceIsChanged", out obj) && obj is bool)
			{
				this.DefaultSourceIsChanged = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryRulesIsChanged", out obj) && obj is bool)
			{
				this.QueryRulesIsChanged = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SearchSourcesIsChanged", out obj) && obj is bool)
			{
				this.SearchSourcesIsChanged = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("RankingModelIsChanged", out obj) && obj is bool)
			{
				this.RankingModelIsChanged = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ResultTypesIsChanged", out obj) && obj is bool)
			{
				this.ResultTypesIsChanged = (bool)obj;
			}
		}
	}
}
