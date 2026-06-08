using System;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003700 RID: 14080
	[Flags]
	internal enum MethodInstanceMatchFlags
	{
		// Token: 0x0401A9B0 RID: 108976
		EqualTo = 0,
		// Token: 0x0401A9B1 RID: 108977
		SmallerThan = 1,
		// Token: 0x0401A9B2 RID: 108978
		LargerThan = 2,
		// Token: 0x0401A9B3 RID: 108979
		Closest = 3,
		// Token: 0x0401A9B4 RID: 108980
		DoNotThrow = 8
	}
}
