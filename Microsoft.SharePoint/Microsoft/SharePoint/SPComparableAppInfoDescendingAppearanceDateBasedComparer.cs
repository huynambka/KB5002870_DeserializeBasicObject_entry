using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020038BC RID: 14524
	internal sealed class SPComparableAppInfoDescendingAppearanceDateBasedComparer : IComparer<SPComparableAppInfo>
	{
		// Token: 0x06021A79 RID: 137849 RVA: 0x00BBD705 File Offset: 0x00BBB905
		int IComparer<SPComparableAppInfo>.Compare(SPComparableAppInfo x, SPComparableAppInfo y)
		{
			return Comparer<DateTime?>.Default.Compare(new DateTime?(y.AppearanceDate), new DateTime?(x.AppearanceDate));
		}
	}
}
