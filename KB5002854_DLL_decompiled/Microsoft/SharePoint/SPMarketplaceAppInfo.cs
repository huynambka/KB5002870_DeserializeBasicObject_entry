using System;

namespace Microsoft.SharePoint;

internal sealed class SPMarketplaceAppInfo
{
	internal Guid TenantId { get; private set; }

	internal Guid ProductId { get; private set; }

	internal string AppName { get; private set; }

	internal string AssetId { get; private set; }

	internal string ContentMarket { get; private set; }

	internal SPMarketplaceAppInfo(Guid tenantId, Guid productId, string appName, string assetId, string contentMarket)
	{
		TenantId = tenantId;
		ProductId = productId;
		AppName = appName;
		AssetId = assetId;
		ContentMarket = contentMarket;
	}
}
