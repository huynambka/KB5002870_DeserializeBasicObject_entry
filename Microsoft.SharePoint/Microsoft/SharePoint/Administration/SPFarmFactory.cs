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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A9 RID: 2217
	public class SPFarmFactory
	{
		// Token: 0x1700198F RID: 6543
		// (get) Token: 0x06005B59 RID: 23385 RVA: 0x002BA43D File Offset: 0x002B863D
		// (set) Token: 0x06005B5A RID: 23386 RVA: 0x002BA445 File Offset: 0x002B8645
		public SqlConnectionStringBuilder ConfigurationDatabase { get; set; }

		// Token: 0x17001990 RID: 6544
		// (get) Token: 0x06005B5B RID: 23387 RVA: 0x002BA44E File Offset: 0x002B864E
		// (set) Token: 0x06005B5C RID: 23388 RVA: 0x002BA456 File Offset: 0x002B8656
		public SqlConnectionStringBuilder AdministrationContentDatabase { get; set; }

		// Token: 0x17001991 RID: 6545
		// (get) Token: 0x06005B5D RID: 23389 RVA: 0x002BA45F File Offset: 0x002B865F
		// (set) Token: 0x06005B5E RID: 23390 RVA: 0x002BA467 File Offset: 0x002B8667
		public SqlConnectionStringBuilder SiteMapDatabase { get; set; }

		// Token: 0x17001992 RID: 6546
		// (get) Token: 0x06005B5F RID: 23391 RVA: 0x002BA470 File Offset: 0x002B8670
		// (set) Token: 0x06005B60 RID: 23392 RVA: 0x002BA478 File Offset: 0x002B8678
		public SqlConnectionStringBuilder TimerServiceDatabase { get; set; }

		// Token: 0x17001993 RID: 6547
		// (get) Token: 0x06005B61 RID: 23393 RVA: 0x002BA481 File Offset: 0x002B8681
		// (set) Token: 0x06005B62 RID: 23394 RVA: 0x002BA489 File Offset: 0x002B8689
		public IdentityType IdentityType
		{
			get
			{
				return this.m_IdentityType;
			}
			set
			{
				if (value == IdentityType.LocalSystem)
				{
					throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount", new object[0]));
				}
				this.m_IdentityType = value;
			}
		}

		// Token: 0x17001994 RID: 6548
		// (get) Token: 0x06005B63 RID: 23395 RVA: 0x002BA4AB File Offset: 0x002B86AB
		private IdentityType AdministrationWebApplicationIdentityType
		{
			get
			{
				if (IdentityType.WindowsServiceVirtualAccount == this.IdentityType)
				{
					return IdentityType.ApplicationPoolIdentity;
				}
				return this.IdentityType;
			}
		}

		// Token: 0x17001995 RID: 6549
		// (get) Token: 0x06005B64 RID: 23396 RVA: 0x002BA4BF File Offset: 0x002B86BF
		// (set) Token: 0x06005B65 RID: 23397 RVA: 0x002BA4C7 File Offset: 0x002B86C7
		public string FarmUser { get; set; }

		// Token: 0x17001996 RID: 6550
		// (get) Token: 0x06005B66 RID: 23398 RVA: 0x002BA4D0 File Offset: 0x002B86D0
		// (set) Token: 0x06005B67 RID: 23399 RVA: 0x002BA4D8 File Offset: 0x002B86D8
		public SecureString FarmPassword { get; set; }

		// Token: 0x17001997 RID: 6551
		// (get) Token: 0x06005B68 RID: 23400 RVA: 0x002BA4E1 File Offset: 0x002B86E1
		// (set) Token: 0x06005B69 RID: 23401 RVA: 0x002BA4E9 File Offset: 0x002B86E9
		public SecureString MasterPassphrase { get; set; }

		// Token: 0x17001998 RID: 6552
		// (get) Token: 0x06005B6A RID: 23402 RVA: 0x002BA4F2 File Offset: 0x002B86F2
		// (set) Token: 0x06005B6B RID: 23403 RVA: 0x002BA4FA File Offset: 0x002B86FA
		public string FarmInitializationSettingsFilePath { get; set; }

		// Token: 0x17001999 RID: 6553
		// (get) Token: 0x06005B6C RID: 23404 RVA: 0x002BA503 File Offset: 0x002B8703
		// (set) Token: 0x06005B6D RID: 23405 RVA: 0x002BA50B File Offset: 0x002B870B
		public bool DoExtraValidation { get; set; }

		// Token: 0x06005B6E RID: 23406 RVA: 0x002BA514 File Offset: 0x002B8714
		public SPFarmFactory()
		{
			this.DoExtraValidation = true;
		}

		// Token: 0x06005B6F RID: 23407 RVA: 0x002BA52C File Offset: 0x002B872C
		public SPFarm Create()
		{
			SPTracingServiceInstance.StaticStart();
			SPFarm spfarm2;
			using (new SPMonitoredScope("SPFarm.Create", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				SPUnattendFarmCreationHandler.Initialize();
				ULS.SendTraceTag(4469667U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the farm {0}", new object[] { SqlSession.GetConnectionStringForLogging(this.ConfigurationDatabase.ToString()) });
				SPFarm.IsBeingCreated = true;
				this.PerformExtraValidation();
				SPServer.ProvisionFarmCreationPrerequisites();
				SPConfigurationDatabase spconfigurationDatabase = this.CreateConfigurationDatabase();
				SPFarm spfarm = new SPFarm(spconfigurationDatabase);
				spfarm.InitializationSettings.Initialize(this.FarmInitializationSettingsFilePath);
				spfarm.Update();
				this.CreateConfigurationDatabaseObject(spfarm);
				FlightHelper.ImportFlightRingSettingFromRegistry();
				this.SetupSecurity(spfarm);
				this.CreateBasicServices(spfarm);
				this.CreateServiceApplications(spfarm);
				SPInstallState spinstallState = spfarm.GetObject(string.Empty, spfarm.Id, typeof(SPInstallState)) as SPInstallState;
				if (null == spinstallState)
				{
					spinstallState = new SPInstallState(string.Empty, spfarm);
				}
				spinstallState.Products = SPFarm.GetInstalledProductIds();
				spinstallState.Update();
				SPManager.CreateGlobalUpgradeSettingsObject(spfarm);
				SPUserSettingsProviderManager.CreateGlobalUserSettingsProviderManager(spfarm);
				SPFarmConfigurationWizardSettings.Create(spfarm);
				SPCentralAdministrationAcl.GetDelegatedAdmins(true);
				SPHealthReportStore sphealthReportStore = new SPHealthReportStore(spfarm);
				sphealthReportStore.Update(true);
				spfarm.ImportObjects(new DirectoryInfo(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Config\\SPPersistedObjects\\Farm")), spfarm);
				SPFarmFactory.AddSPXUserSettingsProvider(spfarm);
				SPPrejoinedFarm.CreateInstance(spfarm);
				SPFarm.OnPostFarmCreated(spfarm);
				ULS.FlushTrace();
				SPFarm.IsBeingCreated = false;
				spfarm.WasJustCreated = true;
				spfarm2 = spfarm;
			}
			return spfarm2;
		}

		// Token: 0x06005B70 RID: 23408 RVA: 0x002BA6C8 File Offset: 0x002B88C8
		internal SPConfigurationDatabase CreateConfigurationDatabase()
		{
			SPConfigurationDatabase spconfigurationDatabase2;
			using (new SPMonitoredScope("Creating the configuration database."))
			{
				SPConfigurationDatabase.Provision(this.ConfigurationDatabase);
				SPConfigurationDatabase spconfigurationDatabase = new SPConfigurationDatabase();
				spconfigurationDatabase.Initialize(this.ConfigurationDatabase, true, false);
				spconfigurationDatabase.CreateContentSafeStoredProcedureRole();
				spconfigurationDatabase2 = spconfigurationDatabase;
			}
			return spconfigurationDatabase2;
		}

		// Token: 0x06005B71 RID: 23409 RVA: 0x002BA724 File Offset: 0x002B8924
		private void CreateConfigurationDatabaseObject(SPFarm farm)
		{
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(this.ConfigurationDatabase.DataSource, out text, out text2);
			Guid guid = Guid.NewGuid();
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, Environment.MachineName))
			{
				guid = SPServer.RegistryServerId;
				if (guid == Guid.Empty)
				{
					guid = (SPServer.RegistryServerId = Guid.NewGuid());
				}
			}
			SPServer spserver = new SPServer(text, farm, guid, false);
			spserver.Update();
			SPDatabaseService spdatabaseService = new SPDatabaseService(SPConstants.DefaultLocalObjectName, farm);
			spdatabaseService.Update();
			SPDatabaseServiceInstance spdatabaseServiceInstance = new SPDatabaseServiceInstance(text2, spserver, spdatabaseService);
			if (!this.ConfigurationDatabase.IntegratedSecurity)
			{
				spdatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
				spdatabaseServiceInstance.SecureDBCredential.Username = this.ConfigurationDatabase.UserID;
				spdatabaseServiceInstance.SecureDBCredential.Password = this.ConfigurationDatabase.Password;
			}
			spdatabaseServiceInstance.Update();
			SPConfigurationDatabase spconfigurationDatabase = new SPConfigurationDatabase(this.ConfigurationDatabase.InitialCatalog, spdatabaseServiceInstance);
			if (!this.ConfigurationDatabase.IntegratedSecurity)
			{
				spconfigurationDatabase.Username = this.ConfigurationDatabase.UserID;
				spconfigurationDatabase.Password = this.ConfigurationDatabase.Password;
			}
			spconfigurationDatabase.Update();
			spconfigurationDatabase.Initialize(this.ConfigurationDatabase, true, true);
			spconfigurationDatabase.Username = this.ConfigurationDatabase.UserID;
			spconfigurationDatabase.Password = this.ConfigurationDatabase.Password;
			if (!string.IsNullOrEmpty(this.ConfigurationDatabase.FailoverPartner))
			{
				spconfigurationDatabase.AddFailoverServiceInstance(this.ConfigurationDatabase.FailoverPartner);
			}
			spconfigurationDatabase.Update();
			farm.PersistedStoreProvider = spconfigurationDatabase;
		}

		// Token: 0x06005B72 RID: 23410 RVA: 0x002BA8A4 File Offset: 0x002B8AA4
		private void SetupSecurity(SPFarm farm)
		{
			this.GenerateCredentialManagementMasterKey(farm);
			using (new SPMonitoredScope("Provisioning certificate authority"))
			{
				SPCertificateAuthority spcertificateAuthority = SPCertificateAuthority.EnsureLocal(farm);
				spcertificateAuthority.Provision();
			}
			using (new SPMonitoredScope("Provisioning trusted root authority manager"))
			{
				SPTrustedRootAuthorityManager sptrustedRootAuthorityManager = SPTrustedRootAuthorityManager.EnsureLocal(farm);
				sptrustedRootAuthorityManager.Provision();
			}
		}

		// Token: 0x06005B73 RID: 23411 RVA: 0x002BA91C File Offset: 0x002B8B1C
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
					ULS.SendTraceTag(4469696U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPIncomingEmailService.");
					SPIncomingEmailService spincomingEmailService = new SPIncomingEmailService(string.Empty, farm);
					spincomingEmailService.Update(true);
				}
				this.CreateTimerService(farm);
				using (new SPMonitoredScope("Creating SPWebService"))
				{
					ULS.SendTraceTag(4469697U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWebService.");
					new SPWebService(string.Empty, farm)
					{
						m_SiteMapDatabaseConnectionString = this.SiteMapDatabase,
						m_TimerServiceDatabaseConnectionString = this.TimerServiceDatabase
					}.Update(true);
				}
				SPFarmFactory.EnsureOutOfBoxFeaturesInstalled(farm);
				this.CreateAdministrationWebService(farm, this.AdministrationContentDatabase, this.AdministrationWebApplicationIdentityType, this.FarmUser, this.FarmPassword);
				using (new SPMonitoredScope("Creating SPAdministrationService"))
				{
					ULS.SendTraceTag(4469699U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPAdministrationService.");
					SPAdministrationService spadministrationService = new SPAdministrationService(SPConstants.AdminServiceName, farm);
					spadministrationService.Update();
				}
				SPWorkflowTimerService.Ensure();
				using (new SPMonitoredScope("Creating SPUserCodeService"))
				{
					ULS.SendTraceTag(4469700U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring SPUserCodeService object in farm.");
					SPUserCodeService.EnsureService(farm, false);
					ULS.SendTraceTag(4469701U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensured SPUserCodeService object in farm.");
				}
				ULS.SendTraceTag(4469702U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWriterService.");
				using (new SPMonitoredScope("Creating SPDiagnosticsService"))
				{
					ULS.SendTraceTag(4469703U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPDiagnosticsService.");
					SPDiagnosticsService spdiagnosticsService = new SPDiagnosticsService(string.Empty, farm);
					spdiagnosticsService.Update();
				}
				using (new SPMonitoredScope("Creating SPUsageService"))
				{
					ULS.SendTraceTag(4469704U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPUsageService.");
					SPUsageService spusageService = new SPUsageService(farm);
					spusageService.Update(true);
					spusageService.Provision();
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
					ULS.SendTraceTag(4469705U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPSecurityTokenService.");
					SPSecurityTokenService spsecurityTokenService = new SPSecurityTokenService(SPConstants.DefaultLocalObjectName, farm);
					spsecurityTokenService.Update(true);
					ULS.SendTraceTag(4469706U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the SPSecurityTokenService.");
					ULS.SendTraceTag(4469707U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the SPSecurityTokenService.");
					spsecurityTokenService.Provision();
					ULS.SendTraceTag(4469708U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the SPSecurityTokenService.");
					ULS.SendTraceTag(4469709U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring the default SPSecurityTokenServiceApplication is created");
					SPSecurityTokenServiceApplication spsecurityTokenServiceApplication = SPSecurityTokenServiceApplication.EnsureDefaultApplication();
					ULS.SendTraceTag(4469710U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully ensured that the default SPSecurityTokenServiceApplication is created");
					ULS.SendTraceTag(4469711U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the default SPSecurityTokenServiceApplication");
					spsecurityTokenServiceApplication.Provision();
					ULS.SendTraceTag(4469712U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the default SPSecurityTokenServiceApplication");
				}
				using (new SPMonitoredScope("Creating SPTopologyWebService service, proxy and application"))
				{
					ULS.SendTraceTag(4469713U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTopologyWebService.");
					SPTopologyWebService sptopologyWebService = new SPTopologyWebService(SPConstants.DefaultLocalObjectName, farm);
					sptopologyWebService.Update(true);
					ULS.SendTraceTag(4469714U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the SPTopologyWebService.");
					ULS.SendTraceTag(4469715U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the SPTopologyWebService.");
					sptopologyWebService.Provision();
					ULS.SendTraceTag(4469716U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the SPTopologyWebService.");
					ULS.SendTraceTag(4469717U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTopologyWebServiceProxy.");
					SPTopologyWebServiceProxy sptopologyWebServiceProxy = new SPTopologyWebServiceProxy(SPConstants.DefaultLocalObjectName, farm);
					sptopologyWebServiceProxy.Update();
					ULS.SendTraceTag(4469718U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the SPTopologyWebServiceProxy.");
					ULS.SendTraceTag(4469719U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the SPTopologyWebServiceProxy.");
					sptopologyWebServiceProxy.Provision();
					ULS.SendTraceTag(4469720U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the SPTopologyWebServiceProxy.");
					ULS.SendTraceTag(4469721U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring the default SPTopologyWebServiceApplication is created and provisioned");
					SPTopologyWebServiceApplication.EnsureDefaultApplication();
					ULS.SendTraceTag(4469722U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully ensured that the default SPTopologyWebServiceApplication is created and provisioned");
				}
				using (new SPMonitoredScope("Creating SPTracingService"))
				{
					ULS.SendTraceTag(4469723U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTracingService.");
					SPTracingService sptracingService = new SPTracingService(farm);
					sptracingService.Update(true);
				}
				farm.EnsureSPDistributedCacheService();
				using (new SPMonitoredScope("Creating SPRequestManagementService"))
				{
					ULS.SendTraceTag(4469724U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPRequestManagementService.");
					SPRequestManagementService sprequestManagementService = new SPRequestManagementService(SPConstants.DefaultLocalObjectName, farm);
					sprequestManagementService.Update(true);
				}
				SPHealthAnalyzer.RegisterCoreRules();
			}
		}

		// Token: 0x06005B74 RID: 23412 RVA: 0x002BAFB4 File Offset: 0x002B91B4
		private void CreateTimerService(SPFarm farm)
		{
			if (farm.TimerService == null)
			{
				using (new SPMonitoredScope("Creating SPTimerService"))
				{
					ULS.SendTraceTag(4469725U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPTimerService.");
					SPTimerService sptimerService = new SPTimerService(SPConstants.TimerServiceName, farm);
					SPProcessIdentity processIdentity = sptimerService.ProcessIdentity;
					processIdentity.CurrentIdentityType = this.IdentityType;
					if (this.IdentityType == IdentityType.SpecificUser)
					{
						processIdentity.Username = this.FarmUser;
						processIdentity.SetPassword(this.FarmPassword);
					}
					else if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsNTServiceVirtualAccountIdentityType(this.IdentityType))
					{
						processIdentity.Username = SPUserUtility.GetNTServiceVirtualAccountName(SPConstants.TimerServiceName);
					}
					sptimerService.Update();
					processIdentity.Update();
					sptimerService.EnsureDefaultJobs();
					farm.ConfigurationDatabase.ServiceInstance.Update();
				}
			}
		}

		// Token: 0x06005B75 RID: 23413 RVA: 0x002BB098 File Offset: 0x002B9298
		private void CreateServiceApplications(SPFarm farm)
		{
			if (farm.InitializationSettings.IsEnabled)
			{
				bool flag = false;
				SPServiceFactory spserviceFactory = new SPServiceFactory();
				SPMonitoredScope spmonitoredScope2;
				SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope("Installing Service Applications", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPCPUCycleCounter()
				}));
				try
				{
					spserviceFactory.InstallServices(false, flag);
				}
				finally
				{
					if (spmonitoredScope2 != null)
					{
						((IDisposable)spmonitoredScope2).Dispose();
					}
				}
				SPExecutionTimeCounter monitor = spmonitoredScope.GetMonitor<SPExecutionTimeCounter>();
				SPCPUCycleCounter monitor2 = spmonitoredScope.GetMonitor<SPCPUCycleCounter>();
				SPSqlQueryCounter monitor3 = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
				ULS.SendTraceTag(4487114U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating service applications took: {0} sec, {1} CPU ticks, {2} SQL queries, {3} SQL duration.", new object[]
				{
					monitor.ElapsedTime.TotalSeconds,
					monitor2.Value,
					monitor3.TotalQueryCount,
					monitor3.TotalDuration
				});
			}
		}

		// Token: 0x06005B76 RID: 23414 RVA: 0x002BB18C File Offset: 0x002B938C
		private void GenerateCredentialManagementMasterKey(SPFarm farm)
		{
			byte[] array = SPCredentialManager.CreateMasterKey(true, this.MasterPassphrase);
			farm.m_rgbMasterKey = array;
			farm.OnMasterPassphraseUpdate();
		}

		// Token: 0x06005B77 RID: 23415 RVA: 0x002BB1B4 File Offset: 0x002B93B4
		internal void CreateAdministrationWebService(SPFarm farm, SqlConnectionStringBuilder administrationContentDatabase, IdentityType identityType, string farmUser, SecureString farmPassword)
		{
			using (new SPMonitoredScope("Creating Admin SPWebService"))
			{
				ULS.SendTraceTag(4469726U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the central administration SPWebService.");
				SPWebService spwebService = new SPWebService(SPConstants.AdminObjectName, farm);
				spwebService.Update(true);
				ULS.SendTraceTag(4469727U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the SPWssAdministrationWebApplication.");
				SPAdministrationWebApplication.CreateDefaultInstance(administrationContentDatabase, spwebService, identityType, farmUser, farmPassword);
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsNTServiceVirtualAccountIdentityType(this.IdentityType))
				{
					bool flag = false;
					farm.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.UpdateUsers, new string[] { farm.TimerService.ProcessIdentity.Username }, null, out flag);
				}
			}
		}

		// Token: 0x06005B78 RID: 23416 RVA: 0x002BB270 File Offset: 0x002B9470
		internal static void EnsureOutOfBoxFeaturesInstalled(SPFarm farm)
		{
			string[] array = new string[]
			{
				"AccessRequests", "AdminLinks", "AnnouncementsList", "AppRegistration", "AppLockdown", "BasicWebParts", "CallTrackList", "CirculationList", "ContactsList", "ContentLightup",
				"ContentTypeSettings", "CTypes", "CustomList", "DataSourceLibrary", "DiscussionsList", "DocumentLibrary", "DownloadFromOfficeDotCom", "EmailTemplates", "EventsList", "ExternalList",
				"FacilityList", "FCGroupsList", "Fields", "GanttTasksList", "GBWProvision", "GBWWebParts", "GettingStarted", "GridList", "GroupWork", "HelpLibrary",
				"HierarchyTasksList", "HolidaysList", "IMEDicList", "IssuesList", "IssueTrackingWorkflow", "LinksList", "MBrowserRedirect", "MBrowserRedirectStapling", "MDSFeature", "MobilityRedirect",
				"MpsWebParts", "NoCodeWorkflowLibrary", "OpenInClient", "PictureLibrary", "PromotedLinksList", "ScheduleList", "SiteHelp", "SiteNotebook", "SiteSettings", "SurveysList",
				"TeamCollab", "TasksList", "TimeCardList", "WebPageLibrary", "WhatsNewList", "WhereaboutsList", "WikiPageHomePage", "WikiWelcome", "WorkflowHistoryList", "workflowProcessList",
				"XmlFormLibrary"
			};
			SPFarmFactory.EnsureOutOfBoxFeaturesInstalled(farm, array, 15);
		}

		// Token: 0x06005B79 RID: 23417 RVA: 0x002BB4AC File Offset: 0x002B96AC
		internal static void EnsureOutOfBoxFeaturesInstalled(SPFarm farm, string[] rgsOutOfBoxFeatures, int compatibilityLevel)
		{
			using (new SPMonitoredScope("Installing OOB Features"))
			{
				Guid empty = Guid.Empty;
				ULS.SendTraceTag(4469728U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Installing out of box features.");
				foreach (string text in rgsOutOfBoxFeatures)
				{
					try
					{
						ULS.SendTraceTag(4469729U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Installing the out of box {0} feature.", new object[] { text });
						string text2 = text + "\\feature.xml";
						farm.FeatureDefinitions.AddInternal(text2, compatibilityLevel, null, empty, null, null, false, true, null);
					}
					catch (InvalidOperationException ex)
					{
						string text3 = "Invalid operation exception while installing out of box feature '{0}', ignoring. (This can occur when a second server is added to the farm, for example.) Exception: {1}";
						ULS.SendTraceTag(4469730U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, text3, new object[]
						{
							text,
							ex.ToString()
						});
					}
				}
			}
		}

		// Token: 0x06005B7A RID: 23418 RVA: 0x002BB5AC File Offset: 0x002B97AC
		private static void AddSPXUserSettingsProvider(SPFarm farm)
		{
			if (!farm.InitializationSettings.GetValueOrDefault<bool>("AddO365SettingsLink", false))
			{
				ULS.SendTraceTag(5297312U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Bypassing external settings service link creation.");
				return;
			}
			try
			{
				ULS.SendTraceTag(5297313U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding the Office 365 Link to the Config DB.");
				string text = "Microsoft.Sharepoint.Spx.Hosted.UserSettingsProviders.O365UserSettingsProvider, Microsoft.SharePoint.Spx.Hosted.UserSettingsProviders, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				Type type = Type.GetType(text);
				if (type == null)
				{
					ULS.SendTraceTag(5297314U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Could not load SPX user settings providers {0}.", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(5297315U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Located the external settings type {0}.", new object[] { type.AssemblyQualifiedName });
					string text2 = "SetO365LinkData";
					MethodInfo method = type.GetMethod(text2, BindingFlags.Static | BindingFlags.Public);
					if (method == null)
					{
						ULS.SendTraceTag(5297344U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "could not find method {0} on type {1}.  Not adding user settings provider link.", new object[] { text2, text });
					}
					else
					{
						method.Invoke(null, null);
						ULS.SendTraceTag(5297345U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Successfully added the Office 365 Link to the Config DB.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5297346U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to add the Office 365 Link to the Config DB {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06005B7B RID: 23419 RVA: 0x002BB708 File Offset: 0x002B9908
		private void PerformExtraValidation()
		{
			if (this.DoExtraValidation)
			{
				using (new SPMonitoredScope("SPFarm creation extra validation"))
				{
					this.ValidateUser();
					SPFarmFactory.UnjoinIfNecessary();
					SPCredentialManager.CleanupMasterKey();
					return;
				}
			}
			SPConfigurationDatabase.CleanRegistryKey();
		}

		// Token: 0x06005B7C RID: 23420 RVA: 0x002BB75C File Offset: 0x002B995C
		private void ValidateUser()
		{
			if (this.IdentityType == IdentityType.SpecificUser)
			{
				string farmUser = this.FarmUser;
				SPFarm.ValidateLogonAccount(ref farmUser, this.FarmPassword);
			}
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x002BB788 File Offset: 0x002B9988
		private static void UnjoinIfNecessary()
		{
			if (SPFarm.Joined)
			{
				ULS.SendTraceTag(4469731U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Create was called while the local machine was already joined to a farm.  The machine will be removed from its old farm and the new farm creation will continue.");
				try
				{
					SPFarm.Local.Unjoin();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4469760U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An exception occurred while unjoining an old farm before creating a new one.  SharePoint will attempt to continue joining the new farm.  Exception message: " + ex.ToString());
				}
			}
		}

		// Token: 0x04003700 RID: 14080
		private IdentityType m_IdentityType = IdentityType.NetworkService;
	}
}
