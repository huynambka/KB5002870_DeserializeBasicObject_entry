using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.FeedCache;

internal interface IFeedCacheLMTRepopulationEnumerator : IEnumerator<KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry>>, IDisposable, IEnumerator
{
	Microsoft.Office.Server.FeedCache.FeedCacheLMTRepopulationStatus Status { get; set; }
}
