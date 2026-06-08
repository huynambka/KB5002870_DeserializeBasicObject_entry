namespace Microsoft.SharePoint.Publishing.Internal;

internal class SitemapWriterFactory
{
	public static SitemapWriter GetSitemapWriterInstance(SPSite site)
	{
		return new FileSitemapWriter(site);
	}
}
