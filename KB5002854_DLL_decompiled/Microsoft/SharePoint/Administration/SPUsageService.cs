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

namespace Microsoft.SharePoint.Administration;

[Guid("1db73734-b107-49f9-bb4b-9802a9ff2b6e")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageService : SPService, IServiceStaticDeployment, IServiceAdministration
{
	private SPUsageManager m_UsageManager;

	public override string TypeName => SPResource.GetString("SPUsageServiceInstanceTypeName");

	public override string Description => SPResource.GetString("SPUsageServiceDescription");

	public override bool Hidden => true;

	public string UsageLogDir => UsageManager.UsageLogDir;

	public uint UsageLogMaxSpaceGB => UsageManager.UsageLogMaxSpaceGB;

	public uint UsageLogCutTime => UsageManager.UsageLogCutTime;

	public bool LoggingEnabled => UsageManager.LoggingEnabled;

	public uint UsageLogMaxFileSize => UsageManager.UsageLogMaxFileSize;

	public SPUsageManager UsageManager
	{
		get
		{
			m_UsageManager = SPUsageManager.Local;
			if (m_UsageManager == null)
			{
				throw new ArgumentNullException("SPUsageManager.Local");
			}
			return m_UsageManager;
		}
	}

	public static SPUsageService Local => GetService();

	public SPUsageService()
	{
	}

	public SPUsageService(SPFarm farm)
		: this(SPConstants.DefaultLocalObjectName, farm)
	{
	}

	internal SPUsageService(string name, SPFarm farm)
		: base(name, farm)
	{
		Status = SPObjectStatus.Offline;
	}

	public override void Provision()
	{
		ULS.SendTraceTag(943010665u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service provisioning.");
		EnsureUsageManager();
		ProvisionTimerJobs();
		RegisterUsageTypes();
		ULS.SendTraceTag(943010666u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Set usage service status to Online.");
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(943010667u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage service provisioning.");
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(943010668u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service unprovisioning.");
		RemoveTimerJobs();
		RemoveApplications();
		UnprovisionServiceInstances();
		base.Unprovision();
		ULS.SendTraceTag(943010669u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage service unprovisioning.");
	}

	public static bool IsLoggingEnabled(SPUsageApplication usageApplication)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local == null || usageApplication == null)
		{
			return false;
		}
		return local.LoggingEnabled;
	}

	public static SPUsageApplication EnsureApplication()
	{
		SPUsageApplication sPUsageApplication = null;
		ULS.SendTraceTag(1630614650u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ensuring existence of usage application in current farm...");
		SPUsageService local = Local;
		if (local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("SPUsageServiceNotFoundExceptionMessage"));
		}
		local.ProvisionUsageServiceInstances();
		if (local.Applications != null && local.Applications.Count > 0)
		{
			foreach (SPServiceApplication application in local.Applications)
			{
				sPUsageApplication = application as SPUsageApplication;
				if (sPUsageApplication != null)
				{
					ULS.SendTraceTag(1630614832u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Found existing usage application named '{0}' in current farm.", sPUsageApplication.Name);
					sPUsageApplication.Provision();
					return sPUsageApplication;
				}
			}
		}
		string text = SPUsageApplication.GenerateUniqueName();
		SPDatabaseParameters usageDatabaseParameters = SPDatabaseParameters.CreateParameters(text, SPDatabaseParameterOptions.ResolveNameConflict);
		sPUsageApplication = local.ProvisionApplicationAndProxy(text, usageDatabaseParameters);
		ULS.SendTraceTag(1630614833u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ensured existence of usage application named '{0}' in current farm.", sPUsageApplication.Name);
		return sPUsageApplication;
	}

	internal static SPUsageService GetService()
	{
		return GetService(SPFarm.Local);
	}

	internal static SPUsageService GetService(SPFarm farm)
	{
		if (null == farm)
		{
			return null;
		}
		return farm.Services.GetValue<SPUsageService>(SPConstants.DefaultLocalObjectName);
	}

	internal T GetUsageJobDefinition<T>() where T : SPJobDefinition, new()
	{
		return base.JobDefinitions.GetValue<T>(SPConstants.DefaultLocalObjectName);
	}

	internal T GetUsageJobDefinition<T>(string objectName) where T : SPJobDefinition, new()
	{
		return base.JobDefinitions.GetValue<T>(objectName);
	}

	internal SPUsageManager EnsureUsageManager()
	{
		ULS.SendTraceTag(943207538u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensuring creation of Usage Manager.");
		SPUsageManager sPUsageManager = base.Farm.GetChild<SPUsageManager>();
		if (sPUsageManager == null)
		{
			ULS.SendTraceTag(943207539u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage Manager does not exist, creating...");
			sPUsageManager = new SPUsageManager(base.Farm);
			sPUsageManager.Update(ensure: true);
			ULS.SendTraceTag(1630890549u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provisioning Usage Manager...");
			sPUsageManager.Provision();
		}
		ULS.SendTraceTag(943207540u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensured creation of Usage Manager.");
		return sPUsageManager;
	}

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
		ULS.SendTraceTag(1630614834u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Start provision for usage proxy and application named '{0}'.", usageApplicationName);
		SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = null;
		SPUsageApplication sPUsageApplication = null;
		SPServiceApplicationProxy sPServiceApplicationProxy = null;
		try
		{
			ULS.SendTraceTag(1630614835u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application named '{0}'.", usageApplicationName);
			sPUsageApplication = SPUsageApplication.Create(usageApplicationName, this, usageDatabaseParameters);
			ULS.SendTraceTag(1630614836u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application proxy named '{0}'.", usageApplicationName);
			sPServiceApplicationProxy = ((IServiceAdministration)this).CreateProxy(sPUsageApplication.Name, (SPServiceApplication)sPUsageApplication, (SPServiceProvisioningContext)null);
			ULS.SendTraceTag(1630614837u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Adding usage application proxy named '{0}' to default group.", usageApplicationName);
			sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
			sPServiceApplicationProxyGroup.Add(sPServiceApplicationProxy);
			sPServiceApplicationProxyGroup.Update();
			ULS.SendTraceTag(1630614838u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provisioning usage application named '{0}'.", usageApplicationName);
			sPUsageApplication.Provision();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630614839u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provision of proxy and usage application named '{0}' failed. Exception: '{1}'.", usageApplicationName, ex);
			if (sPServiceApplicationProxy != null && sPServiceApplicationProxy.WasCreated)
			{
				sPServiceApplicationProxy.Delete();
			}
			if (sPUsageApplication != null && sPUsageApplication.WasCreated)
			{
				sPUsageApplication.Unprovision(deleteData: true);
				sPUsageApplication.Delete();
			}
			throw;
		}
		ULS.SendTraceTag(1630614840u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended provision for usage proxy and application named '{0}'.", usageApplicationName);
		return sPUsageApplication;
	}

	internal void ProvisionUsageServiceInstances()
	{
		if (SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			AutoProvision = true;
			Update();
		}
		List<SPTimerJobAsyncResult> list = new List<SPTimerJobAsyncResult>();
		foreach (SPServer server in base.Farm.Servers)
		{
			SPUsageServiceInstance value = server.ServiceInstances.GetValue<SPUsageServiceInstance>();
			if (!(value == null) && value.Status != SPObjectStatus.Online)
			{
				SPServiceAutoProvisionJobDefinition jobDefinition = new SPServiceAutoProvisionJobDefinition(server, value.Service);
				SPTimerJobAsyncResult item = SPTimerJobUtility.RunOneTimeJob(jobDefinition, SPConstants.DefaultAsynchronousJobTimeout, null, null);
				list.Add(item);
			}
		}
		if (SPManager.PeekIsUpgradeRunning() || !SPFarm.Joined)
		{
			return;
		}
		ULS.SendTraceTag(8938451u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Waiting for usage service instances provisioning jobs to complete.");
		foreach (SPTimerJobAsyncResult item2 in list)
		{
			item2?.End();
		}
		ULS.SendTraceTag(8938452u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage service instances provisioning jobs to complete.");
	}

	internal static bool IsUsageReportingEnabled()
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local == null || !local.LoggingEnabled)
		{
			return false;
		}
		SPUsageService local2 = Local;
		if (local2 == null)
		{
			return false;
		}
		SPUsageProcessingJobDefinition usageJobDefinition = local2.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
		if (usageJobDefinition == null || usageJobDefinition.IsDisabled)
		{
			return false;
		}
		return true;
	}

	internal static bool HasUsageProcessingJobRan()
	{
		SPUsageService local = Local;
		if (local == null)
		{
			return false;
		}
		SPUsageProcessingJobDefinition usageJobDefinition = local.GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
		if (usageJobDefinition == null || usageJobDefinition.IsDisabled || DateTime.Compare(usageJobDefinition.LastRunTime, DateTime.MinValue) == 0)
		{
			return false;
		}
		return true;
	}

	private void ProvisionTimerJobs()
	{
		ULS.SendTraceTag(6320161u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Ensuring that Usage data maintenance job is provisioned.");
		SPUsageMaintenanceJobDefinition usageJobDefinition = GetUsageJobDefinition<SPUsageMaintenanceJobDefinition>(SPUsageMaintenanceJobDefinition.DefaultJobName);
		if (null == usageJobDefinition)
		{
			ULS.SendTraceTag(6320162u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data maintenance job is being provisioned.");
			usageJobDefinition = new SPUsageMaintenanceJobDefinition(this);
			usageJobDefinition.Update(ensure: true);
		}
		ULS.SendTraceTag(6320163u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data maintenance job has been provisioned.");
		ULS.SendTraceTag(943010670u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Ensuring that Usage data import job is provisioned.");
		SPUsageImportJobDefinition usageJobDefinition2 = GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
		if (null == usageJobDefinition2)
		{
			ULS.SendTraceTag(943010671u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data import job is being provisioned.");
			usageJobDefinition2 = new SPUsageImportJobDefinition(this);
			usageJobDefinition2.Update(ensure: true);
		}
		ULS.SendTraceTag(943010672u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage data import job has been provisioned.");
		ULS.SendTraceTag(943010673u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Ensuring that Usage processing job is provisioned.");
		SPUsageProcessingJobDefinition usageJobDefinition3 = GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
		if (null == usageJobDefinition3)
		{
			ULS.SendTraceTag(943010674u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage processing job is being provisioned.");
			usageJobDefinition3 = new SPUsageProcessingJobDefinition(this);
			usageJobDefinition3.IsDisabled = true;
			usageJobDefinition3.Update(ensure: true);
		}
		ULS.SendTraceTag(943010675u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage processing job has been provisioned.");
	}

	internal void UnprovisionServiceInstances()
	{
		foreach (SPServiceInstance instance in base.Instances)
		{
			ULS.SendTraceTag(943010676u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Unprovisioning usage service instance on server {0}.", instance.Server.Name);
			instance.Unprovision();
			if (SPObjectStatus.Disabled != instance.Status)
			{
				ULS.SendTraceTag(943010677u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Disabling usage service instance on server {0}.", instance.Server.Name);
				instance.Status = SPObjectStatus.Disabled;
				instance.Update();
			}
			ULS.SendTraceTag(943010678u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Unprovisioned usage service instance on server {0}.", instance.Server.Name);
		}
		if (SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			AutoProvision = false;
			Update();
		}
	}

	private void RemoveApplications()
	{
		foreach (SPUsageApplication application in base.Applications)
		{
			application.Delete();
		}
	}

	private void RemoveTimerJobs()
	{
		ULS.SendTraceTag(943010679u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service timer job unprovisioning.");
		SPUsageMaintenanceJobDefinition usageJobDefinition = GetUsageJobDefinition<SPUsageMaintenanceJobDefinition>(SPUsageMaintenanceJobDefinition.DefaultJobName);
		if (null != usageJobDefinition)
		{
			ULS.SendTraceTag(6320192u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage maintenance timer job.");
			usageJobDefinition.Delete();
			ULS.SendTraceTag(6320193u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage maintenance timer job.");
		}
		SPUsageImportJobDefinition usageJobDefinition2 = GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
		if (null != usageJobDefinition2)
		{
			ULS.SendTraceTag(943010680u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage import timer job.");
			usageJobDefinition2.Delete();
			ULS.SendTraceTag(943010681u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage import timer job.");
		}
		SPUsageProcessingJobDefinition usageJobDefinition3 = GetUsageJobDefinition<SPUsageProcessingJobDefinition>(SPUsageProcessingJobDefinition.DefaultJobName);
		if (null != usageJobDefinition3)
		{
			ULS.SendTraceTag(943010682u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage processing timer job.");
			usageJobDefinition3.Delete();
			ULS.SendTraceTag(943010913u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage processing timer job.");
		}
		ULS.SendTraceTag(943010914u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage service timer job unprovisioning.");
	}

	internal static void RegisterUsageTypes()
	{
		ULS.SendTraceTag(943010915u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin registration of usage providers.");
		bool flag = !SPGlobal.IsSPO;
		foreach (string key in SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition.Keys)
		{
			if (flag && !SPSimpleUsageEvent.OnPremEvents.Contains(key))
			{
				continue;
			}
			Dictionary<string, SPPersistedColumnDefinition> dictionary = SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition[key];
			List<SPPersistedColumnDefinition> list = new List<SPPersistedColumnDefinition>();
			foreach (SPPersistedColumnDefinition value in dictionary.Values)
			{
				list.Add(value);
			}
			if (flag && key == "SPUnifiedAuditEntry")
			{
				InstallUsageDefinition<SPSimpleUsageEventLog>(SPFarm.Local, string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					SPResource.GetString("SPSimpleUsageEventLogDescription"),
					key
				}), key, list, enabled: false);
			}
			else
			{
				InstallUsageDefinition<SPSimpleUsageEventLog>(SPFarm.Local, string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					SPResource.GetString("SPSimpleUsageEventLogDescription"),
					key
				}), key, list, enabled: true);
			}
		}
		InstallUsageDefinition<SPFileUsageDefinition>(SPFarm.Local, SPResource.GetString("SPFileUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPTimerJobUsageDefinition>(SPFarm.Local, SPResource.GetString("SPTimerJobUsageDefinitionDescription"), string.Empty, null, enabled: true, cilEnabled: true);
		InstallUsageDefinition<SPRequestUsageDefinition>(SPFarm.Local, SPResource.GetString("SPRequestUsageDefinitionDescription"), string.Empty, null, enabled: true, cilEnabled: true);
		InstallUsageDefinition<SPExportUsageDefinition>(SPFarm.Local, SPResource.GetString("ExportUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPImportUsageDefinition>(SPFarm.Local, SPResource.GetString("ImportUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPFeatureUsageDefinition>(SPFarm.Local, SPResource.GetString("SPFeatureUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPSqlExceptionsUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSqlExceptionsUsageDefinitionDescription"), string.Empty, null, enabled: true, cilEnabled: true);
		InstallUsageDefinition<SPSqlIoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSqlIoUsageDefinitionDescription"), string.Empty, null, enabled: false);
		InstallUsageDefinition<SPSqlLatencyUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSqlLatencyUsageDefinitionDescription"), string.Empty, null, enabled: false);
		InstallUsageDefinition<SPAppUsageProvider>(SPFarm.Local, SPResource.GetString("SPAppUsageProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<RUMUsageProvider>(SPFarm.Local, SPResource.GetString("RUMUsageProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPBandwidthUsageDefinition>(SPFarm.Local, SPResource.GetString("SPBandwidthUsageDefinitionDescription"), string.Empty, null, enabled: false);
		InstallUsageDefinition<SPAnalyticsUsageDefinition>(SPFarm.Local, SPResource.GetString("SPAnalyticsUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPTenantLogUsageDefinition>(SPFarm.Local, SPResource.GetString("SPTenantLogUsageDefinitionDescription"), string.Empty, null, enabled: false);
		InstallUsageDefinition<SPUserProfileADImportUsageDefinition>(SPFarm.Local, SPResource.GetString("SPUserProfileADImportUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPTaskUsageDefinition>(SPFarm.Local, SPResource.GetString("SPTaskUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPClientServiceRequestUsageDefinition>(SPFarm.Local, SPResource.GetString("SPClientServiceRequestUsageDefinitionDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPClientServiceActionUsageDefinition>(SPFarm.Local, SPResource.GetString("SPClientServiceActionUsageDefinitionDescription"), string.Empty, null, enabled: true);
		if (!flag)
		{
			InstallUsageDefinition<SPAppStatisticsProvider>(SPFarm.Local, SPResource.GetString("SPAppStatisticsProviderDescription"), string.Empty, null, enabled: true);
			InstallUsageDefinition<SPSiteInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPSiteInfoUsageDefinitionDescription"), string.Empty, null, enabled: true);
			InstallUsageDefinition<SPWebInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPWebInfoUsageDefinitionDescription"), string.Empty, null, enabled: true);
			InstallUsageDefinition<SPDocInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPDocInfoUsageDefinitionDescription"), string.Empty, null, enabled: true);
			InstallUsageDefinition<SPListInfoUsageDefinition>(SPFarm.Local, SPResource.GetString("SPListInfoUsageDefinitionDescription"), string.Empty, null, enabled: true);
			InstallUsageDefinition<SPPersistedObjectStatisticsProvider>(SPFarm.Local, SPResource.GetString("SPPersistedObjectStatisticsJobDefinitionDisplayName"), string.Empty, null, enabled: true);
		}
		InstallUsageDefinition<SPFeatureUseProvider>(SPFarm.Local, SPResource.GetString("SPFeatureUseProviderDescription"), string.Empty, null, enabled: true);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPAdministratorActionUsage))
		{
			InstallUsageDefinition<SPAdministratorActionProvider>(SPFarm.Local, SPResource.GetString("SPAdministratorActionProviderDescription"), string.Empty, null, enabled: true);
		}
		InstallUsageDefinition<SPDatabaseWaitStatisticsProvider>(SPFarm.Local, SPResource.GetString("SPDatabaseWaitStatisticsProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPUsageSandboxRequestProvider>(SPFarm.Local, SPResource.GetString("SandboxRequestsUsageProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPUsageSolutionSandboxResourceMeasureProvider>(SPFarm.Local, SPResource.GetString("SolutionSandboxResourceMeasureProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPUsageSiteSandboxResourceMeasureProvider>(SPFarm.Local, SPResource.GetString("SiteSandboxResourceMeasureProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPFeatureActivationUsageProvider>(SPFarm.Local, SPResource.GetString("SPFeatureActivationUsageProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPSiteCreationUsageProvider>(SPFarm.Local, SPResource.GetString("SPSiteCreationUsageProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPAsyncFeatureActivationJobUsageProvider>(SPFarm.Local, SPResource.GetString("SPAsyncFeatureActivationJobUsageProviderDescription"), string.Empty, null, enabled: true);
		InstallUsageDefinition<SPDatabaseMaintenanceJobUsageProvider>(SPFarm.Local, SPResource.GetString("SPDatabaseMaintenanceJobUsageProviderDescription"), string.Empty, null, enabled: true, cilEnabled: true);
		InstallUsageDefinition<SPDelayedContentTypeActivationUsageProvider>(SPFarm.Local, SPResource.GetString("SPDelayedContentTypeActivationUsageProviderDescription"), string.Empty, null, enabled: true);
		ULS.SendTraceTag(943023717u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended registration of usage providers.");
	}

	internal static void InstallUsageDefinition<T>(SPFarm farm, string description, string instance, IList<SPPersistedColumnDefinition> columnsDefinition, bool enabled) where T : SPUsageDefinition, new()
	{
		InstallUsageDefinition<T>(farm, description, instance, columnsDefinition, enabled, cilEnabled: false);
	}

	internal static void InstallUsageDefinition<T>(SPFarm farm, string description, string instance, IList<SPPersistedColumnDefinition> columnsDefinition, bool enabled, bool cilEnabled) where T : SPUsageDefinition, new()
	{
		ULS.SendTraceTag(946303352u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Installing Usage Definition '{0}'.", description);
		if (null == farm)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1115548u, ULSCat.msoulscat_WSS_Usage, "OperationInvalidInRemoteFarm");
		}
		try
		{
			T val = null;
			bool flag = true;
			if (string.IsNullOrEmpty(instance))
			{
				val = farm.GetChild<T>();
				if (val != null)
				{
					flag = false;
					ULS.SendTraceTag(7889728u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage Definition with Instance Name and Type already Exists '{0}'", typeof(T).ToString());
				}
				else
				{
					val = (T)Activator.CreateInstance(typeof(T), farm);
				}
			}
			else
			{
				SPPersistedObject sPPersistedObject = farm.GetObject(instance, farm.Id, typeof(T));
				if (sPPersistedObject != null)
				{
					flag = false;
					ULS.SendTraceTag(3539547u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage Provider with Instance Name and Type already exists '{0}'. Error message: {1}", instance, typeof(T).ToString());
					val = (T)sPPersistedObject;
				}
				else
				{
					val = (T)Activator.CreateInstance(typeof(T), farm, instance);
				}
			}
			if (flag)
			{
				val.Enabled = enabled;
				val.Update();
			}
			if (!string.IsNullOrEmpty(instance) && columnsDefinition != null)
			{
				SPPersistedColumnDefinitionCollection sPPersistedColumnDefinitionCollection = new SPPersistedColumnDefinitionCollection(val);
				foreach (SPPersistedColumnDefinition item in columnsDefinition)
				{
					SPPersistedObject sPPersistedObject2 = farm.GetObject(item.Name, val.Id, typeof(SPPersistedColumnDefinition));
					if (sPPersistedObject2 == null && !sPPersistedColumnDefinitionCollection.Contains(item))
					{
						sPPersistedColumnDefinitionCollection.Add(item);
						continue;
					}
					ULS.SendTraceTag(7889729u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Column '{0}' {1}", item.Name, (sPPersistedObject2 == null) ? " does not exist in farm" : " already exists in the collection.");
				}
			}
			ULS.SendTraceTag(946303354u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Installed Usage Definition '{0}'. Enabled setting set to {1}", description, enabled);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946303353u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not create usage definition named '{0}'. Error message: {1}", description, ex.ToString());
			throw;
		}
	}

	private SPUsageApplication FindLocalApplication()
	{
		if (base.Applications == null || base.Applications.Count == 0)
		{
			return null;
		}
		SPUsageApplication sPUsageApplication = null;
		foreach (SPServiceApplication application in base.Applications)
		{
			sPUsageApplication = application as SPUsageApplication;
			if (sPUsageApplication != null)
			{
				break;
			}
		}
		return sPUsageApplication;
	}

	Type[] IServiceAdministration.GetApplicationTypes()
	{
		return new Type[1] { typeof(SPUsageApplication) };
	}

	SPPersistedTypeDescription IServiceAdministration.GetApplicationTypeDescription(Type serviceApplicationType)
	{
		if (serviceApplicationType != typeof(SPUsageApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(SPResource.GetString("SPUsageApplicationTypeName"), SPResource.GetString("SPUsageApplicationTypeDescription"));
	}

	SPServiceApplication IServiceAdministration.CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationType != typeof(SPUsageApplication))
		{
			throw new NotSupportedException();
		}
		SPUsageApplication sPUsageApplication = FindLocalApplication();
		if (sPUsageApplication == null)
		{
			sPUsageApplication = SPUsageApplication.Create(name, this, SPDatabaseParameters.CreateParameters("WSS_Logging", SPDatabaseParameterOptions.ResolveNameConflict));
		}
		return sPUsageApplication;
	}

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
		SPUsageServiceProxy sPUsageServiceProxy = base.Farm.GetObject(SPConstants.DefaultLocalObjectName, base.Farm.Id, typeof(SPUsageServiceProxy)) as SPUsageServiceProxy;
		if (null == sPUsageServiceProxy)
		{
			sPUsageServiceProxy = new SPUsageServiceProxy(base.Farm);
			sPUsageServiceProxy.Update(ensure: true);
		}
		SPUsageApplicationProxy sPUsageApplicationProxy = sPUsageServiceProxy.ApplicationProxies.GetValue<SPUsageApplicationProxy>(name);
		if (sPUsageApplicationProxy == null)
		{
			foreach (SPServiceApplicationProxy applicationProxy in sPUsageServiceProxy.ApplicationProxies)
			{
				SPUsageApplicationProxy sPUsageApplicationProxy2 = applicationProxy as SPUsageApplicationProxy;
				if (sPUsageApplicationProxy2 != null && sPUsageApplicationProxy2.UsageApplication != null && sPUsageApplicationProxy2.UsageApplication.Id == serviceApplication.Id)
				{
					sPUsageApplicationProxy = sPUsageApplicationProxy2;
					break;
				}
			}
		}
		if (sPUsageApplicationProxy == null)
		{
			sPUsageApplicationProxy = new SPUsageApplicationProxy(name, sPUsageServiceProxy, (SPUsageApplication)serviceApplication);
			sPUsageApplicationProxy.Update();
		}
		return sPUsageApplicationProxy;
	}

	SPAdministrationLink IServiceAdministration.GetCreateApplicationLink(Type serviceApplicationType)
	{
		if (serviceApplicationType != typeof(SPUsageApplication))
		{
			throw new NotSupportedException();
		}
		return null;
	}

	SPCreateApplicationOptions IServiceAdministration.GetCreateApplicationOptions(Type serviceApplicationType)
	{
		return SPCreateApplicationOptions.Default;
	}

	private void SetStaticConfiguration()
	{
		SPUsageManager usageManager = UsageManager;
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
				ULS.SendTraceTag(5002446u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Static usage logs folder is not valid: {0}.", text);
				try
				{
					string directoryRoot = Directory.GetDirectoryRoot(text);
					DriveInfo driveInfo = new DriveInfo(directoryRoot);
					if (driveInfo.DriveType != DriveType.Fixed)
					{
						string path = text.Substring(directoryRoot.Length);
						text = Path.Combine(new DriveInfo(Environment.GetEnvironmentVariable("SYSTEMDRIVE")).RootDirectory.FullName, path);
						ULS.SendTraceTag(5002447u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Static usage logs folder is on not fixed drive.  Defaulting to system drive: {0}.", text);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5002448u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception occurred trying to find default usage log dir.  Not configuring: {0}", ex.ToString());
				}
			}
			usageManager.UsageLogDir = text;
			flag = true;
		}
		if (value != 0)
		{
			usageManager.UsageLogMaxSpaceGB = value;
			flag = true;
		}
		if (value2 != 0)
		{
			usageManager.UsageLogCutTime = value2;
			flag = true;
			SPUsageImportJobDefinition usageJobDefinition = GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
			if (usageJobDefinition != null && usageJobDefinition.Schedule is SPMinuteSchedule sPMinuteSchedule && sPMinuteSchedule.Interval != value2)
			{
				ULS.SendTraceTag(6305860u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating usage import timer job schedule.");
				sPMinuteSchedule.Interval = (int)value2;
				usageJobDefinition.Schedule = sPMinuteSchedule;
				usageJobDefinition.Update();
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
			dictionary = value3.Split(';').ToDictionary((string s) => s.ToUpperInvariant(), (string s) => true);
		}
		if (!string.IsNullOrEmpty(value4))
		{
			if (usageProvidersMaxTotalSizeInBytes <= 0)
			{
				throw new InvalidOperationException(SPResource.GetString("UsageProvidersMaxTotalSizeInBytesUnattendedConfigSettingNotFoundExceptionMessage"));
			}
			dictionary2 = value4.Split(';').ToDictionary((string s) => s.ToUpperInvariant(), (string s) => usageProvidersMaxTotalSizeInBytes);
		}
		foreach (SPUsageDefinition registeredUsageDefinition in usageManager.RegisteredUsageDefinitions)
		{
			bool flag2 = false;
			string key = registeredUsageDefinition.Description.ToUpperInvariant();
			if (dictionary.ContainsKey(key))
			{
				registeredUsageDefinition.Enabled = true;
				flag2 = true;
			}
			if (dictionary2.ContainsKey(key))
			{
				registeredUsageDefinition.MaxTotalSizeInBytes = dictionary2[key];
				flag2 = true;
			}
			if (flag2)
			{
				registeredUsageDefinition.Update();
			}
		}
	}

	SPServiceApplication IServiceStaticDeployment.CreateStaticApplication()
	{
		SPUsageApplication sPUsageApplication = null;
		string text = "Usage";
		if (base.Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationUsage"))
		{
			sPUsageApplication = base.Applications.GetValue<SPUsageApplication>(text);
			if (sPUsageApplication == null)
			{
				int value = base.Farm.InitializationSettings.GetValue<int>("GridFarmId");
				if (!GetFirstPreconfiguredDatabase("Usage", value, out var dbName, out var dbServer))
				{
					ULS.SendTraceTag(5268758u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Cannot get pre-configured database for usage service.");
					throw new InvalidOperationException("Cannot get pre-configured database for usage service.");
				}
				string username = null;
				SecureString password = null;
				if (!SPKillSwitch.IsActivated(new Guid("8be632e3-9c99-46cd-9d04-937d391e9afe"), "10/24/2017", "DisableUsageDBonAzure"))
				{
					bool flag = false;
					if (!SPKillSwitch.IsActivated(new Guid("e7c55733-7748-47fc-a1c1-0ed0ad547716"), "03/23/2018", "UsageDBUseSQLAuth"))
					{
						flag = !string.IsNullOrEmpty(SPFarm.Local.ConfigurationDatabase.Username) && !string.IsNullOrEmpty(SPFarm.Local.ConfigurationDatabase.Password);
					}
					if (SPFarm.Local.ConfigurationDatabase.IsSqlAzure || flag)
					{
						ULS.SendTraceTag(25262031u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ConfigDatabase is in Azure. Getting SQL username and password for UsageDB");
						username = SPFarm.Local.ConfigurationDatabase.Username;
						password = SPSecureString.FromString(SPFarm.Local.ConfigurationDatabase.Password);
						if (!SPKillSwitch.IsActivated(new Guid("fec33bb5-d96e-4d3d-a67e-8187f8992c24"), "12/4/2017", "GetAzureEndpointForFQDN"))
						{
							string value2 = base.Farm.InitializationSettings.GetValue<string>("SQL_SQLAzureEndpoint");
							if (!string.IsNullOrEmpty(value2))
							{
								dbServer = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { dbServer, value2 });
							}
						}
					}
					else
					{
						ULS.SendTraceTag(25262032u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ConfigDatabase is not in Azure. Will not create UsageDB on SQL Azure");
					}
				}
				else
				{
					ULS.SendTraceTag(25262033u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Will not deploy UsageDB on SQL Azure");
				}
				SPDatabaseParameters sPDatabaseParameters = SPDatabaseParameters.CreateParameters(dbName, dbServer, username, password, null, SPDatabaseParameterOptions.None);
				ULS.SendTraceTag(5002449u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application with {0}.", sPDatabaseParameters.ToString());
				sPUsageApplication = ProvisionApplicationAndProxy(text, sPDatabaseParameters);
				GrantTelemetryAdminAccess(sPUsageApplication);
				SetStaticConfiguration();
			}
		}
		else
		{
			ULS.SendTraceTag(5002450u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping creation of usage application with since static instance creation not configured.");
		}
		return sPUsageApplication;
	}

	private void GrantTelemetryAdminAccess(SPUsageApplication usageApp)
	{
		string value = base.Farm.InitializationSettings.GetValue<string>("TelemetryAdminAccount");
		if (!string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(5002453u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Granting SQL select permissions to telemetry admin account '{0}'.", value);
			try
			{
				usageApp.UsageDatabase.GrantAccess(value, "SPReadOnly");
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5002454u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed granting telemetry users '{0}' read access to usage DB: {1}", value, ex.ToString());
				return;
			}
		}
		ULS.SendTraceTag(5002455u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "No telemetry admin account specified.  Skipping granting of SQL select permissions.");
	}
}
