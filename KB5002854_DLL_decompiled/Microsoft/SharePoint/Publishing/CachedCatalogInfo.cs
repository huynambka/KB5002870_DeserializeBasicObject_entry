using System;

namespace Microsoft.SharePoint.Publishing;

internal class CachedCatalogInfo
{
	public string CatalogUrlTemplate { get; set; }

	public string NavWebUrlCacheId { get; set; }

	public Guid ResultSourceId { get; set; }

	public string CatalogUrl { get; set; }

	internal static string GetCacheKey(CatalogConnectionSettings catalogInfo)
	{
		if (!string.IsNullOrWhiteSpace(catalogInfo.CatalogSiteUrl) && !string.IsNullOrWhiteSpace(catalogInfo.CatalogId))
		{
			return catalogInfo.CatalogSiteUrl.ToUpperInvariant() + catalogInfo.CatalogId.ToUpperInvariant();
		}
		return catalogInfo.CatalogUrl;
	}
}
