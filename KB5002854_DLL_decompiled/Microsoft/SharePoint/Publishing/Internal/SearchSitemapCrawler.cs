using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class SearchSitemapCrawler : SitemapCrawler
{
	public SearchSitemapCrawler(SPSite site)
		: base(site)
	{
	}

	public override IEnumerable<SitemapEntry> GetResultSet()
	{
		return new SearchResultSet(site);
	}
}
