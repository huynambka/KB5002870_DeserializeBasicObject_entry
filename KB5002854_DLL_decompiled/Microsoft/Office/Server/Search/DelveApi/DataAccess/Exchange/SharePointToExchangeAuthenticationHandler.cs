using System;
using System.Collections;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

public class SharePointToExchangeAuthenticationHandler : HttpClientHandler
{
	private IDictionary contextDictionary;

	private Func<string> tokenGenerator;

	public SharePointToExchangeAuthenticationHandler(IDictionary contextDictionary, Func<string> tokenGenerator)
	{
		this.tokenGenerator = tokenGenerator;
		this.contextDictionary = contextDictionary;
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		string parameter = tokenGenerator();
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", parameter);
		return base.SendAsync(request, cancellationToken);
	}
}
