using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003636 RID: 13878
	internal class VersionComparer : IComparer<Version>
	{
		// Token: 0x060203F2 RID: 132082 RVA: 0x00B2D74A File Offset: 0x00B2B94A
		public int Compare(Version x, Version y)
		{
			return x.CompareTo(y) * -1;
		}

		// Token: 0x0401A56C RID: 107884
		public static VersionComparer Instance = new VersionComparer();
	}
}
