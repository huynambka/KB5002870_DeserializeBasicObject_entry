using System;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal enum RssVersion
{
	Empty,
	NotSupported,
	Rss091,
	Rss092,
	Rss093,
	Rss10,
	Rss20
}
