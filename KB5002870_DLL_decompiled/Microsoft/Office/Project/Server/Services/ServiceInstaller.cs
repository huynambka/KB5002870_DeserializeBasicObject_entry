using System;
using System.ComponentModel;
using System.Configuration.Install;
using System.Security.Permissions;
using System.ServiceProcess;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Services;

[RunInstaller(true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ServiceInstaller : Installer, IDisposable
{
	private ServiceProcessInstaller serviceProcessInstaller;

	private System.ServiceProcess.ServiceInstaller serviceInstaller;

	public ServiceInstaller(string serviceName, string displayName)
		: this()
	{
		serviceInstaller.ServiceName = serviceName;
		serviceInstaller.DisplayName = displayName;
	}

	public ServiceInstaller()
	{
		InitializeComponent();
	}

	private void serviceInstaller_AfterInstall(object sender, InstallEventArgs e)
	{
	}

	private void serviceProcessInstaller_AfterInstall(object sender, InstallEventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				if (serviceProcessInstaller != null)
				{
					serviceProcessInstaller.Dispose();
				}
				if (serviceInstaller != null)
				{
					serviceInstaller.Dispose();
				}
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private void InitializeComponent()
	{
		serviceProcessInstaller = new ServiceProcessInstaller();
		serviceInstaller = new System.ServiceProcess.ServiceInstaller();
		serviceProcessInstaller.Password = null;
		serviceProcessInstaller.Username = null;
		serviceProcessInstaller.AfterInstall += serviceProcessInstaller_AfterInstall;
		serviceInstaller.AfterInstall += serviceInstaller_AfterInstall;
		base.Installers.AddRange(new Installer[2] { serviceProcessInstaller, serviceInstaller });
	}
}
