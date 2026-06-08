using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.SecureStoreService.Server.KeyManagement;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("B85F20D0-BDED-4aa9-9449-F0005B4A0482")]
[IisWebServiceApplicationBackupBehavior]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceApplication : SPIisWebServiceApplication, ISecureStoreServiceApplication, IServiceApplicationStaticDeployment, IDisposable
{
	internal const string CameFromTenantAdminSiteHeaderName = "IsTenantAdmin";

	internal const string CameFromTenantAdminSiteHeaderNamespace = "SSS";

	internal const string ProxyVersion = "ProxyVersion";

	internal const string SecureStoreHeaderNamespace = "SecureStore";

	private const int defaultAuditPurgeDays = 30;

	[Persisted]
	private SecureStoreServiceDatabase secureStoreServiceDatabase;

	[Persisted]
	private int purgeDays;

	[Persisted]
	private bool isAuditEnabled;

	[Persisted]
	private bool isMinDBEnabled;

	private object syncRoot = new object();

	private KeyManager keyManager;

	private ISecureStoreDatabaseProvider databaseProvider;

	private SecureStoreRegistry registry;

	private KeyFreshnessTracker tracker;

	private static Dictionary<Guid, SecureStoreRegistry> SecureStoreRegistryById = new Dictionary<Guid, SecureStoreRegistry>();

	private static Dictionary<Guid, KeyFreshnessTracker> KeyFreshnessTrackersById = new Dictionary<Guid, KeyFreshnessTracker>();

	private static object syncKeyFreshnessRoot = new object();

	private static object syncRegistryRoot = new object();

	private static string NetworkServiceAccount;

	private static string domain;

	private IConnectionSettingsManager connectionSettingsManager;

	private ICredentialsManager credentialsManager;

	private ITargetApplicationManager targetApplicationManager;

	private KeyManager KeyManager
	{
		get
		{
			if (keyManager == null)
			{
				lock (syncRoot)
				{
					if (keyManager == null)
					{
						keyManager = new KeyManager(this);
					}
				}
			}
			return keyManager;
		}
	}

	private static string Domain
	{
		get
		{
			if (domain == null)
			{
				using DirectoryEntry directoryEntry = new DirectoryEntry("WinNT://" + Environment.MachineName).Parent;
				domain = directoryEntry.Name;
			}
			return domain;
		}
	}

	internal static SecureStoreServiceApplication Current => SPIisWebServiceApplication.Current as SecureStoreServiceApplication;

	internal SecureStoreServiceDatabase Database => secureStoreServiceDatabase;

	internal static bool IsMinDBEnabledForSecureStore => SPFarm.Local.InitializationSettings.GetValue<bool>("EnableMinDBForSecureStore");

	internal ISecureStoreDatabaseProvider DatabaseProvider
	{
		get
		{
			if (databaseProvider == null)
			{
				lock (syncRoot)
				{
					if (databaseProvider == null)
					{
						if (MinDBEnabled)
						{
							if (SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this) == SPPartitionOptions.UnPartitioned)
							{
								databaseProvider = new SSAdminContentDatabaseProvider(this);
							}
							else
							{
								databaseProvider = new SSContentDatabaseProvider(this);
							}
						}
						else
						{
							databaseProvider = new SSServiceDatabaseProvider(secureStoreServiceDatabase);
						}
					}
				}
			}
			return databaseProvider;
		}
	}

	internal SecureStoreRegistry Registry
	{
		get
		{
			if (registry == null)
			{
				lock (syncRegistryRoot)
				{
					if (registry == null)
					{
						ULS.SendTraceTag(8009408u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Attempting to initialize SecureStoreServiceApplication.Registry.");
						SecureStoreRegistryById.TryGetValue(((SPPersistedObject)this).Id, out registry);
						if (registry == null)
						{
							ULS.SendTraceTag(8009409u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Cache miss, attempting to create SecureStoreServiceApplication.Registry.");
							registry = SecureStoreRegistry.Open(this);
							SecureStoreRegistryById[((SPPersistedObject)this).Id] = registry;
						}
					}
				}
				if (registry == null)
				{
					ULS.SendTraceTag(8009410u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Monitorable, "Failed to initialize SecureStoreServiceApplication.Registry.");
				}
			}
			StartTracker();
			return registry;
		}
	}

	internal string[] Administrators
	{
		get
		{
			List<string> list = new List<string>(1);
			IEnumerable<SPAclAccessRule<SPIisWebServiceApplicationRights>> accessRules = ((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)((SPIisWebServiceApplication)this).GetAccessControl()).GetAccessRules();
			foreach (SPAclAccessRule<SPIisWebServiceApplicationRights> item in accessRules)
			{
				list.Add(((SPAccessRule)item).Name);
			}
			return list.ToArray();
		}
	}

	internal int AuditPurgeDays => purgeDays;

	internal bool AuditEnabled => isAuditEnabled;

	internal bool MinDBEnabled
	{
		get
		{
			return isMinDBEnabled;
		}
		set
		{
			ULS.SendTraceTag(24514837u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Attempt to set SecureStoreServiceApplication.MinDBEnabled to '{0}' from '{1}'.", value, isMinDBEnabled);
			if (value)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			isMinDBEnabled = value;
		}
	}

	internal static string MachineAccount
	{
		get
		{
			if (Domain == null)
			{
				return null;
			}
			return Domain + "\\" + Environment.MachineName + "$";
		}
	}

	internal static string InstallSetupPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\SecureStore");

	internal static int DefaultAuditPurgeDays => 30;

	internal string IisSiteName => ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\').First();

	internal string IisApplicationName => ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\').Last();

	internal static bool StopUsingServiceDatabase
	{
		get
		{
			if (SPFarm.IsSPO)
			{
				return !SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService");
			}
			return false;
		}
	}

	protected override string InstallPath => InstallSetupPath;

	protected override string VirtualPath => "SecureStoreService.svc";

	public override Guid ApplicationClassId => new Guid("3B4573CC-A89D-458c-8AC1-3447531285CC");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override string TypeName => Resources.ResourceManager.GetString("SharedServiceApplication_TypeName");

	public override SPAdministrationLink PropertiesLink => new SPAdministrationLink("/_admin/sssvc/CreateSSSvcApplication.aspx?scenarioid=createsssvcapp&appid=" + ((SPPersistedObject)this).Id.ToString());

	public override SPAdministrationLink ManageLink
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			SecureStoreServiceApplicationProxy associatedProxy = GetAssociatedProxy();
			string text = (((SPPersistedObject)(object)associatedProxy != (SPPersistedObject)null) ? ((SPPersistedObject)associatedProxy).Id.ToString() : string.Empty);
			return new SPAdministrationLink("/_admin/sssvc/ManageSSSvcApplication.aspx?AppId=" + text);
		}
	}

	protected override SPNamedCentralAdministrationRights[] AdministrationAccessRights
	{
		get
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected O, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected O, but got Unknown
			string text = Resources.ResourceManager.GetString("Rights_CreateTargetApplication");
			string text2 = Resources.ResourceManager.GetString("Rights_DeleteTargetApplication");
			string text3 = Resources.ResourceManager.GetString("Rights_ManageTargetApplication");
			string text4 = Resources.ResourceManager.GetString("Rights_AllTargetApplications");
			return (SPNamedCentralAdministrationRights[])(object)new SPNamedCentralAdministrationRights[5]
			{
				SPNamedCentralAdministrationRights.FullControl,
				new SPNamedCentralAdministrationRights(text, (SPCentralAdministrationRights)72057594037927937L),
				new SPNamedCentralAdministrationRights(text2, (SPCentralAdministrationRights)72057594037927938L),
				new SPNamedCentralAdministrationRights(text3, (SPCentralAdministrationRights)72057594037927940L),
				new SPNamedCentralAdministrationRights(text4, (SPCentralAdministrationRights)72057594037927944L)
			};
		}
	}

	protected override string DefaultEndpointName => "https";

	internal IConnectionSettingsManager ConnectionSettingsManager
	{
		get
		{
			if (connectionSettingsManager == null)
			{
				lock (syncRoot)
				{
					if (connectionSettingsManager == null)
					{
						connectionSettingsManager = new ConnectionSettingsManager(this);
					}
				}
			}
			return connectionSettingsManager;
		}
	}

	internal ICredentialsManager CredentialsManager
	{
		get
		{
			if (credentialsManager == null)
			{
				lock (syncRoot)
				{
					if (credentialsManager == null)
					{
						credentialsManager = new CredentialsManager(this);
					}
				}
			}
			return credentialsManager;
		}
	}

	internal ITargetApplicationManager TargetApplicationManager
	{
		get
		{
			if (targetApplicationManager == null)
			{
				lock (syncRoot)
				{
					if (targetApplicationManager == null)
					{
						targetApplicationManager = new TargetApplicationManager(this);
					}
				}
			}
			return targetApplicationManager;
		}
	}

	public SecureStoreServiceApplication()
	{
		NetworkServiceAccount = GetNetworkServiceAccountName();
		ClaimsHelper.InitializeSystemAccountNames();
	}

	~SecureStoreServiceApplication()
	{
		try
		{
			Dispose(disposing: false);
		}
		finally
		{
			((object)this).Finalize();
		}
	}

	private SecureStoreServiceApplication(string name, SecureStoreService service, SPIisWebServiceApplicationPool application, SPPartitionOptions partitionOptions)
		: base(name, (SPIisWebService)(object)service, application)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(service, "service");
		ArgumentValidator.Validate<SPIisWebServiceApplicationPool>(application, "application");
		SPServiceApplicationUtilities.SetPartitionOptions((SPServiceApplication)(object)this, partitionOptions);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		NetworkServiceAccount = GetNetworkServiceAccountName();
		ClaimsHelper.InitializeSystemAccountNames();
	}

	internal static SecureStoreServiceApplication Create(string name, SecureStoreService service, SPDatabaseParameters databaseParameters, SPIisWebServiceApplicationPool iisWebServiceApplicationPool)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(service, "service");
		ArgumentValidator.Validate<SPIisWebServiceApplicationPool>(iisWebServiceApplicationPool, "iisWebServiceApplicationPool");
		if (!StopUsingServiceDatabase)
		{
			ArgumentValidator.Validate<SPDatabaseParameters>(databaseParameters, "databaseParameters");
		}
		return CreateSharedServiceApplication(name, service, databaseParameters, enableAudit: false, null, iisWebServiceApplicationPool, createApplicationProxy: false, SPPartitionOptions.UnPartitioned, StopUsingServiceDatabase);
	}

	internal static SecureStoreServiceApplication Create(string name, SecureStoreService service, string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance, SPIisWebServiceApplicationPool applicationPool, bool enableAudit, int? auditPurgeDays)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(service, "service");
		ArgumentValidator.Validate<SPIisWebServiceApplicationPool>(applicationPool, "applicationPool");
		SPDatabaseParameters databaseParameters = null;
		if (!StopUsingServiceDatabase)
		{
			ArgumentValidator.Validate(dbServer, "dbServer");
			ArgumentValidator.Validate(dbName, "dbName");
			databaseParameters = GetDatabaseParameters(dbServer, dbName, dbUserName, dbPassword, failOverServerInstance);
		}
		return CreateSharedServiceApplication(name, service, databaseParameters, enableAudit, auditPurgeDays, applicationPool, createApplicationProxy: true, SPPartitionOptions.UnPartitioned, StopUsingServiceDatabase);
	}

	internal static SecureStoreServiceApplication Create(string name, SecureStoreService service, string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance, SPIisWebServiceApplicationPool applicationPool, bool enableAudit, int? auditPurgeDays, bool createProxy, SPPartitionOptions partitionOptions, bool enableMinDB)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(service, "service");
		ArgumentValidator.Validate<SPIisWebServiceApplicationPool>(applicationPool, "applicationPool");
		SPDatabaseParameters databaseParameters = null;
		if (!StopUsingServiceDatabase)
		{
			ArgumentValidator.Validate(dbServer, "dbServer");
			ArgumentValidator.Validate(dbName, "dbName");
			databaseParameters = GetDatabaseParameters(dbServer, dbName, dbUserName, dbPassword, failOverServerInstance);
		}
		else
		{
			enableMinDB = true;
		}
		return CreateSharedServiceApplication(name, service, databaseParameters, enableAudit, auditPurgeDays, applicationPool, createProxy, partitionOptions, enableMinDB);
	}

	internal void Update(string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance, SPIisWebServiceApplicationPool applicationPool, bool enableAudit, int? auditPurgeDays)
	{
		Update(dbServer, dbName, dbUserName, dbPassword, failOverServerInstance, applicationPool, enableAudit, auditPurgeDays, StopUsingServiceDatabase);
	}

	internal void Update(string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance, SPIisWebServiceApplicationPool applicationPool, bool enableAudit, int? auditPurgeDays, bool enableMinDB)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1702062132u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Updating the SecureStoreServiceApplication '{0}' with new properties.", ((SPPersistedObject)this).Name);
		if (!IsExtensionEnabled() && enableMinDB)
		{
			throw new ArgumentException("the secure store service database extension is not registered, so do not use minDB");
		}
		MinDBEnabled = enableMinDB;
		if (enableMinDB)
		{
			if ((SPPersistedObject)(object)this.secureStoreServiceDatabase != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1702062644u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleting the old database for the application. As the MinDB is enabled");
				((SPPersistedObject)this.secureStoreServiceDatabase).Delete();
				this.secureStoreServiceDatabase = null;
			}
			return;
		}
		if (enableAudit && !auditPurgeDays.HasValue)
		{
			throw new ArgumentException("auditPurgeDays");
		}
		if ((SPPersistedObject)(object)applicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentException("applicationPool");
		}
		if ((int)SPServer.LocalServerRole != 3 && applicationPool.GetSecurityIdentifier().IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			throw new SecureStoreServiceException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("SecureStore_KM_SecureStoreApplicationApplicationPoolNotAllowedForNonSingleServer"), new object[1] { applicationPool.Name }));
		}
		try
		{
			ULS.SendTraceTag(1702062133u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Updating secure store database to existing database.");
			SPDatabaseParameters databaseParameters = GetDatabaseParameters(dbServer, dbName, dbUserName, dbPassword, failOverServerInstance);
			if ((SPPersistedObject)(object)this.secureStoreServiceDatabase == (SPPersistedObject)null || !this.secureStoreServiceDatabase.IsMatch(databaseParameters))
			{
				ULS.SendTraceTag(1702062134u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Database parameters changed, will update the database.");
				SecureStoreServiceDatabase secureStoreServiceDatabase = SecureStoreServiceDatabase.Create(databaseParameters);
				ULS.SendTraceTag(1702062135u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Persisting the newly created database object to config db.");
				try
				{
					((SPPersistedObject)secureStoreServiceDatabase).Update();
				}
				catch (SPDuplicateObjectException)
				{
					SecureStoreService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreService>();
					SPServiceApplicationCollection applications = ((SPService)value).Applications;
					foreach (SecureStoreServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
					{
						if (!((SPPersistedObject)(object)item == (SPPersistedObject)null) && !(((SPPersistedObject)item).Id == ((SPPersistedObject)this).Id) && item.Database.IsMatch(databaseParameters))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("SharedService_Error_DatabaseAlreadyInUse"), new object[2] { dbName, dbServer }));
						}
					}
					((SPPersistedObject)secureStoreServiceDatabase).Update(true);
				}
				ULS.SendTraceTag(1702062136u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Setting secure store database to application.");
				SecureStoreServiceDatabase secureStoreServiceDatabase2 = this.secureStoreServiceDatabase;
				this.secureStoreServiceDatabase = secureStoreServiceDatabase;
				bool flag = false;
				try
				{
					((SPPersistedObject)this).Update();
					flag = true;
				}
				catch (Exception)
				{
					this.secureStoreServiceDatabase = secureStoreServiceDatabase2;
					throw;
				}
				if (flag)
				{
					((SPPersistedObject)secureStoreServiceDatabase2).Delete();
				}
				ULS.SendTraceTag(1702062137u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Updated the database.");
			}
			else
			{
				ULS.SendTraceTag(1702062384u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "No update in database, just adding failOverServerInstance {0} to the existing database.", failOverServerInstance);
				((SPDatabase)Database).AddFailoverServiceInstance(failOverServerInstance);
				((SPPersistedObject)Database).Update();
				ULS.SendTraceTag(1702062385u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "failOverServerInstance added to the existing database.");
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1702062386u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Updating secure store database to existing database failed. Exception : {0}", ex3);
			throw;
		}
		isAuditEnabled = enableAudit;
		if (!auditPurgeDays.HasValue)
		{
			purgeDays = 30;
		}
		else
		{
			purgeDays = auditPurgeDays.Value;
		}
		SPIisWebServiceApplicationPool applicationPool2 = ((SPIisWebServiceApplication)this).ApplicationPool;
		((SPIisWebServiceApplication)this).ApplicationPool = applicationPool;
		ApplicationPoolChanged(applicationPool2);
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1702062387u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Update done.", ((SPPersistedObject)this).Name);
	}

	internal SecureStoreServiceState GetState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SharedService_Error_SecureStoreServiceApplicationNotProvisioned"));
		}
		_ = StopUsingServiceDatabase;
		return SecureStoreServiceState.GetState(DatabaseProvider, ((SPPersistedObject)this).Id);
	}

	internal void DemandAdminAccess()
	{
		((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)(-1));
	}

	internal SecureStoreServiceApplicationProxy GetAssociatedProxy()
	{
		SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = null;
		SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<SecureStoreServiceProxy>();
		secureStoreServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SecureStoreServiceApplicationProxy>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)secureStoreServiceApplicationProxy == (SPPersistedObject)null || !((SPServiceApplication)this).IsConnected((SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy))
		{
			foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
			{
				if (((SPServiceApplication)this).IsConnected(item))
				{
					secureStoreServiceApplicationProxy = item as SecureStoreServiceApplicationProxy;
					break;
				}
			}
		}
		return secureStoreServiceApplicationProxy;
	}

	internal bool TickKeyFreshnessTracker()
	{
		lock (syncKeyFreshnessRoot)
		{
			if (tracker != null)
			{
				ULS.SendTraceTag(1718760817u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Calling Tick on the tracker.");
				tracker.Tick();
				return tracker.IsMasterKeyFresh;
			}
		}
		return false;
	}

	internal void StartKeyFreshnessTracker()
	{
		StartTracker();
	}

	public static bool IsExtensionEnabled()
	{
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)(object)contentService == (SPPersistedObject)null)
		{
			return false;
		}
		SPContentDatabaseExtensionTypeCollection registeredDatabaseExtensionTypes = contentService.RegisteredDatabaseExtensionTypes;
		if (registeredDatabaseExtensionTypes == null)
		{
			return false;
		}
		bool result = false;
		foreach (Type item in (IEnumerable<Type>)registeredDatabaseExtensionTypes)
		{
			if (item == typeof(SecureStoreServiceDatabaseExtension))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected override void ProvisionLocal(SPServiceInstance serviceInstance)
	{
		ULS.SendTraceTag(1048603u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Started for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
		lock (syncRegistryRoot)
		{
			if (SecureStoreRegistryById.ContainsKey(((SPPersistedObject)this).Id))
			{
				ULS.SendTraceTag(1048604u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Calling SecureStoreRegistryById.Remove({0}) for SecureStoreServiceApplication : {1}", ((SPPersistedObject)this).Id, ((SPPersistedObject)this).Name);
				SecureStoreRegistryById.Remove(((SPPersistedObject)this).Id);
			}
			registry = null;
		}
		List<string> list = new List<string>();
		SecurityIdentifier currentSecurityIdentifier = ((SPWindowsService)((SPPersistedObject)this).Farm.TimerService).ProcessIdentity.CurrentSecurityIdentifier;
		NTAccount nTAccount = (NTAccount)currentSecurityIdentifier.Translate(typeof(NTAccount));
		list.Add(nTAccount.Value);
		SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier();
		if (securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			ULS.SendTraceTag(1048605u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Calling Registry.GrantAccess(NetworkServiceAccount) for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
			list.Add(NetworkServiceAccount);
		}
		else
		{
			NTAccount nTAccount2 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
			ULS.SendTraceTag(1048606u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Calling Registry.GrantAccess({0}) for SecureStoreServiceApplication : {1}", nTAccount2.Value, ((SPPersistedObject)this).Name);
			list.Add(nTAccount2.Value);
		}
		Registry.GrantAccess(list);
		ULS.SendTraceTag(1048607u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Calling Registry.ClearCachedKeys for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
		Registry.ClearCachedKeys();
		ULS.SendTraceTag(1048608u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Calling base ProvisionLocal for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
		((SPIisWebServiceApplication)this).ProvisionLocal(serviceInstance);
		try
		{
			string text = null;
			PSCredential val = null;
			if (((SPPersistedObject)this).Name == "SecureStore")
			{
				text = "SPIisWebServiceApplicationPool";
			}
			else if (((SPPersistedObject)this).Name == "SecureStore-Partitioned")
			{
				text = "SecureStoreEncryptionKey";
			}
			if (text != null && SPFarm.Local.InitializationSettings.TryGetSecret<PSCredential>(text, ref val))
			{
				ULS.SendTraceTag(5595662u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Found passphrase in InitializationSettings for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
				using (SqlCommand sqlCommand = DatabaseProvider.GetPublishPublicKeyCommand(((SPPersistedObject)SPServer.Local).Id, Registry.PublicKey))
				{
					SqlSession session = DatabaseProvider.GetSession(null, forceGetContentDbSession: false);
					if (session == null)
					{
						throw new SecureStoreServiceException("SecureStoreServiceApplication.ProvisionLocal: fail to get session. partitionId: null, command: " + sqlCommand.CommandText);
					}
					session.ExecuteNonQuery(sqlCommand);
				}
				DatabaseProvider.GetEncryptedMasterKey(out var encryptedMasterKey, out var initializationVector, out var _, out var version);
				if (encryptedMasterKey != null)
				{
					byte[] array = null;
					byte[] inArray = null;
					try
					{
						array = CryptoHelper.Decrypt(encryptedMasterKey, CryptoHelper.GetPassPhraseHash(val.Password), initializationVector);
						using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
						string xmlString = Encoding.UTF8.GetString(Registry.PublicKey);
						rSACryptoServiceProvider.FromXmlString(xmlString);
						inArray = rSACryptoServiceProvider.Encrypt(array, fOAEP: true);
					}
					finally
					{
						SecureStringHelper.ClearBytes(array);
					}
					string updatedStatusXml = $"<Parameters><Parameter ServerId=\"{((SPPersistedObject)SPServer.Local).Id}\" EncryptedKey=\"{Convert.ToBase64String(inArray)}\"  KeyVersion=\"{version}\"/></Parameters>";
					using SqlCommand sqlCommand2 = DatabaseProvider.GetUpdateApplicationServersKeyStatusCommand(updatedStatusXml);
					SqlSession session2 = DatabaseProvider.GetSession(null, forceGetContentDbSession: false);
					if (session2 == null)
					{
						throw new SecureStoreServiceException("SecureStoreServiceApplication.ProvisionLocal: fail to get session. partitionId: null, command: " + sqlCommand2.CommandText);
					}
					session2.ExecuteNonQuery(sqlCommand2);
				}
			}
			if (SPFarm.IsSPO)
			{
				ULS.SendTraceTag(7637065u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "ProvisionLocal: Calling RegisterStartupProvider.");
				RegisterStartupProvider();
			}
			else
			{
				ULS.SendTraceTag(7637066u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "ProvisionLocal: Running on-premises so not registering auto start provider");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5595664u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "ProvisionLocal: SetKey failed for SecureStoreServiceApplication : {0} with the following exception: {1}", ((SPPersistedObject)this).Name, ex);
		}
		ULS.SendTraceTag(1048609u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ProvisionLocal: Done for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1702062388u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provisioning started for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		((SPPersistedObject)this).Update();
		if (!MinDBEnabled && (SPPersistedObject)(object)this.secureStoreServiceDatabase != (SPPersistedObject)null)
		{
			try
			{
				try
				{
					((SPPersistedObject)this.secureStoreServiceDatabase).Provision();
				}
				catch (SecureStoreServiceException ex)
				{
					SecureStoreServiceDatabase secureStoreServiceDatabase = this.secureStoreServiceDatabase;
					this.secureStoreServiceDatabase = null;
					((SPPersistedObject)this).Update();
					ULS.SendTraceTag(1718839090u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database provision failed with the following error: {0}.", ex);
					try
					{
						((SPPersistedObject)secureStoreServiceDatabase).Delete();
					}
					catch (InvalidOperationException ex2)
					{
						ULS.SendTraceTag(1718839091u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleting the database from config db failed: {0}.", ex2);
					}
					throw;
				}
			}
			catch
			{
				((SPPersistedObject)this).Status = (SPObjectStatus)2;
				((SPPersistedObject)this).Update();
				throw;
			}
		}
		GrantApplicationPoolAccess();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPIisWebServiceApplication)this).Provision();
		((SPPersistedObject)this).Update();
		if (MinDBEnabled || !((SPDatabase)this.secureStoreServiceDatabase).IsReadOnly)
		{
			TargetApplicationManager.SetAuditInfo(AuditPurgeDays, AuditEnabled);
		}
		else
		{
			ULS.SendTraceTag(1048610u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStore Database is read-only. Not setting Audit Info.");
		}
		ULS.SendTraceTag(1702062391u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provisioning done for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(1702062392u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unprovisioning started for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		if (deleteData && (SPPersistedObject)(object)secureStoreServiceDatabase != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1702062393u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Unprovisioning the database.");
			((SPPersistedObject)secureStoreServiceDatabase).Unprovision();
		}
		((SPIisWebServiceApplication)this).Unprovision(deleteData);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		ULS.SendTraceTag(1702062641u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Disable state set, updating the application on config db.");
		ULS.SendTraceTag(1702062642u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unprovisioning done for SecureStoreServiceApplication : {0}", ((SPPersistedObject)this).Name);
	}

	protected override void UnprovisionLocal(SPServiceInstance serviceInstance)
	{
		((SPIisWebServiceApplication)this).UnprovisionLocal(serviceInstance);
		if (serviceInstance is SecureStoreServiceInstance)
		{
			Registry.Delete();
		}
	}

	public override void Delete()
	{
		ULS.SendTraceTag(1702062643u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleting secure store service application named : {0}", ((SPPersistedObject)this).Name);
		((SPIisWebServiceApplication)this).Delete();
		StopTracker();
		if ((SPPersistedObject)(object)secureStoreServiceDatabase != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6349763u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleting database for the application.");
			((SPPersistedObject)secureStoreServiceDatabase).Delete();
			secureStoreServiceDatabase = null;
		}
		ULS.SendTraceTag(1702062645u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Application deleted.");
	}

	public void RegisterStartupProvider()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		string name = typeof(SecureStoreServicePreload).Name;
		ULS.SendTraceTag(7637067u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicesWebServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. Start", name, IisSiteName, IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
		ServerManager val = new ServerManager();
		try
		{
			Site val2 = val.Sites[IisSiteName];
			Application val3 = val2.Applications["/" + IisApplicationName];
			((ConfigurationElement)val3).SetAttributeValue("serviceAutoStartEnabled", (object)true);
			((ConfigurationElement)val3).SetAttributeValue("serviceAutoStartProvider", (object)name);
			val.CommitChanges();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(7637070u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreServicesWebServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. End", name, IisSiteName, IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
	}

	private static SecureStoreServiceApplication CreateSharedServiceApplication(string name, SecureStoreService service, SPDatabaseParameters databaseParameters, bool enableAudit, int? auditPurgeDays, SPIisWebServiceApplicationPool applicationPool, bool createApplicationProxy, SPPartitionOptions partitionOptions, bool enableMinDB)
	{
		//IL_02c7: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		if (!IsExtensionEnabled() && enableMinDB)
		{
			throw new ArgumentException("the secure store service database extension is not registered, so do not use minDB");
		}
		if (enableAudit && !auditPurgeDays.HasValue)
		{
			throw new ArgumentException("auditPurgeDays");
		}
		if ((SPPersistedObject)(object)applicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("applicationPool");
		}
		ULS.SendTraceTag(1702062646u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Creating Secure Store Service Application '{0}'.", name);
		if ((int)SPServer.LocalServerRole != 3 && applicationPool.GetSecurityIdentifier().IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			ULS.SendTraceTag(1702062648u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Cannot create Secure Store Application '{0}'. SharePoint is intalled in farm mode, NetworkService account cannot be used for Secure Store Application", name);
			throw new SecureStoreServiceException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("SecureStore_KM_SecureStoreApplicationApplicationPoolNotAllowedForNonSingleServer"), new object[1] { applicationPool.Name }));
		}
		SecureStoreServiceApplication secureStoreServiceApplication = null;
		SecureStoreServiceDatabase secureStoreServiceDatabase = null;
		if (!enableMinDB)
		{
			secureStoreServiceDatabase = SecureStoreServiceDatabase.Create(databaseParameters);
			ULS.SendTraceTag(1702062649u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating \"database object\" '{0}' for application. At this time database is not created.", ((SPPersistedObject)secureStoreServiceDatabase).Name);
			try
			{
				ULS.SendTraceTag(1702062896u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Saving \"database object\" '{0}' in the config db.", ((SPPersistedObject)secureStoreServiceDatabase).Name);
				((SPPersistedObject)secureStoreServiceDatabase).Update();
			}
			catch
			{
				ULS.SendTraceTag(1702062897u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Database object '{0}' already exists in the config db.", ((SPPersistedObject)secureStoreServiceDatabase).Name);
				throw;
			}
			try
			{
				if (secureStoreServiceDatabase.Manager.Exists && secureStoreServiceDatabase.Manager.ExistsTable("SSSSecretMasterKey"))
				{
					string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT STATUS FROM [dbo].[SSSState]");
					using SqlCommand command = new SqlCommand(cmdText);
					SqlDataReader sqlDataReader = secureStoreServiceDatabase.SqlSession.ExecuteReader(command);
					if (sqlDataReader.Read())
					{
						int num = (int)sqlDataReader["STATUS"];
						if (num == 2 || num == 3)
						{
							enableMinDB = true;
						}
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(6603328u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to check MinDB status in database {0}.", ((SPPersistedObject)secureStoreServiceDatabase).Name);
			}
		}
		ULS.SendTraceTag(1702062898u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating Secure Store Application, Name : {0}, Application Pool : {1}", name, applicationPool.Name);
		secureStoreServiceApplication = new SecureStoreServiceApplication(name, service, applicationPool, partitionOptions);
		secureStoreServiceApplication.secureStoreServiceDatabase = secureStoreServiceDatabase;
		secureStoreServiceApplication.MinDBEnabled = enableMinDB;
		secureStoreServiceApplication.isAuditEnabled = enableAudit;
		if (!auditPurgeDays.HasValue)
		{
			secureStoreServiceApplication.purgeDays = 30;
		}
		else
		{
			secureStoreServiceApplication.purgeDays = auditPurgeDays.Value;
		}
		try
		{
			ULS.SendTraceTag(1702062899u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Persisting the application '{0}' with Update.", ((SPPersistedObject)secureStoreServiceApplication).Name);
			((SPPersistedObject)secureStoreServiceApplication).Update();
		}
		catch (SPDuplicateObjectException ex)
		{
			SPDuplicateObjectException innerException = ex;
			ULS.SendTraceTag(1702062900u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Application object already exist with name : '{0}'", ((SPPersistedObject)secureStoreServiceApplication).Name);
			((SPPersistedObject)secureStoreServiceDatabase).Delete();
			throw new SecureStoreServiceException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("SharedService_Error_DuplicateSecureStoreApplicationName"), new object[1] { name }), (Exception)(object)innerException);
		}
		SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = null;
		if (createApplicationProxy)
		{
			ULS.SendTraceTag(1702062901u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating default application proxy");
			SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreServiceProxy>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1702062647u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Cannot create Secure Store Application '{0}' as SecureStoreServiceProxy is not installed.", name);
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SharedService_Error_SecureStoreServiceProxyNotInstalled"));
			}
			secureStoreServiceApplicationProxy = new SecureStoreServiceApplicationProxy(name, value, ((SPIisWebServiceApplication)secureStoreServiceApplication).Uri, partitionOptions);
			((SPPersistedObject)secureStoreServiceApplicationProxy).Update(true);
			ULS.SendTraceTag(1702062902u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Application proxy created.");
		}
		if (createApplicationProxy)
		{
			ULS.SendTraceTag(1702062903u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Adding application proxy to default proxy group");
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy);
			((SPPersistedObject)val).Update();
			ULS.SendTraceTag(1702062904u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Application proxy added to default proxy group");
		}
		((SPIisWebServiceApplication)secureStoreServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, "https");
		ULS.SendTraceTag(1702062905u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Secure Store Service Application '{0}' created.", name);
		return secureStoreServiceApplication;
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		((SPIisWebServiceApplication)this).OnProcessIdentityChanged(processSecurityIdentifier);
		GrantApplicationPoolAccess();
	}

	internal void GrantApplicationPoolAccess()
	{
		SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier();
		NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
		ULS.SendTraceTag(1702062389u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Granting user {0} access to database.", nTAccount.Value);
		DatabaseProvider.GrantAccess(nTAccount.Value);
	}

	private static void AddApplicationAdministrators(SPIisWebServiceApplicationSecurity security, string[] administrators)
	{
		if (administrators == null)
		{
			return;
		}
		foreach (string text in administrators)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('\\');
				if (array.Length == 2)
				{
					AddApplicationAdministrator(security, array[0], array[1]);
				}
			}
		}
	}

	private static void AddApplicationAdministrator(SPIisWebServiceApplicationSecurity security, string domainName, string accountName)
	{
		ULS.SendTraceTag(1702063152u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Adding '{0}' as application administrator", accountName);
		NTAccount nTAccount = new NTAccount(domainName, accountName);
		((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)security).SetAccessRule(new SPAclAccessRule<SPIisWebServiceApplicationRights>((IdentityReference)nTAccount, (SPIisWebServiceApplicationRights)(-1)));
		ULS.SendTraceTag(1702063153u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Added '{0}' user as application administrator", accountName);
	}

	private static SPDatabaseParameters GetDatabaseParameters(string dbServer, string dbName, string dbUserName, string dbPassword, string failoverInstance)
	{
		return SPDatabaseParameters.CreateParameters(dbName, dbServer, dbUserName, dbPassword, failoverInstance, (SPDatabaseParameterOptions)0);
	}

	private static string GetNetworkServiceAccountName()
	{
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
		return ((NTAccount)securityIdentifier.Translate(typeof(NTAccount))).Value;
	}

	private void StopTracker()
	{
		ULS.SendTraceTag(1714911080u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "StopTracker called for secure store '{0}'", ((SPPersistedObject)this).Name);
		KeyFreshnessTracker value = tracker;
		if (value == null)
		{
			lock (syncKeyFreshnessRoot)
			{
				KeyFreshnessTrackersById.TryGetValue(((SPPersistedObject)this).Id, out value);
			}
		}
		if (value != null)
		{
			ULS.SendTraceTag(1714911081u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Disposing KeyFreshnessTracker for secure store '{0}'", ((SPPersistedObject)this).Name);
			value.Dispose();
			lock (syncKeyFreshnessRoot)
			{
				if (KeyFreshnessTrackersById.ContainsKey(((SPPersistedObject)this).Id))
				{
					KeyFreshnessTrackersById.Remove(((SPPersistedObject)this).Id);
				}
				value = null;
				tracker = null;
			}
		}
		ULS.SendTraceTag(1714911082u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "StopTracker done for secure store '{0}'", ((SPPersistedObject)this).Name);
	}

	private void StartTracker()
	{
		ULS.SendTraceTag(1714911083u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "StartTracker called for secure store '{0}'", ((SPPersistedObject)this).Name);
		if (!SecureStoreServiceHostFactory.IsCreateServiceHostInvoked)
		{
			ULS.SendTraceTag(1714911084u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Tracker not started because call not made from Service Host.");
			return;
		}
		if (tracker == null)
		{
			lock (syncKeyFreshnessRoot)
			{
				if (tracker == null)
				{
					KeyFreshnessTrackersById.TryGetValue(((SPPersistedObject)this).Id, out tracker);
					if (tracker == null)
					{
						ULS.SendTraceTag(1714911085u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating new KeyFreshnessTracker for secure store '{0}'", ((SPPersistedObject)this).Name);
						tracker = new KeyFreshnessTracker();
						tracker.StartTimer();
						KeyFreshnessTrackersById[((SPPersistedObject)this).Id] = tracker;
					}
				}
			}
		}
		lock (syncKeyFreshnessRoot)
		{
			if (tracker != null && !tracker.IsTimerRunning)
			{
				tracker.StartTimer();
			}
		}
		ULS.SendTraceTag(1714911086u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "StartTracker done for secure store '{0}'", ((SPPersistedObject)this).Name);
	}

	SPServiceApplicationProxy IServiceApplicationStaticDeployment.CreateStaticLocalProxy()
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = null;
		string name = ((SPPersistedObject)this).Name;
		if (NeedToCreateContentProxy() || NeedToCreateFederatedProxy())
		{
			SecureStoreServiceProxy secureStoreServiceProxy = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<SecureStoreServiceProxy>();
			if ((SPPersistedObject)(object)secureStoreServiceProxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6390599u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, Resources.ResourceManager.GetString("ServiceProxyDoesntExistInvokeFirst"));
				secureStoreServiceProxy = new SecureStoreServiceProxy(SPFarm.Local);
				((SPPersistedObject)secureStoreServiceProxy).Update(true);
			}
			secureStoreServiceApplicationProxy = ((SPPersistedObject)secureStoreServiceProxy).GetChild<SecureStoreServiceApplicationProxy>(name);
			if ((SPPersistedObject)(object)secureStoreServiceApplicationProxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6390600u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating default application proxy");
				secureStoreServiceApplicationProxy = new SecureStoreServiceApplicationProxy(name, secureStoreServiceProxy, ((SPIisWebServiceApplication)this).Uri, SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this));
				((SPPersistedObject)secureStoreServiceApplicationProxy).Update(true);
				ULS.SendTraceTag(6390601u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Default application proxy created.");
				if (name == "SecureStore")
				{
					SPServiceApplicationProxyGroup val = ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)SPFarm.Local.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>("UnpartitionedSSS");
					if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
					{
						val = new SPServiceApplicationProxyGroup("UnpartitionedSSS", SPFarm.Local);
					}
					val.Add((SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy);
					((SPPersistedObject)val).Update();
				}
				else if (name == "SecureStore-Partitioned" && SPFarm.Local.InitializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", string.Empty).Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase))
				{
					SPServiceApplicationProxyGroup val2 = SPServiceApplicationProxyGroup.Default;
					val2.Add((SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy);
					((SPPersistedObject)val2).Update();
				}
				((SPPersistedObject)secureStoreServiceApplicationProxy).Provision();
			}
			else
			{
				ULS.SendTraceTag(6390602u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Default proxy {0} already exists. Skip creation.", name);
			}
			List<Uri> list = new List<Uri>(((SPIisWebServiceApplication)this).DefaultEndpoint.ListenUris);
			if (list.Count == 0)
			{
				ULS.SendTraceTag(6390603u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "There are no instances of Secure Store Serivce started. Delay the configuration until first instance provisioned.");
			}
			else
			{
				PSCredential val3 = null;
				if (name == "SecureStore")
				{
					((SPPersistedObject)this).Farm.InitializationSettings.TryGetSecret<PSCredential>("SPIisWebServiceApplicationPool", ref val3);
				}
				else if (name == "SecureStore-Partitioned")
				{
					((SPPersistedObject)this).Farm.InitializationSettings.TryGetSecret<PSCredential>("SecureStoreEncryptionKey", ref val3);
				}
				if (val3 != null)
				{
					secureStoreServiceApplicationProxy.SetKeyforAllServiceAppsInstances(val3.Password);
				}
			}
		}
		return (SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy;
	}

	internal bool NeedToCreateContentProxy()
	{
		if (((SPPersistedObject)this).Name == "SecureStore" && ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationSecureStore"))
		{
			return SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this) == SPPartitionOptions.UnPartitioned;
		}
		return false;
	}

	internal bool NeedToCreateFederatedProxy()
	{
		if (((SPPersistedObject)this).Name == "SecureStore-Partitioned" && ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationSecureStorePartitioned"))
		{
			return SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this) == SPPartitionOptions.UniquePartitionPerSubscription;
		}
		return false;
	}

	internal void ConfigureStaticData()
	{
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Expected O, but got Unknown
		PSCredential val = null;
		if (!(((SPPersistedObject)this).Name == "SecureStore") || !((SPPersistedObject)this).Farm.InitializationSettings.TryGetSecret<PSCredential>("SPIisWebServiceApplicationPool", ref val))
		{
			return;
		}
		if (DatabaseProvider.MasterSecretKeyExists())
		{
			ULS.SendTraceTag(6390604u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStore has been configured unexpectedly. Skip the static configuration.");
			return;
		}
		byte[] iv = null;
		byte[] checksum = null;
		byte[] array = CryptoHelper.GenerateEncryptedMasterKey(CryptoHelper.GetPassPhraseHash(val.Password), out iv, out checksum);
		DatabaseProvider.SetEncryptedMasterKey(array, iv, checksum, out var _);
		bool flag = false;
		if (!SPKillSwitch.IsActivated(new Guid("d1e6c3de-5980-401d-a9be-14c0d336affc"), "3/23/2018", "SkipCreatingUnattendedDataRefreshApplication"))
		{
			ULS.SendTraceTag(36720791u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Skip create secure store unattended data refresh secure store application as it is not needed anymore.");
			flag = false;
		}
		else
		{
			flag = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("EnableDataUnattendedAccount");
			ULS.SendTraceTag(36720792u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "KillSwitch activated. EnableDataUnattendedAccount value in farm initialization settings is '{0}'.", flag);
		}
		if (!flag)
		{
			return;
		}
		string value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>("Security_DataUnattendedAccountAppId");
		string value2 = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>("Security_DataUnattendedAccountOwner");
		string value3 = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>("TenantXP_ReplyToEmailAddress");
		try
		{
			ULS.SendTraceTag(6390605u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating default target application {0}.", value);
			TargetApplication targetApplication = new TargetApplication(value, "Data Refresh Unattended Account (e.g. Excel, Visio, Project)", value3, 0, (TargetApplicationType)1, null);
			IList<TargetApplicationField> list = new List<TargetApplicationField>();
			list.Add(new TargetApplicationField("User Name", masked: false, (SecureStoreCredentialType)5));
			list.Add(new TargetApplicationField("Password", masked: true, (SecureStoreCredentialType)6));
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			PSCredential val2 = null;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6390606u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SPClaimProviderManager was not found.");
				return;
			}
			if (!((SPPersistedObject)this).Farm.InitializationSettings.TryGetSecret<PSCredential>("SPFarmService", ref val2))
			{
				ULS.SendTraceTag(6390607u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to get secrets for SPFarmService.");
				return;
			}
			IList<SecureStoreServiceClaim> list2 = new List<SecureStoreServiceClaim>();
			IList<SecureStoreServiceClaim> list3 = new List<SecureStoreServiceClaim>();
			list2.Add(new SecureStoreServiceClaim(local.ConvertIdentifierToClaim(val2.UserName, (SPIdentifierTypes)1)));
			list3.Add(new SecureStoreServiceClaim(local.ConvertIdentifierToClaim(value2, (SPIdentifierTypes)2)));
			TargetApplicationClaims applicationClaims = new TargetApplicationClaims(list2, list3, null);
			byte[] array2 = null;
			byte[] secureKey = null;
			try
			{
				array2 = CryptoHelper.Decrypt(array, CryptoHelper.GetPassPhraseHash(val.Password), iv);
				secureKey = CryptoHelper.EncryptUsingDpApi(array2);
			}
			finally
			{
				SecureStringHelper.ClearBytes(array2);
			}
			using (SPSqlCommand sPSqlCommand = DatabaseProvider.GetCreateApplicationCommad(SPServiceApplicationUtilities.DefaultPartitionId, targetApplication, list, applicationClaims, CredentialsManager.SecureStoreCryptoProvider, checksum, secureKey, -1))
			{
				SqlSession session = DatabaseProvider.GetSession(SPServiceApplicationUtilities.DefaultPartitionId, forceGetContentDbSession: false);
				if (session == null)
				{
					throw new SecureStoreServiceException(string.Concat("SecureStoreServiceApplication.ConfigureStaticData: fail to get session. partitionId: ", SPServiceApplicationUtilities.DefaultPartitionId, ", command: ", sPSqlCommand.CommandText));
				}
				session.ExecuteNonQuery(sPSqlCommand, new SqlPartitionKey(SPServiceApplicationUtilities.DefaultPartitionId));
				Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, targetApplication.ApplicationId);
			}
			PSCredential val3 = null;
			byte[] credentials = null;
			if (!((SPPersistedObject)this).Farm.InitializationSettings.TryGetSecret<PSCredential>("SPUnattendedDataRefresh", ref val3))
			{
				ULS.SendTraceTag(6390608u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to get secrets for SPUnattendedDataRefresh.");
				return;
			}
			IList<ISecureStoreCredential> list4 = new List<ISecureStoreCredential>();
			list4.Add((ISecureStoreCredential)(object)new SecureStoreCredential(SecureStringHelper.MakeSecureString(val3.UserName), (SecureStoreCredentialType)5));
			list4.Add((ISecureStoreCredential)(object)new SecureStoreCredential(val3.Password, (SecureStoreCredentialType)6));
			SecureStoreCredentialCollection creds = new SecureStoreCredentialCollection(list4);
			using (SerializableSecureStoreCredentialCollection credentials2 = SerializableSecureStoreCredentialCollection.FromSecureStoreCredentialCollection(creds))
			{
				credentials = CredentialsManager.SecureStoreCryptoProvider.Encrypt(list3, credentials2, secureKey);
			}
			using (SPSqlCommand sPSqlCommand2 = DatabaseProvider.GetCredentialsSetCommand(SPServiceApplicationUtilities.DefaultPartitionId, value, null, null, credentials, isGroupCredentials: true, null, verifyAdminClaims: false, checksum))
			{
				SqlSession session2 = DatabaseProvider.GetSession(SPServiceApplicationUtilities.DefaultPartitionId, forceGetContentDbSession: false);
				if (session2 == null)
				{
					throw new SecureStoreServiceException(string.Concat("SecureStoreServiceApplication.ConfigureStaticData: fail to get session. partitionId: ", SPServiceApplicationUtilities.DefaultPartitionId, ", command: ", sPSqlCommand2.CommandText));
				}
				session2.ExecuteNonQuery(sPSqlCommand2, new SqlPartitionKey(SPServiceApplicationUtilities.DefaultPartitionId));
				Helper.ValidateSqlReturnValue(sPSqlCommand2, sPSqlCommand2.ReturnValueParam, null, value);
			}
			ULS.SendTraceTag(6390609u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Default target application {0} created.", value);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6390610u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to configure static target application with exception: {0}", ex);
		}
	}

	internal void ConfigureStaticDataFederated()
	{
		PSCredential val = null;
		if (((SPPersistedObject)this).Name == "SecureStore-Partitioned" && ((SPPersistedObject)this).Farm.InitializationSettings.TryGetSecret<PSCredential>("SecureStoreEncryptionKey", ref val))
		{
			if (DatabaseProvider.MasterSecretKeyExists())
			{
				ULS.SendTraceTag(6697926u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStore has been configured unexpectedly. Skip the static configuration.");
				return;
			}
			byte[] iv = null;
			byte[] checksum = null;
			byte[] encryptedMasterKey = CryptoHelper.GenerateEncryptedMasterKey(CryptoHelper.GetPassPhraseHash(val.Password), out iv, out checksum);
			DatabaseProvider.SetEncryptedMasterKey(encryptedMasterKey, iv, checksum, out var _);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			StopTracker();
		}
	}

	public void CreateApplication(Guid rawPartitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAdminAccess((SPCentralAdministrationRights)72057594037927937L, partitionId, out var needTargetAppAdminCheck);
		TargetApplicationManager.CreateApplication(partitionId, application, applicationFields, applicationClaims, needTargetAppAdminCheck);
	}

	public void CreateConnectionSettings(Guid rawPartitionId, ConnectionSettings connectionSettings)
	{
		ConnectionSettingsManager.CreateConnectionSettings(ResolvePartitionId(rawPartitionId), connectionSettings);
	}

	public void DeleteAllUserCredentials(Guid rawPartitionId, SecureStoreServiceClaim claim)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		if (!DoesUserHasAllApllicationsRight((SPCentralAdministrationRights)72057594037927940L, partitionId))
		{
			string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
			SecureStoreServiceException ex = new SecureStoreServiceException(message);
			ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
			throw ex.GetFaultException();
		}
		CredentialsManager.DeleteAllUserCredentials(partitionId, claim);
	}

	public void DeleteApplication(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAdminAccess((SPCentralAdministrationRights)72057594037927938L, partitionId, out var needTargetAppAdminCheck);
		if (needTargetAppAdminCheck && ((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			needTargetAppAdminCheck = false;
		}
		TargetApplicationManager.DeleteApplication(partitionId, applicationId, needTargetAppAdminCheck);
	}

	public void DeleteConnectionSettings(Guid rawPartitionId, string name)
	{
		ConnectionSettingsManager.DeleteConnectionSettings(ResolvePartitionId(rawPartitionId), name);
	}

	public void DeleteCredentials(Guid rawPartitionId, string applicationId)
	{
		CredentialsManager.DeleteCredentials(ResolvePartitionId(rawPartitionId), applicationId);
	}

	public void DeleteUserCredentials(Guid rawPartitionId, string applicationId, SecureStoreServiceClaim claim)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAdminAccess((SPCentralAdministrationRights)72057594037927940L, partitionId, out var needTargetAppAdminCheck);
		CredentialsManager.DeleteUserCredentials(partitionId, applicationId, claim, needTargetAppAdminCheck);
	}

	public IEnumerable<ConnectionSettings> GetAllConnectionSettings(Guid rawPartitionId, ConnectionSettingsType type)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<ConnectionSettings> enumerable = null;
		return ConnectionSettingsManager.GetAllConnectionSettings(ResolvePartitionId(rawPartitionId), type);
	}

	public TargetApplication GetApplication(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplication(partitionId, applicationId, userApplication: false, needTargetAppAdminCheck);
	}

	public IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplicationAdministratorClaims(partitionId, applicationId, needTargetAppAdminCheck);
	}

	public TargetApplicationClaims GetApplicationClaims(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplicationClaims(partitionId, applicationId, needTargetAppAdminCheck);
	}

	public IList<TargetApplicationField> GetApplicationFields(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplicationFields(partitionId, applicationId, userApplication: false, needTargetAppAdminCheck);
	}

	public IList<SecureStoreServiceClaim> GetApplicationGroupClaims(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplicationGroupClaims(partitionId, applicationId, needTargetAppAdminCheck);
	}

	public IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplicationTicketRedeemerClaims(partitionId, applicationId, needTargetAppAdminCheck);
	}

	public IList<TargetApplication> GetApplications(Guid rawPartitionId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAnyAdminRights(partitionId, out var needTargetAppAdminCheck);
		return TargetApplicationManager.GetApplications(partitionId, needTargetAppAdminCheck);
	}

	public ConnectionSettings GetChildConnectionSettings(Guid rawPartitionId, string parentName)
	{
		ConnectionSettings val = null;
		return ConnectionSettingsManager.GetChildConnectionSettings(ResolvePartitionId(rawPartitionId), parentName);
	}

	public ConnectionSettings GetConnectionSettings(Guid rawPartitionId, string name, bool includeCredentials, out SerializableSecureStoreCredentialCollection targetCredentials, out SerializableSecureStoreCredentialCollection proxyCredentials)
	{
		ConnectionSettings val = null;
		return ConnectionSettingsManager.GetConnectionSettings(ResolvePartitionId(rawPartitionId), name, includeCredentials, out targetCredentials, out proxyCredentials);
	}

	public SerializableSecureStoreCredentialCollection GetCredentials(Guid rawPartitionId, string applicationId)
	{
		return CredentialsManager.GetCredentials(ResolvePartitionId(rawPartitionId), applicationId);
	}

	public SerializableSecureStoreCredentialCollection GetRestrictedCredentials(Guid rawPartitionId, string applicationId)
	{
		return CredentialsManager.GetRestrictedCredentials(ResolvePartitionId(rawPartitionId), applicationId);
	}

	public TargetApplication GetUserApplication(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		return TargetApplicationManager.GetApplication(partitionId, applicationId, userApplication: true, verifyMembership: false);
	}

	public IList<TargetApplicationField> GetUserApplicationFields(Guid rawPartitionId, string applicationId)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		return TargetApplicationManager.GetApplicationFields(partitionId, applicationId, userApplication: true, verifyMembership: false);
	}

	public IList<TargetApplication> GetUserApplications(Guid rawPartitionId)
	{
		return TargetApplicationManager.GetUserApplications(ResolvePartitionId(rawPartitionId));
	}

	public IList<TargetApplication> GetSystemApplications(Guid rawPartitionId)
	{
		if (!ClaimsManager.CurrentUserIsSystemAccount())
		{
			string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
			SecureStoreServiceException ex = new SecureStoreServiceException(message);
			ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
			throw ex.GetFaultException();
		}
		return TargetApplicationManager.GetSystemApplications(ResolvePartitionId(rawPartitionId));
	}

	public string IssueTicket(Guid rawPartitionId)
	{
		return CredentialsManager.IssueTicket(ResolvePartitionId(rawPartitionId));
	}

	public SerializableSecureStoreCredentialCollection RedeemTicket(Guid rawPartitionId, string applicationId, string base64EncodedTicket)
	{
		return CredentialsManager.RedeemTicket(ResolvePartitionId(rawPartitionId), applicationId, base64EncodedTicket);
	}

	public void SetCredentials(Guid rawPartitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials)
	{
		CredentialsManager.SetCredentials(ResolvePartitionId(rawPartitionId), applicationId, credentials);
	}

	public void SetGroupCredentials(Guid rawPartitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAdminAccess((SPCentralAdministrationRights)72057594037927940L, partitionId, out var needTargetAppAdminCheck);
		CredentialsManager.SetGroupCredentials(partitionId, applicationId, credentials, needTargetAppAdminCheck);
	}

	public void SetUserCredentials(Guid rawPartitionId, string applicationId, SecureStoreServiceClaim claim, SerializableSecureStoreCredentialCollection credentials)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAdminAccess((SPCentralAdministrationRights)72057594037927940L, partitionId, out var needTargetAppAdminCheck);
		CredentialsManager.SetUserCredentials(partitionId, applicationId, claim, credentials, needTargetAppAdminCheck);
	}

	public void UpdateApplication(Guid rawPartitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		Guid partitionId = ResolvePartitionId(rawPartitionId);
		ValidateAdminAccess((SPCentralAdministrationRights)72057594037927940L, partitionId, out var needTargetAppAdminCheck);
		TargetApplicationManager.UpdateApplication(partitionId, application, applicationFields, applicationClaims, needTargetAppAdminCheck);
	}

	public void UpdateConnectionSettings(Guid rawPartitionId, ConnectionSettings connectionSettings)
	{
		ConnectionSettingsManager.UpdateConnectionSettings(ResolvePartitionId(rawPartitionId), connectionSettings);
	}

	internal Guid ResolvePartitionId(Guid rawPartitionId)
	{
		return SPServiceApplicationUtilities.ResolvePartitionId((SPServiceApplication)(object)this, rawPartitionId);
	}

	private static bool CallFromTenantAdminSite()
	{
		bool result = false;
		if (OperationContext.Current != null && OperationContext.Current.IncomingMessageHeaders.FindHeader("IsTenantAdmin", "SSS") != -1)
		{
			result = OperationContext.Current.IncomingMessageHeaders.GetHeader<bool>("IsTenantAdmin", "SSS");
		}
		return result;
	}

	private bool DoesUserHasAllApllicationsRight(SPCentralAdministrationRights rights, Guid partitionId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (SPServiceApplicationUtilities.DefaultPartitionId != partitionId)
		{
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this);
			if (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions)
			{
				return CallFromTenantAdminSite();
			}
		}
		if (((SPServiceApplication)this).CheckAdministrationAccess((SPCentralAdministrationRights)(rights | 0x100000000000008L)))
		{
			return true;
		}
		return false;
	}

	private bool DoesUserHasApllicationsRight(SPCentralAdministrationRights rights)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((SPServiceApplication)this).CheckAdministrationAccess(rights);
	}

	private void ValidateAdminAccess(SPCentralAdministrationRights rights, Guid partitionId, out bool needTargetAppAdminCheck)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (SPServiceApplicationUtilities.DefaultPartitionId != partitionId)
		{
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this);
			if (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions)
			{
				needTargetAppAdminCheck = !CallFromTenantAdminSite();
				return;
			}
		}
		if (DoesUserHasAllApllicationsRight(rights, partitionId))
		{
			needTargetAppAdminCheck = false;
			return;
		}
		if (DoesUserHasApllicationsRight(rights))
		{
			needTargetAppAdminCheck = true;
			return;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity claimsIdentity = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (ClaimsHelper.CheckForSystemClaims(claimsIdentity))
		{
			needTargetAppAdminCheck = true;
			return;
		}
		string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
		SecureStoreServiceException ex = new SecureStoreServiceException(message);
		ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
		throw ex.GetFaultException();
	}

	private void ValidateAnyAdminRights(Guid partitionId, out bool needTargetAppAdminCheck)
	{
		needTargetAppAdminCheck = true;
		if (SPServiceApplicationUtilities.DefaultPartitionId != partitionId)
		{
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)this);
			if (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions)
			{
				needTargetAppAdminCheck = !CallFromTenantAdminSite() && !((SPPersistedObject)this).Farm.CurrentUserIsAdministrator();
				return;
			}
		}
		if (((SPServiceApplication)this).CheckAdministrationAccess((SPCentralAdministrationRights)72057594037927937L) || ((SPServiceApplication)this).CheckAdministrationAccess((SPCentralAdministrationRights)72057594037927938L) || ((SPServiceApplication)this).CheckAdministrationAccess((SPCentralAdministrationRights)72057594037927940L))
		{
			if (((SPServiceApplication)this).CheckAdministrationAccess((SPCentralAdministrationRights)72057594037927944L))
			{
				needTargetAppAdminCheck = false;
			}
			return;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity claimsIdentity = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (ClaimsHelper.CheckForSystemClaims(claimsIdentity))
		{
			needTargetAppAdminCheck = true;
			return;
		}
		string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
		SecureStoreServiceException ex = new SecureStoreServiceException(message);
		ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
		throw ex.GetFaultException();
	}

	public string GetChangeMasterSecretKeyToken()
	{
		return KeyManager.GetKeyChangeToken();
	}

	public void ChangeMasterSecretKey(string token, byte[] passPhraseHash)
	{
		KeyManager.ChangeMasterSecretKey(token, passPhraseHash);
	}

	public bool IsMasterSecretKeyPopulated()
	{
		return KeyManager.IsMasterSecretKeyPopulated();
	}

	public void ApplicationPoolChanged(SPIisWebServiceApplicationPool oldApplicationPool)
	{
		ArgumentValidator.Validate<SPIisWebServiceApplicationPool>(oldApplicationPool, "oldApplicationPool");
		if (!(oldApplicationPool.GetSecurityIdentifier() == ((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier()))
		{
			KeyManager.ApplicationPoolChanged(oldApplicationPool);
			if (Database.SqlSession != null)
			{
				Database.SqlSession.ClearPool();
			}
			StopTracker();
		}
	}

	public void SetMasterSecretKey(byte[] passPhraseHash)
	{
		KeyManager.SetMasterSecretKey(passPhraseHash, adminCheck: true);
	}

	public void SetChangeKeyPassphrase(byte[] passPhraseHash)
	{
		KeyManager.SetChangeKeyPassphrase(passPhraseHash);
	}

	internal bool SyncMasterKey()
	{
		bool result = false;
		if (Registry.ChangeKeyPassphrase != null)
		{
			ULS.SendTraceTag(1714842215u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SyncMasterKey - Refreshing the master key with passphrase stored in memory.");
			KeyManager.SetMasterSecretKey(Registry.ChangeKeyPassphrase, adminCheck: false);
			ULS.SendTraceTag(1714842216u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SyncMasterKey - Deleting the passphrase stored in memory.");
			Registry.DeletePassphrase();
			result = true;
		}
		else if (TickKeyFreshnessTracker())
		{
			result = true;
		}
		else
		{
			ULS.SendTraceTag(1714842217u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SyncMasterKey - No passphrase found in memory.");
		}
		return result;
	}
}
