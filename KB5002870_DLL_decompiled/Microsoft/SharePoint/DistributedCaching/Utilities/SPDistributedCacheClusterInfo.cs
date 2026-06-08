using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("D55ADB03-DB27-4230-A079-615230CDC70E")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheClusterInfo : SPPersistedObject, IDisposable
{
	private SPDistributedCacheHostInfoCollection _cachehostsInfo;

	private SPDistributedItemsContainerCollection _itemsContainersInfo;

	[Persisted]
	private SPDistributedCacheClusterConfigStorageLocation _cacheConfigStorageLocation;

	[Persisted]
	private string _clusterSize;

	[Persisted]
	private bool _enableHA;

	[Persisted]
	private bool _isInitialized;

	[Persisted]
	private bool _isDataCacheSecurityEnabled = true;

	private SPSecureDBCredential _secretCredentialSettings;

	public SPDistributedCacheClusterConfigStorageLocation CacheConfigStorageLocation
	{
		get
		{
			return _cacheConfigStorageLocation;
		}
		set
		{
			_cacheConfigStorageLocation = value;
		}
	}

	public SPDistributedCacheHostInfoCollection CacheHostsInfoCollection
	{
		get
		{
			if (_cachehostsInfo == null)
			{
				ULS.SendTraceTag(1951627u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.VerboseEx, "Creating new SPDistributedCacheHostInfoCollection");
				_cachehostsInfo = new SPDistributedCacheHostInfoCollection(this);
			}
			return _cachehostsInfo;
		}
		internal set
		{
			_cachehostsInfo = value;
		}
	}

	internal SPDistributedItemsContainerCollection DistributedItemsContainersInfo
	{
		get
		{
			if (_itemsContainersInfo == null)
			{
				ULS.SendTraceTag(1951628u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.VerboseEx, "Creating new SPDistributedItemsContainerCollection");
				_itemsContainersInfo = new SPDistributedItemsContainerCollection(this);
			}
			return _itemsContainersInfo;
		}
		set
		{
			_itemsContainersInfo = value;
		}
	}

	internal string ClusterSize
	{
		get
		{
			return _clusterSize;
		}
		set
		{
			_clusterSize = value;
		}
	}

	internal bool IsInitialized
	{
		get
		{
			return _isInitialized;
		}
		set
		{
			_isInitialized = value;
		}
	}

	internal bool HAEnabled => _enableHA;

	public bool IsDataCacheSecurityEnabled
	{
		get
		{
			return _isDataCacheSecurityEnabled;
		}
		internal set
		{
			_isDataCacheSecurityEnabled = value;
		}
	}

	public byte[] SecretKey
	{
		get
		{
			try
			{
				if (_secretCredentialSettings == null)
				{
					_secretCredentialSettings = (SPSecureDBCredential)SPFarm.Local.GetObject("DistributedCache", base.Parent.Id, typeof(SPSecureDBCredential));
				}
				return (_secretCredentialSettings == null) ? null : SPDistributedCacheUtils.StringToBytes(_secretCredentialSettings.Password);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6615248u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheClusterInfo while fetching the SecretKey - Exception {0}.", ex.ToString());
				return null;
			}
		}
	}

	public SPDistributedCacheClusterInfo(string name, SPDistributedCacheClusterConfigStorageLocation CacheConfigStorageLocation, string size, SPDistributedCacheClusterInfoManager parent)
		: base(name, parent)
	{
		_cacheConfigStorageLocation = CacheConfigStorageLocation;
		_clusterSize = size;
		_enableHA = false;
		_isInitialized = false;
		try
		{
			_secretCredentialSettings = (SPSecureDBCredential)SPFarm.Local.GetObject("DistributedCache", parent.Id, typeof(SPSecureDBCredential));
			if (_secretCredentialSettings == null)
			{
				SPSecureDBCredential sPSecureDBCredential = null;
				sPSecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings("DistributedCache", bNeedEncrypt: true, SPUtilityInternal.VKEY_FPSECredentials, parent);
				sPSecureDBCredential.Username = "DistributedCacheDummyUser";
				using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
				{
					sPSecureDBCredential.Password = SPDistributedCacheUtils.BytesToString(aesCryptoServiceProvider.Key);
				}
				sPSecureDBCredential.Update();
				_secretCredentialSettings = sPSecureDBCredential;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6615247u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheClusterInfo while setting the SecretKey - Exception {0}.", ex.ToString());
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDistributedCacheClusterInfo()
	{
	}

	internal void EnsureSPDistributedCacheHost(string hostName, bool bNewCluster, string serviceAccount, int hostCacheSize = 0)
	{
		try
		{
			ULS.SendTraceTag(83333u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling EnsureSPDistributedCacheHost with hostName {0} , bNewCluster {1}.", hostName, bNewCluster.ToString());
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = GetSPDistributedCacheHostInfo(hostName);
			if (sPDistributedCacheHostInfo == null)
			{
				SPDistributedCacheClusterConfigHelper.SetServiceStartUpModeToAuto("AppFabricCachingService", "Automatic");
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					SPFarmInitializationSettings initializationSettings = local.InitializationSettings;
					if (initializationSettings != null && initializationSettings.ContainsKey("AppFabricCachingService_UpdateRecoveryOptionsEnabled") && initializationSettings.GetValue<bool>("AppFabricCachingService_UpdateRecoveryOptionsEnabled"))
					{
						uint value = initializationSettings.GetValue<uint>("AppFabricCachingService_ResetFailureCountAfterSeconds");
						uint value2 = initializationSettings.GetValue<uint>("AppFabricCachingService_RestartServiceAfterMs");
						SPDistributedCacheClusterConfigHelper.SetServiceRecoveryOptionsToAlwaysRestartAfterFailure("AppFabricCachingService", value, value2);
					}
					if (initializationSettings != null && initializationSettings.ContainsKey("AppFabricCachingService_ReservePortsEnabled") && initializationSettings.GetValue<bool>("AppFabricCachingService_ReservePortsEnabled"))
					{
						SPDistributedCacheClusterConfigHelper.ReservePortsForAppfabricCachingService();
					}
				}
				SPDistributedCacheClusterConfigHelper.EnableFirewallRules();
				if (bNewCluster)
				{
					CreateFirstCacheHostAndCaches(hostName, serviceAccount);
				}
				else
				{
					sPDistributedCacheHostInfo = new SPDistributedCacheHostInfo(hostName, 22233, 22234, 22235, 22236, serviceAccount, SPDistributedCacheHostStatus.DOWN, this, hostCacheSize);
					SPDistributedCacheClusterConfigHelper.CreateSPDistributedCacheHost(_cacheConfigStorageLocation, sPDistributedCacheHostInfo);
					AddSPDistributedCacheHostInfo(sPDistributedCacheHostInfo);
				}
			}
			ULS.SendTraceTag(83334u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed EnsureSPDistributedCacheHost with hostName {0} , bNewCluster {1}.", hostName, bNewCluster.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83335u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in EnsureSPDistributedCacheHost - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void InitializeCluster()
	{
		try
		{
			SPDistributedCacheClusterConfigHelper.InitSPDistributedCacheCluster(_cacheConfigStorageLocation, _clusterSize);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(262981u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in InitializeCluster - Exception {0}.", ex.ToString());
			throw;
		}
	}

	private void CreateSPDistributedItemsContainerInfo()
	{
		try
		{
			foreach (SPDistributedItemsContainerInfo sPDistributedItemsContainer in SPDistributedItemsContainerInfoCollection.SPDistributedItemsContainers)
			{
				AddSPDistributedItemsContainerInfo(sPDistributedItemsContainer);
			}
			SPDistributedCacheClusterConfigHelper.CreateSPDistributedItemContainers(_cacheConfigStorageLocation, _itemsContainersInfo, _enableHA);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442075u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in CreateSPDistributedItemsContainerInfo - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void EnsureSPDistributedItemsContainersInfo()
	{
		try
		{
			foreach (SPDistributedItemsContainerInfo sPDistributedItemsContainer in SPDistributedItemsContainerInfoCollection.SPDistributedItemsContainers)
			{
				AddSPDistributedItemsContainerInfo(sPDistributedItemsContainer);
				SPDistributedCacheClusterConfigHelper.EnsureSPDistributedItemContainer(_cacheConfigStorageLocation, sPDistributedItemsContainer, _enableHA);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20063495u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedItemsContainersInfo - Exception {0}.", ex.ToString());
			throw;
		}
	}

	private void CreateFirstCacheHostAndCaches(string hostName, string serviceAccount)
	{
		try
		{
			SPDistributedCacheHostInfo cacheHostInfo = new SPDistributedCacheHostInfo(hostName, 22233, 22234, 22235, 22236, serviceAccount, SPDistributedCacheHostStatus.DOWN, this);
			SPDistributedCacheClusterConfigHelper.CreateSPDistributedCacheHost(_cacheConfigStorageLocation, cacheHostInfo);
			AddSPDistributedCacheHostInfo(cacheHostInfo);
			EnsureSPDistributedItemsContainersInfo();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(262982u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in CreateFirstCacheHostAndCaches - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void CreateSPDistributedCacheHost(string hostName, string serviceAccount)
	{
		try
		{
			SPDistributedCacheHostInfo cacheHostInfo = new SPDistributedCacheHostInfo(hostName, 22233, 22234, 22235, 22236, serviceAccount, SPDistributedCacheHostStatus.DOWN, this);
			SPDistributedCacheClusterConfigHelper.CreateSPDistributedCacheHost(_cacheConfigStorageLocation, cacheHostInfo);
			AddSPDistributedCacheHostInfo(cacheHostInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83337u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in CreateSPDistributedCacheHost - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal void AddSPDistributedCacheHostInfo(SPDistributedCacheHostInfo cacheHostInfo)
	{
		CacheHostsInfoCollection.Add(cacheHostInfo);
	}

	internal void RemoveSPDistributedCacheHost(string hostName, bool bForce, bool bRemoveLocalServer)
	{
		try
		{
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = GetSPDistributedCacheHostInfo(hostName);
			if (sPDistributedCacheHostInfo != null)
			{
				RemoveSPDistributedCacheHostInfo(sPDistributedCacheHostInfo);
				SPDistributedCacheClusterConfigHelper.RemoveSPDistributedCacheHost(_cacheConfigStorageLocation, sPDistributedCacheHostInfo, bForce, bRemoveLocalServer);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(83338u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in RemoveSPDistributedCacheHost - Exception {0}.", ex.ToString());
			throw;
		}
	}

	internal SPDistributedCacheHostInfo GetSPDistributedCacheHostInfo(string hostName)
	{
		return CacheHostsInfoCollection[hostName];
	}

	internal void RemoveSPDistributedCacheHostInfo(SPDistributedCacheHostInfo cacheHostInfo)
	{
		CacheHostsInfoCollection.Remove(cacheHostInfo.Id);
	}

	internal void AddSPDistributedItemsContainerInfo(SPDistributedItemsContainerInfo itemsContainerInfo)
	{
		DistributedItemsContainersInfo.Ensure(itemsContainerInfo);
	}

	internal void RemovePDistributedItemsContainerInfo(SPDistributedItemsContainerInfo itemsContainerInfo)
	{
		DistributedItemsContainersInfo.Remove(itemsContainerInfo.Id);
	}

	internal SPDistributedItemsContainerInfo GetSPDistributedItemsContainerInfo(string name)
	{
		return DistributedItemsContainersInfo[name];
	}

	public void Dispose()
	{
	}
}
