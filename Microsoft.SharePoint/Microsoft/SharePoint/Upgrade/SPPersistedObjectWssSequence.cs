using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003344 RID: 13124
	internal abstract class SPPersistedObjectWssSequence : SPPersistedObjectSequence, IBuildVersioned
	{
		// Token: 0x17009F10 RID: 40720
		// (get) Token: 0x0601ECC8 RID: 126152 RVA: 0x00A9AE95 File Offset: 0x00A99095
		public Version TargetBuildVersion
		{
			get
			{
				return SPUtility.CurrentBuildVersion;
			}
		}

		// Token: 0x17009F11 RID: 40721
		// (get) Token: 0x0601ECC9 RID: 126153 RVA: 0x00A9AE9C File Offset: 0x00A9909C
		// (set) Token: 0x0601ECCA RID: 126154 RVA: 0x00A9AEA9 File Offset: 0x00A990A9
		public Version BuildVersion
		{
			get
			{
				return base.GetVersion(SPConstant.BuildVersionId);
			}
			set
			{
				base.SetVersion(SPConstant.BuildVersionId, value);
			}
		}

		// Token: 0x17009F12 RID: 40722
		// (get) Token: 0x0601ECCB RID: 126155 RVA: 0x00A9AEB7 File Offset: 0x00A990B7
		public Version MinSupportedBuildVersion
		{
			get
			{
				return SPConstant.MinSupportedBuildVersion;
			}
		}
	}
}
