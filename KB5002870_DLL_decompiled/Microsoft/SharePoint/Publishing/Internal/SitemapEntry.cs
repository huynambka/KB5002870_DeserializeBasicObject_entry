using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal struct SitemapEntry
{
	public string Url { get; set; }

	public DateTime LastModified { get; set; }

	public long DocId { get; set; }

	public bool RobotsNoIndex { get; set; }
}
