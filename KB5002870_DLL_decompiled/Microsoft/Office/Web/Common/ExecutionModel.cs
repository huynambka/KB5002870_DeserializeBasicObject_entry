using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using System.Web.Hosting;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class ExecutionModel
{
	private static OfficeServiceType _currentAgentType;

	public static void RegisterServiceExitEventCallback(OfficeServiceType service, ServiceExitEventCallback callback)
	{
		RegisterServiceExitEventCallback(service, callback, handleCtrlC: true);
	}

	public static void RegisterServiceExitEventCallbackWithCancellationToken(OfficeServiceType service, ServiceExitEventCallback callback, CancellationToken cancellationToken)
	{
		if (cancellationToken == default(CancellationToken))
		{
			RegisterServiceExitEventCallback(service, callback, handleCtrlC: true);
			return;
		}
		cancellationToken.Register(delegate
		{
			callback();
		});
		RegisterServiceExitEventCallback(service, callback, handleCtrlC: false);
	}

	public static void RegisterServiceExitEventCallback(OfficeServiceType service, ServiceExitEventCallback callback, bool handleCtrlC)
	{
		if (handleCtrlC)
		{
			Console.CancelKeyPress += delegate(object a, ConsoleCancelEventArgs e)
			{
				callback();
				e.Cancel = true;
			};
		}
		try
		{
			EventWaitHandle existingServiceStopEvent = GetExistingServiceStopEvent(service);
			WaitOrTimerCallback callBack = delegate
			{
				callback();
			};
			ThreadPool.RegisterWaitForSingleObject(existingServiceStopEvent, callBack, null, -1, executeOnlyOnce: true);
		}
		catch (WaitHandleCannotBeOpenedException)
		{
		}
	}

	private static string GetServiceExitEventName(OfficeServiceType service)
	{
		return ((object)service).ToString();
	}

	public static EventWaitHandle CreateServiceStopEvent(OfficeServiceType service, out bool createdNew)
	{
		return CreateNamedManualResetEvent(GetServiceExitEventName(service), allowUsersModify: false, out createdNew);
	}

	public static EventWaitHandle CreateNamedManualResetEvent(string name, bool allowUsersModify, out bool createdNew)
	{
		EventWaitHandle eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, name, out createdNew);
		try
		{
			EventWaitHandleRights eventWaitHandleRights = EventWaitHandleRights.Synchronize;
			if (allowUsersModify)
			{
				eventWaitHandleRights |= EventWaitHandleRights.Modify;
			}
			EventWaitHandleSecurity accessControl = eventWaitHandle.GetAccessControl();
			accessControl.AddAccessRule(new EventWaitHandleAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), eventWaitHandleRights, AccessControlType.Allow));
			eventWaitHandle.SetAccessControl(accessControl);
			return eventWaitHandle;
		}
		catch
		{
			eventWaitHandle.Dispose();
			throw;
		}
	}

	public static EventWaitHandle GetExistingServiceStopEvent(OfficeServiceType service)
	{
		return EventWaitHandle.OpenExisting(GetServiceExitEventName(service), EventWaitHandleRights.Synchronize);
	}

	public static OfficeServiceType GuessCurrentAgentType()
	{
		if (_currentAgentType == null)
		{
			string text = new DirectoryInfo(PathFinder.GetAbsolutePathForAuxilliaryFiles(Assembly.GetExecutingAssembly().Location)).Name;
			int num = text.IndexOf('.');
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			_currentAgentType = OfficeServiceType.GetServiceTypeByName(text);
		}
		return _currentAgentType;
	}

	public static void LoadLocalAssemblies()
	{
		HashSet<string> hashSet = new HashSet<string> { "dbghelp.dll", "uls.native.dll" };
		FileInfo[] files = new DirectoryInfo(HostingEnvironment.IsHosted ? HostingEnvironment.MapPath("~/bin") : Environment.CurrentDirectory).GetFiles("*.dll");
		foreach (FileInfo fileInfo in files)
		{
			try
			{
				Assembly.Load(Assembly.ReflectionOnlyLoadFrom(fileInfo.FullName).FullName);
			}
			catch (BadImageFormatException ex)
			{
				if (!hashSet.Contains(fileInfo.Name))
				{
					Log.TraceTag(8156689u, (LogCategory)385, Log.Level.Error, "Failed to load '{0}' : {1}", fileInfo.Name, ex);
				}
			}
			catch (Exception ex2)
			{
				Log.TraceTag(8156690u, (LogCategory)385, Log.Level.Error, "Failed to load '{0}' : {1}", fileInfo.Name, ex2);
				if (ExceptionUtils.IsFatalException(ex2))
				{
					throw;
				}
			}
		}
	}
}
