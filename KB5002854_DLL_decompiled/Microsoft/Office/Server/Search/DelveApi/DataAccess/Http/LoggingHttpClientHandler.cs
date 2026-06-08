using System;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

public class LoggingHttpClientHandler : HttpClientHandler
{
	public LoggingHttpClientHandler(bool followRedirects = true)
	{
		base.AllowAutoRedirect = followRedirects;
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		Stopwatch stopWatch = Stopwatch.StartNew();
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
			LogSuccess(response, stopWatch.ElapsedMilliseconds);
			return response;
		}
		catch (Exception)
		{
			LogFailure(request, stopWatch.ElapsedMilliseconds);
			throw;
		}
	}

	private void LogFailure(HttpRequestMessage request, long elapsedMilliseconds)
	{
		ULS.SendTraceTag(7907230u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "A request has been made to {0} and failed because of an unexpected error. Execution time {1} ms.", request.RequestUri, elapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
	}

	private void LogSuccess(HttpResponseMessage response, long elapsedMilliseconds)
	{
		ULS.SendTraceTag(7907231u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "A request has been made to {0} and was completed with status code {1}. Execution time {2} ms.", response.RequestMessage.RequestUri, response.StatusCode, elapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
	}
}
