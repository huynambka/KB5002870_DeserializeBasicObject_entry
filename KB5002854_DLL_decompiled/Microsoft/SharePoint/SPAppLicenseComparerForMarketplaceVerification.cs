using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPAppLicenseComparerForMarketplaceVerification : IComparer<SPAppLicense>
{
	public int Compare(SPAppLicense license1, SPAppLicense license2)
	{
		if (license1.IsLicenseExpired ^ license2.IsLicenseExpired)
		{
			if (!license1.IsLicenseExpired)
			{
				return -1;
			}
			return 1;
		}
		return license1.OmexLicenseTypeRank - license2.OmexLicenseTypeRank;
	}
}
