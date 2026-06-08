using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class MarketplaceAsset : IAppAsset
{
	public string AssetId;

	public string ContentMarket;

	public int CompareTo(IAppAsset value)
	{
		MarketplaceAsset marketplaceAsset = value as MarketplaceAsset;
		if (marketplaceAsset == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1975772u, ULSCat.msoulscat_WSS_AppDeployment, "value", typeof(ArgumentException));
		}
		return string.Compare(AssetId, marketplaceAsset.AssetId, StringComparison.OrdinalIgnoreCase);
	}
}
