using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[AccessServicesWebServiceApplicationBackupBehavior]
[Guid("D4148EC9-6EF8-402a-886B-411B87DCB425")]
internal sealed class AccessServicesWebServiceApplication : SPIisWebServiceApplication, IServiceConfiguration, IServiceApplicationStaticDeployment
{
	internal const string PropertyMaxDatabasesPerLogicalServer = "MaxDatabasesPerLogicalServer";

	internal const string PropertyMinDatabasesReserved = "MinDatabasesReserved";

	internal const string PropertyRequestDurationMax = "RequestDurationMax";

	internal const string PropertySessionsPerUserMax = "SessionsPerUserMax";

	internal const string PropertySessionsPerAnonymousUserMax = "SessionsPerAnonymousUserMax";

	internal const string PropertyCacheTimeout = "CacheTimeout";

	internal const string PropertyPrivateBytesMax = "PrivateBytesMax";

	internal const string PropertyQueryTimeout = "QueryTimeout";

	internal const string PropertyRecoveryPointObjective = "RecoveryPointObjective";

	internal const string PropertySettingsVersion = "SettingsVersion";

	internal const int CurrentSettingsVersion = 1;

	internal const string CreateAccessServiceAppLink = "/_admin/AccessServicesCreateApplication.aspx";

	private const string c_bestSystemSchemaVersionPropertyName = "BestSystemSchemaVersion";

	private const string c_bestProtocolVersionPropertyName = "BestProtocolVersion";

	private const string c_RCChicagoBuildNumberName = "RCChicagoBuildNumber";

	private static bool chicagoBuildNumberNotFoundEventRaised = false;

	private static bool chicagoBuildNumberFoundEventRaised = false;

	private static Version s_minBestSystemSchemaVersion = new Version("15.0.59.0");

	private static Version s_minBestProtocolVersion = new Version("15.0.24.0");

	private AccessServicesHost m_accessServicesHost;

	private SettingsInformation m_settingsInformation;

	[Persisted]
	private Dictionary<string, object> m_settings = new Dictionary<string, object>(StringComparer.CurrentCultureIgnoreCase);

	[Persisted]
	private string sterlingEdition = "Standard";

	[Persisted]
	private string sterlingSLO = "AccessServicesElasticPool";

	[Persisted]
	private int sterlingMaxDBSize = 1;

	private AccessServicesDatabaseServerGroupCollection m_databaseServerGroupCollection;

	[Persisted]
	private bool m_hosted;

	private int m_initialized;

	[Persisted]
	private Dictionary<PackageSource, Guid> m_sourceToDatabaseGroupMapping = new Dictionary<PackageSource, Guid>();

	public AccessServicesHost AccessServicesHost
	{
		get
		{
			if (m_accessServicesHost == null)
			{
				m_accessServicesHost = new AccessServicesHost(this);
			}
			return m_accessServicesHost;
		}
	}

	public override Guid ApplicationClassId => new Guid("93E231CB-8DCB-4df6-9671-654B64392377");

	public override Version ApplicationVersion => Assembly.GetExecutingAssembly().GetName().Version;

	public int MaxDatabasesPerLogicalServer
	{
		get
		{
			int value = -1;
			TryGetValue("MaxDatabasesPerLogicalServer", ref value);
			return value;
		}
		set
		{
			if (value < -1)
			{
				throw new ArgumentException("Cannot assign negative value to MaxDatabasesPerLogicalServer");
			}
			SetValue("MaxDatabasesPerLogicalServer", value, shouldUpdate: true);
		}
	}

	public int MinDatabasesReserved
	{
		get
		{
			int value = -1;
			TryGetValue("MinDatabasesReserved", ref value);
			return value;
		}
		set
		{
			if (value < -1)
			{
				throw new ArgumentException("Cannot assign negative value to MinDatabasesReserved");
			}
			SetValue("MinDatabasesReserved", value, shouldUpdate: true);
		}
	}

