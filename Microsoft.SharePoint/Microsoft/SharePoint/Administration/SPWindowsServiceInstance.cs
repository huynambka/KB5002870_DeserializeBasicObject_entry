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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200071E RID: 1822
	[Guid("8BDB8089-6251-4c1e-85FD-8B3C6355C5BA")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWindowsServiceInstance : SPServiceInstance
	{
		// Token: 0x060046F2 RID: 18162 RVA: 0x0022F816 File Offset: 0x0022DA16
		public SPWindowsServiceInstance()
		{
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x0022F81E File Offset: 0x0022DA1E
		public SPWindowsServiceInstance(string name, SPServer server, SPWindowsService service)
			: base(name, server, service)
		{
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x0022F829 File Offset: 0x0022DA29
		public override void Provision()
		{
			this.Provision(true);
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x0022F868 File Offset: 0x0022DA68
		public void Provision(bool start)
		{
			bool provisionUpdateStatus = this.ProvisionUpdateStatus;
			SPObjectStatus previousStatus = this.Status;
			if (provisionUpdateStatus)
			{
				base.RunWithConcurrencyRetries(delegate
				{
					this.Status = SPObjectStatus.Provisioning;
					this.Update();
				});
			}
			try
			{
				SPWindowsServiceInstance.Enable(base.Service.Name, this.ProvisionAutoStart);
				this.ProvisionCredentials();
				if (start)
				{
					this.Start();
				}
				base.Provision();
			}
			catch
			{
				if (provisionUpdateStatus)
				{
					base.RunWithConcurrencyRetries(delegate
					{
						this.Status = previousStatus;
						this.Update();
					});
				}
				throw;
			}
		}

		// Token: 0x060046F6 RID: 18166 RVA: 0x0022F910 File Offset: 0x0022DB10
		public override void Unprovision()
		{
			SPWindowsServiceInstance.Disable(base.Service.Name);
			base.Unprovision();
		}

		// Token: 0x060046F7 RID: 18167 RVA: 0x0022F928 File Offset: 0x0022DB28
		public void Start()
		{
			try
			{
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdvApi32.StartService(base.Service.Name);
				}
				else
				{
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
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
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
				catch (Win32Exception ex)
				{
					if (5 == ex.NativeErrorCode)
					{
						throw new InvalidOperationException(SPResource.GetString("FixBadPasswordWithPowerShell", new object[] { managedAccount.Username }));
					}
				}
				throw;
			}
		}

		// Token: 0x060046F8 RID: 18168 RVA: 0x0022FA14 File Offset: 0x0022DC14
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
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x0022FA90 File Offset: 0x0022DC90
		internal bool IsRunning()
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				return SPAdvApi32.IsServiceRunning(base.Service.Name);
			}
			bool flag2;
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				bool flag = false;
				if (!administrationOperation.DoIsWindowsServiceRunning(base.Service.Name, out flag))
				{
					throw new InvalidOperationException(base.Service.Name);
				}
				flag2 = flag;
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			return flag2;
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x0022FB10 File Offset: 0x0022DD10
		internal void ProvisionCredentials()
		{
			(base.Service as SPWindowsService).ProcessIdentity.Provision();
			if (base.GetType().IsDefined(typeof(ReadPerformanceCounterPrivilegeAttribute), true))
			{
				this.GrantPermissionToReadPerformanceCounters();
			}
			if (base.GetType().IsDefined(typeof(StartEventTraceSessionPrivilegeAttribute), true))
			{
				this.GrantPermissionToStartEventTraceSession();
			}
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x0022FB70 File Offset: 0x0022DD70
		protected internal static bool IsDisabled(string serviceName)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				return SPAdvApi32.GetServiceStartupType(serviceName) == 4;
			}
			bool flag2;
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				bool flag = false;
				if (!administrationOperation.DoIsWindowsServiceDisabled(serviceName, out flag))
				{
					throw new InvalidOperationException(serviceName);
				}
				flag2 = flag;
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			return flag2;
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x0022FBD4 File Offset: 0x0022DDD4
		public static void Disable(string serviceName)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdvApi32.SetServiceStartupType(serviceName, 4);
				SPAdvApi32.StopService(serviceName);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoDisableWindowsService(serviceName);
		}

		// Token: 0x060046FD RID: 18173 RVA: 0x0022FC08 File Offset: 0x0022DE08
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

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x0022FC39 File Offset: 0x0022DE39
		protected virtual bool ProvisionAutoStart
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x0022FC3C File Offset: 0x0022DE3C
		internal void GrantPermissionToReadPerformanceCounters()
		{
			SPProcessIdentity processIdentity = (base.Service as SPWindowsService).ProcessIdentity;
			if (!processIdentity.CanMonitorPerformanceCounters)
			{
				ULS.SendTraceTag(1439444U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Adding service account {0} to PerformanceMonitoringUsers {1}", new object[] { processIdentity.Username, base.Instance }));
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					processIdentity.AddToBuiltInGroup(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid);
					return;
				}
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoAddToPerfMonUserGroup(processIdentity.Username);
			}
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x0022FCC0 File Offset: 0x0022DEC0
		internal void GrantPermissionToStartEventTraceSession()
		{
			SPProcessIdentity processIdentity = (base.Service as SPWindowsService).ProcessIdentity;
			if (processIdentity.CurrentIdentityType != IdentityType.LocalService && processIdentity.CurrentIdentityType != IdentityType.LocalSystem && processIdentity.CurrentIdentityType != IdentityType.NetworkService && !processIdentity.IsMemberOfAdminGroup())
			{
				ULS.SendTraceTag(1439445U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Adding service account {0} to PerformanceLoggingUsers {1}", new object[] { processIdentity.Username, base.Instance }));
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
}
