using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
internal enum MicroBlogItemRepository
{
	CategoricalFeed = 4,
	ConsolidatedFeed = 2,
	None = 0,
	PublishedFeed = 1
}
