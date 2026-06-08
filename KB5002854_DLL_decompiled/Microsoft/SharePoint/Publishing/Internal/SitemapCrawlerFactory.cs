namespace Microsoft.SharePoint.Publishing.Internal;

internal class SitemapCrawlerFactory
{
	public static SitemapCrawler GetSitemapCrawlerInstance(SPSite site)
	{
		return new SearchSitemapCrawler(site);
	}
}
