using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedTermNameComparer : IComparer<SharedTerm>
{
	private int lcid;

	private int defaultLcid;

	private CultureInfo culture;

	private CultureInfo Culture
	{
		get
		{
			if (culture == null)
			{
				culture = CultureInfo.GetCultureInfo(lcid);
			}
			return culture;
		}
	}

	internal SharedTermNameComparer(int termStoreDefaultLcid, int lcid)
	{
		defaultLcid = termStoreDefaultLcid;
		this.lcid = lcid;
	}

	public int Compare(SharedTerm term1, SharedTerm term2)
	{
		if (term1 != null && term2 != null)
		{
			return string.Compare(term1.GetName(defaultLcid, lcid), term2.GetName(defaultLcid, lcid), ignoreCase: false, Culture);
		}
		if (term1 == null)
		{
			return -1;
		}
		return 1;
	}
}