	public int RequestDurationMax
	{
		get
		{
			int value = 30;
			TryGetValue("RequestDurationMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("RequestDurationMax", value, shouldUpdate: true);
		}
	}

	public int SessionsPerUserMax
	{
		get
		{
			int value = 10;
			TryGetValue("SessionsPerUserMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("SessionsPerUserMax", value, shouldUpdate: true);
		}
	}

	public int SessionsPerAnonymousUserMax
	{
		get
		{
			int value = 25;
			TryGetValue("SessionsPerAnonymousUserMax", ref value);
			return value;
		}
		set
		{
			SetValue("SessionsPerAnonymousUserMax", value, shouldUpdate: true);
		}
	}

	public int CacheTimeout
	{
		get
		{
			int value = 300;
			TryGetValue("CacheTimeout", ref value);
			return value;
		}
		internal set
		{
			SetValue("CacheTimeout", value, shouldUpdate: true);
		}
	}

	public int PrivateBytesMax
	{
		get
		{
			int value = -1;
			TryGetValue("PrivateBytesMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("PrivateBytesMax", value, shouldUpdate: true);
		}
	}

	public int QueryTimeout
	{
		get
		{
			int value = 60;
			TryGetValue("QueryTimeout", ref value);
			return value;
		}
		internal set
		{
			SetValue("QueryTimeout", value, shouldUpdate: true);
		}
	}

	public int RecoveryPointObjective
	{
		get
		{
			int value = 60;
			TryGetValue("RecoveryPointObjective", ref value);
			return value;
		}
		internal set
		{
			SetValue("RecoveryPointObjective", value, shouldUpdate: true);
		}
	}

	internal AccessServicesDatabaseServerGroupCollection DatabaseServerGroups
	{
		get
		{
			if (m_databaseServerGroupCollection == null)
			{
				m_databaseServerGroupCollection = new AccessServicesDatabaseServerGroupCollection(this);
			}
			return m_databaseServerGroupCollection;
		}
	}

	private Dictionary<PackageSource, Guid> SourceToDatabaseGroupMapping => m_sourceToDatabaseGroupMapping;

	public Version MinSystemSchemaVersion => s_minBestSystemSchemaVersion;

	public Version MinProtocolVersion => s_minBestProtocolVersion;

	public Version ServerSystemSchemaVersion => ServerVersion.ServerSystemSchemaVersion;

	public Version ServerProtocolVersion => ServerVersion.ServerProtocolVersion;

	public Version BestSystemSchemaVersion
	{
		get
		{
			return GetVersionPropertyFromPersistedAppSettings("BestSystemSchemaVersion");
		}
		set
		{
			SetBestVersionProperty("BestSystemSchemaVersion", value);
		}
	}

	public Version BestProtocolVersion
	{
		get
		{
			return GetVersionPropertyFromPersistedAppSettings("BestProtocolVersion");
		}
		set
		{
			SetBestVersionProperty("BestProtocolVersion", value);
		}
	}

	public string RCChicagoBuildNumber
	{
		get
		{
			string rCChicagoBuildNumber = GetRCChicagoBuildNumber();
			if (rCChicagoBuildNumber != null)
			{
				if (!chicagoBuildNumberFoundEventRaised)
				{
					ULSEvent.eventAccSrvRCChicagoBuildNumberFound.Send();
					chicagoBuildNumberFoundEventRaised = true;
				}
			}
			else if (!chicagoBuildNumberNotFoundEventRaised)
			{
				ULSEvent.eventAccSrvRCChicagoBuildNumberNOTFound.Send();
				chicagoBuildNumberNotFoundEventRaised = true;
			}
			return rCChicagoBuildNumber;
		}
		set
		{
			SetRCChicagoBuildNumber(value);
		}
	}

	public string SterlingEdition
	{
		get
		{
			return sterlingEdition;
		}
		set
		{
			sterlingEdition = value;
		}
	}

	public string SterlingSLO
	{
		get
		{
			return sterlingSLO;
		}
		set
		{
			sterlingSLO = value;
		}
	}

	public int SterlingMaxDBSize
	{
		get
		{
			return sterlingMaxDBSize;
		}
		set
		{
			sterlingMaxDBSize = value;
		}
	}

	public bool Hosted => m_hosted;

	public override SPAdministrationLink ManageLink => new SPAdministrationLink(AccessServicesSettingsPage.UrlWithApplicationId("AccessServicesSettingsPage.aspx", ((SPPersistedObject)this).Id, appendAdminSitePrefix: true));

	public override bool Shared
	{
		get
		{
			return false;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override string TypeName => StringManager.GetString(StringManager.StringId.Administration_Services_Application_TypeName);

	internal static AccessServicesWebServiceApplication Local => GetLocal();

	internal int SettingsVersion
	{
		get
		{
			int value = 1;
			TryGetValue("SettingsVersion", ref value);
			return value;
		}
		set
		{
			SetValue("SettingsVersion", value, shouldUpdate: false);
		}
	}

	internal EcsInstanceInformation[] EcsList
	{
		get
		{
			if (IsOnline)
			{
				List<EcsInstanceInformation> list = new List<EcsInstanceInformation>();
				foreach (SPServiceInstance serviceInstance in ((SPServiceApplication)this).ServiceInstances)
				{
					AccessServicesWebServiceInstance accessServicesWebServiceInstance = serviceInstance as AccessServicesWebServiceInstance;
					if ((SPPersistedObject)(object)accessServicesWebServiceInstance != (SPPersistedObject)null && accessServicesWebServiceInstance.IsOnline)
					{
						Uri endpointUri = ((SPIisWebServiceApplication)this).DefaultEndpoint.GetEndpointUri((SPIisWebServiceInstance)(object)accessServicesWebServiceInstance);
						string serverId = ComposeServerId(((SPPersistedObject)accessServicesWebServiceInstance).Id);
						bool isLocal = accessServicesWebServiceInstance.IsLocal;
						EcsInstanceInformation item = new EcsInstanceInformation(serverId, endpointUri, isLocal);
						list.Add(item);
					}
				}
				return list.ToArray();
			}
			ULS.SendTraceTag(566107u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.EcsList: The application {0} is not online.", ((SPPersistedObject)this).Name);
			ULSEvent.eventAccSrvWfeAccessWebServiceApplicationNotOnline_s.Send(((SPPersistedObject)this).Name);
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_AccessWebServiceApplicationNotOnline, ((SPPersistedObject)this).Name));
		}
	}

	internal bool IsOnline => (int)((SPPersistedObject)this).Status == 0;

	internal bool UseHttpsForWebServices => string.Compare(((SPPersistedObject)((SPIisWebServiceApplication)Local).DefaultEndpoint).Name, "https", StringComparison.OrdinalIgnoreCase) == 0;

	internal string IisSiteName => ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\').First();

	internal string IisApplicationName => ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\').Last();

	protected override string InstallPath
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return Path.Combine(SetupUtility.InstallLocation, "WebServices\\Shared\\AccessDataServices");
		}
	}

	protected override string VirtualPath
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return "AccessService.svc";
		}
	}

