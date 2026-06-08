using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebServices;

internal class FlightHandler : DelegatingHandler
{
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		Flighting.InitializeSharePointFlighting();
		if (!Flighting.IsFeatureEnabled("TWSSearchAdminEndpoint", TimeSpan.FromMinutes(5.0)))
		{
			ULS.SendTraceTag(36230731u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HTTP SearchAdminEndpoint flight is DISABLED");
			return HttpRequestMessageExtensions.CreateResponse(request, HttpStatusCode.NotFound);
		}
		return await base.SendAsync(request, cancellationToken);
	}
}
