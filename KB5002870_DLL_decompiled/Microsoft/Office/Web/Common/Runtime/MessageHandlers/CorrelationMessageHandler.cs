using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.Runtime.MessageHandlers;

public class CorrelationMessageHandler : MessageProcessingHandler
{
	private const string OfficeCorrelationIdHeaderName = "X-CorrelationId";

	protected override HttpRequestMessage ProcessRequest(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		Guid result = Guid.NewGuid();
		List<string> list = new List<string>();
		IEnumerable<string> values = null;
		try
		{
			if (request.Headers.TryGetValues("X-CorrelationId", out values) && Guid.TryParse(values.First(), out result))
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "User request CorrelationId: {0}", new object[1] { result }));
			}
			else
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "Unable to get RequestId from client. Using CorrelationId: {0}", new object[1] { result }));
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(18135184u, (LogCategory)702, Log.Level.Error, "Exception encountered obtaining RequestId from '{0}' header: Value '{1}' Exception: {2}", "X-CorrelationId", values, ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		list.Add(string.Format(CultureInfo.InvariantCulture, "Pushing Application Guid[{0}] to the stack, using '{1}' for this request.", new object[2]
		{
			Log.CorrelationGet(),
			result
		}));
		Log.ResetRequestCorrelationStack(result);
		Log.EnsureValidRequestCorrelationStack();
		foreach (string item in list)
		{
			Log.TraceTag(18135185u, (LogCategory)702, Log.Level.Info, item);
		}
		return request;
	}

	protected override HttpResponseMessage ProcessResponse(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		Log.TraceTag(18135186u, (LogCategory)702, Log.Level.Info, "Terminating Log Correlation '{0}' for this request.", Log.CorrelationGet());
		response.Headers.Add("X-CorrelationId", Log.CorrelationGet().ToString());
		Log.CorrelationEnd();
		return response;
	}
}
