using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class RemoteTelemetry : HttpTaskAsyncHandler
{
	internal IRemoteTelemetryConfig RemoteTelemetryConfig;

	public override bool IsReusable => true;

	internal RemoteTelemetry(IRemoteTelemetryConfig _config)
	{
		RemoteTelemetryConfig = _config;
	}

	public RemoteTelemetry()
		: this(new RemoteTelemetryConfig())
	{
	}

	public override Task ProcessRequestAsync(HttpContext context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			Log.TraceTag(36315526u, RemoteTelemetryConfig.RemoteTelemetryLogCategory, Log.Level.Error, "RemoteTelemetry.ProcessRequestAsync: Null context");
			return null;
		}
		return ProcessRequestImplAsync(new HttpContextWrapper(context));
	}

	private Task ProcessRequestImplAsync(HttpContextBase context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(36315528u, RemoteTelemetryConfig.RemoteTelemetryLogCategory, Log.Level.Verbose, "RemoteTelemetry.ProcessRequestAsync: Processing new request.");
		HttpResponse responseFromContextBase = RemoteTelemetryConfig.GetResponseFromContextBase(context);
		if (responseFromContextBase != null)
		{
			MsoSpHttpUtility.AddCommonContentHeaders(responseFromContextBase);
		}
		context.Response.StatusCode = (int)RemoteTelemetryConfig.ProcessTelemetry(context, new RemoteTelemetryPayloadProcessorFactory());
		return Task.FromResult(context.Response.StatusCode == 200);
	}
}
