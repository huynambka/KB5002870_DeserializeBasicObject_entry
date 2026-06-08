using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class QuotaStateReader
{
	protected const double DefaultNearingQutoaPercentage = 0.9;

	protected const long Gigabyte = 1073741824L;

	protected static QuotaStateRange[] s_quotaStateRanges = InitQuotaStateRanges();

	private static QuotaStateRange[] InitQuotaStateRanges()
	{
		long endRange = 10737418240L;
		long endRange2 = 107374182400L;
		List<QuotaStateRange> list = new List<QuotaStateRange>();
		list.Add(new QuotaStateRange(endRange, 0.9));
		list.Add(new QuotaStateRange(endRange2, 0.95));
		list.Add(new QuotaStateRange(long.MaxValue, 0.98));
		return list.OrderBy((QuotaStateRange range) => range.EndRangeInBytes).ToArray();
	}

	protected static double GetQuotaNearingPercentage(long quotaLimit)
	{
		QuotaStateRange[] array = s_quotaStateRanges;
		foreach (QuotaStateRange quotaStateRange in array)
		{
			if (quotaStateRange.EndRangeInBytes > quotaLimit)
			{
				double quotaNearingPercentage = quotaStateRange.QuotaNearingPercentage;
				ULS.SendTraceTag(3989891u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Using quota state nearing percentage of {0}", quotaNearingPercentage);
				return quotaNearingPercentage;
			}
		}
		ULS.SendTraceTag(3989892u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Could not determine quota state nearing percentage for quota limit of {0}", quotaLimit);
		return 0.9;
	}

	public static SiteQuota GetSiteQuota(SPSite site)
	{
		SiteQuota siteQuota = new SiteQuota();
		siteQuota.StorageUsed = site.StorageUsed;
		if (site.StorageQuota > 0)
		{
			long storageUsed = site.StorageUsed;
			siteQuota.StorageQuota = site.StorageQuota;
			double quotaNearingPercentage = GetQuotaNearingPercentage(site.StorageQuota);
			long num = (long)(quotaNearingPercentage * (double)site.StorageQuota);
			if (storageUsed < num)
			{
				siteQuota.QuotaState = QuotaState.Normal;
			}
			else if (storageUsed < site.StorageQuota)
			{
				siteQuota.QuotaState = QuotaState.Nearing;
			}
			else
			{
				siteQuota.QuotaState = QuotaState.Exceeded;
			}
		}
		else
		{
			siteQuota.QuotaState = QuotaState.Normal;
			siteQuota.StorageQuota = 109951162777600L;
		}
		return siteQuota;
	}
}
