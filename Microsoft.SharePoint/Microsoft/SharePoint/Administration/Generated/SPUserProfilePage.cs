using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C4 RID: 196
	internal class SPUserProfilePage : BaseSlapiEvent
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00085E68 File Offset: 0x00084068
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00085E70 File Offset: 0x00084070
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Action { get; private set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00085E79 File Offset: 0x00084079
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x00085E81 File Offset: 0x00084081
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProfileOwner { get; private set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00085E8A File Offset: 0x0008408A
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x00085E92 File Offset: 0x00084092
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x0600067D RID: 1661 RVA: 0x00085E9C File Offset: 0x0008409C
		public SPUserProfilePage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Action", out obj))
			{
				this.Action = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProfileOwner", out obj))
			{
				this.ProfileOwner = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
