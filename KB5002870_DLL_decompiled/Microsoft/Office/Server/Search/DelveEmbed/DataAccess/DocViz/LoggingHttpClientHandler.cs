using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess.DocViz;

internal class LoggingHttpClientHandler : HttpClientHandler
{
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			Guid originalCorrelationId = ULS.CorrelationGet();
			HttpResponseMessage response;
			try
			{
				response = await base.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			}
			LogSuccess(response);
			return response;
		}
		catch (Exception)
		{
			LogFailure(request);
			throw;
		}
	}

	private void LogFailure(HttpRequestMessage request)
	{
		ULS.SendTraceTag(8409749u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "A request has been made to {0} and failed because of an unexpected error.", request.RequestUri);
	}

	private void LogSuccess(HttpResponseMessage response)
	{
		ULS.SendTraceTag(8409750u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "A request has been made to {0} and was completed with status code {1}.", response.RequestMessage.RequestUri, response.StatusCode);
	}
}
