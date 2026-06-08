using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("8BDB8089-6251-4c1e-85FD-8B3C6355C5BA")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWindowsServiceInstance : SPServiceInstance
{
	protected virtual bool ProvisionAutoStart => true;

	public SPWindowsServiceInstance()
	{
	}

	public SPWindowsServiceInstance(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		Provision(start: true);
	}

	public void Provision(bool start)
	{
		bool provisionUpdateStatus = ProvisionUpdateStatus;
		SPObjectStatus previousStatus = Status;
		if (provisionUpdateStatus)
		{
			RunWithConcurrencyRetries(delegate
			{
				Status = SPObjectStatus.Provisioning;
				Update();
			});
		}
		try
		{
			Enable(base.Service.Name, ProvisionAutoStart);
			ProvisionCredentials();
			if (start)
			{
				Start();
			}
			base.Provision();
		}
		catch
		{
			if (provisionUpdateStatus)
			{
				RunWithConcurrencyRetries(delegate
				{
					Status = previousStatus;
					Update();
				});
			}
			throw;
		}
	}

	public override void Unprovision()
	{
		Disable(base.Service.Name);
		base.Unprovision();
	}

	public void Start()
	{
		try
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdvApi32.StartService(base.Service.Name);
				return;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoStartWindowsService(base.Service.Name))
				{
					throw new InvalidOperationException(base.Service.Name);
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		catch
		{
			SPManagedAccount managedAccount = (base.Service as SPWindowsService).ProcessIdentity.ManagedAccount;
			if (null == managedAccount)
			{
				throw;
			}
			try
			{
				managedAccount.Verify();
			}
			catch (Win32Exception ex2)
			{
				if (5 == ex2.NativeErrorCode)
				{
					throw new InvalidOperationException(SPResource.GetString("FixBadPasswordWithPowerShell", managedAccount.Username));
				}
			}
			throw;
		}
	}

	public void Stop()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdvApi32.StopService(base.Service.Name);
			return;
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoStopWindowsService(base.Service.Name))
			{
				throw new InvalidOperationException(base.Service.Name);
			}
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	internal bool IsRunning()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			return SPAdvApi32.IsServiceRunning(base.Service.Name);
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			bool result = false;
			if (!administrationOperation.DoIsWindowsServiceRunning(base.Service.Name, ref result))
			{
				throw new InvalidOperationException(base.Service.Name);
			}
			return result;
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	internal void ProvisionCredentials()
	{
		(base.Service as SPWindowsService).ProcessIdentity.Provision();
		if (GetType().IsDefined(typeof(ReadPerformanceCounterPrivilegeAttribute), inherit: true))
		{
			GrantPermissionToReadPerformanceCounters();
		}
		if (GetType().IsDefined(typeof(StartEventTraceSessionPrivilegeAttribute), inherit: true))
		{
			GrantPermissionToStartEventTraceSession();
		}
	}

	protected internal static bool IsDisabled(string serviceName)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			return SPAdvApi32.GetServiceStartupType(serviceName) == 4;
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			bool result = false;
			if (!administrationOperation.DoIsWindowsServiceDisabled(serviceName, ref result))
			{
				throw new InvalidOperationException(serviceName);
			}
			return result;
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	public static void Disable(string serviceName)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdvApi32.SetServiceStartupType(serviceName, 4);
			SPAdvApi32.StopService(serviceName);
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoDisableWindowsService(serviceName);
		}
	}

	protected internal static void Enable(string serviceName, bool autoStart)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdvApi32.SetServiceStartupType(serviceName, autoStart ? 2 : 3);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoEnableWindowsService(serviceName, autoStart);
	}

	internal void GrantPermissionToReadPerformanceCounters()
	{
		SPProcessIdentity processIdentity = (base.Service as SPWindowsService).ProcessIdentity;
		if (!processIdentity.CanMonitorPerformanceCounters)
		{
			ULS.SendTraceTag(1439444u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Adding service account {0} to PerformanceMonitoringUsers {1}", new object[2] { processIdentity.Username, base.Instance }));
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				processIdentity.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoAddToPerfMonUserGroup(processIdentity.Username);
		}
	}

	internal void GrantPermissionToStartEventTraceSession()
	{
		SPProcessIdentity processIdentity = (base.Service as SPWindowsService).ProcessIdentity;
		if (processIdentity.CurrentIdentityType != IdentityType.LocalService && processIdentity.CurrentIdentityType != IdentityType.LocalSystem && processIdentity.CurrentIdentityType != IdentityType.NetworkService && !processIdentity.IsMemberOfAdminGroup())
		{
			ULS.SendTraceTag(1439445u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Adding service account {0} to PerformanceLoggingUsers {1}", new object[2] { processIdentity.Username, base.Instance }));
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				processIdentity.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceLoggingUsersSid);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoAddToPerfLoggingUserGroup(processIdentity.Username);
		}
	}
}
