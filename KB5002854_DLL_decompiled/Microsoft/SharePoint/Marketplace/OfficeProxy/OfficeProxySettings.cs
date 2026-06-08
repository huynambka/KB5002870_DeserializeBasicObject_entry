using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

[Guid("FE82C892-E329-4459-9D4F-6D8E354C614C")]
internal class OfficeProxySettings : SPPersistedObject
{
	public const string PersistedObjectName = "Microsoft.SharePoint.MarketPlace.OfficeProxy.OfficeProxySettings";

	[Persisted]
	public string serviceUrl;

	[Persisted]
	public bool MarketplaceConnectionEnabled = true;

	[Persisted]
	public string ClientId;

	[Persisted]
	public Version CustomProxyVersion;

	private static readonly Version proxyVersion = new Version("16.2.0.0");

	[Persisted]
	public string FederationProvider;

	[Persisted]
	private Guid databaseGuid;

	private static Guid cacheGuid;

	private static OfficeProxySettings cachedInitializationSettings;

	public static Version ProxyVersion
	{
		get
		{
			OfficeProxySettings officeProxySettings = GetOfficeProxySettings();
			if (officeProxySettings != null && officeProxySettings.CustomProxyVersion != null)
			{
				if (officeProxySettings.CustomProxyVersion.CompareTo(proxyVersion) >= 0)
				{
					return proxyVersion;
				}
				return officeProxySettings.CustomProxyVersion;
			}
			return proxyVersion;
		}
	}

	public static bool IsDirty
	{
		get
		{
			OfficeProxySettings officeProxySettings = GetOfficeProxySettings();
			if (null == officeProxySettings)
			{
				return !cacheGuid.Equals(Guid.Empty);
			}
			return officeProxySettings.databaseGuid.CompareTo(cacheGuid) != 0;
		}
	}

