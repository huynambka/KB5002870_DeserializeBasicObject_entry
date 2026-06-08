using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02003559 RID: 13657
	internal class VersionUtility
	{
		// Token: 0x0601FC93 RID: 130195 RVA: 0x00B020D2 File Offset: 0x00B002D2
		public static bool Satisfies(Version v1, Version v2)
		{
			return v1 == null || (!(v2 == null) && v1.Major == v2.Major && v2.CompareTo(v1) >= 0);
		}
	}
}
