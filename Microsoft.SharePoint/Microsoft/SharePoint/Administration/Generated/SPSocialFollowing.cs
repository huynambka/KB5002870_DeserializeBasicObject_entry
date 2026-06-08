using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C3 RID: 195
	internal class SPSocialFollowing : BaseSlapiEvent
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00085D5C File Offset: 0x00083F5C
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x00085D64 File Offset: 0x00083F64
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FollowingType { get; private set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00085D6D File Offset: 0x00083F6D
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x00085D75 File Offset: 0x00083F75
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TargetObjectType { get; private set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00085D7E File Offset: 0x00083F7E
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x00085D86 File Offset: 0x00083F86
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string TargetObjectId { get; private set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00085D8F File Offset: 0x00083F8F
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x00085D97 File Offset: 0x00083F97
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ResultType { get; private set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00085DA0 File Offset: 0x00083FA0
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x00085DA8 File Offset: 0x00083FA8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string YammerSwitchOn { get; private set; }

		// Token: 0x06000676 RID: 1654 RVA: 0x00085DB4 File Offset: 0x00083FB4
		public SPSocialFollowing(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("FollowingType", out obj))
			{
				this.FollowingType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TargetObjectType", out obj))
			{
				this.TargetObjectType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TargetObjectId", out obj))
			{
				this.TargetObjectId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResultType", out obj))
			{
				this.ResultType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("YammerSwitchOn", out obj))
			{
				this.YammerSwitchOn = obj as string;
			}
		}
	}
}
