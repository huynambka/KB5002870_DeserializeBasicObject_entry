using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CCB RID: 7371
	[Guid("FE82C892-E329-4459-9D4F-6D8E354C614C")]
	internal class OfficeProxySettings : SPPersistedObject
	{
		// Token: 0x170058D4 RID: 22740
		// (get) Token: 0x06012440 RID: 74816 RVA: 0x00703134 File Offset: 0x00701334
		public static Version ProxyVersion
		{
			get
			{
				OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
				if (!(officeProxySettings != null) || !(officeProxySettings.CustomProxyVersion != null))
				{
					return OfficeProxySettings.proxyVersion;
				}
				if (officeProxySettings.CustomProxyVersion.CompareTo(OfficeProxySettings.proxyVersion) >= 0)
				{
					return OfficeProxySettings.proxyVersion;
				}
				return officeProxySettings.CustomProxyVersion;
			}
		}

		// Token: 0x170058D5 RID: 22741
		// (get) Token: 0x06012441 RID: 74817 RVA: 0x00703184 File Offset: 0x00701384
		public static bool IsDirty
		{
			get
			{
				OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
				if (null == officeProxySettings)
				{
					return !OfficeProxySettings.cacheGuid.Equals(Guid.Empty);
				}
				return officeProxySettings.databaseGuid.CompareTo(OfficeProxySettings.cacheGuid) != 0;
			}
		}

		// Token: 0x170058D6 RID: 22742
		// (get) Token: 0x06012442 RID: 74818 RVA: 0x007031CC File Offset: 0x007013CC
		public static string EnvironmentNotice
		{
			get
			{
				OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
				string text = ((null != officeProxySettings) ? officeProxySettings.ClientId : string.Empty);
				if (string.Compare(text, "SPO_Gallatin", true, CultureInfo.InvariantCulture) == 0)
				{
					return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_Storefront_AppDataNotification", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x170058D7 RID: 22743
		// (get) Token: 0x06012443 RID: 74819 RVA: 0x00703224 File Offset: 0x00701424
		private static OfficeProxySettings initializationSettings
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					ULS.SendTraceTag(4489481U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "OfficeProxySettings.initializationSettings was loaded before the farm was joined.");
					return null;
				}
				if (null == OfficeProxySettings.cachedInitializationSettings && local.InitializationSettings.IsEnabled)
				{
					OfficeProxySettings.cachedInitializationSettings = new OfficeProxySettings();
					string valueOrDefault = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_SharePointAppMarketplaceUri", null);
					if (!string.IsNullOrEmpty(valueOrDefault))
					{
						if (valueOrDefault.Trim().Equals("off", StringComparison.OrdinalIgnoreCase))
						{
							OfficeProxySettings.cachedInitializationSettings.MarketplaceConnectionEnabled = false;
						}
						else
						{
							OfficeProxySettings.cachedInitializationSettings.serviceUrl = valueOrDefault;
						}
					}
					string valueOrDefault2 = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_SharePointAppStoreWebServiceVersion", null);
					Version version;
					if (!string.IsNullOrEmpty(valueOrDefault2) && global::System.Version.TryParse(valueOrDefault2, out version))
					{
						OfficeProxySettings.cachedInitializationSettings.CustomProxyVersion = version;
					}
					string valueOrDefault3 = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_SharePointAppStoreWebServiceClient", null);
					if (!string.IsNullOrEmpty(valueOrDefault3))
					{
						OfficeProxySettings.cachedInitializationSettings.ClientId = valueOrDefault3;
					}
					string valueOrDefault4 = local.InitializationSettings.GetValueOrDefault<string>("ExternalService_FederationProvider", null);
					if (!string.IsNullOrEmpty(valueOrDefault4))
					{
						OfficeProxySettings.cachedInitializationSettings.FederationProvider = valueOrDefault4;
					}
					OfficeProxySettings.cachedInitializationSettings.databaseGuid = Guid.NewGuid();
				}
				return OfficeProxySettings.cachedInitializationSettings;
			}
		}

		// Token: 0x06012444 RID: 74820 RVA: 0x0070335A File Offset: 0x0070155A
		public OfficeProxySettings()
		{
		}

		// Token: 0x06012445 RID: 74821 RVA: 0x00703369 File Offset: 0x00701569
		public OfficeProxySettings(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x06012446 RID: 74822 RVA: 0x0070337A File Offset: 0x0070157A
		public static OfficeProxySettings GetOfficeProxySettings()
		{
			return OfficeProxySettings.GetOfficeProxySettings(true);
		}

		// Token: 0x06012447 RID: 74823 RVA: 0x007033B8 File Offset: 0x007015B8
		public static OfficeProxySettings GetOfficeProxySettings(bool useInitializationSettings)
		{
			SPFarm farm = SPFarm.Local;
			if (null == farm)
			{
				ULS.SendTraceTag(4489482U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "OfficeProxySettings.GetOfficeProxySettings was loaded before the farm was joined.");
				return null;
			}
			OfficeProxySettings officeProxySettings = null;
			OfficeProxySettings officeProxySettingsFromInit = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				officeProxySettings = farm.GetChild<OfficeProxySettings>("Microsoft.SharePoint.MarketPlace.OfficeProxy.OfficeProxySettings");
				if (useInitializationSettings)
				{
					officeProxySettingsFromInit = OfficeProxySettings.initializationSettings;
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
				return new OfficeProxySettings
				{
					serviceUrl = officeProxySettings.serviceUrl,
					MarketplaceConnectionEnabled = officeProxySettings.MarketplaceConnectionEnabled,
					ClientId = officeProxySettings.ClientId,
					CustomProxyVersion = officeProxySettings.CustomProxyVersion,
					FederationProvider = officeProxySettings.FederationProvider,
					databaseGuid = officeProxySettings.databaseGuid
				};
			}
			return new OfficeProxySettings
			{
				serviceUrl = (string.IsNullOrEmpty(officeProxySettings.serviceUrl) ? officeProxySettingsFromInit.serviceUrl : officeProxySettings.serviceUrl),
				MarketplaceConnectionEnabled = officeProxySettings.MarketplaceConnectionEnabled,
				ClientId = (string.IsNullOrEmpty(officeProxySettings.ClientId) ? officeProxySettingsFromInit.ClientId : officeProxySettings.ClientId),
				CustomProxyVersion = ((null == officeProxySettings.CustomProxyVersion) ? officeProxySettingsFromInit.CustomProxyVersion : officeProxySettings.CustomProxyVersion),
				FederationProvider = (string.IsNullOrEmpty(officeProxySettings.FederationProvider) ? officeProxySettings.FederationProvider : officeProxySettings.FederationProvider),
				databaseGuid = officeProxySettings.databaseGuid
			};
		}

		// Token: 0x06012448 RID: 74824 RVA: 0x007035D8 File Offset: 0x007017D8
		public static void PersistOfficeProxySettings(OfficeProxySettings settings)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(4489483U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "OfficeProxySettings.PersistOfficeProxySettings was called before the farm was joined.");
				return;
			}
			if (!local.CurrentUserIsAdministrator() || !SPFarm.CurrentUserIsBoxAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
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
			officeProxySettings.Update(true);
		}

		// Token: 0x06012449 RID: 74825 RVA: 0x00703744 File Offset: 0x00701944
		public static void Clean()
		{
			OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
			OfficeProxySettings.cacheGuid = ((null != officeProxySettings) ? officeProxySettings.databaseGuid : Guid.Empty);
		}

		// Token: 0x0400BDC6 RID: 48582
		public const string PersistedObjectName = "Microsoft.SharePoint.MarketPlace.OfficeProxy.OfficeProxySettings";

		// Token: 0x0400BDC7 RID: 48583
		[Persisted]
		public string serviceUrl;

		// Token: 0x0400BDC8 RID: 48584
		[Persisted]
		public bool MarketplaceConnectionEnabled = true;

		// Token: 0x0400BDC9 RID: 48585
		[Persisted]
		public string ClientId;

		// Token: 0x0400BDCA RID: 48586
		[Persisted]
		public Version CustomProxyVersion;

		// Token: 0x0400BDCB RID: 48587
		private static readonly Version proxyVersion = new Version("16.2.0.0");

		// Token: 0x0400BDCC RID: 48588
		[Persisted]
		public string FederationProvider;

		// Token: 0x0400BDCD RID: 48589
		[Persisted]
		private Guid databaseGuid;

		// Token: 0x0400BDCE RID: 48590
		private static Guid cacheGuid;

		// Token: 0x0400BDCF RID: 48591
		private static OfficeProxySettings cachedInitializationSettings;
	}
}
