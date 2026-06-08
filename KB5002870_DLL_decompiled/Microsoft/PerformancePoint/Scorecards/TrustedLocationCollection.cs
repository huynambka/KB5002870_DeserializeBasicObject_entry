using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
[Serializable]
public class TrustedLocationCollection : SPPersistedChildCollection<TrustedLocation>
{
	public TrustedLocationCollection(SPPersistedObject parent)
		: base(parent)
	{
	}

	public bool ContainsSite(Guid siteID)
	{
		foreach (TrustedLocation item in (SPPersistedObjectCollection<TrustedLocation>)(object)this)
		{
			if (item.SiteID == siteID)
			{
				return true;
			}
		}
		return false;
	}
}
