using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal struct DiscoverySearchExchangeQuery
{
	public string ConnectionEndPoint;

	public string Query;

	public List<string> MailboxIds;

	public bool SearchAllMailboxes;
}