	public static string EnvironmentNotice
	{
		get
		{
			OfficeProxySettings officeProxySettings = GetOfficeProxySettings();
			string strA = ((null != officeProxySettings) ? officeProxySettings.ClientId : string.Empty);
			if (string.Compare(strA, "SPO_Gallatin", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_Storefront_AppDataNotification");
			}
			return string.Empty;
		}
	}

	private static OfficeProxySettings initializationSettings
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(4489481u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "OfficeProxySettings.initializationSettings was loaded before the farm was joined.");
				return null;
			}
			if (null == cachedInitializationSettings && local.InitializationSettings.IsEnabled)
			{
				cachedInitializationSettings = new OfficeProxySettings();
				string valueOrDefault = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_SharePointAppMarketplaceUri", null);
				if (!string.IsNullOrEmpty(valueOrDefault))
				{
					if (valueOrDefault.Trim().Equals("off", StringComparison.OrdinalIgnoreCase))
					{
						cachedInitializationSettings.MarketplaceConnectionEnabled = false;
					}
					else
					{
						cachedInitializationSettings.serviceUrl = valueOrDefault;
					}
				}
				string valueOrDefault2 = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_SharePointAppStoreWebServiceVersion", null);
				if (!string.IsNullOrEmpty(valueOrDefault2) && System.Version.TryParse(valueOrDefault2, out var result))
				{
					cachedInitializationSettings.CustomProxyVersion = result;
				}
				string valueOrDefault3 = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_SharePointAppStoreWebServiceClient", null);
				if (!string.IsNullOrEmpty(valueOrDefault3))
				{
					cachedInitializationSettings.ClientId = valueOrDefault3;
				}
				string valueOrDefault4 = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_FederationProvider", null);
				if (!string.IsNullOrEmpty(valueOrDefault4))
				{
					cachedInitializationSettings.FederationProvider = valueOrDefault4;
				}
				cachedInitializationSettings.databaseGuid = Guid.NewGuid();
			}
			return cachedInitializationSettings;
		}
	}

	public OfficeProxySettings()
	{
	}

	public OfficeProxySettings(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public static OfficeProxySettings GetOfficeProxySettings()
	{
		return GetOfficeProxySettings(useInitializationSettings: true);
	}

	public static OfficeProxySettings GetOfficeProxySettings(bool useInitializationSettings)
	{
		SPFarm farm = SPFarm.Local;
		if (null == farm)
		{
			ULS.SendTraceTag(4489482u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "OfficeProxySettings.GetOfficeProxySettings was loaded before the farm was joined.");
			return null;
		}
		OfficeProxySettings officeProxySettings = null;
		OfficeProxySettings officeProxySettingsFromInit = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			officeProxySettings = farm.GetChild<OfficeProxySettings>("Microsoft.SharePoint.MarketPlace.OfficeProxy.OfficeProxySettings");
			if (useInitializationSettings)
			{
				officeProxySettingsFromInit = initializationSettings;
			}
		});
		if (null == officeProxySettings && null == officeProxySettingsFromInit)
		{
			return null;
		}
		if (null == officeProxySettings && null != officeProxySettingsFromInit)
		{
			return officeProxySettingsFromInit;
		}
		if (null != officeProxySettings && null == officeProxySettingsFromInit)
		{
			OfficeProxySettings officeProxySettings2 = new OfficeProxySettings();
			officeProxySettings2.serviceUrl = officeProxySettings.serviceUrl;
			officeProxySettings2.MarketplaceConnectionEnabled = officeProxySettings.MarketplaceConnectionEnabled;
			officeProxySettings2.ClientId = officeProxySettings.ClientId;
			officeProxySettings2.CustomProxyVersion = officeProxySettings.CustomProxyVersion;
			officeProxySettings2.FederationProvider = officeProxySettings.FederationProvider;
			officeProxySettings2.databaseGuid = officeProxySettings.databaseGuid;
			return officeProxySettings2;
		}
		OfficeProxySettings officeProxySettings3 = new OfficeProxySettings();
		officeProxySettings3.serviceUrl = (string.IsNullOrEmpty(officeProxySettings.serviceUrl) ? officeProxySettingsFromInit.serviceUrl : officeProxySettings.serviceUrl);
		officeProxySettings3.MarketplaceConnectionEnabled = officeProxySettings.MarketplaceConnectionEnabled;
		officeProxySettings3.ClientId = (string.IsNullOrEmpty(officeProxySettings.ClientId) ? officeProxySettingsFromInit.ClientId : officeProxySettings.ClientId);
		officeProxySettings3.CustomProxyVersion = ((null == officeProxySettings.CustomProxyVersion) ? officeProxySettingsFromInit.CustomProxyVersion : officeProxySettings.CustomProxyVersion);
		officeProxySettings3.FederationProvider = (string.IsNullOrEmpty(officeProxySettings.FederationProvider) ? officeProxySettings.FederationProvider : officeProxySettings.FederationProvider);
		officeProxySettings3.databaseGuid = officeProxySettings.databaseGuid;
		return officeProxySettings3;
	}

	public static void PersistOfficeProxySettings(OfficeProxySettings settings)
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			ULS.SendTraceTag(4489483u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "OfficeProxySettings.PersistOfficeProxySettings was called before the farm was joined.");
			return;
		}
		if (!local.CurrentUserIsAdministrator() || !SPFarm.CurrentUserIsBoxAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		OfficeProxySettings officeProxySettings = local.GetChild<OfficeProxySettings>("Microsoft.SharePoint.MarketPlace.OfficeProxy.OfficeProxySettings");
		if (null == officeProxySettings)
		{
			officeProxySettings = new OfficeProxySettings("Microsoft.SharePoint.MarketPlace.OfficeProxy.OfficeProxySettings", local);
		}
		bool flag = false;
		if (!string.IsNullOrWhiteSpace(settings.ClientId))
		{
			if (string.Compare(settings.ClientId, officeProxySettings.ClientId, StringComparison.OrdinalIgnoreCase) != 0)
			{
				flag = true;
			}
		}
		else if (!string.IsNullOrWhiteSpace(officeProxySettings.ClientId))
		{
			flag = true;
		}
		if (null != settings.CustomProxyVersion)
		{
			if (settings.CustomProxyVersion.CompareTo(officeProxySettings.CustomProxyVersion) != 0)
			{
				flag = true;
			}
		}
		else if (null != officeProxySettings.CustomProxyVersion)
		{
			flag = true;
		}
		if (!string.IsNullOrWhiteSpace(settings.FederationProvider))
		{
			if (string.Compare(settings.FederationProvider, officeProxySettings.FederationProvider, StringComparison.OrdinalIgnoreCase) != 0)
			{
				flag = true;
			}
		}
		else if (!string.IsNullOrWhiteSpace(officeProxySettings.FederationProvider))
		{
			flag = true;
		}
		officeProxySettings.serviceUrl = settings.serviceUrl;
		officeProxySettings.MarketplaceConnectionEnabled = settings.MarketplaceConnectionEnabled;
		officeProxySettings.CustomProxyVersion = settings.CustomProxyVersion;
		officeProxySettings.ClientId = settings.ClientId;
		officeProxySettings.FederationProvider = settings.FederationProvider;
		if (flag)
		{
			officeProxySettings.databaseGuid = Guid.NewGuid();
		}
		officeProxySettings.Update(ensure: true);
	}

	public static void Clean()
	{
		OfficeProxySettings officeProxySettings = GetOfficeProxySettings();
		cacheGuid = ((null != officeProxySettings) ? officeProxySettings.databaseGuid : Guid.Empty);
	}
}
