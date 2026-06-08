using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C2 RID: 194
	internal class SPSocialDeletePost : BaseSlapiEvent
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00085C50 File Offset: 0x00083E50
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00085C58 File Offset: 0x00083E58
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MBEntityType { get; private set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00085C61 File Offset: 0x00083E61
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x00085C69 File Offset: 0x00083E69
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00085C72 File Offset: 0x00083E72
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x00085C7A File Offset: 0x00083E7A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00085C83 File Offset: 0x00083E83
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00085C8B File Offset: 0x00083E8B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TargetedPost { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00085C94 File Offset: 0x00083E94
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00085C9C File Offset: 0x00083E9C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x0600066B RID: 1643 RVA: 0x00085CA8 File Offset: 0x00083EA8
		public SPSocialDeletePost(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("TargetedPost", out obj))
			{
				this.TargetedPost = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
