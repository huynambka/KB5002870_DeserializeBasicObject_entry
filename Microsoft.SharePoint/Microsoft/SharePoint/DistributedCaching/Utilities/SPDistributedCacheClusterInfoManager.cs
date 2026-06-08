using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A4C RID: 6732
	[Guid("BA2AA1D3-52C9-4D7B-88A7-B40C62281E8E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheClusterInfoManager : SPPersistedObject, IDisposable
	{
		// Token: 0x06010DC9 RID: 69065 RVA: 0x0068467A File Offset: 0x0068287A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPDistributedCacheClusterInfoManager()
		{
		}

		// Token: 0x06010DCA RID: 69066 RVA: 0x0068468D File Offset: 0x0068288D
		public SPDistributedCacheClusterInfoManager(SPFarm parent)
			: base("ObjSPDistributedCacheClusterManagerKey", parent)
		{
			this.EnsureDataCacheFactorySetting();
		}

		// Token: 0x06010DCB RID: 69067 RVA: 0x006846AC File Offset: 0x006828AC
		internal void EnsureDataCacheFactorySetting()
		{
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedAccessCache, new SPDistributedCacheClientConfigurationSettings());
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedBouncerCache, new SPDistributedCacheClientConfigurationSettings());
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedFileLockThrottlerCache, new SPDistributedCacheClientConfigurationSettings());
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedFileStorePerformanceTraceCache, new SPDistributedCacheClientConfigurationSettings
			{
				RequestTimeout = TimeSpan.FromMilliseconds(500.0),
				ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0)
			});
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedLogonTokenCache, spdistributedCacheClientConfigurationSettings);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSearchCache, new SPDistributedCacheClientConfigurationSettings());
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSecurityTrimmingCache, new SPDistributedCacheClientConfigurationSettings());
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedServerToAppServerAccessTokenCache, new SPDistributedCacheClientConfigurationSettings());
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedDefaultCache, new SPDistributedCacheClientConfigurationSettings());
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings2 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings2.RequestTimeout = TimeSpan.FromMilliseconds(3000.0);
			spdistributedCacheClientConfigurationSettings2.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(3000.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedActivityFeedCache, spdistributedCacheClientConfigurationSettings2);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedActivityFeedLMTCache, spdistributedCacheClientConfigurationSettings2);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings3 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings3.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			spdistributedCacheClientConfigurationSettings3.RequestTimeout = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedViewStateCache, spdistributedCacheClientConfigurationSettings3);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSharedWithUserCache, new SPDistributedCacheClientConfigurationSettings());
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings4 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings4.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(100.0);
			spdistributedCacheClientConfigurationSettings4.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedUnifiedGroupsCache, spdistributedCacheClientConfigurationSettings4);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings5 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings5.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings5.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			spdistributedCacheClientConfigurationSettings5.ChannelInitializationTimeout = TimeSpan.FromMilliseconds(20.0);
			spdistributedCacheClientConfigurationSettings5.ReceiveTimeout = TimeSpan.FromMilliseconds(60000.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedResourceTallyCache, spdistributedCacheClientConfigurationSettings5);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings6 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings6.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings6.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			spdistributedCacheClientConfigurationSettings6.ChannelInitializationTimeout = TimeSpan.FromMilliseconds(20.0);
			spdistributedCacheClientConfigurationSettings6.ReceiveTimeout = TimeSpan.FromMilliseconds(60000.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedHealthScoreCache, spdistributedCacheClientConfigurationSettings6);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings7 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings7.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings7.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedStopgapCache, spdistributedCacheClientConfigurationSettings7);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings8 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings8.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings8.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedEdgeHeaderCache, spdistributedCacheClientConfigurationSettings8);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings9 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings9.RequestTimeout = TimeSpan.FromMilliseconds(20.0);
			spdistributedCacheClientConfigurationSettings9.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedUnifiedAuditCache, spdistributedCacheClientConfigurationSettings9);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings10 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings10.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings10.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedDbLevelFailoverCache, spdistributedCacheClientConfigurationSettings10);
			SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings11 = new SPDistributedCacheClientConfigurationSettings();
			spdistributedCacheClientConfigurationSettings11.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			spdistributedCacheClientConfigurationSettings11.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedUnifiedAppsCache, spdistributedCacheClientConfigurationSettings11);
			if (!SPKillSwitch.IsActivated(new Guid("ea641181-63b3-4720-a176-26a9543c7d64"), "8/17/2017", "SPOAuthTokenDistributedCache"))
			{
				SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings12 = new SPDistributedCacheClientConfigurationSettings();
				spdistributedCacheClientConfigurationSettings12.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
				spdistributedCacheClientConfigurationSettings12.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
				this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSPOAuthTokenCache, spdistributedCacheClientConfigurationSettings12);
			}
			if (!SPKillSwitch.IsActivated(new Guid("232C57A1-63C0-4BB1-A75B-8C2439B52E42"), "10/06/2017", "SPCertificateValidatorCache"))
			{
				SPDistributedCacheClientConfigurationSettings spdistributedCacheClientConfigurationSettings13 = new SPDistributedCacheClientConfigurationSettings();
				spdistributedCacheClientConfigurationSettings13.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
				spdistributedCacheClientConfigurationSettings13.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
				this._dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSPCertificateValidatorCache, spdistributedCacheClientConfigurationSettings13);
			}
		}

		// Token: 0x17005357 RID: 21335
		// (get) Token: 0x06010DCC RID: 69068 RVA: 0x00684B60 File Offset: 0x00682D60
		public static SPDistributedCacheClusterInfoManager Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
				}
				SPDistributedCacheClusterInfoManager spdistributedCacheClusterInfoManager = local.GetObject("ObjSPDistributedCacheClusterManagerKey", local.Id, typeof(SPDistributedCacheClusterInfoManager)) as SPDistributedCacheClusterInfoManager;
				if (null == spdistributedCacheClusterInfoManager)
				{
					spdistributedCacheClusterInfoManager = new SPDistributedCacheClusterInfoManager(local);
					spdistributedCacheClusterInfoManager.Update();
				}
				return spdistributedCacheClusterInfoManager;
			}
		}

		// Token: 0x06010DCD RID: 69069 RVA: 0x00684BCF File Offset: 0x00682DCF
		public SPDistributedCacheClientConfigurationSettings GetSPDistributedCacheClientConfigurationSettings(SPDistributedCacheContainerType type)
		{
			return this._dataCacheFactorySettings[type];
		}

		// Token: 0x17005358 RID: 21336
		// (get) Token: 0x06010DCE RID: 69070 RVA: 0x00684BDD File Offset: 0x00682DDD
		internal List<SPDistributedCacheClientConfigurationSettings> DataCacheFactorySettings
		{
			get
			{
				return new List<SPDistributedCacheClientConfigurationSettings>(this._dataCacheFactorySettings.Values);
			}
		}

		// Token: 0x17005359 RID: 21337
		// (get) Token: 0x06010DCF RID: 69071 RVA: 0x00684BEF File Offset: 0x00682DEF
		// (set) Token: 0x06010DD0 RID: 69072 RVA: 0x00684C24 File Offset: 0x00682E24
		internal SPDistributedCacheClusterInfoCollection CacheClusterInfoCollection
		{
			get
			{
				if (this._cacheClustersInfo == null)
				{
					ULS.SendTraceTag(1951629U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.VerboseEx, "Creating new SPDistributedCacheClusterInfoCollection");
					this._cacheClustersInfo = new SPDistributedCacheClusterInfoCollection(this);
				}
				return this._cacheClustersInfo;
			}
			set
			{
				this._cacheClustersInfo = value;
			}
		}

		// Token: 0x06010DD1 RID: 69073 RVA: 0x00684C2D File Offset: 0x00682E2D
		internal void UpdateSPDistributedCacheClusterInfo(SPDistributedCacheClusterInfo cacheClusterInfo)
		{
			this.CacheClusterInfoCollection.Ensure(cacheClusterInfo);
		}

		// Token: 0x06010DD2 RID: 69074 RVA: 0x00684C3C File Offset: 0x00682E3C
		public SPDistributedCacheClusterInfo GetSPDistributedCacheClusterInfo(string clusterName)
		{
			return this.CacheClusterInfoCollection[clusterName];
		}

		// Token: 0x06010DD3 RID: 69075 RVA: 0x00684C4C File Offset: 0x00682E4C
		internal bool IsSPDistributedCacheClusterInitialized(SPDistributedCacheClusterConfigStorageLocation clusterConfigStorageLocation)
		{
			bool flag;
			try
			{
				flag = SPDistributedCacheClusterConfigHelper.IsCacheClusterInitialized(clusterConfigStorageLocation);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83339U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in IsSPDistributedCacheClusterInitialized - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
			return flag;
		}

		// Token: 0x06010DD4 RID: 69076 RVA: 0x00684CA0 File Offset: 0x00682EA0
		internal void EnsureSPDistributedCacheClusterInfo(string clusterName, SqlConnectionStringBuilder spconfigDBConnectionString, string provider)
		{
			try
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(spconfigDBConnectionString.ToString());
				SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
				SPDistributedCacheClusterConfigHelper.UpdateRegistryKeyPermissions();
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = this.CacheClusterInfoCollection[clusterName];
				if (spdistributedCacheClusterInfo == null)
				{
					SPDistributedCacheClusterConfigStorageLocation spdistributedCacheClusterConfigStorageLocation = new SPDistributedCacheClusterConfigStorageLocation(provider, sqlConnectionStringBuilder.ToString());
					spdistributedCacheClusterInfo = new SPDistributedCacheClusterInfo(clusterName, spdistributedCacheClusterConfigStorageLocation, "small", this);
					this.CacheClusterInfoCollection.Add(spdistributedCacheClusterInfo);
					this.EnsureSPDistributedCacheCryptoInfo(spdistributedCacheClusterInfo);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83340U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedCacheClusterInfo - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DD5 RID: 69077 RVA: 0x00684D48 File Offset: 0x00682F48
		internal void EnsureSPDistributedCacheClusterInfoInConfigDB(string clusterName, string spconfigDBConnectionString, string provider)
		{
			try
			{
				SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = this.CacheClusterInfoCollection[clusterName];
				if (spdistributedCacheClusterInfo == null)
				{
					SPDistributedCacheClusterConfigStorageLocation spdistributedCacheClusterConfigStorageLocation = new SPDistributedCacheClusterConfigStorageLocation(provider, spconfigDBConnectionString.ToString());
					spdistributedCacheClusterInfo = new SPDistributedCacheClusterInfo(clusterName, spdistributedCacheClusterConfigStorageLocation, "small", this);
					this.CacheClusterInfoCollection.Add(spdistributedCacheClusterInfo);
					this.EnsureSPDistributedCacheCryptoInfo(spdistributedCacheClusterInfo);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442076U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedCacheClusterInfo - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DD6 RID: 69078 RVA: 0x00684DDC File Offset: 0x00682FDC
		internal void EnsureSPDistributedCacheCryptoInfo(SPDistributedCacheClusterInfo cacheClusterInfo)
		{
			try
			{
				SPDistributedCacheCryptoInfo spdistributedCacheCryptoInfo = SPDistributedCacheCryptoInfo.Get(cacheClusterInfo);
				if (spdistributedCacheCryptoInfo != null)
				{
					ULS.SendTraceTag(6410769U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully created SPDistributedCacheCryptoInfo");
				}
				else
				{
					ULS.SendTraceTag(6410770U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Could not create SPDistributedCacheCryptoInfo");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6410771U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedCacheCryptoInfo - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DD7 RID: 69079 RVA: 0x00684E64 File Offset: 0x00683064
		internal static SPDistributedCacheContainerType GetSPDistributedCacheContainerType(SPDistributedCacheContainerType preferredSPDistributedCacheContainerType)
		{
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
			{
				preferredSPDistributedCacheContainerType.ToString(),
				SPFarm.Local.Id.ToString()
			});
			if (spdistributedCacheClusterInfo.GetSPDistributedItemsContainerInfo(text) != null)
			{
				return preferredSPDistributedCacheContainerType;
			}
			ULS.SendTraceTag(20063496U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPDistributedCacheContainer {0} doesn't exist, using DistributedStopgapCache instead.", new object[] { preferredSPDistributedCacheContainerType.ToString() });
			return SPDistributedCacheContainerType.DistributedStopgapCache;
		}

		// Token: 0x06010DD8 RID: 69080 RVA: 0x00684F07 File Offset: 0x00683107
		public void Dispose()
		{
		}

		// Token: 0x0400AD55 RID: 44373
		internal const int FeedCacheClientTimeout = 3000;

		// Token: 0x0400AD56 RID: 44374
		internal const string _lookupKey = "ObjSPDistributedCacheClusterManagerKey";

		// Token: 0x0400AD57 RID: 44375
		private SPDistributedCacheClusterInfoCollection _cacheClustersInfo;

		// Token: 0x0400AD58 RID: 44376
		[Persisted]
		private ConcurrentDictionary<SPDistributedCacheContainerType, SPDistributedCacheClientConfigurationSettings> _dataCacheFactorySettings = new ConcurrentDictionary<SPDistributedCacheContainerType, SPDistributedCacheClientConfigurationSettings>();
	}
}
