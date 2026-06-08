using System;
using System.Security.Permissions;
using System.ServiceProcess;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.Services;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class UberService : ServiceBase
{
	private string _serviceName;

	private string _execPath;

	private ProcessWatcher _processWatcher;

	public UberService(string serviceName, string execPath)
	{
		_serviceName = serviceName;
		_execPath = execPath;
		base.CanPauseAndContinue = false;
		base.ServiceName = serviceName;
	}

	protected override void OnStart(string[] args)
	{
		Thread thread = new Thread(BackgroundStart);
		thread.IsBackground = true;
		thread.Start();
	}

	private void BackgroundStart()
	{
		_processWatcher = new ProcessWatcher(_serviceName, _execPath);
		_processWatcher.Start();
	}

	protected override void OnStop()
	{
		ULS.SendTraceTag(947545208u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}", _serviceName + ": shutting down");
		_processWatcher.Stop();
		_processWatcher.Dispose();
	}

	protected override void OnPause()
	{
	}

	protected override void OnContinue()
	{
	}

	private bool StartServiceInDebugger()
	{
		try
		{
			string name = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\Server";
			string name2 = "DebugService";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name, writable: true);
			if (registryKey != null)
			{
				object value = registryKey.GetValue(name2);
				if (value != null && registryKey.GetValueKind(name2) == RegistryValueKind.DWord && (int)value != 0)
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}
}
