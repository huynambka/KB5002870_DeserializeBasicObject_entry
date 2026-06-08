using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C0 RID: 192
	internal class SPSocialNewPost : BaseSlapiEvent
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00085884 File Offset: 0x00083A84
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0008588C File Offset: 0x00083A8C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MBEntityType { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00085895 File Offset: 0x00083A95
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0008589D File Offset: 0x00083A9D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x000858A6 File Offset: 0x00083AA6
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x000858AE File Offset: 0x00083AAE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000858B7 File Offset: 0x00083AB7
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x000858BF File Offset: 0x00083ABF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PostType { get; private set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x000858C8 File Offset: 0x00083AC8
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x000858D0 File Offset: 0x00083AD0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Length { get; private set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x000858D9 File Offset: 0x00083AD9
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x000858E1 File Offset: 0x00083AE1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Mentions { get; private set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000858EA File Offset: 0x00083AEA
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x000858F2 File Offset: 0x00083AF2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Tags { get; private set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x000858FB File Offset: 0x00083AFB
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00085903 File Offset: 0x00083B03
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Links { get; private set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0008590C File Offset: 0x00083B0C
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00085914 File Offset: 0x00083B14
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Attachments { get; private set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0008591D File Offset: 0x00083B1D
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00085925 File Offset: 0x00083B25
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string RootPostId { get; private set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0008592E File Offset: 0x00083B2E
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00085936 File Offset: 0x00083B36
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x06000651 RID: 1617 RVA: 0x00085940 File Offset: 0x00083B40
		public SPSocialNewPost(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("MBEntityType", out obj))
			{
				this.MBEntityType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj))
			{
				this.SiteId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj))
			{
				this.WebId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PostType", out obj))
			{
				this.PostType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Length", out obj) && obj is int)
			{
				this.Length = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Mentions", out obj) && obj is int)
			{
				this.Mentions = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Tags", out obj) && obj is int)
			{
				this.Tags = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Links", out obj) && obj is int)
			{
				this.Links = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Attachments", out obj) && obj is int)
			{
				this.Attachments = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RootPostId", out obj))
			{
				this.RootPostId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
