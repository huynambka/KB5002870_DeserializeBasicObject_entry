using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.WebServices;

public abstract class RedirectionHandler : DelegatingHandler, IRedirectionInfoProvider
{
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		Guid realmId = new Guid(ChameleonTools.ExtractRealm(request.RequestUri));
		RedirectionInfo redirectionInfo = GetRedirectionInfo(realmId);
		if (redirectionInfo.IsRedirectionNeeded)
		{
			HttpResponseMessage httpResponseMessage = HttpRequestMessageExtensions.CreateResponse(request, HttpStatusCode.TemporaryRedirect);
			httpResponseMessage.Headers.Add("Location", redirectionInfo.Location);
			httpResponseMessage.Headers.Add("X-Fast-PrimaryFarm", redirectionInfo.Location);
			httpResponseMessage.Headers.Add("X-SP-RedirectType", redirectionInfo.RedirectionType);
			return httpResponseMessage;
		}
		return await base.SendAsync(request, cancellationToken);
	}

	public abstract RedirectionInfo GetRedirectionInfo(Guid realm);
}
