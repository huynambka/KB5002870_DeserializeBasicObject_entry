using System;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Web.Common.WebService;

public class RemoteTelemetryConfig : IRemoteTelemetryConfig
{
	private const LogCategory RtLogCategory = (LogCategory)913;

	public LogCategory RemoteTelemetryLogCategory => (LogCategory)913;

	public HttpResponse GetResponseFromContextBase(HttpContextBase context)
	{
		return context.ApplicationInstance.Context.Response;
	}

	public HttpStatusCode ProcessTelemetry(HttpContextBase context, IRemoteTelemetryPayloadProcessorFactory factory)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		RemoteTelemetryRequest remoteTelemetryRequest = null;
		using (StreamReader streamReader = new StreamReader(context.Request.InputStream))
		{
			string text = streamReader.ReadToEnd();
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					remoteTelemetryRequest = new JavaScriptSerializer().Deserialize<RemoteTelemetryRequest>(text);
				}
				catch (Exception arg)
				{
					Log.TraceTag(36315529u, RemoteTelemetryLogCategory, Log.Level.Error, $"Failed to deserialize remote telemetry request body: [Exception: {arg}]");
				}
			}
		}
		if (remoteTelemetryRequest == null || remoteTelemetryRequest.type == null || remoteTelemetryRequest.payloadJson == null)
		{
			Log.TraceTag(36315530u, RemoteTelemetryLogCategory, Log.Level.Error, "RemoteTelemetryRequest json is null or does not contain required fields.");
			return HttpStatusCode.BadRequest;
		}
		return factory.CreateProcessor(remoteTelemetryRequest.type)?.ProcessTelemetryPayload(remoteTelemetryRequest.payloadJson) ?? HttpStatusCode.BadRequest;
	}
}
