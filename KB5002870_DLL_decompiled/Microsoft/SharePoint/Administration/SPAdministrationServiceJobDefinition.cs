using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("8B686CB8-5D39-4307-9DD5-0EEEBBD00ADC")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAdministrationServiceJobDefinition : SPJobDefinition
{
	[ThreadStatic]
	private static bool s_AllowTimerUpdate;

	internal static bool AllowTimerUpdate => s_AllowTimerUpdate;

	protected SPAdministrationServiceJobDefinition()
	{
	}

	protected SPAdministrationServiceJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
		: base(name, service, server, lockType)
	{
		if (!s_AllowTimerUpdate && !(this is SPUpgradeJobDefinition) && !SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			throw new SecurityException(SPResource.GetString("AccessDeniedInAdminServiceJobConstructor", GetType().AssemblyQualifiedName));
		}
	}

	public void RefreshAndEnable(bool enable)
	{
		if (!base.WasCreated)
		{
			throw new InvalidOperationException();
		}
		try
		{
			try
			{
				s_AllowTimerUpdate = true;
				SPJobDefinition sPJobDefinition = (SPJobDefinition)Clone();
				sPJobDefinition.IsDisabled = !enable;
				sPJobDefinition.Update();
				Initialize(sPJobDefinition);
			}
			finally
			{
				s_AllowTimerUpdate = false;
			}
		}
		catch
		{
			s_AllowTimerUpdate = false;
			throw;
		}
	}

	internal void ExecuteAdminJob(Guid targetInstanceId)
	{
		if (!base.WasCreated)
		{
			throw new InvalidOperationException();
		}
		s_AllowTimerUpdate = true;
		try
		{
			try
			{
				Execute(targetInstanceId);
			}
			finally
			{
				s_AllowTimerUpdate = false;
			}
		}
		catch
		{
			s_AllowTimerUpdate = false;
			throw;
		}
	}

	internal static void StartBackupRestoreThread(ThreadStart start)
	{
		if (!SPBackupRestoreJobDefinition.IsRunningOnCurrentThread || !s_AllowTimerUpdate)
		{
			throw new InvalidOperationException();
		}
		Thread thread = new Thread(RunBackupRestoreThread);
		thread.Start(start);
	}

	private static void RunBackupRestoreThread(object startObject)
	{
		s_AllowTimerUpdate = true;
		try
		{
			try
			{
				ThreadStart threadStart = startObject as ThreadStart;
				threadStart();
			}
			finally
			{
				s_AllowTimerUpdate = false;
			}
		}
		catch
		{
			s_AllowTimerUpdate = false;
			throw;
		}
	}

	protected override void Validate()
	{
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			if (!s_AllowTimerUpdate && !(this is SPUpgradeJobDefinition))
			{
				throw new SecurityException(SPResource.GetString("AccessDeniedInAdminServiceJobConstructor"));
			}
			if (WindowsIdentity.GetCurrent().User != base.Farm.TimerService.ProcessIdentity.GetCurrentSecurityIdentifier())
			{
				throw new SecurityException(SPResource.GetString("AccessDeniedInAdminServiceJobConstructor"));
			}
		}
		base.Validate();
	}
}
