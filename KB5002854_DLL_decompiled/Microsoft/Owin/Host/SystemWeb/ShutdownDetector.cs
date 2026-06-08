using System;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb;

internal class ShutdownDetector : IRegisteredObject, IDisposable
{
	private const string TraceName = "Microsoft.Owin.Host.SystemWeb.ShutdownDetector";

	private readonly CancellationTokenSource _cts;

	private readonly ITrace _trace;

	private IDisposable _checkAppPoolTimer;

	internal CancellationToken Token => _cts.Token;

	public ShutdownDetector()
	{
		_cts = new CancellationTokenSource();
		_trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.ShutdownDetector");
	}

	internal void Initialize()
	{
		try
		{
			HostingEnvironment.RegisterObject(this);
			if (HttpRuntime.UsingIntegratedPipeline && !RegisterForStopListeningEvent() && UnsafeIISMethods.CanDetectAppDomainRestart)
			{
				_checkAppPoolTimer = new Timer(CheckForAppDomainRestart, null, TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(10.0));
			}
		}
		catch (Exception error)
		{
			_trace.WriteError(Resources.Trace_ShutdownDetectionSetupException, error);
		}
	}

	private bool RegisterForStopListeningEvent()
	{
		EventInfo eventInfo = typeof(HostingEnvironment).GetEvent("StopListening");
		if (eventInfo == null)
		{
			return false;
		}
		eventInfo.AddEventHandler(null, new EventHandler(StopListening));
		return true;
	}

	private void StopListening(object sender, EventArgs e)
	{
		Cancel();
	}

	private void CheckForAppDomainRestart(object state)
	{
		if (UnsafeIISMethods.RequestedAppDomainRestart)
		{
			Cancel();
		}
	}

	public void Stop(bool immediate)
	{
		Cancel();
		HostingEnvironment.UnregisterObject(this);
	}

	private void Cancel()
	{
		if (_checkAppPoolTimer != null)
		{
			_checkAppPoolTimer.Dispose();
		}
		try
		{
			_cts.Cancel(throwOnFirstException: false);
		}
		catch (ObjectDisposedException)
		{
		}
		catch (AggregateException error)
		{
			_trace.WriteError(Resources.Trace_ShutdownException, error);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_cts.Dispose();
			if (_checkAppPoolTimer != null)
			{
				_checkAppPoolTimer.Dispose();
			}
		}
	}
}