	protected override string DefaultEndpointName => "http";

	public AccessServicesWebServiceApplication()
	{
	}

	internal AccessServicesWebServiceApplication(string name, AccessServicesWebService service, SPIisWebServiceApplicationPool applicationPool)
		: base(name, (SPIisWebService)(object)service, applicationPool)
	{
	}

	public AccessServicesDatabaseServerGroup GetSourceDatabaseGroupMapping(PackageSource packageSource)
	{
		if (m_sourceToDatabaseGroupMapping.TryGetValue(packageSource, out var value))
		{
			return ((SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)DatabaseServerGroups)[value];
		}
		return null;
	}

	public void SetSourceDatabaseGroupMapping(PackageSource packageSource, AccessServicesDatabaseServerGroup serverGroup)
	{
		if ((SPPersistedObject)(object)serverGroup == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serverGroup");
		}
		if (packageSource == PackageSource.InvalidSource)
		{
			throw new ArgumentException("Cannot add an InvalidSource package source mapping");
		}
		SetSourceDatabaseGroupMapping(packageSource, ((SPPersistedObject)serverGroup).Id);
	}

	public void ClearSourceDatabaseGroupMapping(PackageSource packageSource)
	{
		if (packageSource == PackageSource.InvalidSource)
		{
			throw new ArgumentException("Cannot add an InvalidSource package source mapping");
		}
		SetSourceDatabaseGroupMapping(packageSource, Guid.Empty);
	}

	private void SetSourceDatabaseGroupMapping(PackageSource packageSource, Guid serverGroupId)
	{
		m_sourceToDatabaseGroupMapping[packageSource] = serverGroupId;
	}

	public void SetBestVersionsToMinimumSupportedVersions()
	{
		ULS.SendTraceTag(4331616u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "AccessServicesWebServiceApplication.SetBestVersionsToMinimumSupportedVersions: Updating the best versions to latest. CurrentSystemSchemaVersion={0}; CurrentProtocolVersion={1}; MinSystemSchemaVersion={2}; MinProtocolVersion={3}.", BestSystemSchemaVersion, BestProtocolVersion, MinSystemSchemaVersion, MinProtocolVersion);
		BestSystemSchemaVersion = MinSystemSchemaVersion;
		BestProtocolVersion = MinProtocolVersion;
	}

	public void SetBestVersionsToLatest()
	{
		ULS.SendTraceTag(4331617u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "AccessServicesWebServiceApplication.SetBestVersionsToLatest: Updating the best versions to latest. CurrentSystemSchemaVersion={0}; CurrentProtocolVersion={1}; LatestSystemSchemaVersion={2}; LatestProtocolVersion={3}.", BestSystemSchemaVersion, BestProtocolVersion, ServerVersion.ServerSystemSchemaVersion, ServerVersion.ServerProtocolVersion);
		BestSystemSchemaVersion = ServerVersion.ServerSystemSchemaVersion;
		BestProtocolVersion = ServerVersion.ServerProtocolVersion;
	}

	public void SetRCChicagoBuildNumber(string chicagoBuildNumber)
	{
		ValidateChicagoBuildNumber(chicagoBuildNumber);
		SetValue("RCChicagoBuildNumber", chicagoBuildNumber, shouldUpdate: true);
	}

	private static void ValidateChicagoBuildNumber(string chicagoBuildNumber)
	{
		if (!Regex.IsMatch(chicagoBuildNumber, "^\\d{4}$"))
		{
			throw new InvalidOperationException("Invalid Chicago Build Number : " + chicagoBuildNumber + ", It should be a four digit number . e.g 0001 or 0570 etc.");
		}
	}

	public string GetRCChicagoBuildNumber()
	{
		string value = null;
		if (!TryGetValue("RCChicagoBuildNumber", ref value))
		{
			return null;
		}
		return value;
	}

	internal static void UpgradeServiceEndpoint(SPIisWebServiceApplication webServiceApplication, string oldEndpointName, string newEndpointName, SPIisWebServiceBindingType bindingType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UpgradeServiceEndpoint(webServiceApplication, oldEndpointName, newEndpointName, bindingType, string.Empty);
	}

