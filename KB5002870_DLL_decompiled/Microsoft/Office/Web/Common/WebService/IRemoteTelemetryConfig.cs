using System.Net;
using System.Web;

namespace Microsoft.Office.Web.Common.WebService;

public interface IRemoteTelemetryConfig
{
	LogCategory RemoteTelemetryLogCategory { get; }

	HttpResponse GetResponseFromContextBase(HttpContextBase context);

	HttpStatusCode ProcessTelemetry(HttpContextBase context, IRemoteTelemetryPayloadProcessorFactory factory);
}
