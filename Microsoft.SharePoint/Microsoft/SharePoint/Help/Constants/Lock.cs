using System;

namespace Microsoft.SharePoint.Help.Constants
{
	// Token: 0x02001AE0 RID: 6880
	internal class Lock
	{
		// Token: 0x0400B5A8 RID: 46504
		internal const string LockDir = "Lock";

		// Token: 0x0400B5A9 RID: 46505
		internal const string LockFileSuffixAfterHCNamespace = ".Lock.Txt";

		// Token: 0x0400B5AA RID: 46506
		internal const int MaxAgeInMinutesOfLockFileBeforeForceDelete = 15;

		// Token: 0x0400B5AB RID: 46507
		internal const string LockParamNameMns = "/mns";

		// Token: 0x0400B5AC RID: 46508
		internal const string LockParamNameLoc = "/loc";

		// Token: 0x0400B5AD RID: 46509
		internal const string LockParamNameActiveGuid = "/activeguid";

		// Token: 0x0400B5AE RID: 46510
		internal const string LockParamNameYyyyUtcCreated = "/yyyy-mm-dd_hh:mm:ssZ_utc_created";

		// Token: 0x0400B5AF RID: 46511
		internal const string LockParamNameYyyyUtcBecomesOld = "/yyyy-mm-dd_hh:mm:ssZ_utc_becomesold";
	}
}
