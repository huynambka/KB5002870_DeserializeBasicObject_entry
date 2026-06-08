using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D1 RID: 209
	internal class ProjectDataAnalytics : BaseSlapiEvent
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x000868AC File Offset: 0x00084AAC
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x000868B4 File Offset: 0x00084AB4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DbName { get; private set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x000868BD File Offset: 0x00084ABD
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x000868C5 File Offset: 0x00084AC5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DbServerName { get; private set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x000868CE File Offset: 0x00084ACE
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x000868D6 File Offset: 0x00084AD6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x000868DF File Offset: 0x00084ADF
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x000868E7 File Offset: 0x00084AE7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x000868F0 File Offset: 0x00084AF0
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x000868F8 File Offset: 0x00084AF8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteSubscriptionId2 { get; private set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00086901 File Offset: 0x00084B01
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x00086909 File Offset: 0x00084B09
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EntityType { get; private set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00086912 File Offset: 0x00084B12
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0008691A File Offset: 0x00084B1A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Category { get; private set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00086923 File Offset: 0x00084B23
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0008692B File Offset: 0x00084B2B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CategoryName { get; private set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00086934 File Offset: 0x00084B34
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0008693C File Offset: 0x00084B3C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00086945 File Offset: 0x00084B45
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0008694D File Offset: 0x00084B4D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Value { get; private set; }

		// Token: 0x060006F4 RID: 1780 RVA: 0x00086958 File Offset: 0x00084B58
		public ProjectDataAnalytics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DbName", out obj))
			{
				this.DbName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DbServerName", out obj))
			{
				this.DbServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteSubscriptionId2", out obj) && obj is Guid)
			{
				this.SiteSubscriptionId2 = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("EntityType", out obj))
			{
				this.EntityType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Category", out obj))
			{
				this.Category = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CategoryName", out obj))
			{
				this.CategoryName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Value", out obj) && obj is int)
			{
				this.Value = (int)obj;
			}
		}
	}
}
