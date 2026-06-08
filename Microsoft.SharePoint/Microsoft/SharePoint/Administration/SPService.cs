using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200071A RID: 1818
	[Guid("DACA2A15-B9B5-43da-BEA3-6B75FBE3A883")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPService : SPPersistedUpgradableObject
	{
		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x060046B0 RID: 18096 RVA: 0x0022EB64 File Offset: 0x0022CD64
		public SPServiceInstanceDependencyCollection Instances
		{
			get
			{
				return new SPServiceInstanceDependencyCollection(this);
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x060046B1 RID: 18097 RVA: 0x0022EB6C File Offset: 0x0022CD6C
		public SPServiceApplicationCollection Applications
		{
			get
			{
				if (this.m_ServiceApplicationCollection == null)
				{
					this.m_ServiceApplicationCollection = new SPServiceApplicationCollection(this);
				}
				return this.m_ServiceApplicationCollection;
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x060046B2 RID: 18098 RVA: 0x0022EB88 File Offset: 0x0022CD88
		public virtual bool Required
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x060046B3 RID: 18099 RVA: 0x0022EB8B File Offset: 0x0022CD8B
		public virtual bool SystemService
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x060046B4 RID: 18100 RVA: 0x0022EB8E File Offset: 0x0022CD8E
		public virtual bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x060046B5 RID: 18101 RVA: 0x0022EB91 File Offset: 0x0022CD91
		// (set) Token: 0x060046B6 RID: 18102 RVA: 0x0022EBAB File Offset: 0x0022CDAB
		public virtual bool AutoProvision
		{
			get
			{
				return this.Required || this.SystemService || this.m_AutoProvision;
			}
			set
			{
				this.m_AutoProvision = value;
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x060046B7 RID: 18103 RVA: 0x0022EBB4 File Offset: 0x0022CDB4
		internal SPActionLink DisableAutoProvisionLink
		{
			get
			{
				string @string = SPResource.GetString("DisableServiceAutoProvisionPrompt", new object[] { this.TypeName });
				return new SPActionLink(SPActionLinkType.ObjectModel, null, @string);
			}
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x060046B8 RID: 18104 RVA: 0x0022EBE5 File Offset: 0x0022CDE5
		public bool? CompliantWithMinRole
		{
			get
			{
				return SPServerRoleManager.IsServiceCompliantWithMinRole(this);
			}
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x0022EBED File Offset: 0x0022CDED
		public virtual string Description
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x060046BA RID: 18106 RVA: 0x0022EBF4 File Offset: 0x0022CDF4
		public SPService()
		{
		}

		// Token: 0x060046BB RID: 18107 RVA: 0x0022EBFC File Offset: 0x0022CDFC
		protected SPService(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x060046BC RID: 18108 RVA: 0x0022EC08 File Offset: 0x0022CE08
		public override void Delete()
		{
			foreach (SPJobDefinition spjobDefinition in this.JobDefinitions)
			{
				spjobDefinition.Delete();
			}
			base.Delete();
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x060046BD RID: 18109 RVA: 0x0022EC5C File Offset: 0x0022CE5C
		public SPJobDefinitionCollection JobDefinitions
		{
			get
			{
				SPJobDefinitionCollection spjobDefinitionCollection = this.m_JobDefinitions;
				if (spjobDefinitionCollection == null)
				{
					spjobDefinitionCollection = new SPJobDefinitionCollection(this);
					this.m_JobDefinitions = spjobDefinitionCollection;
				}
				return spjobDefinitionCollection;
			}
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x060046BE RID: 18110 RVA: 0x0022EC82 File Offset: 0x0022CE82
		public SPRunningJobCollection RunningJobs
		{
			get
			{
				return new SPRunningJobCollection(this);
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x060046BF RID: 18111 RVA: 0x0022EC8A File Offset: 0x0022CE8A
		public IEnumerable<SPJobHistory> JobHistoryEntries
		{
			get
			{
				return new SPJobHistoryEntries(this);
			}
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x060046C0 RID: 18112 RVA: 0x0022EC92 File Offset: 0x0022CE92
		internal virtual bool IsMonitorable
		{
			get
			{
				return this.Status == SPObjectStatus.Online && this.HasOnlineInstances();
			}
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x060046C1 RID: 18113 RVA: 0x0022EE74 File Offset: 0x0022D074
		internal static IEnumerable<SPService> MonitoredServices
		{
			get
			{
				foreach (SPService svc in SPFarm.Local.Services)
				{
					if (!svc.IsMonitorable)
					{
						ULS.SendTraceTag(1718368304U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Skipping the check of the {0} service.  It is not monitorable, offline or has no online service instances.", new object[]
						{
							svc.ToString(),
							svc.Status
						});
					}
					else
					{
						yield return svc;
					}
				}
				yield break;
			}
		}

		// Token: 0x060046C2 RID: 18114 RVA: 0x0022EE8A File Offset: 0x0022D08A
		public virtual SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
		{
			return null;
		}

		// Token: 0x060046C3 RID: 18115 RVA: 0x0022EE8D File Offset: 0x0022D08D
		public virtual SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType)
		{
			return SPCreateApplicationOptions.Default;
		}

		// Token: 0x060046C4 RID: 18116 RVA: 0x0022EE90 File Offset: 0x0022D090
		public bool IsUserLicensedForEntity(string licensableEntity)
		{
			List<string> list;
			return !base.Farm.UserLicensingEnabled || !base.Farm.UserLicenseClaimsManager.GetUserLicenses(out list) || base.Farm.UserLicensableEntityMappingManager.IsUserLicensedForEntity(list, licensableEntity);
		}

		// Token: 0x060046C5 RID: 18117 RVA: 0x0022EED4 File Offset: 0x0022D0D4
		protected Dictionary<string, string> GetPreconfiguredDatabaseInfo(string role, int farmId)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = string.Concat(new string[]
			{
				"DB-",
				role,
				"-",
				farmId.ToString(),
				"-"
			});
			foreach (string text2 in base.Farm.InitializationSettings.Keys)
			{
				if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					string[] array = text2.Split(new char[] { '-' });
					if (array.Length != 5 || array[4].Length == 0)
					{
						ULS.SendTraceTag(5002441U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found farm initialization key that looks like a DB, but cannot be parsed: {0}", new object[] { text2 });
					}
					else
					{
						string text3 = array[4];
						string value = base.Farm.InitializationSettings.GetValue<string>(text2);
						ULS.SendTraceTag(5002442U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found preconfigured DB, DBName: {0}, DBServer: {1}", new object[] { text3, value });
						dictionary[text3] = value;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060046C6 RID: 18118 RVA: 0x0022F01C File Offset: 0x0022D21C
		protected bool GetFirstPreconfiguredDatabase(string role, int farmId, out string dbName, out string dbServer)
		{
			dbName = null;
			dbServer = null;
			Dictionary<string, string> preconfiguredDatabaseInfo = this.GetPreconfiguredDatabaseInfo(role, farmId);
			if (preconfiguredDatabaseInfo.Count == 0)
			{
				ULS.SendTraceTag(5268756U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "No preconfigured service DB name found.");
				return false;
			}
			dbName = preconfiguredDatabaseInfo.Keys.First<string>();
			if (preconfiguredDatabaseInfo.Count > 1)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in preconfiguredDatabaseInfo.Keys)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "DB:{0},Server:{1};", new object[]
					{
						text,
						preconfiguredDatabaseInfo[text]
					});
				}
				ULS.SendTraceTag(5268757U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Multiple ({0}) preconfigured service DB names found.  Using first one ({1}).  DBs: {2}.", new object[]
				{
					preconfiguredDatabaseInfo.Count,
					dbName,
					stringBuilder.ToString()
				});
			}
			dbServer = preconfiguredDatabaseInfo[dbName];
			return true;
		}

		// Token: 0x060046C7 RID: 18119 RVA: 0x0022F130 File Offset: 0x0022D330
		private bool HasOnlineInstances()
		{
			foreach (SPServiceInstance spserviceInstance in this.Instances)
			{
				if (spserviceInstance.Status == SPObjectStatus.Online)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x0022F188 File Offset: 0x0022D388
		internal bool HasInstances()
		{
			return this.Instances != null && this.Instances.Count > 0;
		}

		// Token: 0x060046C9 RID: 18121 RVA: 0x0022F1A2 File Offset: 0x0022D3A2
		internal bool HasApplications()
		{
			return this.Applications != null && this.Applications.Count > 0;
		}

		// Token: 0x060046CA RID: 18122 RVA: 0x0022F1BC File Offset: 0x0022D3BC
		internal virtual void ProvisionInCustomRoles()
		{
			string text = string.Empty;
			Guid guid = Guid.Empty;
			try
			{
				foreach (SPServiceInstance spserviceInstance in this.Instances)
				{
					text = spserviceInstance.Server.Name;
					guid = spserviceInstance.Server.Id;
					if (!SPServerRoleManager.IsManagedRole(spserviceInstance.Server.Role) && (SPObjectStatus.Disabled == spserviceInstance.Status || SPObjectStatus.Offline == spserviceInstance.Status))
					{
						new SPServiceInstanceJobDefinition(spserviceInstance, true)
						{
							Schedule = new SPOneTimeSchedule(DateTime.Now)
						}.Update();
						ULS.SendTraceTag(20246687U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Started provisioning {0} on farm server name: '{1}', Id: '{2}'.", new object[]
						{
							this.TypeName,
							text,
							guid.ToString()
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20246688U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to provision {0} on farm server name: '{1}', Id: '{2}'.", new object[]
				{
					this.TypeName,
					text,
					guid.ToString()
				});
				throw ex;
			}
		}

		// Token: 0x060046CB RID: 18123 RVA: 0x0022F308 File Offset: 0x0022D508
		internal virtual void UnprovisionInCustomRoles()
		{
			string text = string.Empty;
			Guid guid = Guid.Empty;
			try
			{
				foreach (SPServiceInstance spserviceInstance in this.Instances)
				{
					text = spserviceInstance.Server.Name;
					guid = spserviceInstance.Server.Id;
					if (!SPServerRoleManager.IsManagedRole(spserviceInstance.Server.Role) && spserviceInstance.Status == SPObjectStatus.Online)
					{
						new SPServiceInstanceJobDefinition(spserviceInstance, false)
						{
							Schedule = new SPOneTimeSchedule(DateTime.Now)
						}.Update();
						ULS.SendTraceTag(20246689U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Started unprovisioning {0} on farm server name: '{1}', Id: '{2}'.", new object[]
						{
							this.TypeName,
							text,
							guid.ToString()
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20246690U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to unprovision {0} on farm server name: '{1}', Id: '{2}'.", new object[]
				{
					this.TypeName,
					text,
					guid.ToString()
				});
				throw ex;
			}
		}

		// Token: 0x04002CB0 RID: 11440
		private SPJobDefinitionCollection m_JobDefinitions;

		// Token: 0x04002CB1 RID: 11441
		[Persisted]
		private bool m_AutoProvision;

		// Token: 0x04002CB2 RID: 11442
		private SPServiceApplicationCollection m_ServiceApplicationCollection;
	}
}
