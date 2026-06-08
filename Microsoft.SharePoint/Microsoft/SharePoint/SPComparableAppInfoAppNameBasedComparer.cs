using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x020038BB RID: 14523
	internal sealed class SPComparableAppInfoAppNameBasedComparer : IComparer<SPComparableAppInfo>
	{
		// Token: 0x06021A77 RID: 137847 RVA: 0x00BBD6D4 File Offset: 0x00BBB8D4
		int IComparer<SPComparableAppInfo>.Compare(SPComparableAppInfo x, SPComparableAppInfo y)
		{
			return this.comparer.Compare(x.AppName, y.AppName);
		}

		// Token: 0x0401B12A RID: 110890
		private CaseInsensitiveComparer comparer = new CaseInsensitiveComparer(CultureInfo.CurrentCulture);
	}
}
