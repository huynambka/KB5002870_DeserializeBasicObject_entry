using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Routing;
using Microsoft.Owin.Builder;
using Microsoft.Owin.Host.SystemWeb.CallEnvironment;
using Microsoft.Owin.Host.SystemWeb.DataProtection;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;
using Microsoft.Owin.Logging;
using Owin;

namespace Microsoft.Owin.Host.SystemWeb;

internal class OwinAppContext
{
	private const string TraceName = "Microsoft.Owin.Host.SystemWeb.OwinAppContext";

	private readonly ITrace _trace;

	private bool _detectWebSocketSupportStageTwoExecuted;

	private object _detectWebSocketSupportStageTwoLock;

	internal IDictionary<string, object> Capabilities { get; private set; }

	internal bool WebSocketSupport { get; set; }

	internal Func<IDictionary<string, object>, Task> AppFunc { get; set; }

	internal string AppName { get; private set; }

	public OwinAppContext()
	{
		_trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.OwinAppContext");
		AppName = HostingEnvironment.SiteName + HostingEnvironment.ApplicationID;
		if (string.IsNullOrWhiteSpace(AppName))
		{
			AppName = Guid.NewGuid().ToString();
		}
	}

	internal void Initialize(Action<IAppBuilder> startup)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		Capabilities = new ConcurrentDictionary<string, object>();
		AppBuilder val = new AppBuilder();
		val.Properties["owin.Version"] = "1.0";
		val.Properties["host.TraceOutput"] = TraceTextWriter.Instance;
		val.Properties["host.AppName"] = AppName;
		val.Properties["host.OnAppDisposing"] = OwinApplication.ShutdownToken;
		val.Properties["host.ReferencedAssemblies"] = new ReferencedAssembliesWrapper();
		val.Properties["server.Capabilities"] = Capabilities;
		val.Properties["security.DataProtectionProvider"] = new MachineKeyDataProtectionProvider().ToOwinFunction();
		AppBuilderLoggerExtensions.SetLoggerFactory((IAppBuilder)(object)val, (ILoggerFactory)new DiagnosticsLoggerFactory());
		Capabilities["sendfile.Version"] = "1.0";
		CompilationSection compilationSection = (CompilationSection)ConfigurationManager.GetSection("system.web/compilation");
		if (compilationSection.Debug)
		{
			val.Properties["host.AppMode"] = "development";
		}
		DetectWebSocketSupportStageOne();
		try
		{
			startup((IAppBuilder)(object)val);
		}
		catch (Exception error)
		{
			_trace.WriteError(Resources.Trace_EntryPointException, error);
			throw;
		}
		AppFunc = (Func<IDictionary<string, object>, Task>)val.Build(typeof(Func<IDictionary<string, object>, Task>));
	}

	public OwinCallContext CreateCallContext(RequestContext requestContext, string requestPathBase, string requestPath, AsyncCallback callback, object extraData)
	{
		DetectWebSocketSupportStageTwo(requestContext);
		return new OwinCallContext(this, requestContext, requestPathBase, requestPath, callback, extraData);
	}

	private void DetectWebSocketSupportStageOne()
	{
		if (HttpRuntime.IISVersion != null && HttpRuntime.IISVersion.Major >= 8)
		{
			WebSocketSupport = true;
			Capabilities["websocket.Version"] = "1.0";
		}
		else
		{
			_trace.Write(TraceEventType.Information, Resources.Trace_WebSocketsSupportNotDetected);
		}
	}

	private void DetectWebSocketSupportStageTwo(RequestContext requestContext)
	{
		object target = null;
		if (!WebSocketSupport)
		{
			return;
		}
		LazyInitializer.EnsureInitialized(ref target, ref _detectWebSocketSupportStageTwoExecuted, ref _detectWebSocketSupportStageTwoLock, delegate
		{
			string value = requestContext.HttpContext.Request.ServerVariables["WEBSOCKET_VERSION"];
			if (string.IsNullOrEmpty(value))
			{
				Capabilities.Remove("websocket.Version");
				WebSocketSupport = false;
				_trace.Write(TraceEventType.Information, Resources.Trace_WebSocketsSupportNotDetected);
			}
			else
			{
				_trace.Write(TraceEventType.Information, Resources.Trace_WebSocketsSupportDetected);
			}
			return (object)null;
		});
	}
}
