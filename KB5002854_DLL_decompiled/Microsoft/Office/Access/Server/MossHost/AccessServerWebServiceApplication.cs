using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Access.Server.MossHost;

[AccessServerWebServiceApplicationBackupBehavior]
[Guid("2350B4D3-B851-4e10-855F-38B4D70B0B2B")]
internal sealed class AccessServerWebServiceApplication : SPIisWebServiceApplication, IServiceApplicationStaticDeployment
{
	internal const string PropertyColumnsMax = "ColumnsMax";

	internal const string PropertyRowsMax = "RowsMax";

	internal const string PropertySourcesMax = "SourcesMax";

	internal const string PropertyOutputCalculatedColumnsMax = "OutputCalculatedColumnsMax";

	internal const string PropertyOrderByMax = "OrderByMax";

	internal const string PropertyOuterJoinsAllowed = "OuterJoinsAllowed";

	internal const string PropertyNonRemotableQueriesAllowed = "NonRemotableQueriesAllowed";

	internal const string PropertyRecordsInTableMax = "RecordsInTableMax";

	internal const string PropertyApplicationLogSizeMax = "ApplicationLogSizeMax";

	internal const string PropertyRequestDurationMax = "RequestDurationMax";

	internal const string PropertySessionsPerUserMax = "SessionsPerUserMax";

	internal const string PropertySessionsPerAnonymousUserMax = "SessionsPerAnonymousUserMax";

	internal const string PropertyCacheTimeout = "CacheTimeout";

	internal const string PropertySessionMemoryMax = "SessionMemoryMax";

	internal const string PropertyPrivateBytesMax = "PrivateBytesMax";

	internal const string PropertyTemplateSizeMax = "TemplateSizeMax";

	internal const string PropertySettingsVersion = "SettingsVersion";

	internal const int CurrentSettingsVersion = 1;

	internal const string CreateAccessServiceAppLink = "/_admin/AccessServerCreateApplication.aspx";

	private SettingsInformation m_settingsInformation;

	[Persisted]
	private Dictionary<string, object> m_settings = new Dictionary<string, object>(StringComparer.CurrentCultureIgnoreCase);

	private bool m_initialized;

	public override Guid ApplicationClassId => new Guid("15CE6DFE-9527-44cd-9DF1-3C6EA551308A");

	public override Version ApplicationVersion => Assembly.GetExecutingAssembly().GetName().Version;

