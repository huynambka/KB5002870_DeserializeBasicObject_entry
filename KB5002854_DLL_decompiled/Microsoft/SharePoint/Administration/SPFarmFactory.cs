using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Security;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration;

public class SPFarmFactory
{
	private IdentityType m_IdentityType = IdentityType.NetworkService;

	public SqlConnectionStringBuilder ConfigurationDatabase { get; set; }

	public SqlConnectionStringBuilder AdministrationContentDatabase { get; set; }

	public SqlConnectionStringBuilder SiteMapDatabase { get; set; }

	public SqlConnectionStringBuilder TimerServiceDatabase { get; set; }

	public IdentityType IdentityType
	{
		get
		{
			return m_IdentityType;
		}
		set
		{
			if (value == IdentityType.LocalSystem)
			{
				throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount"));
			}
			m_IdentityType = value;
		}
	}

	private IdentityType AdministrationWebApplicationIdentityType
	{
		get
		{
			if (IdentityType.WindowsServiceVirtualAccount == IdentityType)
			{
				return IdentityType.ApplicationPoolIdentity;
			}
			return IdentityType;
		}
	}

	public string FarmUser { get; set; }

	public SecureString FarmPassword { get; set; }

	public SecureString MasterPassphrase { get; set; }

	public string FarmInitializationSettingsFilePath { get; set; }

	public bool DoExtraValidation { get; set; }

	public SPFarmFactory()
	{
		DoExtraValidation = true;
	}

