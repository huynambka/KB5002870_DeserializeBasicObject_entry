using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.FeedCache;

internal delegate Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetRecentEntries(SPServiceContext context, Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, TimeSpan feedCacheTTL, out DateTime? lastDeleted);
