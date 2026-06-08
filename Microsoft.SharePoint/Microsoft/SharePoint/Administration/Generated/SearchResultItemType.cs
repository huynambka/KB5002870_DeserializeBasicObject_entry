using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B9 RID: 185
	internal class SearchResultItemType : BaseSlapiEvent
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00084B58 File Offset: 0x00082D58
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x00084B60 File Offset: 0x00082D60
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ResultItemTypeId { get; private set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00084B69 File Offset: 0x00082D69
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x00084B71 File Offset: 0x00082D71
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Action { get; private set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x00084B7A File Offset: 0x00082D7A
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x00084B82 File Offset: 0x00082D82
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ResultItemTypeName { get; private set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00084B8B File Offset: 0x00082D8B
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00084B93 File Offset: 0x00082D93
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid WebId { get; private set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00084B9C File Offset: 0x00082D9C
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00084BA4 File Offset: 0x00082DA4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00084BAD File Offset: 0x00082DAD
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x00084BB5 File Offset: 0x00082DB5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Rules { get; private set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00084BBE File Offset: 0x00082DBE
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00084BC6 File Offset: 0x00082DC6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RulePriority { get; private set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00084BCF File Offset: 0x00082DCF
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00084BD7 File Offset: 0x00082DD7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DisplayProperties { get; private set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00084BE0 File Offset: 0x00082DE0
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00084BE8 File Offset: 0x00082DE8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DisplayTemplateUrl { get; private set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00084BF1 File Offset: 0x00082DF1
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x00084BF9 File Offset: 0x00082DF9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SourceId { get; private set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00084C02 File Offset: 0x00082E02
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x00084C0A File Offset: 0x00082E0A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool OptimizeForFrequentUse { get; private set; }

		// Token: 0x060005CE RID: 1486 RVA: 0x00084C14 File Offset: 0x00082E14
		public SearchResultItemType(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ResultItemTypeId", out obj) && obj is Guid)
			{
				this.ResultItemTypeId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Action", out obj))
			{
				this.Action = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResultItemTypeName", out obj))
			{
				this.ResultItemTypeName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj) && obj is Guid)
			{
				this.WebId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("Rules", out obj))
			{
				this.Rules = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RulePriority", out obj) && obj is int)
			{
				this.RulePriority = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DisplayProperties", out obj))
			{
				this.DisplayProperties = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DisplayTemplateUrl", out obj))
			{
				this.DisplayTemplateUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SourceId", out obj) && obj is Guid)
			{
				this.SourceId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("OptimizeForFrequentUse", out obj) && obj is bool)
			{
				this.OptimizeForFrequentUse = (bool)obj;
			}
		}
	}
}
