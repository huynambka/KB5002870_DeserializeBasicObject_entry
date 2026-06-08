namespace Microsoft.SharePoint.Publishing.Internal;

internal abstract class SitemapWriter
{
	protected const int MaxEntries = 49500;

	protected const long MaxSize = 10483712L;

	public abstract void WriteEntry(SitemapEntry entry);

	public abstract void Close();
}
