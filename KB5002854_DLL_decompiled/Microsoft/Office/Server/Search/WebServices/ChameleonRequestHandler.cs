using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.WebServices;

internal class ChameleonRequestHandler : DelegatingHandler
{
	public async Task<ChameleonRequest> ParseRequest(HttpRequestMessage request)
	{
		Verify.NotNull<HttpRequestMessage>(request, "request");
		ULS.SendTraceTag(36275025u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Received request");
		string method = ChameleonTools.GetWebApiQueryParameter(request, "method");
		byte[] requestData = await request.Content.ReadAsByteArrayAsync();
		ChameleonRequest chameleonRequest;
		if (string.IsNullOrEmpty(method) || method.Equals("unknown", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				chameleonRequest = ChameleonTools.Deserialize<ChameleonRequest>(requestData);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36275027u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Chameleon: Failed to deserialize: {0}", ex);
				throw ex;
			}
		}
		else
		{
			try
			{
				chameleonRequest = ChameleonTools.DataContractDeserialize<ChameleonRequest>(requestData, ChameleonTools.GetKnownTypes(method));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36979484u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Chameleon: Failed to deserialize: {0}", ex2);
				throw ex2;
			}
		}
		if (chameleonRequest == null || chameleonRequest.Method == null)
		{
			throw new ArgumentNullException("Request cannot be deserialized");
		}
		ULS.SendTraceTag(36275026u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Received query for method {0}", chameleonRequest.Method);
		return chameleonRequest;
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		try
		{
			ChameleonRequest chameleonRequest = await ParseRequest(request);
			request.Properties["X-Chameleon-Request"] = chameleonRequest;
		}
		catch (Exception ex)
		{
			return HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, (Exception)new BadRequestException("Failed to parse ChameleonRequest", ex));
		}
		return await base.SendAsync(request, cancellationToken);
	}
}
