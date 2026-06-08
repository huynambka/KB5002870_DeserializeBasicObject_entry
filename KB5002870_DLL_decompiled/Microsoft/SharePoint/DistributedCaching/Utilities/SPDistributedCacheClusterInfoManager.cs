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

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("BA2AA1D3-52C9-4D7B-88A7-B40C62281E8E")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheClusterInfoManager : SPPersistedObject, IDisposable
{
	internal const int FeedCacheClientTimeout = 3000;

	internal const string _lookupKey = "ObjSPDistributedCacheClusterManagerKey";

	private SPDistributedCacheClusterInfoCollection _cacheClustersInfo;

	[Persisted]
	private ConcurrentDictionary<SPDistributedCacheContainerType, SPDistributedCacheClientConfigurationSettings> _dataCacheFactorySettings = new ConcurrentDictionary<SPDistributedCacheContainerType, SPDistributedCacheClientConfigurationSettings>();

	public static SPDistributedCacheClusterInfoManager Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
			}
			SPDistributedCacheClusterInfoManager sPDistributedCacheClusterInfoManager = local.GetObject("ObjSPDistributedCacheClusterManagerKey", local.Id, typeof(SPDistributedCacheClusterInfoManager)) as SPDistributedCacheClusterInfoManager;
			if (null == sPDistributedCacheClusterInfoManager)
			{
				sPDistributedCacheClusterInfoManager = new SPDistributedCacheClusterInfoManager(local);
				sPDistributedCacheClusterInfoManager.Update();
			}
			return sPDistributedCacheClusterInfoManager;
		}
	}

	internal List<SPDistributedCacheClientConfigurationSettings> DataCacheFactorySettings => new List<SPDistributedCacheClientConfigurationSettings>(_dataCacheFactorySettings.Values);

	internal SPDistributedCacheClusterInfoCollection CacheClusterInfoCollection
	{
		get
		{
			if (_cacheClustersInfo == null)
			{
				ULS.SendTraceTag(1951629u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.VerboseEx, "Creating new SPDistributedCacheClusterInfoCollection");
				_cacheClustersInfo = new SPDistributedCacheClusterInfoCollection(this);
			}
			return _cacheClustersInfo;
		}
		set
		{
			_cacheClustersInfo = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDistributedCacheClusterInfoManager()
	{
	}

	public SPDistributedCacheClusterInfoManager(SPFarm parent)
		: base("ObjSPDistributedCacheClusterManagerKey", parent)
	{
		EnsureDataCacheFactorySetting();
	}

	internal void EnsureDataCacheFactorySetting()
	{
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedAccessCache, new SPDistributedCacheClientConfigurationSettings());
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedBouncerCache, new SPDistributedCacheClientConfigurationSettings());
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedFileLockThrottlerCache, new SPDistributedCacheClientConfigurationSettings());
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedFileStorePerformanceTraceCache, new SPDistributedCacheClientConfigurationSettings
		{
			RequestTimeout = TimeSpan.FromMilliseconds(500.0),
			ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0)
		});
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedLogonTokenCache, sPDistributedCacheClientConfigurationSettings);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSearchCache, new SPDistributedCacheClientConfigurationSettings());
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSecurityTrimmingCache, new SPDistributedCacheClientConfigurationSettings());
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedServerToAppServerAccessTokenCache, new SPDistributedCacheClientConfigurationSettings());
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedDefaultCache, new SPDistributedCacheClientConfigurationSettings());
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings2 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings2.RequestTimeout = TimeSpan.FromMilliseconds(3000.0);
		sPDistributedCacheClientConfigurationSettings2.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(3000.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedActivityFeedCache, sPDistributedCacheClientConfigurationSettings2);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedActivityFeedLMTCache, sPDistributedCacheClientConfigurationSettings2);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings3 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings3.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		sPDistributedCacheClientConfigurationSettings3.RequestTimeout = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedViewStateCache, sPDistributedCacheClientConfigurationSettings3);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSharedWithUserCache, new SPDistributedCacheClientConfigurationSettings());
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings4 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings4.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(100.0);
		sPDistributedCacheClientConfigurationSettings4.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedUnifiedGroupsCache, sPDistributedCacheClientConfigurationSettings4);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings5 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings5.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings5.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		sPDistributedCacheClientConfigurationSettings5.ChannelInitializationTimeout = TimeSpan.FromMilliseconds(20.0);
		sPDistributedCacheClientConfigurationSettings5.ReceiveTimeout = TimeSpan.FromMilliseconds(60000.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedResourceTallyCache, sPDistributedCacheClientConfigurationSettings5);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings6 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings6.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings6.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		sPDistributedCacheClientConfigurationSettings6.ChannelInitializationTimeout = TimeSpan.FromMilliseconds(20.0);
		sPDistributedCacheClientConfigurationSettings6.ReceiveTimeout = TimeSpan.FromMilliseconds(60000.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedHealthScoreCache, sPDistributedCacheClientConfigurationSettings6);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings7 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings7.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings7.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedStopgapCache, sPDistributedCacheClientConfigurationSettings7);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings8 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings8.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings8.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedEdgeHeaderCache, sPDistributedCacheClientConfigurationSettings8);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings9 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings9.RequestTimeout = TimeSpan.FromMilliseconds(20.0);
		sPDistributedCacheClientConfigurationSettings9.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedUnifiedAuditCache, sPDistributedCacheClientConfigurationSettings9);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings10 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings10.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings10.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedDbLevelFailoverCache, sPDistributedCacheClientConfigurationSettings10);
		SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings11 = new SPDistributedCacheClientConfigurationSettings();
		sPDistributedCacheClientConfigurationSettings11.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
		sPDistributedCacheClientConfigurationSettings11.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
		_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedUnifiedAppsCache, sPDistributedCacheClientConfigurationSettings11);
		if (!SPKillSwitch.IsActivated(new Guid("ea641181-63b3-4720-a176-26a9543c7d64"), "8/17/2017", "SPOAuthTokenDistributedCache"))
		{
			SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings12 = new SPDistributedCacheClientConfigurationSettings();
			sPDistributedCacheClientConfigurationSettings12.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			sPDistributedCacheClientConfigurationSettings12.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSPOAuthTokenCache, sPDistributedCacheClientConfigurationSettings12);
		}
		if (!SPKillSwitch.IsActivated(new Guid("232C57A1-63C0-4BB1-A75B-8C2439B52E42"), "10/06/2017", "SPCertificateValidatorCache"))
		{
			SPDistributedCacheClientConfigurationSettings sPDistributedCacheClientConfigurationSettings13 = new SPDistributedCacheClientConfigurationSettings();
			sPDistributedCacheClientConfigurationSettings13.RequestTimeout = TimeSpan.FromMilliseconds(500.0);
			sPDistributedCacheClientConfigurationSettings13.ChannelOpenTimeOut = TimeSpan.FromMilliseconds(20.0);
			_dataCacheFactorySettings.TryAdd(SPDistributedCacheContainerType.DistributedSPCertificateValidatorCache, sPDistributedCacheClientConfigurationSettings13);
		}
	}

	public SPDistributedCacheClientConfigurationSettings GetSPDistributedCacheClientConfigurationSettings(SPDistributedCacheContainerType type)
	{
		return _dataCacheFactorySettings[type];
	}

	internal void UpdateSPDistributedCacheClusterInfo(SPDistributedCacheClusterInfo cacheClusterInfo)
	{
		CacheClusterInfoCollection.Ensure(cacheClusterInfo);
	}

	public SPDistributedCacheClusterInfo GetSPDistributedCacheClusterInfo(string clusterName)
	{
		return CacheClusterInfoCollection[clusterName];
	}

	internal bool IsSPDistributedCacheClusterInitialized(SPDistributedCacheClusterConfigStorageLocation clusterConfigStorageLocation)
	{
		try
		{
			return SPDistributedCacheClusterConfigHelper.IsCacheClusterInitialized(clusterConfigStorageLocation);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83339u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in IsSPDistributedCacheClusterInitialized - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void EnsureSPDistributedCacheClusterInfo(string clusterName, SqlConnectionStringBuilder spconfigDBConnectionString, string provider)
	{
		try
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(spconfigDBConnectionString.ToString());
			SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
			SPDistributedCacheClusterConfigHelper.UpdateRegistryKeyPermissions();
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = CacheClusterInfoCollection[clusterName];
			if (sPDistributedCacheClusterInfo == null)
			{
				SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation = new SPDistributedCacheClusterConfigStorageLocation(provider, sqlConnectionStringBuilder.ToString());
				sPDistributedCacheClusterInfo = new SPDistributedCacheClusterInfo(clusterName, cacheConfigStorageLocation, "small", this);
				CacheClusterInfoCollection.Add(sPDistributedCacheClusterInfo);
				EnsureSPDistributedCacheCryptoInfo(sPDistributedCacheClusterInfo);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83340u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedCacheClusterInfo - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void EnsureSPDistributedCacheClusterInfoInConfigDB(string clusterName, string spconfigDBConnectionString, string provider)
	{
		try
		{
			SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = CacheClusterInfoCollection[clusterName];
			if (sPDistributedCacheClusterInfo == null)
			{
				SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation = new SPDistributedCacheClusterConfigStorageLocation(provider, spconfigDBConnectionString.ToString());
				sPDistributedCacheClusterInfo = new SPDistributedCacheClusterInfo(clusterName, cacheConfigStorageLocation, "small", this);
				CacheClusterInfoCollection.Add(sPDistributedCacheClusterInfo);
				EnsureSPDistributedCacheCryptoInfo(sPDistributedCacheClusterInfo);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442076u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedCacheClusterInfo - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void EnsureSPDistributedCacheCryptoInfo(SPDistributedCacheClusterInfo cacheClusterInfo)
	{
		try
		{
			SPDistributedCacheCryptoInfo sPDistributedCacheCryptoInfo = SPDistributedCacheCryptoInfo.Get(cacheClusterInfo);
			if (sPDistributedCacheCryptoInfo != null)
			{
				ULS.SendTraceTag(6410769u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully created SPDistributedCacheCryptoInfo");
			}
			else
			{
				ULS.SendTraceTag(6410770u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Could not create SPDistributedCacheCryptoInfo");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6410771u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedCacheCryptoInfo - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal static SPDistributedCacheContainerType GetSPDistributedCacheContainerType(SPDistributedCacheContainerType preferredSPDistributedCacheContainerType)
	{
		SPDistributedCacheClusterInfoManager local = Local;
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
		string name = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			preferredSPDistributedCacheContainerType.ToString(),
			SPFarm.Local.Id.ToString()
		});
		if (sPDistributedCacheClusterInfo.GetSPDistributedItemsContainerInfo(name) != null)
		{
			return preferredSPDistributedCacheContainerType;
		}
		ULS.SendTraceTag(20063496u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPDistributedCacheContainer {0} doesn't exist, using DistributedStopgapCache instead.", preferredSPDistributedCacheContainerType.ToString());
		return SPDistributedCacheContainerType.DistributedStopgapCache;
	}

	public void Dispose()
	{
	}
}
