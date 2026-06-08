using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001183 RID: 4483
	[Flags]
	internal enum AccessInformationOptions
	{
		// Token: 0x040066DE RID: 26334
		None = 0,
		// Token: 0x040066DF RID: 26335
		ExcludeCurrentUser = 1,
		// Token: 0x040066E0 RID: 26336
		ExcludeSiteAdmin = 2,
		// Token: 0x040066E1 RID: 26337
		ExcludeSecurityGroups = 4,
		// Token: 0x040066E2 RID: 26338
		RetrievePermissionLevels = 8,
		// Token: 0x040066E3 RID: 26339
		RetrievePermissionLevelsForTeamSite = 16
	}
}
