using System;
using System.Collections.Generic;
using System.Web;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class RequestInstrumentationScopeManager
{
	private const string PushContextKey = "Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey";

	private const string PushInstrumentationScopeKey = "Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope";

	private static readonly Guid InstrumentationForAllRequestsKillSwitchId;

	private bool _finished;

	private Context _onDemandContext;

	internal static readonly Guid RequestInstrumentationScopeManagerKillSwitch;

	private readonly Atom _traceKey;

	public Context CobaltContext
	{
		get
		{
			if (_onDemandContext == null)
			{
				_onDemandContext = Context.CreateInstance(synchronize: false, HostServices.Instance);
			}
			return _onDemandContext;
		}
	}

	public InstrumentationScope InstrumentationScope { get; private set; }

	public static void OnBeginCallContext(CallContext callContext)
	{
		if (HttpContext.Current != null && HttpContext.Current.Items[typeof(RequestInstrumentationScopeManager)] is RequestInstrumentationScopeManager requestInstrumentationScopeManager)
		{
			if (callContext.GetObject<PushContext>("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey") == null)
			{
				PushContext obj = new PushContext(callContext.GetStack<PushContext>(), requestInstrumentationScopeManager.CobaltContext, disposeContext: false);
				callContext.SetObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey", obj);
			}
			if (callContext.GetObject<PushInstrumentationScope>("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope") == null)
			{
				PushInstrumentationScope obj2 = new PushInstrumentationScope(callContext.GetStack<PushInstrumentationScope>(), requestInstrumentationScopeManager.InstrumentationScope);
				callContext.SetObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope", obj2);
			}
		}
	}

	public static void OnEndCallContext(CallContext callContext)
	{
		callContext.DisposeObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope");
		callContext.DisposeObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey");
	}

	public RequestInstrumentationScopeManager(HttpContext context)
	{
		ThreadTracer.Config config = PerformanceTracing.CreateConfigFromRequestHeaders(context.Request.Headers);
		bool flag = config != null;
		config = config ?? new ThreadTracer.Config(isTracingEnabled: true, PerformanceTraceType.Aggregated, 0uL);
		if (flag)
		{
			_traceKey = PerformanceTraceCacher.CreateKey();
			PerformanceTracing.SetResponseHeaderTraceKey(context.Response.Headers, _traceKey);
		}
		InstrumentationScope = new SPInstrumentationScope(config);
	}

	public void Finish(HttpContext context)
	{
		if (_finished)
		{
			return;
		}
		_finished = true;
		InstrumentationScope.Result result = InstrumentationScope.FinishScope();
		if (!SPKillSwitch.IsActivated(InstrumentationForAllRequestsKillSwitchId, "9/7/2017", "Log performance trace for all requests") || !result.WasNoOp)
		{
			byte[] array = PerformanceTraceSerializationUtils.ComponentTotalDurationsToBytes(result.PerformanceTrace, 5u, 50u);
			if (array != null)
			{
				string value = Convert.ToBase64String(array);
				context.Items["PFT"] = value;
				if (result.PerformanceTrace is AggregatedPerformanceTrace)
				{
					Atom atom = CobaltSerializable.Serialize(result.PerformanceTrace);
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary["PerformanceTrace"] = atom.ToBase64();
					SPUserEngagement.WriteLog("RequestPerformanceTrace", dictionary);
				}
				if (_traceKey != null)
				{
					PerformanceTraceCacher.CacheTrace(result.PerformanceTrace, _traceKey);
				}
			}
		}
		InstrumentationScope = null;
		if (_onDemandContext != null)
		{
			_onDemandContext.Dispose();
		}
	}

	public static EventHandler WrapBeginRequestEventHandler(EventHandler originalBeginRequestHandler)
	{
		return delegate(object oSender, EventArgs ea)
		{
			HttpContext httpContext = ((oSender is HttpApplication httpApplication) ? httpApplication.Context : null);
			if (httpContext != null && !SPKillSwitch.IsActivated(RequestInstrumentationScopeManagerKillSwitch, "8/30/2017", "RequestInstrumentationScopeManagerKillSwitch"))
			{
				try
				{
					httpContext.Items[typeof(RequestInstrumentationScopeManager)] = new RequestInstrumentationScopeManager(httpContext);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24512419u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed in WrapBeginRequestEventHandler. Telemetry may be incorrect: {0}", ex);
				}
				using (ComponentTracer.Create(ComponentId.SPRequestModuleBeginRequestHandler, "WrapBeginRequestEventHandler", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ApplicationRuntime\\RequestInstrumentationScopeManager.cs", 213))
				{
					originalBeginRequestHandler(oSender, ea);
					return;
				}
			}
			originalBeginRequestHandler(oSender, ea);
		};
	}

	public static EventHandler WrapEndRequestEventHandler(EventHandler originalEndRequestHandler)
	{
		return delegate(object oSender, EventArgs ea)
		{
			HttpContext httpContext = ((oSender is HttpApplication httpApplication) ? httpApplication.Context : null);
			if (httpContext != null)
			{
				try
				{
					if (httpContext.Items[typeof(RequestInstrumentationScopeManager)] is RequestInstrumentationScopeManager requestInstrumentationScopeManager)
					{
						requestInstrumentationScopeManager.Finish(httpContext);
						httpContext.Items[typeof(RequestInstrumentationScopeManager)] = null;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24512448u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed in WrapEndRequestEventHandler. Telemetry may be incorrect: {0}", ex);
				}
			}
			originalEndRequestHandler(oSender, ea);
		};
	}

	static RequestInstrumentationScopeManager()
	{
		InstrumentationForAllRequestsKillSwitchId = new Guid("cadc62a9-18d1-4fa4-8f47-e03ba9d185b6");
		RequestInstrumentationScopeManagerKillSwitch = new Guid("29314AB0-4033-4279-AC4D-39C8ABC7D49C");
		Context.Global.SetHostServices(HostServices.Instance);
	}
}
