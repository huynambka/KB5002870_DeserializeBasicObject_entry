using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint;

internal sealed class SPComparableAppInfoAppNameBasedComparer : IComparer<SPComparableAppInfo>
{
	private CaseInsensitiveComparer comparer = new CaseInsensitiveComparer(CultureInfo.CurrentCulture);

	int IComparer<SPComparableAppInfo>.Compare(SPComparableAppInfo x, SPComparableAppInfo y)
	{
		return comparer.Compare(x.AppName, y.AppName);
	}
}
