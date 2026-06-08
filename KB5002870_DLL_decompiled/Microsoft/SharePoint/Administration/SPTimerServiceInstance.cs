using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("80A8FEC4-3AD8-4a0e-8958-BFFFD93241BD")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTimerServiceInstance : SPWindowsServiceInstance
{
	[Persisted]
	private bool m_allowContentDatabaseJobs = true;

	[Persisted]
	private bool m_allowServiceJobs = true;

	public bool AllowServiceJobs
	{
		get
		{
			return m_allowServiceJobs;
		}
		set
		{
			m_allowServiceJobs = value;
		}
	}

	public bool AllowContentDatabaseJobs
	{
		get
		{
			return m_allowContentDatabaseJobs;
		}
		set
		{
			if (!value)
			{
				List<string> list = new List<string>();
				foreach (SPService service in base.Farm.Services)
				{
					SPWebService sPWebService = service as SPWebService;
					if (sPWebService == null)
					{
						continue;
					}
					foreach (SPWebApplication webApplication in sPWebService.WebApplications)
					{
						foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
						{
							if (contentDatabase != null && contentDatabase.PreferredTimerServiceInstance == this)
							{
								list.Add(contentDatabase.DisplayName);
							}
						}
					}
				}
				if (list.Count > 0)
				{
					throw new SPException(SPResource.GetString("UsedAsPreferredServer", base.Server.DisplayName, string.Join(",", list.ToArray())));
				}
			}
			m_allowContentDatabaseJobs = value;
		}
	}

	internal static SPTimerServiceInstance Local => SPServer.Local.ServiceInstances.GetValue<SPTimerServiceInstance>();

	public SPTimerServiceInstance()
	{
	}

	internal SPTimerServiceInstance(string name, SPServer server, SPTimerService service)
		: base(name, server, service)
	{
	}

	internal static void GrantPermissionToReadMetaBase()
	{
		if (Environment.OSVersion.Version.Major < 6)
		{
			return;
		}
		string empty = string.Empty;
		try
		{
			string name = string.Format(CultureInfo.InvariantCulture, "NT Service\\{0}", new object[1] { SPConstants.TimerServiceName });
			string path = string.Format(CultureInfo.InvariantCulture, "{0}\\inetsrv\\config", new object[1] { Environment.SystemDirectory });
			ULS.SendTraceTag(1635149169u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Setting sidtype to unrestricted on {0} service", new object[1] { SPConstants.TimerServiceName }));
			string arguments = string.Format(CultureInfo.InvariantCulture, "sidtype {0} unrestricted", new object[1] { SPConstants.TimerServiceName });
			using (Process process = new Process())
			{
				process.StartInfo.FileName = string.Format(CultureInfo.InvariantCulture, "{0}\\sc.exe", new object[1] { Environment.SystemDirectory });
				process.StartInfo.Arguments = arguments;
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				ULS.SendTraceTag(1681339753u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Launching... {0} {1}", new object[2]
				{
					process.StartInfo.FileName,
					process.StartInfo.Arguments
				}));
				process.Start();
				empty = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				ULS.SendTraceTag(1635149170u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Output from sc.exe: {0}", new object[1] { empty }));
			}
			ULS.SendTraceTag(1635149171u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Granting enough priviledge to {0} to read from IIS metabase", new object[1] { SPConstants.TimerServiceName }));
			NTAccount nTAccount = new NTAccount(name);
			SecurityIdentifier identity = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			DirectorySecurity accessControl = directoryInfo.GetAccessControl();
			accessControl.AddAccessRule(new FileSystemAccessRule(identity, FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			directoryInfo.SetAccessControl(accessControl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1635149172u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "An error occured when granting enough priviledge to {0} to read from IIS metabase. {1}", new object[2]
			{
				SPConstants.TimerServiceName,
				ex
			}));
			throw;
		}
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		m_allowServiceJobs = base.Farm.InitializationSettings.GetValueOrDefault("AllowServiceTimerJobs", defaultValue: true);
		m_allowContentDatabaseJobs = base.Farm.InitializationSettings.GetValueOrDefault("AllowContentDatabaseJobs", defaultValue: true);
	}

	public override void Provision()
	{
		Provision(start: false);
		GrantPermissionToReadMetaBase();
		GrantPermissionToReadPerformanceCounters();
		GrantPermissionToStartEventTraceSession();
		SPAdvApi32.EnableFailureActionsForServiceErrors(base.Service.Name);
		Status = SPObjectStatus.Online;
		Update();
	}

	internal void ProvisionInternal(SecureString sstrPassword, bool isRunningInTimer)
	{
		SPProcessIdentity processIdentity = (base.Service as SPTimerService).ProcessIdentity;
		processIdentity.ProvisionInternal(sstrPassword, isRunningInTimer);
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole && SPServerRole.WebFrontEnd != serverRole && SPServerRole.DistributedCache != serverRole && SPServerRole.Search != serverRole)
		{
			return SPServerRole.Custom == serverRole;
		}
		return true;
	}

	public override void Unprovision()
	{
		RemovePreferredTimerServiceInstances();
		base.Unprovision();
	}

	public override void Delete()
	{
		RemovePreferredTimerServiceInstances();
		base.Delete();
	}

	private void RemovePreferredTimerServiceInstances()
	{
		if (SPKillSwitch.IsActivated(new Guid("365acb91-5646-417d-9d5b-4aef32f3d776"), "3/30/2017", "Remove Preferred Content Databases from timer service instance"))
		{
			return;
		}
		foreach (SPContentDatabase item in new SPPersistedDependencyCollection<SPContentDatabase>(this))
		{
			if (item.PreferredTimerServiceInstance == this)
			{
				ULS.SendTraceTag(22418648u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing the PreferredTimerService Instance property on [{0}] ", item.Name);
				item.PreferredTimerServiceInstance = null;
				item.Update();
			}
			else
			{
				ULS.SendTraceTag(22418649u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "PreferredTimerServiceInstance was not set to this timerservice on database [{0}]. The database has a dependency to this timerservice instance for an other reason. ", item.Name);
			}
		}
	}
}
