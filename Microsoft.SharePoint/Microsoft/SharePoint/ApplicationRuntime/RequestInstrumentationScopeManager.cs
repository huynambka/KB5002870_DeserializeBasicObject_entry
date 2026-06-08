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

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FDC RID: 4060
	internal class RequestInstrumentationScopeManager
	{
		// Token: 0x0600A4CF RID: 42191 RVA: 0x00431840 File Offset: 0x0042FA40
		public static void OnBeginCallContext(CallContext callContext)
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			RequestInstrumentationScopeManager requestInstrumentationScopeManager = HttpContext.Current.Items[typeof(RequestInstrumentationScopeManager)] as RequestInstrumentationScopeManager;
			if (requestInstrumentationScopeManager == null)
			{
				return;
			}
			if (callContext.GetObject<PushContext>("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey") == null)
			{
				PushContext pushContext = new PushContext(callContext.GetStack<PushContext>(), requestInstrumentationScopeManager.CobaltContext, false);
				callContext.SetObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey", pushContext);
			}
			if (callContext.GetObject<PushInstrumentationScope>("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope") == null)
			{
				PushInstrumentationScope pushInstrumentationScope = new PushInstrumentationScope(callContext.GetStack<PushInstrumentationScope>(), requestInstrumentationScopeManager.InstrumentationScope, false);
				callContext.SetObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope", pushInstrumentationScope);
			}
		}

		// Token: 0x0600A4D0 RID: 42192 RVA: 0x004318D0 File Offset: 0x0042FAD0
		public static void OnEndCallContext(CallContext callContext)
		{
			callContext.DisposeObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope");
			callContext.DisposeObject("Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey");
		}

		// Token: 0x0600A4D1 RID: 42193 RVA: 0x004318E8 File Offset: 0x0042FAE8
		public RequestInstrumentationScopeManager(HttpContext context)
		{
			ThreadTracer.Config config = PerformanceTracing.CreateConfigFromRequestHeaders(context.Request.Headers);
			bool flag = config != null;
			config = config ?? new ThreadTracer.Config(true, PerformanceTraceType.Aggregated, 0UL);
			if (flag)
			{
				this._traceKey = PerformanceTraceCacher.CreateKey();
				PerformanceTracing.SetResponseHeaderTraceKey(context.Response.Headers, this._traceKey);
			}
			this.InstrumentationScope = new SPInstrumentationScope(config);
		}

		// Token: 0x17003214 RID: 12820
		// (get) Token: 0x0600A4D2 RID: 42194 RVA: 0x00431953 File Offset: 0x0042FB53
		public Context CobaltContext
		{
			get
			{
				if (this._onDemandContext == null)
				{
					this._onDemandContext = Context.CreateInstance(false, HostServices.Instance);
				}
				return this._onDemandContext;
			}
		}

		// Token: 0x17003215 RID: 12821
		// (get) Token: 0x0600A4D3 RID: 42195 RVA: 0x00431974 File Offset: 0x0042FB74
		// (set) Token: 0x0600A4D4 RID: 42196 RVA: 0x0043197C File Offset: 0x0042FB7C
		public InstrumentationScope InstrumentationScope { get; private set; }

		// Token: 0x0600A4D5 RID: 42197 RVA: 0x00431988 File Offset: 0x0042FB88
		public void Finish(HttpContext context)
		{
			if (this._finished)
			{
				return;
			}
			this._finished = true;
			InstrumentationScope.Result result = this.InstrumentationScope.FinishScope();
			if (!SPKillSwitch.IsActivated(RequestInstrumentationScopeManager.InstrumentationForAllRequestsKillSwitchId, "9/7/2017", "Log performance trace for all requests") || !result.WasNoOp)
			{
				byte[] array = PerformanceTraceSerializationUtils.ComponentTotalDurationsToBytes(result.PerformanceTrace, 5U, 50U);
				if (array != null)
				{
					string text = Convert.ToBase64String(array);
					context.Items["PFT"] = text;
					if (result.PerformanceTrace is AggregatedPerformanceTrace)
					{
						Atom atom = CobaltSerializable.Serialize(result.PerformanceTrace, null, 1);
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary["PerformanceTrace"] = atom.ToBase64();
						SPUserEngagement.WriteLog("RequestPerformanceTrace", dictionary);
					}
					if (this._traceKey != null)
					{
						PerformanceTraceCacher.CacheTrace(result.PerformanceTrace, this._traceKey);
					}
				}
			}
			this.InstrumentationScope = null;
			if (this._onDemandContext != null)
			{
				this._onDemandContext.Dispose();
			}
		}

		// Token: 0x0600A4D6 RID: 42198 RVA: 0x00431B58 File Offset: 0x0042FD58
		public static EventHandler WrapBeginRequestEventHandler(EventHandler originalBeginRequestHandler)
		{
			return delegate(object oSender, EventArgs ea)
			{
				HttpApplication httpApplication = oSender as HttpApplication;
				HttpContext httpContext = ((httpApplication != null) ? httpApplication.Context : null);
				if (httpContext != null && !SPKillSwitch.IsActivated(RequestInstrumentationScopeManager.RequestInstrumentationScopeManagerKillSwitch, "8/30/2017", "RequestInstrumentationScopeManagerKillSwitch"))
				{
					try
					{
						httpContext.Items[typeof(RequestInstrumentationScopeManager)] = new RequestInstrumentationScopeManager(httpContext);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24512419U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed in WrapBeginRequestEventHandler. Telemetry may be incorrect: {0}", new object[] { ex });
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

		// Token: 0x0600A4D7 RID: 42199 RVA: 0x00431C30 File Offset: 0x0042FE30
		public static EventHandler WrapEndRequestEventHandler(EventHandler originalEndRequestHandler)
		{
			return delegate(object oSender, EventArgs ea)
			{
				HttpApplication httpApplication = oSender as HttpApplication;
				HttpContext httpContext = ((httpApplication != null) ? httpApplication.Context : null);
				if (httpContext != null)
				{
					try
					{
						RequestInstrumentationScopeManager requestInstrumentationScopeManager = httpContext.Items[typeof(RequestInstrumentationScopeManager)] as RequestInstrumentationScopeManager;
						if (requestInstrumentationScopeManager != null)
						{
							requestInstrumentationScopeManager.Finish(httpContext);
							httpContext.Items[typeof(RequestInstrumentationScopeManager)] = null;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24512448U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed in WrapEndRequestEventHandler. Telemetry may be incorrect: {0}", new object[] { ex });
					}
				}
				originalEndRequestHandler(oSender, ea);
			};
		}

		// Token: 0x0600A4D8 RID: 42200 RVA: 0x00431C56 File Offset: 0x0042FE56
		static RequestInstrumentationScopeManager()
		{
			Context.Global.SetHostServices(HostServices.Instance, false);
		}

		// Token: 0x04005F20 RID: 24352
		private const string PushContextKey = "Microsoft.SharePoint.RequestInstrumentationScopeManager.PushContextKey";

		// Token: 0x04005F21 RID: 24353
		private const string PushInstrumentationScopeKey = "Microsoft.SharePoint.RequestInstrumentationScopeManager.PushInstrumentationScope";

		// Token: 0x04005F22 RID: 24354
		private static readonly Guid InstrumentationForAllRequestsKillSwitchId = new Guid("cadc62a9-18d1-4fa4-8f47-e03ba9d185b6");

		// Token: 0x04005F23 RID: 24355
		private bool _finished;

		// Token: 0x04005F24 RID: 24356
		private Context _onDemandContext;

		// Token: 0x04005F25 RID: 24357
		internal static readonly Guid RequestInstrumentationScopeManagerKillSwitch = new Guid("29314AB0-4033-4279-AC4D-39C8ABC7D49C");

		// Token: 0x04005F26 RID: 24358
		private readonly Atom _traceKey;
	}
}
