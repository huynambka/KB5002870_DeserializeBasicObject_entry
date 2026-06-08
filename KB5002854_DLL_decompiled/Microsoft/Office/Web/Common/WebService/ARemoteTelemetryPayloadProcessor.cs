using System.Net;

namespace Microsoft.Office.Web.Common.WebService;

public abstract class ARemoteTelemetryPayloadProcessor
{
	public virtual HttpStatusCode ProcessTelemetryPayload(string payloadJson)
	{
		return HttpStatusCode.BadRequest;
	}
}
