using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020038B3 RID: 14515
	[ClientCallableType(Name = "AppLicenseType", ServerTypeId = "{A6459162-864D-42CB-942B-C832EC683C0D}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.All)]
	internal enum SPAppLicenseType
	{
		// Token: 0x0401B10C RID: 110860
		[ClientCallable(Name = "PerpetualMultiUser")]
		FullMultiUser,
		// Token: 0x0401B10D RID: 110861
		[ClientCallable(Name = "PerpetualAllUsers")]
		FullAllUsers,
		// Token: 0x0401B10E RID: 110862
		TrialMultiUser,
		// Token: 0x0401B10F RID: 110863
		TrialAllUsers
	}
}
