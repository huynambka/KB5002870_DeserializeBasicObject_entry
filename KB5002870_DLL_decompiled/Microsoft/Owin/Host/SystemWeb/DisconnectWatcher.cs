using System;
using System.Reflection;
using System.Threading;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb;

internal class DisconnectWatcher : IDisposable
{
	private const string TraceName = "Microsoft.Owin.Host.SystemWeb.DisconnectWatcher";

	private static readonly ITrace Trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.DisconnectWatcher");

	private static readonly TimerCallback ConnectionTimerCallback = CheckIsClientConnected;

	private static readonly bool IsSystemWebVersion451OrGreater = CheckIsSystemWebVersion451OrGreater();

	private static readonly bool IsClientDisconnectedTokenAvailable = CheckIsClientDisconnectedTokenAvailable();

	private readonly HttpResponseBase _httpResponse;

	private CancellationTokenSource _callCancelledSource;

	private IDisposable _connectionCheckTimer;

	internal DisconnectWatcher(HttpResponseBase httpResponse)
	{
		_httpResponse = httpResponse;
	}

	internal CancellationToken BindDisconnectNotification()
	{
		if (IsClientDisconnectedTokenAvailable && IsSystemWebVersion451OrGreater)
		{
			return _httpResponse.ClientDisconnectedToken;
		}
		_callCancelledSource = new CancellationTokenSource();
		_connectionCheckTimer = new Timer(ConnectionTimerCallback, this, TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(10.0));
		return _callCancelledSource.Token;
	}

	public void Dispose()
	{
		UnbindDisconnectNotification();
	}

	private void UnbindDisconnectNotification()
	{
		if (_callCancelledSource != null)
		{
			_callCancelledSource.Dispose();
		}
		if (_connectionCheckTimer != null)
		{
			_connectionCheckTimer.Dispose();
		}
	}

	private static void CheckIsClientConnected(object obj)
	{
		DisconnectWatcher disconnectWatcher = (DisconnectWatcher)obj;
		if (!disconnectWatcher._httpResponse.IsClientConnected)
		{
			disconnectWatcher._connectionCheckTimer.Dispose();
			SetDisconnected(disconnectWatcher);
		}
	}

	private static void SetDisconnected(object obj)
	{
		DisconnectWatcher disconnectWatcher = (DisconnectWatcher)obj;
		CancellationTokenSource callCancelledSource = disconnectWatcher._callCancelledSource;
		if (callCancelledSource == null)
		{
			return;
		}
		try
		{
			callCancelledSource.Cancel(throwOnFirstException: false);
		}
		catch (ObjectDisposedException)
		{
		}
		catch (AggregateException error)
		{
			Trace.WriteError(Resources.Trace_RequestDisconnectCallbackExceptions, error);
		}
	}

	internal void OnFaulted()
	{
		SetDisconnected(this);
	}

	private static bool CheckIsClientDisconnectedTokenAvailable()
	{
		Version version = new Version(7, 5);
		Version iISVersion = HttpRuntime.IISVersion;
		if (iISVersion != null && iISVersion >= version)
		{
			return HttpRuntime.UsingIntegratedPipeline;
		}
		return false;
	}

	private static bool CheckIsSystemWebVersion451OrGreater()
	{
		Assembly assembly = typeof(HttpContextBase).Assembly;
		return assembly.GetType("System.Web.AspNetEventSource") != null;
	}
}
