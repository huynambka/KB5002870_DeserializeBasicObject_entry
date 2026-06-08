using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public interface IAutodiscoveryAdapter
{
	AutodiscoverResponse Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, ExchangeSettings exchangeSettings);
}
