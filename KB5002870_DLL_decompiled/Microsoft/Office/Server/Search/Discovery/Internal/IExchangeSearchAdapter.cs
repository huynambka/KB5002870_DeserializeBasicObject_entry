using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal interface IExchangeSearchAdapter
{
	ResultTableCollection ExecuteInboxQuery(string queryText, Dictionary<string, string> federationSettings, string[] selectProperties);
}
