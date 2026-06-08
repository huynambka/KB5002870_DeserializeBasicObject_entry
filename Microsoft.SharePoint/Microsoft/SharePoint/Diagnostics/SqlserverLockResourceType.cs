using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AB5 RID: 10933
	internal enum SqlserverLockResourceType
	{
		// Token: 0x0401145E RID: 70750
		UNKNOWNLOCKRESOURCE,
		// Token: 0x0401145F RID: 70751
		NULLRESOURCE,
		// Token: 0x04011460 RID: 70752
		DATABASE,
		// Token: 0x04011461 RID: 70753
		FILE,
		// Token: 0x04011462 RID: 70754
		UNUSED1,
		// Token: 0x04011463 RID: 70755
		OBJECT,
		// Token: 0x04011464 RID: 70756
		PAGE,
		// Token: 0x04011465 RID: 70757
		KEY,
		// Token: 0x04011466 RID: 70758
		EXTENT,
		// Token: 0x04011467 RID: 70759
		RID,
		// Token: 0x04011468 RID: 70760
		APPLICATION,
		// Token: 0x04011469 RID: 70761
		METADATA,
		// Token: 0x0401146A RID: 70762
		HOBT,
		// Token: 0x0401146B RID: 70763
		ALLOCATIONUNIT,
		// Token: 0x0401146C RID: 70764
		LASTRESOURCE
	}
}
