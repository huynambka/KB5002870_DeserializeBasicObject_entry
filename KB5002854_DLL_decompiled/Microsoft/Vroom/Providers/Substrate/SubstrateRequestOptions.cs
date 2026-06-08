using System.Collections.Specialized;
using System.Linq;
using System.Net;

namespace Microsoft.Vroom.Providers.Substrate;

public class SubstrateRequestOptions
{
	public RequestOptions RequestOptions { get; internal set; }

	public CustomRequestHeaders CustomRequestHeaders { get; internal set; }

	public WebProxy ProxyForDebugRequest { get; internal set; }

	public string AuthorizationTokenForDebugMode { get; internal set; }

	public string UserAgent { get; set; }

	public NameValueCollection QueryStringCollection { get; internal set; }

	public LoggingOptions LoggingOptions { get; internal set; }

	internal string GetQueryString()
	{
		if (QueryStringCollection != null && QueryStringCollection.HasKeys())
		{
			return string.Join("&", QueryStringCollection.AllKeys.Select((string p) => $"{p}={QueryStringCollection[p]}"));
		}
		return null;
	}
}
