using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal abstract class SitemapCrawler
{
	protected SPSite site;

	public SitemapCrawler(SPSite site)
	{
		this.site = site;
	}

	public abstract IEnumerable<SitemapEntry> GetResultSet();
}
