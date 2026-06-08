using System.Net;

namespace Microsoft.Vroom.Providers.Substrate;

public interface IExchangeCredentials
{
	ICredentials GetExchangeCredentials(string scope);
}
