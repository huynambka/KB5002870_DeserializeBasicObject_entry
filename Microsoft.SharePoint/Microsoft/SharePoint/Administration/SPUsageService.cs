using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C39 RID: 3129
	[Guid("1db73734-b107-49f9-bb4b-9802a9ff2b6e")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageService : SPService, IServiceStaticDeployment, IServiceAdministration
	{
		// Token: 0x0600865B RID: 34395 RVA: 0x003BCAA8 File Offset: 0x003BACA8
		public SPUsageService()
		{
		}

		// Token: 0x0600865C RID: 34396 RVA: 0x003BCAB0 File Offset: 0x003BACB0
		public SPUsageService(SPFarm farm)
			: this(SPConstants.DefaultLocalObjectName, farm)
		{
		}

		// Token: 0x0600865D RID: 34397 RVA: 0x003BCABE File Offset: 0x003BACBE
		internal SPUsageService(string name, SPFarm farm)
			: base(name, farm)
		{
			this.Status = SPObjectStatus.Offline;
		}

		// Token: 0x170027F6 RID: 10230
		// (get) Token: 0x0600865E RID: 34398 RVA: 0x003BCACF File Offset: 0x003BACCF
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPUsageServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x170027F7 RID: 10231
		// (get) Token: 0x0600865F RID: 34399 RVA: 0x003BCAE1 File Offset: 0x003BACE1
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageServiceDescription", new object[0]);
			}
		}

		// Token: 0x170027F8 RID: 10232
		// (get) Token: 0x06008660 RID: 34400 RVA: 0x003BCAF3 File Offset: 0x003BACF3
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170027F9 RID: 10233
		// (get) Token: 0x06008661 RID: 34401 RVA: 0x003BCAF6 File Offset: 0x003BACF6
		public string UsageLogDir
		{
			get
			{
				return this.UsageManager.UsageLogDir;
			}
		}

		// Token: 0x170027FA RID: 10234
		// (get) Token: 0x06008662 RID: 34402 RVA: 0x003BCB03 File Offset: 0x003BAD03
		public uint UsageLogMaxSpaceGB
		{
			get
			{
				return this.UsageManager.UsageLogMaxSpaceGB;
			}
		}

		// Token: 0x170027FB RID: 10235
		// (get) Token: 0x06008663 RID: 34403 RVA: 0x003BCB10 File Offset: 0x003BAD10
		public uint UsageLogCutTime
		{
			get
			{
				return this.UsageManager.UsageLogCutTime;
			}
		}

		// Token: 0x170027FC RID: 10236
		// (get) Token: 0x06008664 RID: 34404 RVA: 0x003BCB1D File Offset: 0x003BAD1D
		public bool LoggingEnabled
		{
			get
			{
				return this.UsageManager.LoggingEnabled;
			}
		}

		// Token: 0x170027FD RID: 10237
		// (get) Token: 0x06008665 RID: 34405 RVA: 0x003BCB2A File Offset: 0x003BAD2A
		public uint UsageLogMaxFileSize
		{
			get
			{
				return this.UsageManager.UsageLogMaxFileSize;
			}
		}

		// Token: 0x170027FE RID: 10238
		// (get) Token: 0x06008666 RID: 34406 RVA: 0x003BCB37 File Offset: 0x003BAD37
		public SPUsageManager UsageManager
		{
			get
			{
				this.m_UsageManager = SPUsageManager.Local;
				if (this.m_UsageManager == null)
				{
					throw new ArgumentNullException("SPUsageManager.Local");
				}
				return this.m_UsageManager;
			}
		}

		// Token: 0x170027FF RID: 10239
		// (get) Token: 0x06008667 RID: 34407 RVA: 0x003BCB63 File Offset: 0x003BAD63
		public static SPUsageService Local
		{
			get
			{
				return SPUsageService.GetService();
			}
		}

		// Token: 0x06008668 RID: 34408 RVA: 0x003BCB6C File Offset: 0x003BAD6C
		public override void Provision()
		{
			ULS.SendTraceTag(943010665U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service provisioning.");
			this.EnsureUsageManager();
			this.ProvisionTimerJobs();
			SPUsageService.RegisterUsageTypes();
			ULS.SendTraceTag(943010666U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Set usage service status to Online.");
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(943010667U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage service provisioning.");
		}

		// Token: 0x06008669 RID: 34409 RVA: 0x003BCBDC File Offset: 0x003BADDC
		public override void Unprovision()
		{
			ULS.SendTraceTag(943010668U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service unprovisioning.");
			this.RemoveTimerJobs();
			this.RemoveApplications();
			this.UnprovisionServiceInstances();
			base.Unprovision();
			ULS.SendTraceTag(943010669U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage service unprovisioning.");
		}

		// Token: 0x0600866A RID: 34410 RVA: 0x003BCC30 File Offset: 0x003BAE30
		public static bool IsLoggingEnabled(SPUsageApplication usageApplication)
		{
			SPUsageManager local = SPUsageManager.Local;
			return !(local == null) && !(usageApplication == null) && local.LoggingEnabled;
		}

		// Token: 0x0600866B RID: 34411 RVA: 0x003BCC60 File Offset: 0x003BAE60
		public static SPUsageApplication EnsureApplication()
		{
			ULS.SendTraceTag(1630614650U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ensuring existence of usage application in current farm...");
			SPUsageService local = SPUsageService.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SPUsageServiceNotFoundExceptionMessage", new object[0]));
			}
			local.ProvisionUsageServiceInstances();
			SPUsageApplication spusageApplication;
			if (local.Applications != null && local.Applications.Count > 0)
			{
				foreach (SPServiceApplication spserviceApplication in local.Applications)
				{
					spusageApplication = spserviceApplication as SPUsageApplication;
					if (spusageApplication != null)
					{
						ULS.SendTraceTag(1630614832U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Found existing usage application named '{0}' in current farm.", new object[] { spusageApplication.Name });
						spusageApplication.Provision();
						return spusageApplication;
					}
				}
			}
			string text = SPUsageApplication.GenerateUniqueName();
			SPDatabaseParameters spdatabaseParameters = SPDatabaseParameters.CreateParameters(text, SPDatabaseParameterOptions.ResolveNameConflict);
			spusageApplication = local.ProvisionApplicationAndProxy(text, spdatabaseParameters);
			ULS.SendTraceTag(1630614833U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ensured existence of usage application named '{0}' in current farm.", new object[] { spusageApplication.Name });
			return spusageApplication;
		}

		// Token: 0x0600866C RID: 34412 RVA: 0x003BCD94 File Offset: 0x003BAF94
		internal static SPUsageService GetService()
		{
			return SPUsageService.GetService(SPFarm.Local);
		}

		// Token: 0x0600866D RID: 34413 RVA: 0x003BCDA0 File Offset: 0x003BAFA0
		internal static SPUsageService GetService(SPFarm farm)
		{
			if (null == farm)
			{
				return null;
			}
			return farm.Services.GetValue<SPUsageService>(SPConstants.DefaultLocalObjectName);
		}

		// Token: 0x0600866E RID: 34414 RVA: 0x003BCDBD File Offset: 0x003BAFBD
		internal T GetUsageJobDefinition<T>() where T : SPJobDefinition, new()
		{
			return base.JobDefinitions.GetValue<T>(SPConstants.DefaultLocalObjectName);
		}

		// Token: 0x0600866F RID: 34415 RVA: 0x003BCDCF File Offset: 0x003BAFCF
		internal T GetUsageJobDefinition<T>(string objectName) where T : SPJobDefinition, new()
		{
			return base.JobDefinitions.GetValue<T>(objectName);
		}

		// Token: 0x06008670 RID: 34416 RVA: 0x003BCDE0 File Offset: 0x003BAFE0
		internal SPUsageManager EnsureUsageManager()
		{
			ULS.SendTraceTag(943207538U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensuring creation of Usage Manager.");
			SPUsageManager spusageManager = base.Farm.GetChild<SPUsageManager>();
			if (spusageManager == null)
			{
				ULS.SendTraceTag(943207539U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage Manager does not exist, creating...");
				spusageManager = new SPUsageManager(base.Farm);
				spusageManager.Update(true);
				ULS.SendTraceTag(1630890549U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provisioning Usage Manager...");
				spusageManager.Provision();
			}
			ULS.SendTraceTag(943207540U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensured creation of Usage Manager.");
			return spusageManager;
		}

		// Token: 0x06008671 RID: 34417 RVA: 0x003BCE74 File Offset: 0x003BB074
		internal SPUsageApplication ProvisionApplicationAndProxy(string usageApplicationName, SPDatabaseParameters usageDatabaseParameters)
		{
			if (string.IsNullOrEmpty(usageApplicationName))
			{
				throw new ArgumentNullException("usageApplicationName");
			}
			if (usageDatabaseParameters == null)
			{
				throw new ArgumentNullException("usageDatabaseParameters");
			}
			ULS.SendTraceTag(1630614834U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Start provision for usage proxy and application named '{0}'.", new object[] { usageApplicationName });
			SPUsageApplication spusageApplication = null;
			SPServiceApplicationProxy spserviceApplicationProxy = null;
			try
			{
				ULS.SendTraceTag(1630614835U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application named '{0}'.", new object[] { usageApplicationName });
				spusageApplication = SPUsageApplication.Create(usageApplicationName, this, usageDatabaseParameters);
				ULS.SendTraceTag(1630614836U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application proxy named '{0}'.", new object[] { usageApplicationName });
				spserviceApplicationProxy = ((IServiceAdministration)this).CreateProxy(spusageApplication.Name, spusageApplication, null);
				ULS.SendTraceTag(1630614837U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Adding usage application proxy named '{0}' to default group.", new object[] { usageApplicationName });
				SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
				@default.Add(spserviceApplicationProxy);
				@default.Update();
				ULS.SendTraceTag(1630614838U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provisioning usage application named '{0}'.", new object[] { usageApplicationName });
				spusageApplication.Provision();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630614839U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provision of proxy and usage application named '{0}' failed. Exception: '{1}'.", new object[] { usageApplicationName, ex });
				if (spserviceApplicationProxy != null && spserviceApplicationProxy.WasCreated)
				{
					spserviceApplicationProxy.Delete();
				}
				if (spusageApplication != null && spusageApplication.WasCreated)
				{
					spusageApplication.Unprovision(true);
					spusageApplication.Delete();
				}
				throw;
			}
			ULS.SendTraceTag(1630614840U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended provision for usage proxy and application named '{0}'.", new object[] { usageApplicationName });
			return spusageApplication;
		}

		// Token: 0x06008672 RID: 34418 RVA: 0x003BD02C File Offset: 0x003BB22C
		internal void ProvisionUsageServiceInstances()
		{
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				this.AutoProvision = true;
				this.Update();
			}
			List<SPTimerJobAsyncResult> list = new List<SPTimerJobAsyncResult>();
			foreach (SPServer spserver in base.Farm.Servers)
			{
				SPUsageServiceInstance value = spserver.ServiceInstances.GetValue<SPUsageServiceInstance>();
				if (!(value == null) && value.Status != SPObjectStatus.Online)
				{
					SPServiceAutoProvisionJobDefinition spserviceAutoProvisionJobDefinition = new SPServiceAutoProvisionJobDefinition(spserver, value.Service);
					SPTimerJobAsyncResult sptimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(spserviceAutoProvisionJobDefinition, SPConstants.DefaultAsynchronousJobTimeout, null, null);
					list.Add(sptimerJobAsyncResult);
				}
			}
			if (!SPManager.PeekIsUpgradeRunning() && SPFarm.Joined)
			{
				ULS.SendTraceTag(8938451U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Waiting for usage service instances provisioning jobs to complete.");
				foreach (SPTimerJobAsyncResult sptimerJobAsyncResult2 in list)
				{
					if (sptimerJobAsyncResult2 != null)
					{
						sptimerJobAsyncResult2.End();
					}
				}
				ULS.SendTraceTag(8938452U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage service instances provisioning jobs to complete.");
			}
		}

		// Token: 0x06008673 RID: 34419 RVA: 0x003BD154 File Offset: 0x003BB354
		internal static bool IsUsageReportingEnabled()
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local == null || !local.LoggingEnabled)
			{
				return false;
			}
			SPUsageService local2 = SPUsageService.Local;
			if (local2 == null)
			{
				return false;
			}
			SPUsageProcessingJobDefinition usageJobDefinition = local2.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
			return !(usageJobDefinition == null) && !usageJobDefinition.IsDisabled;
		}

		// Token: 0x06008674 RID: 34420 RVA: 0x003BD1AC File Offset: 0x003BB3AC
		internal static bool HasUsageProcessingJobRan()
		{
			SPUsageService local = SPUsageService.Local;
			if (local == null)
			{
				return false;
			}
			SPUsageProcessingJobDefinition usageJobDefinition = local.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
			return !(usageJobDefinition == null) && !usageJobDefinition.IsDisabled && DateTime.Compare(usageJobDefinition.LastRunTime, DateTime.MinValue) != 0;
		}

		// Token: 0x06008675 RID: 34421 RVA: 0x003BD1FC File Offset: 0x003BB3FC
		private void ProvisionTimerJobs()
		{
			ULS.SendTraceTag(6320161U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Ensuring that Usage data maintenance job is provisioned.");
			SPUsageMaintenanceJobDefinition spusageMaintenanceJobDefinition = this.GetUsageJobDefinition<SPUsageMaintenanceJobDefinition>(SPUsageMaintenanceJobDefinition.DefaultJobName);
			if (null == spusageMaintenanceJobDefinition)
			{
				ULS.SendTraceTag(6320162U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data maintenance job is being provisioned.");
				spusageMaintenanceJobDefinition = new SPUsageMaintenanceJobDefinition(this);
				spusageMaintenanceJobDefinition.Update(true);
			}
			ULS.SendTraceTag(6320163U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data maintenance job has been provisioned.");
			ULS.SendTraceTag(943010670U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Ensuring that Usage data import job is provisioned.");
			SPUsageImportJobDefinition spusageImportJobDefinition = this.GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
			if (null == spusageImportJobDefinition)
			{
				ULS.SendTraceTag(943010671U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data import job is being provisioned.");
				spusageImportJobDefinition = new SPUsageImportJobDefinition(this);
				spusageImportJobDefinition.Update(true);
			}
			ULS.SendTraceTag(943010672U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data import job has been provisioned.");
			ULS.SendTraceTag(943010673U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Ensuring that Usage processing job is provisioned.");
			SPUsageProcessingJobDefinition usageJobDefinition = this.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
			if (null == usageJobDefinition)
			{
				ULS.SendTraceTag(943010674U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage processing job is being provisioned.");
				new SPUsageProcessingJobDefinition(this)
				{
					IsDisabled = true
				}.Update(true);
			}
			ULS.SendTraceTag(943010675U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage processing job has been provisioned.");
		}

		// Token: 0x06008676 RID: 34422 RVA: 0x003BD340 File Offset: 0x003BB540
		internal void UnprovisionServiceInstances()
		{
			foreach (SPServiceInstance spserviceInstance in base.Instances)
			{
				ULS.SendTraceTag(943010676U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Unprovisioning usage service instance on server {0}.", new object[] { spserviceInstance.Server.Name });
				spserviceInstance.Unprovision();
				if (SPObjectStatus.Disabled != spserviceInstance.Status)
				{
					ULS.SendTraceTag(943010677U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Disabling usage service instance on server {0}.", new object[] { spserviceInstance.Server.Name });
					spserviceInstance.Status = SPObjectStatus.Disabled;
					spserviceInstance.Update();
				}
				ULS.SendTraceTag(943010678U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Unprovisioned usage service instance on server {0}.", new object[] { spserviceInstance.Server.Name });
			}
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				this.AutoProvision = false;
				this.Update();
			}
		}

		// Token: 0x06008677 RID: 34423 RVA: 0x003BD444 File Offset: 0x003BB644
		private void RemoveApplications()
		{
			foreach (SPServiceApplication spserviceApplication in base.Applications)
			{
				SPUsageApplication spusageApplication = (SPUsageApplication)spserviceApplication;
				spusageApplication.Delete();
			}
		}

		// Token: 0x06008678 RID: 34424 RVA: 0x003BD498 File Offset: 0x003BB698
		private void RemoveTimerJobs()
		{
			ULS.SendTraceTag(943010679U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service timer job unprovisioning.");
			SPUsageMaintenanceJobDefinition usageJobDefinition = this.GetUsageJobDefinition<SPUsageMaintenanceJobDefinition>(SPUsageMaintenanceJobDefinition.DefaultJobName);
			if (null != usageJobDefinition)
			{
				ULS.SendTraceTag(6320192U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage maintenance timer job.");
				usageJobDefinition.Delete();
				ULS.SendTraceTag(6320193U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage maintenance timer job.");
			}
			SPUsageImportJobDefinition usageJobDefinition2 = this.GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
			if (null != usageJobDefinition2)
			{
				ULS.SendTraceTag(943010680U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage import timer job.");
				usageJobDefinition2.Delete();
				ULS.SendTraceTag(943010681U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage import timer job.");
			}
			SPUsageProcessingJobDefinition usageJobDefinition3 = this.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
			if (null != usageJobDefinition3)
			{
				ULS.SendTraceTag(943010682U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage processing timer job.");
				usageJobDefinition3.Delete();
				ULS.SendTraceTag(943010913U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage processing timer job.");
			}
			ULS.SendTraceTag(943010914U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage service timer job unprovisioning.");
		}

		// Token: 0x06008679 RID: 34425 RVA: 0x003BD5A8 File Offset: 0x003BB7A8
		internal static void RegisterUsageTypes()
		{
			ULS.SendTraceTag(943010915U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin registration of usage providers.");
			bool flag = !SPGlobal.IsSPO;
			foreach (string text in SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition.Keys)
			{
				if (!flag || SPSimpleUsageEvent.OnPremEvents.Contains(text))
				{
					Dictionary<string, SPPersistedColumnDefinition> dictionary = SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition[text];
					List<SPPersistedColumnDefinition> list = new List<SPPersistedColumnDefinition>();
					foreach (SPPersistedColumnDefinition sppersistedColumnDefinition in dictionary.Values)
					{
						list.Add(sppersistedColumnDefinition);
					}
					if (flag && text == "SPUnifiedAuditEntry")
					{
						SPUsageService.InstallUsageDefinition<SPSimpleUsageEventLog>(SPFarm.Local, string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
						{
							SPResource.GetString("SPSimpleUsageEventLogDescription", new object[0]),
							text
						}), text, list, false);
					}
					else
					{
						SPUsageService.InstallUsageDefinition<SPSimpleUsageEventLog>(SPFarm.Local, string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
						{
							SPResource.GetString("SPSimpleUsageEventLogDescription", new object[0]),
							text
						}), text, list, true);
					}
				}
			}
			SPUsageService.InstallUsageDefinition<SPFileUsageDefinition>(SPFarm.Local, SPResource.GetString("SPFileUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPTimerJobUsageDefinition>(SPFarm.Local, SPResource.GetString("SPTimerJobUsageDefinitionDescription", new object[0]), string.Empty, null, true, true);
			SPUsageService.InstallUsageDefinition<SPRequestUsageDefinition>(SPFarm.Local, SPResource.GetString("SPRequestUsageDefinitionDescription", new object[0]), string.Empty, null, true, true);
			SPUsageService.InstallUsageDefinition<SPExportUsageDefinition>(SPFarm.Local, SPResource.GetString("ExportUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPImportUsageDefinition>(SPFarm.Local, SPResource.GetString("ImportUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPFeatureUsageDefinition>(SPFarm.Local, SPResource.GetString("SPFeatureUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPSqlExceptionsUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSqlExceptionsUsageDefinitionDescription", new object[0]), string.Empty, null, true, true);
			SPUsageService.InstallUsageDefinition<SPSqlIoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSqlIoUsageDefinitionDescription", new object[0]), string.Empty, null, false);
			SPUsageService.InstallUsageDefinition<SPSqlLatencyUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSqlLatencyUsageDefinitionDescription", new object[0]), string.Empty, null, false);
			SPUsageService.InstallUsageDefinition<SPAppUsageProvider>(SPFarm.Local, SPResource.GetString("SPAppUsageProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<RUMUsageProvider>(SPFarm.Local, SPResource.GetString("RUMUsageProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPBandwidthUsageDefinition>(SPFarm.Local, SPResource.GetString("SPBandwidthUsageDefinitionDescription", new object[0]), string.Empty, null, false);
			SPUsageService.InstallUsageDefinition<SPAnalyticsUsageDefinition>(SPFarm.Local, SPResource.GetString("SPAnalyticsUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPTenantLogUsageDefinition>(SPFarm.Local, SPResource.GetString("SPTenantLogUsageDefinitionDescription", new object[0]), string.Empty, null, false);
			SPUsageService.InstallUsageDefinition<SPUserProfileADImportUsageDefinition>(SPFarm.Local, SPResource.GetString("SPUserProfileADImportUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPTaskUsageDefinition>(SPFarm.Local, SPResource.GetString("SPTaskUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPClientServiceRequestUsageDefinition>(SPFarm.Local, SPResource.GetString("SPClientServiceRequestUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPClientServiceActionUsageDefinition>(SPFarm.Local, SPResource.GetString("SPClientServiceActionUsageDefinitionDescription", new object[0]), string.Empty, null, true);
			if (!flag)
			{
				SPUsageService.InstallUsageDefinition<SPAppStatisticsProvider>(SPFarm.Local, SPResource.GetString("SPAppStatisticsProviderDescription", new object[0]), string.Empty, null, true);
				SPUsageService.InstallUsageDefinition<SPSiteInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSiteInfoUsageDefinitionDescription", new object[0]), string.Empty, null, true);
				SPUsageService.InstallUsageDefinition<SPWebInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPWebInfoUsageDefinitionDescription", new object[0]), string.Empty, null, true);
				SPUsageService.InstallUsageDefinition<SPDocInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPDocInfoUsageDefinitionDescription", new object[0]), string.Empty, null, true);
				SPUsageService.InstallUsageDefinition<SPListInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPListInfoUsageDefinitionDescription", new object[0]), string.Empty, null, true);
				SPUsageService.InstallUsageDefinition<SPPersistedObjectStatisticsProvider>(SPFarm.Local, SPResource.GetString("SPPersistedObjectStatisticsJobDefinitionDisplayName", new object[0]), string.Empty, null, true);
			}
			SPUsageService.InstallUsageDefinition<SPFeatureUseProvider>(SPFarm.Local, SPResource.GetString("SPFeatureUseProviderDescription", new object[0]), string.Empty, null, true);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPAdministratorActionUsage))
			{
				SPUsageService.InstallUsageDefinition<SPAdministratorActionProvider>(SPFarm.Local, SPResource.GetString("SPAdministratorActionProviderDescription", new object[0]), string.Empty, null, true);
			}
			SPUsageService.InstallUsageDefinition<SPDatabaseWaitStatisticsProvider>(SPFarm.Local, SPResource.GetString("SPDatabaseWaitStatisticsProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPUsageSandboxRequestProvider>(SPFarm.Local, SPResource.GetString("SandboxRequestsUsageProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPUsageSolutionSandboxResourceMeasureProvider>(SPFarm.Local, SPResource.GetString("SolutionSandboxResourceMeasureProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPUsageSiteSandboxResourceMeasureProvider>(SPFarm.Local, SPResource.GetString("SiteSandboxResourceMeasureProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPFeatureActivationUsageProvider>(SPFarm.Local, SPResource.GetString("SPFeatureActivationUsageProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPSiteCreationUsageProvider>(SPFarm.Local, SPResource.GetString("SPSiteCreationUsageProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPAsyncFeatureActivationJobUsageProvider>(SPFarm.Local, SPResource.GetString("SPAsyncFeatureActivationJobUsageProviderDescription", new object[0]), string.Empty, null, true);
			SPUsageService.InstallUsageDefinition<SPDatabaseMaintenanceJobUsageProvider>(SPFarm.Local, SPResource.GetString("SPDatabaseMaintenanceJobUsageProviderDescription", new object[0]), string.Empty, null, true, true);
			SPUsageService.InstallUsageDefinition<SPDelayedContentTypeActivationUsageProvider>(SPFarm.Local, SPResource.GetString("SPDelayedContentTypeActivationUsageProviderDescription", new object[0]), string.Empty, null, true);
			ULS.SendTraceTag(943023717U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended registration of usage providers.");
		}

		// Token: 0x0600867A RID: 34426 RVA: 0x003BDBE8 File Offset: 0x003BBDE8
		internal static void InstallUsageDefinition<T>(SPFarm farm, string description, string instance, IList<SPPersistedColumnDefinition> columnsDefinition, bool enabled) where T : SPUsageDefinition, new()
		{
			SPUsageService.InstallUsageDefinition<T>(farm, description, instance, columnsDefinition, enabled, false);
		}

		// Token: 0x0600867B RID: 34427 RVA: 0x003BDBF8 File Offset: 0x003BBDF8
		internal static void InstallUsageDefinition<T>(SPFarm farm, string description, string instance, IList<SPPersistedColumnDefinition> columnsDefinition, bool enabled, bool cilEnabled) where T : SPUsageDefinition, new()
		{
			ULS.SendTraceTag(946303352U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Installing Usage Definition '{0}'.", new object[] { description });
			if (null == farm)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1115548U, ULSCat.msoulscat_WSS_Usage, "OperationInvalidInRemoteFarm", new object[0]);
			}
			try
			{
				T t = default(T);
				bool flag = true;
				if (string.IsNullOrEmpty(instance))
				{
					t = farm.GetChild<T>();
					if (t != null)
					{
						flag = false;
						ULS.SendTraceTag(7889728U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage Definition with Instance Name and Type already Exists '{0}'", new object[] { typeof(T).ToString() });
					}
					else
					{
						t = (T)((object)Activator.CreateInstance(typeof(T), new object[] { farm }));
					}
				}
				else
				{
					SPPersistedObject @object = farm.GetObject(instance, farm.Id, typeof(T));
					if (@object != null)
					{
						flag = false;
						ULS.SendTraceTag(3539547U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage Provider with Instance Name and Type already exists '{0}'. Error message: {1}", new object[]
						{
							instance,
							typeof(T).ToString()
						});
						t = (T)((object)@object);
					}
					else
					{
						t = (T)((object)Activator.CreateInstance(typeof(T), new object[] { farm, instance }));
					}
				}
				if (flag)
				{
					t.Enabled = enabled;
					t.Update();
				}
				if (!string.IsNullOrEmpty(instance) && columnsDefinition != null)
				{
					SPPersistedColumnDefinitionCollection sppersistedColumnDefinitionCollection = new SPPersistedColumnDefinitionCollection(t);
					foreach (SPPersistedColumnDefinition sppersistedColumnDefinition in columnsDefinition)
					{
						SPPersistedObject object2 = farm.GetObject(sppersistedColumnDefinition.Name, t.Id, typeof(SPPersistedColumnDefinition));
						if (object2 == null && !sppersistedColumnDefinitionCollection.Contains(sppersistedColumnDefinition))
						{
							sppersistedColumnDefinitionCollection.Add(sppersistedColumnDefinition);
						}
						else
						{
							ULS.SendTraceTag(7889729U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Column '{0}' {1}", new object[]
							{
								sppersistedColumnDefinition.Name,
								(object2 == null) ? " does not exist in farm" : " already exists in the collection."
							});
						}
					}
				}
				ULS.SendTraceTag(946303354U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Installed Usage Definition '{0}'. Enabled setting set to {1}", new object[] { description, enabled });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946303353U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not create usage definition named '{0}'. Error message: {1}", new object[]
				{
					description,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0600867C RID: 34428 RVA: 0x003BDEF4 File Offset: 0x003BC0F4
		private SPUsageApplication FindLocalApplication()
		{
			if (base.Applications == null || base.Applications.Count == 0)
			{
				return null;
			}
			SPUsageApplication spusageApplication = null;
			foreach (SPServiceApplication spserviceApplication in base.Applications)
			{
				spusageApplication = spserviceApplication as SPUsageApplication;
				if (spusageApplication != null)
				{
					break;
				}
			}
			return spusageApplication;
		}

		// Token: 0x0600867D RID: 34429 RVA: 0x003BDF64 File Offset: 0x003BC164
		Type[] IServiceAdministration.GetApplicationTypes()
		{
			return new Type[] { typeof(SPUsageApplication) };
		}

		// Token: 0x0600867E RID: 34430 RVA: 0x003BDF86 File Offset: 0x003BC186
		SPPersistedTypeDescription IServiceAdministration.GetApplicationTypeDescription(Type serviceApplicationType)
		{
			if (serviceApplicationType != typeof(SPUsageApplication))
			{
				throw new NotSupportedException();
			}
			return new SPPersistedTypeDescription(SPResource.GetString("SPUsageApplicationTypeName", new object[0]), SPResource.GetString("SPUsageApplicationTypeDescription", new object[0]));
		}

		// Token: 0x0600867F RID: 34431 RVA: 0x003BDFC8 File Offset: 0x003BC1C8
		SPServiceApplication IServiceAdministration.CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
		{
			if (serviceApplicationType != typeof(SPUsageApplication))
			{
				throw new NotSupportedException();
			}
			SPUsageApplication spusageApplication = this.FindLocalApplication();
			if (spusageApplication == null)
			{
				spusageApplication = SPUsageApplication.Create(name, this, SPDatabaseParameters.CreateParameters("WSS_Logging", SPDatabaseParameterOptions.ResolveNameConflict));
			}
			return spusageApplication;
		}

		// Token: 0x06008680 RID: 34432 RVA: 0x003BE014 File Offset: 0x003BC214
		SPServiceApplicationProxy IServiceAdministration.CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
		{
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			if (name == null)
			{
				name = string.Empty;
			}
			if (serviceApplication.GetType() != typeof(SPUsageApplication))
			{
				throw new NotSupportedException();
			}
			SPUsageServiceProxy spusageServiceProxy = base.Farm.GetObject(SPConstants.DefaultLocalObjectName, base.Farm.Id, typeof(SPUsageServiceProxy)) as SPUsageServiceProxy;
			if (null == spusageServiceProxy)
			{
				spusageServiceProxy = new SPUsageServiceProxy(base.Farm);
				spusageServiceProxy.Update(true);
			}
			SPUsageApplicationProxy spusageApplicationProxy = spusageServiceProxy.ApplicationProxies.GetValue<SPUsageApplicationProxy>(name);
			if (spusageApplicationProxy == null)
			{
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in spusageServiceProxy.ApplicationProxies)
				{
					SPUsageApplicationProxy spusageApplicationProxy2 = spserviceApplicationProxy as SPUsageApplicationProxy;
					if (spusageApplicationProxy2 != null && spusageApplicationProxy2.UsageApplication != null && spusageApplicationProxy2.UsageApplication.Id == serviceApplication.Id)
					{
						spusageApplicationProxy = spusageApplicationProxy2;
						break;
					}
				}
			}
			if (spusageApplicationProxy == null)
			{
				spusageApplicationProxy = new SPUsageApplicationProxy(name, spusageServiceProxy, (SPUsageApplication)serviceApplication);
				spusageApplicationProxy.Update();
			}
			return spusageApplicationProxy;
		}

		// Token: 0x06008681 RID: 34433 RVA: 0x003BE150 File Offset: 0x003BC350
		SPAdministrationLink IServiceAdministration.GetCreateApplicationLink(Type serviceApplicationType)
		{
			if (serviceApplicationType != typeof(SPUsageApplication))
			{
				throw new NotSupportedException();
			}
			return null;
		}

		// Token: 0x06008682 RID: 34434 RVA: 0x003BE16B File Offset: 0x003BC36B
		SPCreateApplicationOptions IServiceAdministration.GetCreateApplicationOptions(Type serviceApplicationType)
		{
			return SPCreateApplicationOptions.Default;
		}

		// Token: 0x06008683 RID: 34435 RVA: 0x003BE194 File Offset: 0x003BC394
		private void SetStaticConfiguration()
		{
			SPUsageManager usageManager = this.UsageManager;
			if (usageManager == null)
			{
				throw new SPException("Null usage manager.");
			}
			bool flag = false;
			string text = base.Farm.InitializationSettings.GetValue<string>("UsageServiceLogDir");
			uint value = base.Farm.InitializationSettings.GetValue<uint>("UsageServiceLogMaxSpaceGB");
			uint value2 = base.Farm.InitializationSettings.GetValue<uint>("UsageServiceLogCutTime");
			long usageProvidersMaxTotalSizeInBytes = base.Farm.InitializationSettings.GetValue<long>("UsageProvidersMaxTotalSizeInBytes");
			if (!string.IsNullOrEmpty(text))
			{
				if (!SPUtilityInternal.IsLogLocationValid(text, 181))
				{
					ULS.SendTraceTag(5002446U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Static usage logs folder is not valid: {0}.", new object[] { text });
					try
					{
						string directoryRoot = Directory.GetDirectoryRoot(text);
						DriveInfo driveInfo = new DriveInfo(directoryRoot);
						if (driveInfo.DriveType != DriveType.Fixed)
						{
							string text2 = text.Substring(directoryRoot.Length);
							text = Path.Combine(new DriveInfo(Environment.GetEnvironmentVariable("SYSTEMDRIVE")).RootDirectory.FullName, text2);
							ULS.SendTraceTag(5002447U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Static usage logs folder is on not fixed drive.  Defaulting to system drive: {0}.", new object[] { text });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5002448U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception occurred trying to find default usage log dir.  Not configuring: {0}", new object[] { ex.ToString() });
					}
				}
				usageManager.UsageLogDir = text;
				flag = true;
			}
			if (value > 0U)
			{
				usageManager.UsageLogMaxSpaceGB = value;
				flag = true;
			}
			if (value2 > 0U)
			{
				usageManager.UsageLogCutTime = value2;
				flag = true;
				SPUsageImportJobDefinition usageJobDefinition = this.GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
				if (usageJobDefinition != null)
				{
					SPMinuteSchedule spminuteSchedule = usageJobDefinition.Schedule as SPMinuteSchedule;
					if (spminuteSchedule != null && (long)spminuteSchedule.Interval != (long)((ulong)value2))
					{
						ULS.SendTraceTag(6305860U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating usage import timer job schedule.");
						spminuteSchedule.Interval = (int)value2;
						usageJobDefinition.Schedule = spminuteSchedule;
						usageJobDefinition.Update();
					}
				}
			}
			if (flag)
			{
				usageManager.Update();
			}
			string value3 = base.Farm.InitializationSettings.GetValue<string>("UsageProvidersToEnable");
			string value4 = base.Farm.InitializationSettings.GetValue<string>("UsageProvidersToSetMaxTotalSize");
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			Dictionary<string, long> dictionary2 = new Dictionary<string, long>();
			if (!string.IsNullOrEmpty(value3))
			{
				dictionary = value3.Split(new char[] { ';' }).ToDictionary<string, string, bool>((string s) => s.ToUpperInvariant(), (string s) => true);
			}
			if (!string.IsNullOrEmpty(value4))
			{
				if (usageProvidersMaxTotalSizeInBytes <= 0L)
				{
					throw new InvalidOperationException(SPResource.GetString("UsageProvidersMaxTotalSizeInBytesUnattendedConfigSettingNotFoundExceptionMessage", new object[0]));
				}
				dictionary2 = value4.Split(new char[] { ';' }).ToDictionary<string, string, long>((string s) => s.ToUpperInvariant(), (string s) => usageProvidersMaxTotalSizeInBytes);
			}
			foreach (SPUsageDefinition spusageDefinition in usageManager.RegisteredUsageDefinitions)
			{
				bool flag2 = false;
				string text3 = spusageDefinition.Description.ToUpperInvariant();
				if (dictionary.ContainsKey(text3))
				{
					spusageDefinition.Enabled = true;
					flag2 = true;
				}
				if (dictionary2.ContainsKey(text3))
				{
					spusageDefinition.MaxTotalSizeInBytes = dictionary2[text3];
					flag2 = true;
				}
				if (flag2)
				{
					spusageDefinition.Update();
				}
			}
		}

		// Token: 0x06008684 RID: 34436 RVA: 0x003BE550 File Offset: 0x003BC750
		SPServiceApplication IServiceStaticDeployment.CreateStaticApplication()
		{
			SPUsageApplication spusageApplication = null;
			string text = "Usage";
			if (base.Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationUsage"))
			{
				spusageApplication = base.Applications.GetValue<SPUsageApplication>(text);
				if (spusageApplication == null)
				{
					int value = base.Farm.InitializationSettings.GetValue<int>("GridFarmId");
					string text2;
					string text3;
					if (!base.GetFirstPreconfiguredDatabase("Usage", value, out text2, out text3))
					{
						ULS.SendTraceTag(5268758U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Cannot get pre-configured database for usage service.");
						throw new InvalidOperationException("Cannot get pre-configured database for usage service.");
					}
					string text4 = null;
					SecureString secureString = null;
					if (!SPKillSwitch.IsActivated(new Guid("8be632e3-9c99-46cd-9d04-937d391e9afe"), "10/24/2017", "DisableUsageDBonAzure"))
					{
						bool flag = false;
						if (!SPKillSwitch.IsActivated(new Guid("e7c55733-7748-47fc-a1c1-0ed0ad547716"), "03/23/2018", "UsageDBUseSQLAuth"))
						{
							flag = !string.IsNullOrEmpty(SPFarm.Local.ConfigurationDatabase.Username) && !string.IsNullOrEmpty(SPFarm.Local.ConfigurationDatabase.Password);
						}
						if (SPFarm.Local.ConfigurationDatabase.IsSqlAzure || flag)
						{
							ULS.SendTraceTag(25262031U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ConfigDatabase is in Azure. Getting SQL username and password for UsageDB");
							text4 = SPFarm.Local.ConfigurationDatabase.Username;
							secureString = SPSecureString.FromString(SPFarm.Local.ConfigurationDatabase.Password);
							if (!SPKillSwitch.IsActivated(new Guid("fec33bb5-d96e-4d3d-a67e-8187f8992c24"), "12/4/2017", "GetAzureEndpointForFQDN"))
							{
								string value2 = base.Farm.InitializationSettings.GetValue<string>("SQL_SQLAzureEndpoint");
								if (!string.IsNullOrEmpty(value2))
								{
									text3 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[] { text3, value2 });
								}
							}
						}
						else
						{
							ULS.SendTraceTag(25262032U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ConfigDatabase is not in Azure. Will not create UsageDB on SQL Azure");
						}
					}
					else
					{
						ULS.SendTraceTag(25262033U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Will not deploy UsageDB on SQL Azure");
					}
					SPDatabaseParameters spdatabaseParameters = SPDatabaseParameters.CreateParameters(text2, text3, text4, secureString, null, SPDatabaseParameterOptions.None);
					ULS.SendTraceTag(5002449U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application with {0}.", new object[] { spdatabaseParameters.ToString() });
					spusageApplication = this.ProvisionApplicationAndProxy(text, spdatabaseParameters);
					this.GrantTelemetryAdminAccess(spusageApplication);
					this.SetStaticConfiguration();
				}
			}
			else
			{
				ULS.SendTraceTag(5002450U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping creation of usage application with since static instance creation not configured.");
			}
			return spusageApplication;
		}

		// Token: 0x06008685 RID: 34437 RVA: 0x003BE7A8 File Offset: 0x003BC9A8
		private void GrantTelemetryAdminAccess(SPUsageApplication usageApp)
		{
			string value = base.Farm.InitializationSettings.GetValue<string>("TelemetryAdminAccount");
			if (!string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(5002453U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Granting SQL select permissions to telemetry admin account '{0}'.", new object[] { value });
				try
				{
					usageApp.UsageDatabase.GrantAccess(value, "SPReadOnly");
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5002454U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed granting telemetry users '{0}' read access to usage DB: {1}", new object[]
					{
						value,
						ex.ToString()
					});
					return;
				}
			}
			ULS.SendTraceTag(5002455U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "No telemetry admin account specified.  Skipping granting of SQL select permissions.");
		}

		// Token: 0x04004BA8 RID: 19368
		private SPUsageManager m_UsageManager;
	}
}