	public int ColumnsMax
	{
		get
		{
			int value = 40;
			TryGetValue("ColumnsMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("ColumnsMax", value, shouldUpdate: true);
		}
	}

	public int RowsMax
	{
		get
		{
			int value = 25000;
			TryGetValue("RowsMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("RowsMax", value, shouldUpdate: true);
		}
	}

	public int SourcesMax
	{
		get
		{
			int value = 12;
			TryGetValue("SourcesMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("SourcesMax", value, shouldUpdate: true);
		}
	}

	public int OutputCalculatedColumnsMax
	{
		get
		{
			int value = 10;
			TryGetValue("OutputCalculatedColumnsMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("OutputCalculatedColumnsMax", value, shouldUpdate: true);
		}
	}

	public int OrderByMax
	{
		get
		{
			int value = 4;
			TryGetValue("OrderByMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("OrderByMax", value, shouldUpdate: true);
		}
	}

	public bool OuterJoinsAllowed
	{
		get
		{
			bool value = true;
			TryGetValue("OuterJoinsAllowed", ref value);
			return value;
		}
		internal set
		{
			SetValue("OuterJoinsAllowed", value, shouldUpdate: true);
		}
	}

	public bool NonRemotableQueriesAllowed
	{
		get
		{
			bool value = true;
			TryGetValue("NonRemotableQueriesAllowed", ref value);
			return value;
		}
		internal set
		{
			SetValue("NonRemotableQueriesAllowed", value, shouldUpdate: true);
		}
	}

	public int RecordsInTableMax
	{
		get
		{
			int value = 500000;
			TryGetValue("RecordsInTableMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("RecordsInTableMax", value, shouldUpdate: true);
		}
	}

	public int ApplicationLogSizeMax
	{
		get
		{
			int value = 3000;
			TryGetValue("ApplicationLogSizeMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("ApplicationLogSizeMax", value, shouldUpdate: true);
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
			int value = 1500;
			TryGetValue("CacheTimeout", ref value);
			return value;
		}
		internal set
		{
			SetValue("CacheTimeout", value, shouldUpdate: true);
		}
	}

	public int SessionMemoryMax
	{
		get
		{
			int value = 64;
			TryGetValue("SessionMemoryMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("SessionMemoryMax", value, shouldUpdate: true);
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

	public int TemplateSizeMax
	{
		get
		{
			int value = 30;
			TryGetValue("TemplateSizeMax", ref value);
			return value;
		}
		internal set
		{
			SetValue("TemplateSizeMax", value, shouldUpdate: true);
		}
	}

	public override SPAdministrationLink ManageLink => new SPAdministrationLink(AccessServerSettingsPage.UrlWithApplicationId("AccessServerSettingsPage.aspx", ((SPPersistedObject)this).Id, appendAdminSitePrefix: true));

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

	public override string TypeName => StringManager.GetString(StringManager.StringId.Administration_Services_Application_TypeName, false, StringManager.EncodingType.NoEncoding);

	internal static AccessServerWebServiceApplication Local => GetLocal(null);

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
					AccessServerWebServiceInstance accessServerWebServiceInstance = serviceInstance as AccessServerWebServiceInstance;
					if ((SPPersistedObject)(object)accessServerWebServiceInstance != (SPPersistedObject)null && accessServerWebServiceInstance.IsOnline)
					{
						Uri endpointUri = ((SPIisWebServiceApplication)this).DefaultEndpoint.GetEndpointUri((SPIisWebServiceInstance)(object)accessServerWebServiceInstance);
						string serverId = ComposeServerId(((SPPersistedObject)accessServerWebServiceInstance).Id);
						bool isLocal = accessServerWebServiceInstance.IsLocal;
						EcsInstanceInformation item = new EcsInstanceInformation(serverId, endpointUri, isLocal);
						list.Add(item);
					}
				}
				return list.ToArray();
			}
			ULS.SendTraceTag(1684961846u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.EcsList: The application {0} is not online.", ((SPPersistedObject)this).Name);
			ULSEvent.eventAccSrv14WfeAccessWebServiceApplicationNotOnline_s.Send(((SPPersistedObject)this).Name);
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_AccessWebServiceApplicationNotOnline, false, StringManager.EncodingType.NoEncoding, ((SPPersistedObject)this).Name));
		}
	}

	internal bool IsOnline => (int)((SPPersistedObject)this).Status == 0;

	internal bool UseHttpsForWebServices => string.Compare(((SPPersistedObject)((SPIisWebServiceApplication)Local).DefaultEndpoint).Name, "https", StringComparison.OrdinalIgnoreCase) == 0;

	internal string IisSiteName
	{
		get
		{
			string result = string.Empty;
			string[] array = ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\');
			ULS.ShipAssertTag(16783378u, ULSCat.msoulscat_ACCSRV14_Administration, array != null, "AccessServerWebServiceApplication.IisSiteName: Invalid IisVirtualDirectoryPath: {0}", ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath);
			if (array != null)
			{
				result = array[0];
			}
			return result;
		}
	}

	internal string IisApplicationName
	{
		get
		{
			string result = string.Empty;
			string[] array = ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\');
			ULS.ShipAssertTag(16783380u, ULSCat.msoulscat_ACCSRV14_Administration, array != null, "AccessServerWebServiceApplication.IisApplicationName: Invalid IisVirtualDirectoryPath: {0}", ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath);
			if (array != null)
			{
				result = array[array.Length - 1];
			}
			return result;
		}
	}

	protected override string InstallPath
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return Path.Combine(SetupUtility.InstallLocation, "WebServices\\Shared\\AccessDataServer");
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

	public AccessServerWebServiceApplication()
	{
	}

	internal AccessServerWebServiceApplication(string name, AccessServerWebService service, SPIisWebServiceApplicationPool applicationPool)
		: base(name, (SPIisWebService)(object)service, applicationPool)
	{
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
			ULS.SendTraceTag(5269186u, UlsInformation.Management, ULSTraceLevel.High, "Adding the {0} endpoint to application '{1}'", newEndpointName, ((object)webServiceApplication).ToString());
			webServiceApplication.AddServiceEndpoint(newEndpointName, bindingType, relativeAddress);
		}
		try
		{
			ULS.SendTraceTag(5269187u, UlsInformation.Management, ULSTraceLevel.High, "Removing the {0} endpoint from application '{1}'", oldEndpointName, ((object)webServiceApplication).ToString());
			SPIisWebServiceEndpoint defaultEndpoint = webServiceApplication.DefaultEndpoint;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultEndpoint && string.Equals(((SPPersistedObject)endpointByName).Name, ((SPPersistedObject)defaultEndpoint).Name, StringComparison.Ordinal))
			{
				endpointByName2 = GetEndpointByName(webServiceApplication, newEndpointName);
				if (!((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName2))
				{
					ULS.SendTraceTag(5269188u, UlsInformation.Management, ULSTraceLevel.High, "An error occurred while deleting the {0} endpoint from application '{1}'. The {0} endpoint cannot be deleted because an alternative default endpoint cannot be found.", oldEndpointName, ((object)webServiceApplication).ToString());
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
			ULS.SendTraceTag(5269189u, UlsInformation.Management, ULSTraceLevel.High, "An error occurred while deleting the {0} endpoint from application '{1}'. Exception details: {2}", oldEndpointName, ((object)webServiceApplication).ToString(), ex.ToString());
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
		UpgradeServiceEndpoint((SPIisWebServiceApplication)(object)this, string.Empty, "http", (SPIisWebServiceBindingType)1);
		UpgradeServiceEndpoint((SPIisWebServiceApplication)(object)this, "secure", "https", (SPIisWebServiceBindingType)2);
		RequestUsageProvider.Register();
		((SPIisWebServiceApplication)this).Provision();
	}

	protected override void ProvisionLocal(SPServiceInstance serviceInstance)
	{
		ULS.SendTraceTag(16783382u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.ProvisionLocal: Start");
		((SPIisWebServiceApplication)this).ProvisionLocal(serviceInstance);
		try
		{
			if (SPFarm.Local.InitializationSettings.GetValue<bool>("IsSPO"))
			{
				ULS.SendTraceTag(16783383u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.ProvisionLocal: Calling RegisterStartupProvider.");
				RegisterStartupProvider();
			}
			else
			{
				ULS.SendTraceTag(16783384u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.ProvisionLocal: Running on-premises. SKipping StartupProvider Registration");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16783385u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "AccessServerWebServiceApplication.ProvisionLocal: Failed to add Startup provider configuration. Exception: '{0}'", ex);
		}
		ULS.SendTraceTag(16783386u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.ProvisionLocal: End");
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void Update()
	{
		DemandAdministrationWriteAccess();
		((SPIisWebServiceApplication)this).Update();
	}

	public void SetValue(string settingName, object value, bool shouldUpdate)
	{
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
			ULS.SendTraceTag(963457121u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "Tried to obtain setting {0} from Conversion Service Application, but it didn't exist.", settingName);
			return false;
		}
		if (!(m_settings[settingName] is T))
		{
			ULS.SendTraceTag(963457122u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "TTried to obtain setting {0} but it was not of the specified type.", settingName);
			return false;
		}
		value = (T)m_settings[settingName];
		return true;
	}

	internal static string GetProxyNameForApplicationName(string applicationName)
	{
		SPFarm local = SPFarm.Local;
		AccessServerWebServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies).GetValue<AccessServerWebServiceProxy>();
		foreach (AccessServerWebServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
		{
			if (((SPPersistedObject)item.Application).Name == applicationName)
			{
				return ((SPPersistedObject)item).Name;
			}
		}
		return string.Empty;
	}

	internal static AccessServerWebServiceApplication GetLocal(SPSite siteOrNull)
	{
		AccessServerWebServiceApplication accessServerWebServiceApplication = null;
		if ((SPPersistedObject)(object)SPIisWebServiceApplication.Current != (SPPersistedObject)null)
		{
			accessServerWebServiceApplication = SPIisWebServiceApplication.Current as AccessServerWebServiceApplication;
			if ((SPPersistedObject)(object)accessServerWebServiceApplication != (SPPersistedObject)null)
			{
				accessServerWebServiceApplication.InitAttributes();
				return accessServerWebServiceApplication;
			}
		}
		try
		{
			AccessServerWebServiceApplicationProxy local = AccessServerWebServiceApplicationProxy.GetLocal(siteOrNull);
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1681012530u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.GetLocal: Could not get the Access Services Application proxy. This indicates that the Access Server service is not properly registered or provisioned.");
				throw new InvalidOperationException();
			}
			accessServerWebServiceApplication = local.Application;
			if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1681012531u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.GetLocal: Could not get the application associated with this {0} proxy. This indicates that the Access Server service is not properly registered or provisioned.", ((SPPersistedObject)local).Name);
				ULSEvent.eventAccSrv14WfeNoAccessWebServiceApplicationInProxy_s.Send(((SPPersistedObject)local).Name);
				throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_NoAccessWebServiceApplicationInProxy, false, StringManager.EncodingType.NoEncoding, ((SPPersistedObject)local).Name));
			}
			accessServerWebServiceApplication.InitAttributes();
			return accessServerWebServiceApplication;
		}
		catch (InvalidOperationException ex)
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (null != contextUri)
			{
				ULS.SendTraceTag(1684961848u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.GetLocal: An invalid operatiotion exception was thrown by configdb infrastructure: {0}. Request Url: {1}", ex, contextUri);
			}
			else
			{
				ULS.SendTraceTag(1684961849u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.GetLocal: An invalid operatiotion exception was thrown by configdb infrastructure: {0}. Can't determine request Url.", ex);
			}
			throw;
		}
		catch (Exception ex2)
		{
			Uri contextUri2 = SPAlternateUrl.ContextUri;
			if (null != contextUri2)
			{
				ULS.SendTraceTag(1651126324u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.GetLocal: An exception was thrown by configdb infrastructure: {0}. Request Url: {1}", ex2, contextUri2);
			}
			else
			{
				ULS.SendTraceTag(1651126325u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebServiceApplication.GetLocal: An exception was thrown by configdb infrastructure: {0}. Can't determine request Url.", ex2);
			}
			ULSEvent.eventAccSrv14ConfigDbAccessFailed_sss.Send(BrandStrings.AccessServices, BrandStrings.OfficeServerSharedServicesDatabase, ex2.Message);
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication, false, StringManager.EncodingType.NoEncoding));
		}
	}

	internal static AccessServerWebServiceApplicationProxy GetProxyForApplicationName(string applicationName)
	{
		string proxyNameForApplicationName = GetProxyNameForApplicationName(applicationName);
		if (!string.IsNullOrEmpty(proxyNameForApplicationName))
		{
			SPFarm local = SPFarm.Local;
			AccessServerWebServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies).GetValue<AccessServerWebServiceProxy>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				AccessServerWebServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<AccessServerWebServiceApplicationProxy>(proxyNameForApplicationName);
				if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
				{
					return value2;
				}
			}
			ULS.SendTraceTag(963457123u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.GetProxyForApplicationName: Did not find applicaion proxy. The application ({0}) proxy ({1}) does not exist.", applicationName, proxyNameForApplicationName);
		}
		else
		{
			ULS.SendTraceTag(963457124u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.GetProxyForApplicationName: The application ({0}) does not have proxy name specified.", applicationName);
		}
		return null;
	}

	internal static void UnprovisionApplicationWithProxy(string applicationName)
	{
		ULS.SendTraceTag(963457125u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.UnprovisionApplicationWithProxy: Did not find proxy for application ({0}.", applicationName);
		ULS.SendTraceTag(963457126u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.UnprovisionDefault: Unprovisioning default application.");
		AccessServerWebServiceApplicationProxy proxyForApplicationName = GetProxyForApplicationName(applicationName);
		if ((SPPersistedObject)(object)proxyForApplicationName != (SPPersistedObject)null)
		{
			((SPPersistedObject)proxyForApplicationName).Delete();
		}
		else
		{
			ULS.SendTraceTag(963457127u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.UnprovisionApplicationWithProxy: Skipped unprovisioning service applicaion proxy. Did not find the application ({0}) proxy.", applicationName);
		}
		AccessServerWebService local = AccessServerWebService.Local;
		AccessServerWebServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications).GetValue<AccessServerWebServiceApplication>(applicationName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			((SPPersistedObject)value).Delete();
			value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications).GetValue<AccessServerWebServiceApplication>(applicationName);
			return;
		}
		ULS.SendTraceTag(963457129u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.UnprovisionApplicationWithProxy: Skipped deleting default service applicaion. Application ({0}) does not exist.", applicationName);
		throw new SettingException(AccessServerMessageId.SettingApplicationNameNotFound, applicationName);
	}

	internal static void UnprovisionApplicationWithProxy(Guid applicationId)
	{
		AccessServerWebServiceApplication webApplicationById = AccessServerWebService.Local.GetWebApplicationById(applicationId);
		if ((SPPersistedObject)(object)webApplicationById != (SPPersistedObject)null)
		{
			UnprovisionApplicationWithProxy(((SPPersistedObject)webApplicationById).Name);
			return;
		}
		throw new SettingException(AccessServerMessageId.SettingApplicationIdNotFound, applicationId);
	}

	public void RegisterStartupProvider()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		string accessServerPreloaderTypeName = GetAccessServerPreloaderTypeName();
		ULS.SendTraceTag(16783387u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. Start", accessServerPreloaderTypeName, IisSiteName, IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
		ServerManager val = new ServerManager();
		try
		{
			Site val2 = val.Sites[IisSiteName];
			Application val3 = val2.Applications["/" + IisApplicationName];
			((ConfigurationElement)val3).SetAttributeValue("serviceAutoStartEnabled", (object)true);
			((ConfigurationElement)val3).SetAttributeValue("serviceAutoStartProvider", (object)accessServerPreloaderTypeName);
			val.CommitChanges();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(16783390u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServerWebServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. End", accessServerPreloaderTypeName, IisSiteName, IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
	}

	private static string GetAccessServerPreloaderTypeName()
	{
		return "AccessServerPreload";
	}

	internal static AccessServerWebServiceApplication GetApplicationByName(string name)
	{
		return AccessServerWebService.Local.GetWebApplicationByName(name);
	}

	internal static AccessServerWebServiceApplication GetApplicationById(Guid applicationId)
	{
		return AccessServerWebService.Local.GetWebApplicationById(applicationId);
	}

	internal static string GetLocalAdsServerId()
	{
		AccessServerWebServiceInstance local = AccessServerWebServiceInstance.Local;
		return ComposeServerId(((SPPersistedObject)local).Id);
	}

	internal void InitAttributes()
	{
		if (!m_initialized)
		{
			m_initialized = true;
			AccessServicesHost.AdsSettings.InitEcsSettings(this);
		}
	}

	internal void RegisterAsDefaultApplication()
	{
		ULS.SendTraceTag(1651126327u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.RegisterApplicationAsDefault: {0} has to be added into default proxy group", ((SPPersistedObject)this).Name);
		AccessServerWebServiceApplicationProxy proxyForApplicationName = GetProxyForApplicationName(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)proxyForApplicationName != (SPPersistedObject)null)
		{
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)proxyForApplicationName);
			((SPPersistedObject)val).Update(true);
			ULS.SendTraceTag(1651126328u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.RegisterApplicationAsDefault: {0} has been added into default proxy group.", ((SPPersistedObject)this).Name);
			return;
		}
		ULS.SendTraceTag(1651126329u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.RegisterApplicationAsDefault: Failed to find proxy for application {0}.", ((SPPersistedObject)this).Name);
		throw new SettingException(AccessServerMessageId.SettingApplicationProxyNameNotFound, ((SPPersistedObject)this).Name);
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
			ULS.SendTraceTag(1651126369u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.LogValue: Value of property {0} is {1}.", propertyName, propertyValue);
		}
		else
		{
			ULS.SendTraceTag(1651126370u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AccessServerWebServiceApplication.LogValue: Value of property {0} is {1} (default).", propertyName, propertyValue);
		}
	}

	private void LogValues()
	{
		LogValue("ColumnsMax", ColumnsMax);
		LogValue("RowsMax", RowsMax);
		LogValue("SourcesMax", SourcesMax);
		LogValue("OutputCalculatedColumnsMax", OutputCalculatedColumnsMax);
		LogValue("OrderByMax", OrderByMax);
		LogValue("OuterJoinsAllowed", OuterJoinsAllowed);
		LogValue("NonRemotableQueriesAllowed", NonRemotableQueriesAllowed);
		LogValue("RecordsInTableMax", RecordsInTableMax);
		LogValue("ApplicationLogSizeMax", ApplicationLogSizeMax);
		LogValue("RequestDurationMax", RequestDurationMax);
		LogValue("SessionsPerUserMax", SessionsPerUserMax);
		LogValue("CacheTimeout", CacheTimeout);
		LogValue("SessionMemoryMax", SessionMemoryMax);
		LogValue("PrivateBytesMax", PrivateBytesMax);
		LogValue("TemplateSizeMax", TemplateSizeMax);
		LogValue("SettingsVersion", SettingsVersion);
	}

	SPServiceApplicationProxy IServiceApplicationStaticDeployment.CreateStaticLocalProxy()
	{
		ULS.SendTraceTag(5269190u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Creating AccessLegacy service proxy.");
		AccessServerWebServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<AccessServerWebServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			value = new AccessServerWebServiceProxy(((SPPersistedObject)this).Farm);
			((SPPersistedObject)value).Update(true);
		}
		AccessServerWebServiceApplicationProxy accessServerWebServiceApplicationProxy = (AccessServerWebServiceApplicationProxy)(object)AccessServerWebService.Local.CreateProxy(((SPPersistedObject)this).Name, checkIfExist: false, (SPServiceApplication)(object)this, null);
		((SPPersistedObject)accessServerWebServiceApplicationProxy).Update(true);
		RegisterAsDefaultApplication();
		((SPPersistedObject)accessServerWebServiceApplicationProxy).Provision();
		return (SPServiceApplicationProxy)(object)accessServerWebServiceApplicationProxy;
	}
}
