using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F5C RID: 8028
	internal enum SPFeatureCallOutOperation
	{
		// Token: 0x0400CFAC RID: 53164
		FeatureInstalled,
		// Token: 0x0400CFAD RID: 53165
		FeatureUninstalling,
		// Token: 0x0400CFAE RID: 53166
		FeatureActivated,
		// Token: 0x0400CFAF RID: 53167
		FeatureDeactivating,
		// Token: 0x0400CFB0 RID: 53168
		FeatureUpgrading,
		// Token: 0x0400CFB1 RID: 53169
		InvalidOperation
	}
}