	internal static void UpgradeServiceEndpoint(SPIisWebServiceApplication webServiceApplication, string oldEndpointName, string newEndpointName, SPIisWebServiceBindingType bindingType, string relativeAddress)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		SPIisWebServiceEndpoint endpointByName = GetEndpointByName(webServiceApplication, oldEndpointName);
		if (!((SPPersistedObject)(object)endpointByName != (SPPersistedObject)null))
		{
			return;
		}
		SPIisWebServiceEndpoint endpointByName2 = GetEndpointByName(webServiceApplication, newEndpointName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)endpointByName2)
		{
			ULS.SendTraceTag(566108u, UlsInformation.Management, ULSTraceLevel.High, "Adding the {0} endpoint to application '{1}'", newEndpointName, ((object)webServiceApplication).ToString());
			webServiceApplication.AddServiceEndpoint(newEndpointName, bindingType, relativeAddress);
		}
		try
		{
			ULS.SendTraceTag(566109u, UlsInformation.Management, ULSTraceLevel.High, "Removing the {0} endpoint from application '{1}'", oldEndpointName, ((object)webServiceApplication).ToString());
			SPIisWebServiceEndpoint defaultEndpoint = webServiceApplication.DefaultEndpoint;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultEndpoint && string.Equals(((SPPersistedObject)endpointByName).Name, ((SPPersistedObject)defaultEndpoint).Name, StringComparison.Ordinal))
			{
				endpointByName2 = GetEndpointByName(webServiceApplication, newEndpointName);
				if (!((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName2))
				{
					ULS.SendTraceTag(566110u, UlsInformation.Management, ULSTraceLevel.High, "An error occurred while deleting the {0} endpoint from application '{1}'. The {0} endpoint cannot be deleted because an alternative default endpoint cannot be found.", oldEndpointName, ((object)webServiceApplication).ToString());
					return;
				}
				webServiceApplication.DefaultEndpoint = endpointByName2;
				((SPPersistedObject)webServiceApplication).Update();
			}
			((SPPersistedObject)endpointByName).Unprovision();
			((SPPersistedObject)endpointByName).Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(566111u, UlsInformation.Management, ULSTraceLevel.High, "An error occurred while deleting the {0} endpoint from application '{1}'. Exception details: {2}", oldEndpointName, ((object)webServiceApplication).ToString(), ex.ToString());
		}
	}

	private static SPIisWebServiceEndpoint GetEndpointByName(SPIisWebServiceApplication webServiceApplication, string endpointName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (endpointName == null)
		{
			return null;
		}
		SPIisWebServiceEndpoint result = null;
		foreach (SPIisWebServiceEndpoint endpoint in webServiceApplication.Endpoints)
		{
			SPIisWebServiceEndpoint val = endpoint;
			if (string.Equals(endpointName, ((SPPersistedObject)val).Name, StringComparison.Ordinal))
			{
				result = val;
				break;
			}
		}
		return result;
	}

	public override void Provision()
	{
		ULS.SendTraceTag(634952u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.Provision: Start");
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		((SPPersistedObject)this).Update();
		try
		{
			((SPIisWebServiceApplication)this).Provision();
			UpgradeServiceEndpoint((SPIisWebServiceApplication)(object)this, string.Empty, "http", (SPIisWebServiceBindingType)1);
			UpgradeServiceEndpoint((SPIisWebServiceApplication)(object)this, "secure", "https", (SPIisWebServiceBindingType)2);
		}
		catch
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)2;
			((SPPersistedObject)this).Update();
			throw;
		}
		RegisterTimerJobs();
		RegisterUsageProviders();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		RegisterAsDatabaseProvider();
		ULS.SendTraceTag(634957u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.Provision: End");
	}

	protected override void ProvisionLocal(SPServiceInstance serviceInstance)
	{
		ULS.SendTraceTag(7087881u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.ProvisionLocal: Start");
		((SPIisWebServiceApplication)this).ProvisionLocal(serviceInstance);
		try
		{
			if (SPFarm.IsSPO)
			{
				ULS.SendTraceTag(7087882u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.ProvisionLocal: Calling RegisterStartupProvider.");
				RegisterStartupProvider();
			}
			else
			{
				ULS.SendTraceTag(7087883u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.ProvisionLocal: Running on-premises.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7087884u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServicesWebServiceApplication.ProvisionLocal: Failed to add Startup provider configuration. Exception: '{0}'", ex);
		}
		ULS.SendTraceTag(7087885u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.ProvisionLocal: End");
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void Update()
	{
		DemandAdministrationWriteAccess();
		((SPIisWebServiceApplication)this).Update();
	}

	private void SetBestVersionProperty(string versionPropertyName, Version versionPropertyValue, bool shouldUpdate = true)
	{
		ValidateBestVersionProperty(versionPropertyName, versionPropertyValue);
		SetValue(versionPropertyName, versionPropertyValue, shouldUpdate);
	}

	private static void ValidateBestVersionProperty(string versionPropertyName, Version versionPropertyValue)
	{
		bool flag = false;
		ULS.SendTraceTag(4331618u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.ValidateBestVersionProperty: VersionPropertyName={0}. VersionPropertyValue={1}.", versionPropertyName, versionPropertyValue);
		if (versionPropertyName switch
		{
			"BestSystemSchemaVersion" => (from action in SystemSchemaUpgradeActions.List
				where action.Version >= s_minBestSystemSchemaVersion
				select action.Version).Contains(versionPropertyValue) ? 1 : 0, 
			"BestProtocolVersion" => (from action in ProtocolUpgradeActions.List
				where action.Version >= s_minBestProtocolVersion
				select action.Version).Contains(versionPropertyValue) ? 1 : 0, 
			_ => 0, 
		} == 0 && versionPropertyValue != null)
		{
			ULS.SendTraceTag(3409507u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServicesWebServiceApplication.ValidateBestVersionProperty: Invalid value passed for BestVersion property. Property={0}; Value={1}.", versionPropertyName, versionPropertyValue);
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.VersionException_ServerNotCompatibleWithClient));
		}
	}

	public void SetValue(string settingName, object value, bool shouldUpdate)
	{
		ULS.SendTraceTag(4331619u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "AccessServicesWebServiceApplication.SetValue: Updating settings property. SettingName={0}; Value={1}; ShouldUpdate={2}.", settingName, value, shouldUpdate);
		m_settings[settingName] = value;
		if (shouldUpdate)
		{
			((SPPersistedObject)this).Update();
		}
	}

	public bool ContainsSetting(string settingName)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			throw new ArgumentException("Argument 'settingName' was null!");
		}
		return m_settings.ContainsKey(settingName);
	}

	public bool TryGetValue<T>(string settingName, ref T value)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			return false;
		}
		if (!m_settings.ContainsKey(settingName))
		{
			ULS.SendTraceTag(566113u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Tried to obtain setting {0} from Conversion Service Application, but it didn't exist.", settingName);
			return false;
		}
		if (!(m_settings[settingName] is T))
		{
			ULS.SendTraceTag(566114u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "TTried to obtain setting {0} but it was not of the specified type.", settingName);
			return false;
		}
		value = (T)m_settings[settingName];
		return true;
	}

	protected override void OnPreCreate()
	{
		((SPPersistedObject)this).OnPreCreate();
		ULS.SendTraceTag(4532124u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreate() Setting configuration properties.");
		OnPreCreateVersionSetting();
		OnPreCreateDatabaseServerSetting();
		ULS.SendTraceTag(4784896u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreate() finishes setting configuration properties.");
	}

	private void OnPreCreateVersionSetting()
	{
		ULS.SendTraceTag(4784897u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() Setting Version.");
		string valueOrDefault = ((SPPersistedObject)this).Farm.InitializationSettings.GetValueOrDefault<string>("AccessServicesVersionSetting", (string)null);
		if (valueOrDefault != null)
		{
			ULS.SendTraceTag(4532125u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() AccessServicesVersionSetting: {0}.", valueOrDefault);
			if (valueOrDefault.Equals("Minimal", StringComparison.OrdinalIgnoreCase))
			{
				if (BestSystemSchemaVersion == null)
				{
					ULS.SendTraceTag(4532126u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() Setting BestSystemSchmaVersion to MinSystemSchmaVersion.");
					SetBestVersionProperty("BestSystemSchemaVersion", MinSystemSchemaVersion, shouldUpdate: false);
				}
				if (BestProtocolVersion == null)
				{
					ULS.SendTraceTag(4532127u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() Setting BestProtocolVersion to MinProtocolVersion.");
					SetBestVersionProperty("BestProtocolVersion", MinProtocolVersion, shouldUpdate: false);
				}
			}
			else
			{
				ULS.SendTraceTag(4532128u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() Setting BestVersion properties to match ServerVersion.");
				SetBestVersionProperty("BestSystemSchemaVersion", ServerVersion.ServerSystemSchemaVersion, shouldUpdate: false);
				SetBestVersionProperty("BestProtocolVersion", ServerVersion.ServerProtocolVersion, shouldUpdate: false);
			}
		}
		else
		{
			ULS.SendTraceTag(4532129u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() AccessServicesVersionSetting not set. No action taken.");
		}
		ULS.SendTraceTag(4532130u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateVersionSetting() BestSystemSchemaVersion={0}; BestProtocolVersion={1}", BestSystemSchemaVersion, BestProtocolVersion);
	}

	private void OnPreCreateDatabaseServerSetting()
	{
		ULS.SendTraceTag(4784898u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateDatabaseServerSetting() Setting Database properties.");
		string valueOrDefault = ((SPPersistedObject)this).Farm.InitializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", (string)null);
		if (valueOrDefault != null)
		{
			ULS.SendTraceTag(4784899u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateDatabaseServerSetting() Deployment Target Environment: {0}", valueOrDefault);
			bool flag = valueOrDefault.Equals("DevBox", StringComparison.OrdinalIgnoreCase) || valueOrDefault.Equals("NBox", StringComparison.OrdinalIgnoreCase);
			SetValue("MaxDatabasesPerLogicalServer", flag ? 250 : 450, shouldUpdate: false);
			SetValue("MinDatabasesReserved", flag ? 50 : 50, shouldUpdate: false);
		}
		ULS.SendTraceTag(4784900u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication: OnPreCreateDatabaseServerSetting() MaxDatabasesPerLogicalServer: {0}, MinDatabasesReserved {1}.", MaxDatabasesPerLogicalServer, MinDatabasesReserved);
	}

	internal static AccessServicesWebServiceApplication Create(string name, AccessServicesWebService service, SPIisWebServiceApplicationPool applicationPool, bool hosted)
	{
		ULS.SendTraceTag(634958u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Entering AccessServicesWebServiceApplication::Create()");
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)service)
		{
			throw new ArgumentNullException("service");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		ULS.SendTraceTag(634960u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Creating the service app with application pool : {0}", ((SPPersistedObject)applicationPool).DisplayName);
		AccessServicesWebServiceApplication accessServicesWebServiceApplication = new AccessServicesWebServiceApplication(name, service, applicationPool);
		accessServicesWebServiceApplication.m_hosted = hosted;
		ULS.SendTraceTag(634961u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Persisting the application '{0}' with Update.", ((SPPersistedObject)accessServicesWebServiceApplication).Name);
		try
		{
			((SPPersistedObject)accessServicesWebServiceApplication).Update();
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(634963u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "The service app already exists; now giving up.");
			throw;
		}
		EnsureProcessAccountIsSecureStoreSystemAccount(applicationPool.ProcessAccount);
		ULS.SendTraceTag(634964u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Exiting AccessServicesWebServiceApplication::Create()");
		return accessServicesWebServiceApplication;
	}

	internal ServiceDatabase GetServiceDatabase()
	{
		return ServiceDatabase.Get(this);
	}

	internal static AccessServicesWebServiceApplication GetLocal()
	{
		AccessServicesWebServiceApplication accessServicesWebServiceApplication = null;
		if ((SPPersistedObject)(object)SPIisWebServiceApplication.Current != (SPPersistedObject)null)
		{
			accessServicesWebServiceApplication = SPIisWebServiceApplication.Current as AccessServicesWebServiceApplication;
			if ((SPPersistedObject)(object)accessServicesWebServiceApplication != (SPPersistedObject)null)
			{
				accessServicesWebServiceApplication.InitAttributes();
				return accessServicesWebServiceApplication;
			}
		}
		try
		{
			AccessServicesWebServiceApplicationProxy local = AccessServicesWebServiceApplicationProxy.GetLocal();
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(566115u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.GetLocal: Could not get the Access Services Application proxy. This indicates that the Access Server service is not properly registered or provisioned.");
				throw new InvalidOperationException();
			}
			accessServicesWebServiceApplication = local.Application;
			if ((SPPersistedObject)(object)accessServicesWebServiceApplication == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(566144u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.GetLocal: Could not get the application associated with this {0} proxy. This indicates that the Access Server service is not properly registered or provisioned.", ((SPPersistedObject)local).Name);
				ULSEvent.eventAccSrvWfeNoAccessWebServiceApplicationInProxy_s.Send(((SPPersistedObject)local).Name);
				throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_NoAccessWebServiceApplicationInProxy, ((SPPersistedObject)local).Name));
			}
			accessServicesWebServiceApplication.InitAttributes();
			return accessServicesWebServiceApplication;
		}
		catch (InvalidOperationException ex)
		{
			Uri requestUrl = ApplicationHost.GetRequestUrl();
			if (null != requestUrl)
			{
				ULS.SendTraceTag(566145u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.GetLocal: An invalid operatiotion exception was thrown by configdb infrastructure: {0}. Request Url: {1}", ex, requestUrl);
			}
			else
			{
				ULS.SendTraceTag(566146u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.GetLocal: An invalid operatiotion exception was thrown by configdb infrastructure: {0}. Can't determine request Url.", ex);
			}
			throw;
		}
		catch (Exception ex2)
		{
			Uri requestUrl2 = ApplicationHost.GetRequestUrl();
			if (null != requestUrl2)
			{
				ULS.SendTraceTag(566147u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.GetLocal: An exception was thrown by configdb infrastructure: {0}. Request Url: {1}", ex2, requestUrl2);
			}
			else
			{
				ULS.SendTraceTag(566148u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.GetLocal: An exception was thrown by configdb infrastructure: {0}. Can't determine request Url.", ex2);
			}
			ULSEvent.eventAccSrvConfigDbAccessFailed_sss.Send(BrandStrings.AccessServices, BrandStrings.OfficeServerSharedServicesDatabase, ex2.Message);
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication));
		}
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(804827u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Entering AccessServicesWebServiceApplication::Unprovision()");
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		((SPPersistedObject)this).Update();
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)AccessServicesWebService.Local).Applications).Count == 1 && (SPPersistedObject)(object)((SPServiceApplication)this).Service != (SPPersistedObject)null)
		{
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("AccessServicesMonitorTimerJob");
			hashSet.Add("SqlConnectionStatsProvider");
			hashSet.Add("SqlEventLogProvider");
			HashSet<string> hashSet2 = hashSet;
			foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)((SPServiceApplication)this).Service.JobDefinitions)
			{
				if (hashSet2.Contains(((SPPersistedObject)item).Name))
				{
					((SPPersistedObject)item).Delete();
					ULS.SendTraceTag(2883681u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.Unprovision: Deleted job '{0}'", ((SPPersistedObject)item).DisplayName);
				}
			}
		}
		((SPIisWebServiceApplication)this).Unprovision(deleteData);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(804828u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Exiting AccessServicesWebServiceApplication::Unprovision()");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(804829u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Deleting AccessServicesWebServiceApplication application named : {0}", ((SPPersistedObject)this).Name);
		foreach (AccessServicesDatabaseServerGroup item in (SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)DatabaseServerGroups)
		{
			item.Delete(this);
		}
		((SPIisWebServiceApplication)this).Delete();
		ULS.SendTraceTag(804831u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Application deleted.");
	}

	public void RegisterStartupProvider()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		string name = typeof(AccessServicesPreload).Name;
		ULS.SendTraceTag(7087886u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. Start", name, IisSiteName, IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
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
		ULS.SendTraceTag(7087889u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesWebServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. End", name, IisSiteName, IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
	}

	internal static AccessServicesWebServiceApplication GetApplicationByName(string name)
	{
		return AccessServicesWebService.Local.GetWebApplicationByName(name);
	}

	internal static AccessServicesWebServiceApplication GetApplicationById(Guid applicationId)
	{
		return AccessServicesWebService.Local.GetWebApplicationById(applicationId);
	}

	internal static string GetLocalAdsServerId()
	{
		AccessServicesWebServiceInstance local = AccessServicesWebServiceInstance.Local;
		return ComposeServerId(((SPPersistedObject)local).Id);
	}

	internal void InitAttributes()
	{
		if (Interlocked.CompareExchange(ref m_initialized, 1, 0) == 0)
		{
			AccessServicesHost.AdsSettings.InitEcsSettings(this);
		}
	}

	internal void RegisterAsDefaultApplication(AccessServicesWebServiceApplicationProxy proxy)
	{
		ULS.SendTraceTag(566157u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplication.RegisterApplicationAsDefault: {0} has to be added into default proxy group", ((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
		val.Add((SPServiceApplicationProxy)(object)proxy);
		((SPPersistedObject)val).Update();
		((SPPersistedObject)((SPServiceApplication)this).ServiceApplicationProxyGroup).Uncache();
		ULS.SendTraceTag(566158u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplication.RegisterApplicationAsDefault: {0} has been added into default proxy group.", ((SPPersistedObject)this).Name);
	}

	internal void DemandAdministrationReadAccess()
	{
		((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)72057594037927936L);
	}

	internal void DemandAdministrationWriteAccess()
	{
		((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)144115188075855872L);
	}

	internal void CloneValues(HybridDictionary incomingValues)
	{
		if (m_settingsInformation == null)
		{
			m_settingsInformation = new SettingsInformation(this);
		}
		m_settingsInformation.SetValuesFromDictionary(incomingValues);
		m_settingsInformation.LogChanges(WindowsIdentity.GetCurrent().Name);
	}

	internal void CommitChanges()
	{
		m_settingsInformation.Update();
		((SPPersistedObject)this).Update();
	}

	internal NTAccount GetApplicationPoolAccount()
	{
		SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier();
		return securityIdentifier.Translate(typeof(NTAccount)) as NTAccount;
	}

	protected override void OnDeserialization()
	{
		((SPIisWebServiceApplication)this).OnDeserialization();
		LogValues();
		if (!m_settings.ContainsKey("SettingsVersion"))
		{
			SettingsVersion = 1;
		}
		m_settingsInformation = new SettingsInformation(this);
	}

	private static string ComposeServerId(Guid guid)
	{
		return guid.ToString();
	}

	private bool ValidateValueDependencies()
	{
		return true;
	}

	private void LogValue(string propertyName, object propertyValue)
	{
		if (m_settings.ContainsKey(propertyName))
		{
			ULS.SendTraceTag(566160u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplication.LogValue: Value of property {0} is {1}.", propertyName, propertyValue);
		}
		else
		{
			ULS.SendTraceTag(566161u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplication.LogValue: Value of property {0} is {1} (default).", propertyName, propertyValue);
		}
	}

	private void LogValues()
	{
		LogValue("RequestDurationMax", RequestDurationMax);
		LogValue("SessionsPerUserMax", SessionsPerUserMax);
		LogValue("CacheTimeout", CacheTimeout);
		LogValue("PrivateBytesMax", PrivateBytesMax);
		LogValue("QueryTimeout", QueryTimeout);
		LogValue("RecoveryPointObjective", RecoveryPointObjective);
		LogValue("SettingsVersion", SettingsVersion);
	}

	private static void RegisterAsDatabaseProvider()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		string assemblyQualifiedName = typeof(MossDatabaseProvider).AssemblyQualifiedName;
		string assemblyQualifiedName2 = typeof(WindowsAzureDatabaseProvider).AssemblyQualifiedName;
		ULS.SendTraceTag(1410246u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.RegisterAsDatabaseProvider: Registering SharePoint Database Provider: {0} and Azure Database Provider: {1}", assemblyQualifiedName, assemblyQualifiedName2);
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
		}
		DatabaseProviderTypePersistedObject child = ((SPPersistedObject)local).GetChild<DatabaseProviderTypePersistedObject>(DatabaseProviderConstants.DatabaseProviderTypePersistedObjectName);
		if ((SPPersistedObject)(object)child == (SPPersistedObject)null)
		{
			child = new DatabaseProviderTypePersistedObject(DatabaseProviderConstants.DatabaseProviderTypePersistedObjectName, (SPPersistedObject)(object)local, DatabaseProviderConstants.DatabaseProviderTypePersistedObjectGuid);
			child.ProviderAssemblyQualifiedTypeName = assemblyQualifiedName;
			child.WindowsAzureProviderAssemblyQualifiedTypeName = assemblyQualifiedName2;
			((SPPersistedObject)child).Update();
		}
		ULS.SendTraceTag(1410248u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.RegisterAsDatabaseProvider: SharePoint Database Provider registration succeeded.", assemblyQualifiedName);
	}

	private static void RegisterUsageProviders()
	{
		AccessServicesMonitorUsageProvider.Register();
		DatabaseOperationUsageProvider.Register();
		ResponseTimeUsageProvider.Register();
		AccessServicesResourceConsumptionProvider.Register();
		if (ServerApplication.IsSPO)
		{
			SqlConnectionStatsUsageProvider.Register();
			SqlEventLogUsageProvider.Register();
		}
		else
		{
			ULS.SendTraceTag(37003340u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebServiceApplication.Provision: Not register SqlConnectionStats and SqlEventLog usage providers. Running on-premises.");
		}
	}

	private void RegisterTimerJobs()
	{
		List<SPJobDefinition> list2;
		if (ServerApplication.IsSPO)
		{
			List<SPJobDefinition> list = new List<SPJobDefinition>();
			list.Add((SPJobDefinition)(object)new AccessServicesMonitorTimerJob(((SPServiceApplication)this).Service));
			list.Add((SPJobDefinition)(object)new SqlConnectionStatsProvider(((SPServiceApplication)this).Service));
			list.Add((SPJobDefinition)(object)new SqlEventLogProvider(((SPServiceApplication)this).Service));
			list2 = list;
		}
		else
		{
			List<SPJobDefinition> list3 = new List<SPJobDefinition>();
			list3.Add((SPJobDefinition)(object)new AccessServicesMonitorTimerJob(((SPServiceApplication)this).Service));
			list2 = list3;
		}
		foreach (SPJobDefinition item in list2)
		{
			((SPPersistedObject)item).Update(true);
		}
	}

	private static void EnsureProcessAccountIsSecureStoreSystemAccount(SPProcessAccount account)
	{
		string text = account.LookupName();
		ULS.SendTraceTag(2446227u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Adding account '{0}' to Secure Store system accounts.", text);
		SPFarm local = SPFarm.Local;
		List<string> list = new List<string>();
		if (((SPPersistedObject)local).Properties["SystemAccountName"] is string text2)
		{
			list = text2.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		}
		if (!list.Contains(text))
		{
			list.Add(text);
			string value = string.Join(";", list);
			((SPPersistedObject)local).Properties["SystemAccountName"] = value;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(2446228u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Account '{0}' was added to the Secure Store system accounts.", text);
		}
		else
		{
			ULS.SendTraceTag(2446229u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Account '{0}' is already a Secure Store system account.", text);
		}
	}

	private Version GetVersionPropertyFromPersistedAppSettings(string versionPropertyName)
	{
		Version value = null;
		if (!TryGetValue(versionPropertyName, ref value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<IDatabaseServer> GetDatabaseServers(PackageSource packageSource)
	{
		if (m_sourceToDatabaseGroupMapping.TryGetValue(packageSource, out var value))
		{
			ULS.SendTraceTag(2393408u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Group with id '{0}' configured for package source '{1:G}'.", value, packageSource);
			AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup = ((SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)DatabaseServerGroups)[value];
			if ((SPPersistedObject)(object)accessServicesDatabaseServerGroup == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1431563u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "Group with id '{0}' configured for package source '{1:G}' doesn't exist.", value, packageSource);
			}
			AccessServicesDatabaseServerCollection databaseServers = ((SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)DatabaseServerGroups)[value].DatabaseServers;
			if (((SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)databaseServers).Count == 0)
			{
				ULS.SendTraceTag(1431564u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Group '{0}' configured for package source '{1:G}' doesn't contain any servers.", ((SPPersistedObject)accessServicesDatabaseServerGroup).DisplayName, packageSource);
			}
			return (IEnumerable<IDatabaseServer>)(object)databaseServers;
		}
		ULS.SendTraceTag(1431565u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "No group mapping for Package Source: {0:G}.", packageSource);
		return new IDatabaseServer[0];
	}

	SPServiceApplicationProxy IServiceApplicationStaticDeployment.CreateStaticLocalProxy()
	{
		ULS.SendTraceTag(5284421u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Creating Access service application proxy.");
		AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)AccessServicesWebService.Local.CreateProxy(((SPPersistedObject)this).Name, checkIfExist: false, (SPServiceApplication)(object)this, null);
		((SPPersistedObject)accessServicesWebServiceApplicationProxy).Update(true);
		RegisterAsDefaultApplication(accessServicesWebServiceApplicationProxy);
		((SPPersistedObject)accessServicesWebServiceApplicationProxy).Provision();
		return (SPServiceApplicationProxy)(object)accessServicesWebServiceApplicationProxy;
	}
}
