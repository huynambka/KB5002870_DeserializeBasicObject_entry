using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public interface ICrawlDBStore
{
	List<CrawlDBEntry> GetEntries(long fromDocId);
}
