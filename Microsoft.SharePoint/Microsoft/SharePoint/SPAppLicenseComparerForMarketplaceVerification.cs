using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020038B2 RID: 14514
	internal class SPAppLicenseComparerForMarketplaceVerification : IComparer<SPAppLicense>
	{
		// Token: 0x06021A39 RID: 137785 RVA: 0x00BBC2AD File Offset: 0x00BBA4AD
		public int Compare(SPAppLicense license1, SPAppLicense license2)
		{
			if (!(license1.IsLicenseExpired ^ license2.IsLicenseExpired))
			{
				return license1.OmexLicenseTypeRank - license2.OmexLicenseTypeRank;
			}
			if (!license1.IsLicenseExpired)
			{
				return -1;
			}
			return 1;
		}
	}
}
