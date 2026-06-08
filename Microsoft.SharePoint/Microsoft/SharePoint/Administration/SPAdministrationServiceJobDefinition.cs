using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000711 RID: 1809
	[Guid("8B686CB8-5D39-4307-9DD5-0EEEBBD00ADC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPAdministrationServiceJobDefinition : SPJobDefinition
	{
		// Token: 0x06004676 RID: 18038 RVA: 0x0022D439 File Offset: 0x0022B639
		protected SPAdministrationServiceJobDefinition()
		{
		}

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x0022D441 File Offset: 0x0022B641
		internal static bool AllowTimerUpdate
		{
			get
			{
				return SPAdministrationServiceJobDefinition.s_AllowTimerUpdate;
			}
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x0022D448 File Offset: 0x0022B648
		protected SPAdministrationServiceJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
			: base(name, service, server, lockType)
		{
			if (!SPAdministrationServiceJobDefinition.s_AllowTimerUpdate && !(this is SPUpgradeJobDefinition) && !SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDeniedInAdminServiceJobConstructor", new object[] { base.GetType().AssemblyQualifiedName }));
			}
		}

		// Token: 0x06004679 RID: 18041 RVA: 0x0022D49C File Offset: 0x0022B69C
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
					SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = true;
					SPJobDefinition spjobDefinition = (SPJobDefinition)base.Clone();
					spjobDefinition.IsDisabled = !enable;
					spjobDefinition.Update();
					base.Initialize(spjobDefinition);
				}
				finally
				{
					SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = false;
				}
			}
			catch
			{
				SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = false;
				throw;
			}
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x0022D510 File Offset: 0x0022B710
		internal void ExecuteAdminJob(Guid targetInstanceId)
		{
			if (!base.WasCreated)
			{
				throw new InvalidOperationException();
			}
			SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = true;
			try
			{
				try
				{
					this.Execute(targetInstanceId);
				}
				finally
				{
					SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = false;
				}
			}
			catch
			{
				SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = false;
				throw;
			}
		}

		// Token: 0x0600467B RID: 18043 RVA: 0x0022D568 File Offset: 0x0022B768
		internal static void StartBackupRestoreThread(ThreadStart start)
		{
			if (!SPBackupRestoreJobDefinition.IsRunningOnCurrentThread || !SPAdministrationServiceJobDefinition.s_AllowTimerUpdate)
			{
				throw new InvalidOperationException();
			}
			Thread thread = new Thread(new ParameterizedThreadStart(SPAdministrationServiceJobDefinition.RunBackupRestoreThread));
			thread.Start(start);
		}

		// Token: 0x0600467C RID: 18044 RVA: 0x0022D5A4 File Offset: 0x0022B7A4
		private static void RunBackupRestoreThread(object startObject)
		{
			SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = true;
			try
			{
				try
				{
					ThreadStart threadStart = startObject as ThreadStart;
					threadStart();
				}
				finally
				{
					SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = false;
				}
			}
			catch
			{
				SPAdministrationServiceJobDefinition.s_AllowTimerUpdate = false;
				throw;
			}
		}

		// Token: 0x0600467D RID: 18045 RVA: 0x0022D5F4 File Offset: 0x0022B7F4
		protected override void Validate()
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				if (!SPAdministrationServiceJobDefinition.s_AllowTimerUpdate && !(this is SPUpgradeJobDefinition))
				{
					throw new SecurityException(SPResource.GetString("AccessDeniedInAdminServiceJobConstructor", new object[0]));
				}
				if (WindowsIdentity.GetCurrent().User != base.Farm.TimerService.ProcessIdentity.GetCurrentSecurityIdentifier())
				{
					throw new SecurityException(SPResource.GetString("AccessDeniedInAdminServiceJobConstructor", new object[0]));
				}
			}
			base.Validate();
		}

		// Token: 0x04002CA0 RID: 11424
		[ThreadStatic]
		private static bool s_AllowTimerUpdate;
	}
}
