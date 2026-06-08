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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ACA RID: 2762
	[Guid("80A8FEC4-3AD8-4a0e-8958-BFFFD93241BD")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTimerServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x170021E0 RID: 8672
		// (get) Token: 0x060074DF RID: 29919 RVA: 0x0035E390 File Offset: 0x0035C590
		// (set) Token: 0x060074E0 RID: 29920 RVA: 0x0035E398 File Offset: 0x0035C598
		public bool AllowServiceJobs
		{
			get
			{
				return this.m_allowServiceJobs;
			}
			set
			{
				this.m_allowServiceJobs = value;
			}
		}

		// Token: 0x170021E1 RID: 8673
		// (get) Token: 0x060074E1 RID: 29921 RVA: 0x0035E3A1 File Offset: 0x0035C5A1
		// (set) Token: 0x060074E2 RID: 29922 RVA: 0x0035E3AC File Offset: 0x0035C5AC
		public bool AllowContentDatabaseJobs
		{
			get
			{
				return this.m_allowContentDatabaseJobs;
			}
			set
			{
				if (!value)
				{
					List<string> list = new List<string>();
					foreach (SPService spservice in base.Farm.Services)
					{
						SPWebService spwebService = spservice as SPWebService;
						if (!(spwebService == null))
						{
							foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
							{
								foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
								{
									if (spcontentDatabase != null && spcontentDatabase.PreferredTimerServiceInstance == this)
									{
										list.Add(spcontentDatabase.DisplayName);
									}
								}
							}
						}
					}
					if (list.Count > 0)
					{
						throw new SPException(SPResource.GetString("UsedAsPreferredServer", new object[]
						{
							base.Server.DisplayName,
							string.Join(",", list.ToArray())
						}));
					}
				}
				this.m_allowContentDatabaseJobs = value;
			}
		}

		// Token: 0x170021E2 RID: 8674
		// (get) Token: 0x060074E3 RID: 29923 RVA: 0x0035E50C File Offset: 0x0035C70C
		internal static SPTimerServiceInstance Local
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPTimerServiceInstance>();
			}
		}

		// Token: 0x060074E4 RID: 29924 RVA: 0x0035E51D File Offset: 0x0035C71D
		public SPTimerServiceInstance()
		{
		}

		// Token: 0x060074E5 RID: 29925 RVA: 0x0035E533 File Offset: 0x0035C733
		internal SPTimerServiceInstance(string name, SPServer server, SPTimerService service)
			: base(name, server, service)
		{
		}

		// Token: 0x060074E6 RID: 29926 RVA: 0x0035E54C File Offset: 0x0035C74C
		internal static void GrantPermissionToReadMetaBase()
		{
			if (Environment.OSVersion.Version.Major >= 6)
			{
				string text = string.Empty;
				try
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "NT Service\\{0}", new object[] { SPConstants.TimerServiceName });
					string text3 = string.Format(CultureInfo.InvariantCulture, "{0}\\inetsrv\\config", new object[] { Environment.SystemDirectory });
					ULS.SendTraceTag(1635149169U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Setting sidtype to unrestricted on {0} service", new object[] { SPConstants.TimerServiceName }));
					string text4 = string.Format(CultureInfo.InvariantCulture, "sidtype {0} unrestricted", new object[] { SPConstants.TimerServiceName });
					using (Process process = new Process())
					{
						process.StartInfo.FileName = string.Format(CultureInfo.InvariantCulture, "{0}\\sc.exe", new object[] { Environment.SystemDirectory });
						process.StartInfo.Arguments = text4;
						process.StartInfo.UseShellExecute = false;
						process.StartInfo.RedirectStandardOutput = true;
						process.StartInfo.CreateNoWindow = true;
						ULS.SendTraceTag(1681339753U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Launching... {0} {1}", new object[]
						{
							process.StartInfo.FileName,
							process.StartInfo.Arguments
						}));
						process.Start();
						text = process.StandardOutput.ReadToEnd();
						process.WaitForExit();
						ULS.SendTraceTag(1635149170U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Output from sc.exe: {0}", new object[] { text }));
					}
					ULS.SendTraceTag(1635149171U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Granting enough priviledge to {0} to read from IIS metabase", new object[] { SPConstants.TimerServiceName }));
					NTAccount ntaccount = new NTAccount(text2);
					SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
					DirectoryInfo directoryInfo = new DirectoryInfo(text3);
					DirectorySecurity accessControl = directoryInfo.GetAccessControl();
					accessControl.AddAccessRule(new FileSystemAccessRule(securityIdentifier, FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directoryInfo.SetAccessControl(accessControl);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1635149172U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "An error occured when granting enough priviledge to {0} to read from IIS metabase. {1}", new object[]
					{
						SPConstants.TimerServiceName,
						ex
					}));
					throw;
				}
			}
		}

		// Token: 0x060074E7 RID: 29927 RVA: 0x0035E814 File Offset: 0x0035CA14
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			this.m_allowServiceJobs = base.Farm.InitializationSettings.GetValueOrDefault<bool>("AllowServiceTimerJobs", true);
			this.m_allowContentDatabaseJobs = base.Farm.InitializationSettings.GetValueOrDefault<bool>("AllowContentDatabaseJobs", true);
		}

		// Token: 0x060074E8 RID: 29928 RVA: 0x0035E854 File Offset: 0x0035CA54
		public override void Provision()
		{
			base.Provision(false);
			SPTimerServiceInstance.GrantPermissionToReadMetaBase();
			base.GrantPermissionToReadPerformanceCounters();
			base.GrantPermissionToStartEventTraceSession();
			SPAdvApi32.EnableFailureActionsForServiceErrors(base.Service.Name);
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x060074E9 RID: 29929 RVA: 0x0035E88C File Offset: 0x0035CA8C
		internal void ProvisionInternal(SecureString sstrPassword, bool isRunningInTimer)
		{
			SPProcessIdentity processIdentity = (base.Service as SPTimerService).ProcessIdentity;
			processIdentity.ProvisionInternal(sstrPassword, isRunningInTimer);
		}

		// Token: 0x060074EA RID: 29930 RVA: 0x0035E8B2 File Offset: 0x0035CAB2
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.DistributedCache == serverRole || SPServerRole.Search == serverRole || SPServerRole.Custom == serverRole;
		}

		// Token: 0x060074EB RID: 29931 RVA: 0x0035E8CE File Offset: 0x0035CACE
		public override void Unprovision()
		{
			this.RemovePreferredTimerServiceInstances();
			base.Unprovision();
		}

		// Token: 0x060074EC RID: 29932 RVA: 0x0035E8DC File Offset: 0x0035CADC
		public override void Delete()
		{
			this.RemovePreferredTimerServiceInstances();
			base.Delete();
		}

		// Token: 0x060074ED RID: 29933 RVA: 0x0035E8EC File Offset: 0x0035CAEC
		private void RemovePreferredTimerServiceInstances()
		{
			if (!SPKillSwitch.IsActivated(new Guid("365acb91-5646-417d-9d5b-4aef32f3d776"), "3/30/2017", "Remove Preferred Content Databases from timer service instance"))
			{
				foreach (SPContentDatabase spcontentDatabase in new SPPersistedDependencyCollection<SPContentDatabase>(this))
				{
					if (spcontentDatabase.PreferredTimerServiceInstance == this)
					{
						ULS.SendTraceTag(22418648U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing the PreferredTimerService Instance property on [{0}] ", new object[] { spcontentDatabase.Name });
						spcontentDatabase.PreferredTimerServiceInstance = null;
						spcontentDatabase.Update();
					}
					else
					{
						ULS.SendTraceTag(22418649U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "PreferredTimerServiceInstance was not set to this timerservice on database [{0}]. The database has a dependency to this timerservice instance for an other reason. ", new object[] { spcontentDatabase.Name });
					}
				}
			}
		}

		// Token: 0x0400437C RID: 17276
		[Persisted]
		private bool m_allowContentDatabaseJobs = true;

		// Token: 0x0400437D RID: 17277
		[Persisted]
		private bool m_allowServiceJobs = true;
	}
}
