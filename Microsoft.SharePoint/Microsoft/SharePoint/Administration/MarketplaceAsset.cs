using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006AD RID: 1709
	internal class MarketplaceAsset : IAppAsset
	{
		// Token: 0x0600433A RID: 17210 RVA: 0x00213A44 File Offset: 0x00211C44
		public int CompareTo(IAppAsset value)
		{
			MarketplaceAsset marketplaceAsset = value as MarketplaceAsset;
			if (marketplaceAsset == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1975772U, ULSCat.msoulscat_WSS_AppDeployment, "value", typeof(ArgumentException));
			}
			return string.Compare(this.AssetId, marketplaceAsset.AssetId, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04002AD9 RID: 10969
		public string AssetId;

		// Token: 0x04002ADA RID: 10970
		public string ContentMarket;
	}
}