	public SPFarm Create()
	{
		SPTracingServiceInstance.StaticStart();
		using (new SPMonitoredScope("SPFarm.Create", TraceSeverity.High, new SPSqlQueryCounter()))
		{
			SPUnattendFarmCreationHandler.Initialize();
			ULS.SendTraceTag(4469667u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the farm {0}", SqlSession.GetConnectionStringForLogging(ConfigurationDatabase.ToString()));
			SPFarm.IsBeingCreated = true;
			PerformExtraValidation();
			SPServer.ProvisionFarmCreationPrerequisites();
			SPConfigurationDatabase configDb = CreateConfigurationDatabase();
			SPFarm sPFarm = new SPFarm(configDb);
			sPFarm.InitializationSettings.Initialize(FarmInitializationSettingsFilePath);
			sPFarm.Update();
			CreateConfigurationDatabaseObject(sPFarm);
			FlightHelper.ImportFlightRingSettingFromRegistry();
			SetupSecurity(sPFarm);
			CreateBasicServices(sPFarm);
			CreateServiceApplications(sPFarm);
			SPInstallState sPInstallState = sPFarm.GetObject(string.Empty, sPFarm.Id, typeof(SPInstallState)) as SPInstallState;
			if (null == sPInstallState)
			{
				sPInstallState = new SPInstallState(string.Empty, sPFarm);
			}
			sPInstallState.Products = SPFarm.GetInstalledProductIds();
			sPInstallState.Update();
			SPManager.CreateGlobalUpgradeSettingsObject(sPFarm);
			SPUserSettingsProviderManager.CreateGlobalUserSettingsProviderManager(sPFarm);
			SPFarmConfigurationWizardSettings.Create(sPFarm);
			SPCentralAdministrationAcl.GetDelegatedAdmins(createIfMissing: true);
			SPHealthReportStore sPHealthReportStore = new SPHealthReportStore(sPFarm);
			sPHealthReportStore.Update(ensure: true);
			sPFarm.ImportObjects(new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Config\\SPPersistedObjects\\Farm")), sPFarm);
			AddSPXUserSettingsProvider(sPFarm);
			SPPrejoinedFarm.CreateInstance(sPFarm);
			SPFarm.OnPostFarmCreated(sPFarm);
			ULS.FlushTrace();
			SPFarm.IsBeingCreated = false;
			sPFarm.WasJustCreated = true;
			return sPFarm;
		}
	}

	internal SPConfigurationDatabase CreateConfigurationDatabase()
	{
		using (new SPMonitoredScope("Creating the configuration database."))
		{
			SPConfigurationDatabase.Provision(ConfigurationDatabase);
			SPConfigurationDatabase sPConfigurationDatabase = new SPConfigurationDatabase();
			sPConfigurationDatabase.Initialize(ConfigurationDatabase, enableCaching: true, checkCompatibility: false);
			sPConfigurationDatabase.CreateContentSafeStoredProcedureRole();
			return sPConfigurationDatabase;
		}
	}

	private void CreateConfigurationDatabaseObject(SPFarm farm)
	{
		SPSqlConnectionString.SplitServerAndInstance(ConfigurationDatabase.DataSource, out var server, out var instance);
		Guid guid = Guid.NewGuid();
		if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(server, Environment.MachineName))
		{
			guid = SPServer.RegistryServerId;
			if (guid == Guid.Empty)
			{
				guid = (SPServer.RegistryServerId = Guid.NewGuid());
			}
		}
		SPServer sPServer = new SPServer(server, farm, guid, bIsSQlAzure: false);
		sPServer.Update();
		SPDatabaseService sPDatabaseService = new SPDatabaseService(SPConstants.DefaultLocalObjectName, farm);
		sPDatabaseService.Update();
		SPDatabaseServiceInstance sPDatabaseServiceInstance = new SPDatabaseServiceInstance(instance, sPServer, sPDatabaseService);
		if (!ConfigurationDatabase.IntegratedSecurity)
		{
			sPDatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
			sPDatabaseServiceInstance.SecureDBCredential.Username = ConfigurationDatabase.UserID;
			sPDatabaseServiceInstance.SecureDBCredential.Password = ConfigurationDatabase.Password;
		}
		sPDatabaseServiceInstance.Update();
		SPConfigurationDatabase sPConfigurationDatabase = new SPConfigurationDatabase(ConfigurationDatabase.InitialCatalog, sPDatabaseServiceInstance);
		if (!ConfigurationDatabase.IntegratedSecurity)
		{
			sPConfigurationDatabase.Username = ConfigurationDatabase.UserID;
			sPConfigurationDatabase.Password = ConfigurationDatabase.Password;
		}
		sPConfigurationDatabase.Update();
		sPConfigurationDatabase.Initialize(ConfigurationDatabase, enableCaching: true, checkCompatibility: true);
		sPConfigurationDatabase.Username = ConfigurationDatabase.UserID;
		sPConfigurationDatabase.Password = ConfigurationDatabase.Password;
		if (!string.IsNullOrEmpty(ConfigurationDatabase.FailoverPartner))
		{
			sPConfigurationDatabase.AddFailoverServiceInstance(ConfigurationDatabase.FailoverPartner);
		}
		sPConfigurationDatabase.Update();
		farm.PersistedStoreProvider = sPConfigurationDatabase;
	}

	private void SetupSecurity(SPFarm farm)
	{
		GenerateCredentialManagementMasterKey(farm);
		using (new SPMonitoredScope("Provisioning certificate authority"))
		{
			SPCertificateAuthority sPCertificateAuthority = SPCertificateAuthority.EnsureLocal(farm);
			sPCertificateAuthority.Provision();
		}
		using (new SPMonitoredScope("Provisioning trusted root authority manager"))
		{
			SPTrustedRootAuthorityManager sPTrustedRootAuthorityManager = SPTrustedRootAuthorityManager.EnsureLocal(farm);
			sPTrustedRootAuthorityManager.Provision();
		}
	}

	private void CreateBasicServices(SPFarm farm)
	{
		SPServiceApplicationProxyGroup.EnsureDefault(farm);
		using (new SPMonitoredScope("Provisioning file url redirect manager"))
		{
			SPFileUrlRedirectManager.Create(farm);
		}
		using (new SPMonitoredScope("Creating Core Services"))
		{
			using (new SPMonitoredScope("Creating SPIncomingEmailService"))
			{
				ULS.SendTraceTag(4469696u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPIncomingEmailService.");
				SPIncomingEmailService sPIncomingEmailService = new SPIncomingEmailService(string.Empty, farm);
				sPIncomingEmailService.Update(ensure: true);
			}
			CreateTimerService(farm);
			using (new SPMonitoredScope("Creating SPWebService"))
			{
				ULS.SendTraceTag(4469697u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWebService.");
				SPWebService sPWebService = new SPWebService(string.Empty, farm);
				sPWebService.m_SiteMapDatabaseConnectionString = SiteMapDatabase;
				sPWebService.m_TimerServiceDatabaseConnectionString = TimerServiceDatabase;
				sPWebService.Update(ensure: true);
			}
			EnsureOutOfBoxFeaturesInstalled(farm);
			CreateAdministrationWebService(farm, AdministrationContentDatabase, AdministrationWebApplicationIdentityType, FarmUser, FarmPassword);
			using (new SPMonitoredScope("Creating SPAdministrationService"))
			{
				ULS.SendTraceTag(4469699u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPAdministrationService.");
				SPAdministrationService sPAdministrationService = new SPAdministrationService(SPConstants.AdminServiceName, farm);
				sPAdministrationService.Update();
			}
			SPWorkflowTimerService.Ensure();
			using (new SPMonitoredScope("Creating SPUserCodeService"))
			{
				ULS.SendTraceTag(4469700u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring SPUserCodeService object in farm.");
				SPUserCodeService.EnsureService(farm, upgrading: false);
				ULS.SendTraceTag(4469701u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensured SPUserCodeService object in farm.");
			}
			ULS.SendTraceTag(4469702u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWriterService.");
			using (new SPMonitoredScope("Creating SPDiagnosticsService"))
			{
				ULS.SendTraceTag(4469703u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPDiagnosticsService.");
				SPDiagnosticsService sPDiagnosticsService = new SPDiagnosticsService(string.Empty, farm);
				sPDiagnosticsService.Update();
			}
			using (new SPMonitoredScope("Creating SPUsageService"))
			{
				ULS.SendTraceTag(4469704u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPUsageService.");
				SPUsageService sPUsageService = new SPUsageService(farm);
				sPUsageService.Update(ensure: true);
				sPUsageService.Provision();
			}
			using (new SPMonitoredScope("Registering SPServiceCallUsageProvider"))
			{
				SPServiceCallUsageProvider.RegisterUsageProvider();
			}
			using (new SPMonitoredScope("Registering SPDistributedCacheCallUsageProvider"))
			{
				SPDistributedCacheCallUsageProvider.RegisterUsageProvider();
			}
			using (new SPMonitoredScope("Creating SPSecurityTokenService service and application"))
			{
				ULS.SendTraceTag(4469705u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPSecurityTokenService.");
				SPSecurityTokenService sPSecurityTokenService = new SPSecurityTokenService(SPConstants.DefaultLocalObjectName, farm);
				sPSecurityTokenService.Update(ensure: true);
				ULS.SendTraceTag(4469706u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the SPSecurityTokenService.");
				ULS.SendTraceTag(4469707u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the SPSecurityTokenService.");
				sPSecurityTokenService.Provision();
				ULS.SendTraceTag(4469708u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the SPSecurityTokenService.");
				ULS.SendTraceTag(4469709u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring the default SPSecurityTokenServiceApplication is created");
				SPSecurityTokenServiceApplication sPSecurityTokenServiceApplication = SPSecurityTokenServiceApplication.EnsureDefaultApplication();
				ULS.SendTraceTag(4469710u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully ensured that the default SPSecurityTokenServiceApplication is created");
				ULS.SendTraceTag(4469711u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the default SPSecurityTokenServiceApplication");
				sPSecurityTokenServiceApplication.Provision();
				ULS.SendTraceTag(4469712u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the default SPSecurityTokenServiceApplication");
			}
			using (new SPMonitoredScope("Creating SPTopologyWebService service, proxy and application"))
			{
				ULS.SendTraceTag(4469713u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTopologyWebService.");
				SPTopologyWebService sPTopologyWebService = new SPTopologyWebService(SPConstants.DefaultLocalObjectName, farm);
				sPTopologyWebService.Update(ensure: true);
				ULS.SendTraceTag(4469714u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the SPTopologyWebService.");
				ULS.SendTraceTag(4469715u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the SPTopologyWebService.");
				sPTopologyWebService.Provision();
				ULS.SendTraceTag(4469716u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the SPTopologyWebService.");
				ULS.SendTraceTag(4469717u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTopologyWebServiceProxy.");
				SPTopologyWebServiceProxy sPTopologyWebServiceProxy = new SPTopologyWebServiceProxy(SPConstants.DefaultLocalObjectName, farm);
				sPTopologyWebServiceProxy.Update();
				ULS.SendTraceTag(4469718u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the SPTopologyWebServiceProxy.");
				ULS.SendTraceTag(4469719u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the SPTopologyWebServiceProxy.");
				sPTopologyWebServiceProxy.Provision();
				ULS.SendTraceTag(4469720u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the SPTopologyWebServiceProxy.");
				ULS.SendTraceTag(4469721u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring the default SPTopologyWebServiceApplication is created and provisioned");
				SPTopologyWebServiceApplication.EnsureDefaultApplication();
				ULS.SendTraceTag(4469722u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully ensured that the default SPTopologyWebServiceApplication is created and provisioned");
			}
			using (new SPMonitoredScope("Creating SPTracingService"))
			{
				ULS.SendTraceTag(4469723u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTracingService.");
				SPTracingService sPTracingService = new SPTracingService(farm);
				sPTracingService.Update(ensure: true);
			}
			farm.EnsureSPDistributedCacheService();
			using (new SPMonitoredScope("Creating SPRequestManagementService"))
			{
				ULS.SendTraceTag(4469724u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPRequestManagementService.");
				SPRequestManagementService sPRequestManagementService = new SPRequestManagementService(SPConstants.DefaultLocalObjectName, farm);
				sPRequestManagementService.Update(ensure: true);
			}
			SPHealthAnalyzer.RegisterCoreRules();
		}
	}

	private void CreateTimerService(SPFarm farm)
	{
		if (!(farm.TimerService == null))
		{
			return;
		}
		using (new SPMonitoredScope("Creating SPTimerService"))
		{
			ULS.SendTraceTag(4469725u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTimerService.");
			SPTimerService sPTimerService = new SPTimerService(SPConstants.TimerServiceName, farm);
			SPProcessIdentity processIdentity = sPTimerService.ProcessIdentity;
			processIdentity.CurrentIdentityType = IdentityType;
			if (IdentityType == IdentityType.SpecificUser)
			{
				processIdentity.Username = FarmUser;
				processIdentity.SetPassword(FarmPassword);
			}
			else if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsNTServiceVirtualAccountIdentityType(IdentityType))
			{
				processIdentity.Username = SPUserUtility.GetNTServiceVirtualAccountName(SPConstants.TimerServiceName);
			}
			sPTimerService.Update();
			processIdentity.Update();
			sPTimerService.EnsureDefaultJobs();
			farm.ConfigurationDatabase.ServiceInstance.Update();
		}
	}

	private void CreateServiceApplications(SPFarm farm)
	{
		if (farm.InitializationSettings.IsEnabled)
		{
			bool provisionServices = false;
			SPServiceFactory sPServiceFactory = new SPServiceFactory();
			SPMonitoredScope sPMonitoredScope;
			using (sPMonitoredScope = new SPMonitoredScope("Installing Service Applications", TraceSeverity.High, new SPSqlQueryCounter(), new SPCPUCycleCounter()))
			{
				sPServiceFactory.InstallServices(installServiceInstances: false, provisionServices);
			}
			SPExecutionTimeCounter monitor = sPMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
			SPCPUCycleCounter monitor2 = sPMonitoredScope.GetMonitor<SPCPUCycleCounter>();
			SPSqlQueryCounter monitor3 = sPMonitoredScope.GetMonitor<SPSqlQueryCounter>();
			ULS.SendTraceTag(4487114u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating service applications took: {0} sec, {1} CPU ticks, {2} SQL queries, {3} SQL duration.", monitor.ElapsedTime.TotalSeconds, monitor2.Value, monitor3.TotalQueryCount, monitor3.TotalDuration);
		}
	}

	private void GenerateCredentialManagementMasterKey(SPFarm farm)
	{
		byte[] rgbMasterKey = SPCredentialManager.CreateMasterKey(generateKeyIfNeeded: true, MasterPassphrase);
		farm.m_rgbMasterKey = rgbMasterKey;
		farm.OnMasterPassphraseUpdate();
	}

	internal void CreateAdministrationWebService(SPFarm farm, SqlConnectionStringBuilder administrationContentDatabase, IdentityType identityType, string farmUser, SecureString farmPassword)
	{
		using (new SPMonitoredScope("Creating Admin SPWebService"))
		{
			ULS.SendTraceTag(4469726u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the central administration SPWebService.");
			SPWebService sPWebService = new SPWebService(SPConstants.AdminObjectName, farm);
			sPWebService.Update(ensure: true);
			ULS.SendTraceTag(4469727u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWssAdministrationWebApplication.");
			SPAdministrationWebApplication.CreateDefaultInstance(administrationContentDatabase, sPWebService, identityType, farmUser, farmPassword);
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsNTServiceVirtualAccountIdentityType(IdentityType))
			{
				bool groupExists = false;
				farm.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.UpdateUsers, new string[1] { farm.TimerService.ProcessIdentity.Username }, null, out groupExists);
			}
		}
	}

	internal static void EnsureOutOfBoxFeaturesInstalled(SPFarm farm)
	{
		string[] rgsOutOfBoxFeatures = new string[61]
		{
			"AccessRequests", "AdminLinks", "AnnouncementsList", "AppRegistration", "AppLockdown", "BasicWebParts", "CallTrackList", "CirculationList", "ContactsList", "ContentLightup",
			"ContentTypeSettings", "CTypes", "CustomList", "DataSourceLibrary", "DiscussionsList", "DocumentLibrary", "DownloadFromOfficeDotCom", "EmailTemplates", "EventsList", "ExternalList",
			"FacilityList", "FCGroupsList", "Fields", "GanttTasksList", "GBWProvision", "GBWWebParts", "GettingStarted", "GridList", "GroupWork", "HelpLibrary",
			"HierarchyTasksList", "HolidaysList", "IMEDicList", "IssuesList", "IssueTrackingWorkflow", "LinksList", "MBrowserRedirect", "MBrowserRedirectStapling", "MDSFeature", "MobilityRedirect",
			"MpsWebParts", "NoCodeWorkflowLibrary", "OpenInClient", "PictureLibrary", "PromotedLinksList", "ScheduleList", "SiteHelp", "SiteNotebook", "SiteSettings", "SurveysList",
			"TeamCollab", "TasksList", "TimeCardList", "WebPageLibrary", "WhatsNewList", "WhereaboutsList", "WikiPageHomePage", "WikiWelcome", "WorkflowHistoryList", "workflowProcessList",
			"XmlFormLibrary"
		};
		EnsureOutOfBoxFeaturesInstalled(farm, rgsOutOfBoxFeatures, 15);
	}

	internal static void EnsureOutOfBoxFeaturesInstalled(SPFarm farm, string[] rgsOutOfBoxFeatures, int compatibilityLevel)
	{
		using (new SPMonitoredScope("Installing OOB Features"))
		{
			Guid empty = Guid.Empty;
			ULS.SendTraceTag(4469728u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Installing out of box features.");
			foreach (string text in rgsOutOfBoxFeatures)
			{
				try
				{
					ULS.SendTraceTag(4469729u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Installing the out of box {0} feature.", text);
					string relativePathToFeatureManifest = text + "\\feature.xml";
					farm.FeatureDefinitions.AddInternal(relativePathToFeatureManifest, compatibilityLevel, null, empty, null, null, force: false, fDoValidation: true, null);
				}
				catch (InvalidOperationException ex)
				{
					string output = "Invalid operation exception while installing out of box feature '{0}', ignoring. (This can occur when a second server is added to the farm, for example.) Exception: {1}";
					ULS.SendTraceTag(4469730u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, output, text, ex.ToString());
				}
			}
		}
	}

	private static void AddSPXUserSettingsProvider(SPFarm farm)
	{
		if (!farm.InitializationSettings.GetValueOrDefault("AddO365SettingsLink", defaultValue: false))
		{
			ULS.SendTraceTag(5297312u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Bypassing external settings service link creation.");
			return;
		}
		try
		{
			ULS.SendTraceTag(5297313u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding the Office 365 Link to the Config DB.");
			string text = "Microsoft.Sharepoint.Spx.Hosted.UserSettingsProviders.O365UserSettingsProvider, Microsoft.SharePoint.Spx.Hosted.UserSettingsProviders, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			Type type = Type.GetType(text);
			if (type == null)
			{
				ULS.SendTraceTag(5297314u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Could not load SPX user settings providers {0}.", text);
				return;
			}
			ULS.SendTraceTag(5297315u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Located the external settings type {0}.", type.AssemblyQualifiedName);
			string text2 = "SetO365LinkData";
			MethodInfo method = type.GetMethod(text2, BindingFlags.Static | BindingFlags.Public);
			if (method == null)
			{
				ULS.SendTraceTag(5297344u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "could not find method {0} on type {1}.  Not adding user settings provider link.", text2, text);
			}
			else
			{
				method.Invoke(null, null);
				ULS.SendTraceTag(5297345u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Successfully added the Office 365 Link to the Config DB.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5297346u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to add the Office 365 Link to the Config DB {0}.", ex.ToString());
		}
	}

	private void PerformExtraValidation()
	{
		if (DoExtraValidation)
		{
			using (new SPMonitoredScope("SPFarm creation extra validation"))
			{
				ValidateUser();
				UnjoinIfNecessary();
				SPCredentialManager.CleanupMasterKey();
				return;
			}
		}
		SPConfigurationDatabase.CleanRegistryKey();
	}

	private void ValidateUser()
	{
		if (IdentityType == IdentityType.SpecificUser)
		{
			string username = FarmUser;
			SPFarm.ValidateLogonAccount(ref username, FarmPassword);
		}
	}

	private static void UnjoinIfNecessary()
	{
		if (SPFarm.Joined)
		{
			ULS.SendTraceTag(4469731u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Create was called while the local machine was already joined to a farm.  The machine will be removed from its old farm and the new farm creation will continue.");
			try
			{
				SPFarm.Local.Unjoin();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4469760u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An exception occurred while unjoining an old farm before creating a new one.  SharePoint will attempt to continue joining the new farm.  Exception message: " + ex.ToString());
			}
		}
	}
}
