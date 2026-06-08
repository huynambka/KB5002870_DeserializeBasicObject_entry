using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal sealed class SPComparableAppInfoDescendingAppearanceDateBasedComparer : IComparer<SPComparableAppInfo>
{
	int IComparer<SPComparableAppInfo>.Compare(SPComparableAppInfo x, SPComparableAppInfo y)
	{
		return Comparer<DateTime?>.Default.Compare(y.AppearanceDate, x.AppearanceDate);
	}
}
