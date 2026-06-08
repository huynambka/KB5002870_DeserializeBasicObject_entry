using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003491 RID: 13457
	internal class QuotaStateReader
	{
		// Token: 0x0601F658 RID: 128600 RVA: 0x00ACA464 File Offset: 0x00AC8664
		private static QuotaStateRange[] InitQuotaStateRanges()
		{
			long num = 10737418240L;
			long num2 = 107374182400L;
			return new List<QuotaStateRange>
			{
				new QuotaStateRange(num, 0.9),
				new QuotaStateRange(num2, 0.95),
				new QuotaStateRange(long.MaxValue, 0.98)
			}.OrderBy<QuotaStateRange, long>((QuotaStateRange range) => range.EndRangeInBytes).ToArray<QuotaStateRange>();
		}

		// Token: 0x0601F659 RID: 128601 RVA: 0x00ACA4FC File Offset: 0x00AC86FC
		protected static double GetQuotaNearingPercentage(long quotaLimit)
		{
			foreach (QuotaStateRange quotaStateRange in QuotaStateReader.s_quotaStateRanges)
			{
				if (quotaStateRange.EndRangeInBytes > quotaLimit)
				{
					double quotaNearingPercentage = quotaStateRange.QuotaNearingPercentage;
					ULS.SendTraceTag(3989891U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Using quota state nearing percentage of {0}", new object[] { quotaNearingPercentage });
					return quotaNearingPercentage;
				}
			}
			ULS.SendTraceTag(3989892U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Could not determine quota state nearing percentage for quota limit of {0}", new object[] { quotaLimit });
			return 0.9;
		}

		// Token: 0x0601F65A RID: 128602 RVA: 0x00ACA59C File Offset: 0x00AC879C
		public static SiteQuota GetSiteQuota(SPSite site)
		{
			SiteQuota siteQuota = new SiteQuota();
			siteQuota.StorageUsed = site.StorageUsed;
			if (site.StorageQuota > 0L)
			{
				long storageUsed = site.StorageUsed;
				siteQuota.StorageQuota = site.StorageQuota;
				double quotaNearingPercentage = QuotaStateReader.GetQuotaNearingPercentage(site.StorageQuota);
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

		// Token: 0x04019C86 RID: 105606
		protected const double DefaultNearingQutoaPercentage = 0.9;

		// Token: 0x04019C87 RID: 105607
		protected const long Gigabyte = 1073741824L;

		// Token: 0x04019C88 RID: 105608
		protected static QuotaStateRange[] s_quotaStateRanges = QuotaStateReader.InitQuotaStateRanges();
	}
}
