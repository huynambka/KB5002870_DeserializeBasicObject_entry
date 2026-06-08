using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C1 RID: 193
	internal class SPSocialLikePost : BaseSlapiEvent
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00085ADC File Offset: 0x00083CDC
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00085AE4 File Offset: 0x00083CE4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MBEntityType { get; private set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00085AED File Offset: 0x00083CED
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00085AF5 File Offset: 0x00083CF5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00085AFE File Offset: 0x00083CFE
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00085B06 File Offset: 0x00083D06
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00085B0F File Offset: 0x00083D0F
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00085B17 File Offset: 0x00083D17
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LikeOp { get; private set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00085B20 File Offset: 0x00083D20
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00085B28 File Offset: 0x00083D28
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TargetedPost { get; private set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00085B31 File Offset: 0x00083D31
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00085B39 File Offset: 0x00083D39
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Likers { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00085B42 File Offset: 0x00083D42
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00085B4A File Offset: 0x00083D4A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x06000660 RID: 1632 RVA: 0x00085B54 File Offset: 0x00083D54
		public SPSocialLikePost(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("LikeOp", out obj))
			{
				this.LikeOp = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TargetedPost", out obj))
			{
				this.TargetedPost = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Likers", out obj) && obj is int)
			{
				this.Likers = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
