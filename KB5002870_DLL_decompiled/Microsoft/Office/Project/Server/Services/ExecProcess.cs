using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Services;

internal class ExecProcess : IExecProcess, IDisposable
{
	protected delegate int AsyncExecuteAssembly(string execPath, string[] args);

	private AppDomain _appDomain;

	private EventWaitHandle _ewh;

	private ManualResetEvent _processWaitHandle = new ManualResetEvent(initialState: false);

	private int _waitHandleIndex;

	private Guid _psiId;

	private string _runningUsername;

	private string _execPath;

	private string _serviceName;

	private string _serviceAppName;

	private List<string> _argList = new List<string>();

	private bool _started;

	private bool _disposed;

	private string _disposedMessage;

	protected AppDomain AppDomain => _appDomain;

	public EventWaitHandle NamedEvent => _ewh;

	public WaitHandle WaitHandle
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			return _processWaitHandle;
		}
	}

	public bool Signaled
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			return WaitHandle.WaitOne(0, exitContext: true);
		}
	}

	public int WaitHandleIndex
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			return _waitHandleIndex;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			_waitHandleIndex = value;
		}
	}

	public Guid SAGuid
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			return _psiId;
		}
	}

	public string ExecPath
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			return _execPath;
		}
	}

	public string ServiceName
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
			return _serviceName;
		}
	}

	public string ServiceAppName => _serviceAppName;

	public ExecProcess(string serviceName, string execPath, IPsiServiceApplication sa)
		: this(serviceName, execPath, sa, -1)
	{
	}

	public ExecProcess(string serviceName, string execPath, IPsiServiceApplication sa, int waitHandleIndex)
	{
		_serviceName = serviceName;
		_psiId = sa.Id;
		_execPath = execPath;
		_waitHandleIndex = waitHandleIndex;
		_runningUsername = sa.Username;
		_serviceAppName = sa.Name;
		int id = Process.GetCurrentProcess().Id;
		string name = WindowsIdentity.GetCurrent().Name;
		ULS.SendTraceTag(959472753u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] '{0}': WindowsIdentity: '{1}', ServiceAppGuid: '{2}', ServiceAppIdentity: '{3}'", _serviceName, name, SAGuid, _runningUsername);
		EventWaitHandleSecurity eventWaitHandleSecurityObject = GetEventWaitHandleSecurityObject(name);
		string text = id + "_" + SAGuid.ToString(string.Empty, CultureInfo.InvariantCulture);
		_ewh = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, text, out var _, eventWaitHandleSecurityObject);
		SetupWindowStationPermissions();
		SetupDesktopPermissions();
		string friendlyName = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", new object[3] { _serviceName, _serviceAppName, SAGuid });
		_appDomain = AppDomain.CreateDomain(friendlyName);
		_appDomain.AssemblyResolve += AppDomain_AssemblyResolve;
		_appDomain.UnhandledException += AppDomain_UnhandledException;
		_argList.Add("-exec");
		_argList.Add("-ssp");
		_argList.Add(SAGuid.ToString(null, CultureInfo.InvariantCulture));
		_argList.Add("-ewh");
		_argList.Add(text);
		_argList.Add("-ppid");
		_argList.Add(id.ToString(CultureInfo.InvariantCulture));
	}

	private static void AppDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		AppDomain appDomain = sender as AppDomain;
		string text = "null";
		if (appDomain != null)
		{
			text = appDomain.FriendlyName;
		}
		ULS.SendTraceTag(1872457u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "Unhandled exception in App Domain: '{0}', exception: '{1}'", text, e.ExceptionObject);
		ULSEvent.eventPsServiceAppDomainUnandledException.Send(text, e.ExceptionObject.ToString());
	}

	private static Assembly AppDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		AppDomain appDomain = sender as AppDomain;
		string text = "null";
		if (appDomain != null)
		{
			text = appDomain.FriendlyName;
		}
		string text2 = "null";
		if (args.RequestingAssembly != null)
		{
			text2 = args.RequestingAssembly.FullName;
		}
		ULS.SendTraceTag(1872458u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "failed to load assembly {0} requested by assembly {1} in app domain {2}, stack trace = {3}", args.Name, text2, text, new StackTrace());
		return null;
	}

	public void Start()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
		try
		{
			AsyncExecuteAssembly asyncExecuteAssembly = CreateAsyncExecuteAssembly();
			asyncExecuteAssembly.BeginInvoke(_execPath, _argList.ToArray(), AppDomainCompleteCallback, null);
			_started = true;
			ULS.SendTraceTag(959472754u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] '{0}': Started ExecProcess for ServiceApp: '{1}'", _serviceName, SAGuid);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947545137u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "[SERVICE] '{0}': Unable to start ExecProcess for ServiceApp: '{1}', caught exception: '{2}'", _serviceName, SAGuid, ex);
			ULSEvent.eventULS7882.Send(SAGuid.ToString(string.Empty, CultureInfo.InvariantCulture), _serviceName);
			if (!_ewh.WaitOne(0))
			{
				throw;
			}
		}
	}

	private void AppDomainCompleteCallback(IAsyncResult asyncResult)
	{
		try
		{
			AsyncResult asyncResult2 = (AsyncResult)asyncResult;
			AsyncExecuteAssembly asyncExecuteAssembly = (AsyncExecuteAssembly)asyncResult2.AsyncDelegate;
			int num = asyncExecuteAssembly.EndInvoke(asyncResult);
			ULS.SendTraceTag(624026u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[SERVICE] '{0}': App Domain '{1}', retval = '{2}'", _serviceName, _appDomain.FriendlyName, num);
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendTraceTag(630940u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, ex, "[SERVICE] '{0}': Exception during AppDomainCompleteCallback for App Domain '{1}', exception '{2}'", _serviceName, _appDomain.FriendlyName, ex.Message);
			ULSEvent.eventPsServiceAppDomainCallbackError.Send(_serviceName, _appDomain.FriendlyName, ex.Message);
		}
		finally
		{
			_processWaitHandle.Set();
		}
	}

	public void Stop()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ExecProcess", _disposedMessage);
		_ewh.Set();
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
		{
			new StackTrace(),
			Thread.CurrentThread.ManagedThreadId
		});
		if (!disposing)
		{
			return;
		}
		if (_ewh != null)
		{
			_ewh.Set();
			if (_processWaitHandle != null && _started)
			{
				_processWaitHandle.WaitOne();
			}
		}
		if (_appDomain != null)
		{
			try
			{
				AppDomain.Unload(_appDomain);
			}
			catch (CannotUnloadAppDomainException ex)
			{
				ULS.SendTraceTag(926669u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "caught exception unloading app domain {0}, exception = {1}", _appDomain.FriendlyName, ex);
			}
			_appDomain = null;
		}
		PSUtility.SafeDispose(ref _ewh);
		PSUtility.SafeDispose(ref _processWaitHandle);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void SetupWindowStationPermissions()
	{
		using WindowStation windowStation = WindowStation.GetProcessWindowStation();
		WindowStationSecurity windowStationSecurity = new WindowStationSecurity(windowStation, AccessControlSections.Access);
		WindowObjectAccessRule rule = new WindowObjectAccessRule(_runningUsername, WindowObjectRights.WinstaInteractiveGenericAll, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow);
		windowStationSecurity.AddAccessRule(rule);
		rule = new WindowObjectAccessRule(_runningUsername, WindowObjectRights.WinstaInteractiveGenericAll, InheritanceFlags.ObjectInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow);
		rule = new WindowObjectAccessRule(_runningUsername, WindowObjectRights.WinstaEnumerate, InheritanceFlags.ObjectInherit, PropagationFlags.InheritOnly, AccessControlType.Allow);
		windowStationSecurity.AddAccessRule(rule);
		windowStation.SetAccessControl(windowStationSecurity);
	}

	private void SetupDesktopPermissions()
	{
		using Desktop desktop = new Desktop();
		desktop.OpenDesktop("Default", allowOtherAccountHook: false, inherit: false, WindowObjectRights.ReadControl | WindowObjectRights.WriteDac | WindowObjectRights.WinstaEnumDesktops | WindowObjectRights.DesktopWriteObjects);
		DesktopSecurity desktopSecurity = new DesktopSecurity(desktop, AccessControlSections.Access);
		WindowObjectAccessRule rule = new WindowObjectAccessRule(_runningUsername, WindowObjectRights.DesktopGenericAll, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow);
		desktopSecurity.AddAccessRule(rule);
		desktop.SetAccessControl(desktopSecurity);
	}

	private EventWaitHandleSecurity GetEventWaitHandleSecurityObject(string user)
	{
		EventWaitHandleSecurity eventWaitHandleSecurity = new EventWaitHandleSecurity();
		EventWaitHandleAccessRule rule = new EventWaitHandleAccessRule(user, EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, AccessControlType.Allow);
		eventWaitHandleSecurity.AddAccessRule(rule);
		rule = new EventWaitHandleAccessRule(_runningUsername, EventWaitHandleRights.Modify | EventWaitHandleRights.Synchronize, AccessControlType.Allow);
		eventWaitHandleSecurity.AddAccessRule(rule);
		rule = new EventWaitHandleAccessRule(_runningUsername, EventWaitHandleRights.ChangePermissions, AccessControlType.Deny);
		eventWaitHandleSecurity.AddAccessRule(rule);
		return eventWaitHandleSecurity;
	}

	protected virtual AsyncExecuteAssembly CreateAsyncExecuteAssembly()
	{
		return _appDomain.ExecuteAssembly;
	}
}
