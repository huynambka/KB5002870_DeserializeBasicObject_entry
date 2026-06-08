using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000BF RID: 191
	internal class SPSocialGetFeed : BaseSlapiEvent
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00085748 File Offset: 0x00083948
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x00085750 File Offset: 0x00083950
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MBEntityType { get; private set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00085759 File Offset: 0x00083959
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00085761 File Offset: 0x00083961
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0008576A File Offset: 0x0008396A
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x00085772 File Offset: 0x00083972
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0008577B File Offset: 0x0008397B
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x00085783 File Offset: 0x00083983
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FeedSource { get; private set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0008578C File Offset: 0x0008398C
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00085794 File Offset: 0x00083994
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Newest { get; private set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0008579D File Offset: 0x0008399D
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x000857A5 File Offset: 0x000839A5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x0600063A RID: 1594 RVA: 0x000857B0 File Offset: 0x000839B0
		public SPSocialGetFeed(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("FeedSource", out obj))
			{
				this.FeedSource = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Newest", out obj))
			{
				this.Newest = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
