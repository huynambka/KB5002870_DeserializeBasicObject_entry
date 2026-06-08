using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A49 RID: 6729
	[Guid("D55ADB03-DB27-4230-A079-615230CDC70E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheClusterInfo : SPPersistedObject, IDisposable
	{
		// Token: 0x06010DA5 RID: 69029 RVA: 0x00683EA0 File Offset: 0x006820A0
		public SPDistributedCacheClusterInfo(string name, SPDistributedCacheClusterConfigStorageLocation CacheConfigStorageLocation, string size, SPDistributedCacheClusterInfoManager parent)
			: base(name, parent)
		{
			this._cacheConfigStorageLocation = CacheConfigStorageLocation;
			this._clusterSize = size;
			this._enableHA = false;
			this._isInitialized = false;
			try
			{
				this._secretCredentialSettings = (SPSecureDBCredential)SPFarm.Local.GetObject("DistributedCache", parent.Id, typeof(SPSecureDBCredential));
				if (this._secretCredentialSettings == null)
				{
					SPSecureDBCredential spsecureDBCredential = null;
					spsecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings("DistributedCache", true, SPUtilityInternal.VKEY_FPSECredentials, parent);
					spsecureDBCredential.Username = "DistributedCacheDummyUser";
					using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
					{
						spsecureDBCredential.Password = SPDistributedCacheUtils.BytesToString(aesCryptoServiceProvider.Key);
					}
					spsecureDBCredential.Update();
					this._secretCredentialSettings = spsecureDBCredential;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6615247U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheClusterInfo while setting the SecretKey - Exception {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06010DA6 RID: 69030 RVA: 0x00683FAC File Offset: 0x006821AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPDistributedCacheClusterInfo()
		{
		}

		// Token: 0x1700534D RID: 21325
		// (get) Token: 0x06010DA7 RID: 69031 RVA: 0x00683FBB File Offset: 0x006821BB
		// (set) Token: 0x06010DA8 RID: 69032 RVA: 0x00683FC3 File Offset: 0x006821C3
		public SPDistributedCacheClusterConfigStorageLocation CacheConfigStorageLocation
		{
			get
			{
				return this._cacheConfigStorageLocation;
			}
			set
			{
				this._cacheConfigStorageLocation = value;
			}
		}

		// Token: 0x06010DA9 RID: 69033 RVA: 0x00683FCC File Offset: 0x006821CC
		internal void EnsureSPDistributedCacheHost(string hostName, bool bNewCluster, string serviceAccount, int hostCacheSize = 0)
		{
			try
			{
				ULS.SendTraceTag(83333U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling EnsureSPDistributedCacheHost with hostName {0} , bNewCluster {1}.", new object[]
				{
					hostName,
					bNewCluster.ToString()
				});
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = this.GetSPDistributedCacheHostInfo(hostName);
				if (spdistributedCacheHostInfo == null)
				{
					SPDistributedCacheClusterConfigHelper.SetServiceStartUpModeToAuto("AppFabricCachingService", "Automatic");
					SPFarm local = SPFarm.Local;
					if (local != null)
					{
						SPFarmInitializationSettings initializationSettings = local.InitializationSettings;
						if (initializationSettings != null && initializationSettings.ContainsKey("AppFabricCachingService_UpdateRecoveryOptionsEnabled"))
						{
							bool value = initializationSettings.GetValue<bool>("AppFabricCachingService_UpdateRecoveryOptionsEnabled");
							if (value)
							{
								uint value2 = initializationSettings.GetValue<uint>("AppFabricCachingService_ResetFailureCountAfterSeconds");
								uint value3 = initializationSettings.GetValue<uint>("AppFabricCachingService_RestartServiceAfterMs");
								SPDistributedCacheClusterConfigHelper.SetServiceRecoveryOptionsToAlwaysRestartAfterFailure("AppFabricCachingService", value2, value3);
							}
						}
						if (initializationSettings != null && initializationSettings.ContainsKey("AppFabricCachingService_ReservePortsEnabled"))
						{
							bool value4 = initializationSettings.GetValue<bool>("AppFabricCachingService_ReservePortsEnabled");
							if (value4)
							{
								SPDistributedCacheClusterConfigHelper.ReservePortsForAppfabricCachingService();
							}
						}
					}
					SPDistributedCacheClusterConfigHelper.EnableFirewallRules();
					if (bNewCluster)
					{
						this.CreateFirstCacheHostAndCaches(hostName, serviceAccount);
					}
					else
					{
						spdistributedCacheHostInfo = new SPDistributedCacheHostInfo(hostName, 22233, 22234, 22235, 22236, serviceAccount, SPDistributedCacheHostStatus.DOWN, this, hostCacheSize);
						SPDistributedCacheClusterConfigHelper.CreateSPDistributedCacheHost(this._cacheConfigStorageLocation, spdistributedCacheHostInfo);
						this.AddSPDistributedCacheHostInfo(spdistributedCacheHostInfo);
					}
				}
				ULS.SendTraceTag(83334U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed EnsureSPDistributedCacheHost with hostName {0} , bNewCluster {1}.", new object[]
				{
					hostName,
					bNewCluster.ToString()
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83335U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in EnsureSPDistributedCacheHost - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DAA RID: 69034 RVA: 0x00684174 File Offset: 0x00682374
		internal void InitializeCluster()
		{
			try
			{
				SPDistributedCacheClusterConfigHelper.InitSPDistributedCacheCluster(this._cacheConfigStorageLocation, this._clusterSize);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(262981U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in InitializeCluster - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DAB RID: 69035 RVA: 0x006841D0 File Offset: 0x006823D0
		private void CreateSPDistributedItemsContainerInfo()
		{
			try
			{
				foreach (SPDistributedItemsContainerInfo spdistributedItemsContainerInfo in SPDistributedItemsContainerInfoCollection.SPDistributedItemsContainers)
				{
					this.AddSPDistributedItemsContainerInfo(spdistributedItemsContainerInfo);
				}
				SPDistributedCacheClusterConfigHelper.CreateSPDistributedItemContainers(this._cacheConfigStorageLocation, this._itemsContainersInfo, this._enableHA);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442075U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in CreateSPDistributedItemsContainerInfo - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DAC RID: 69036 RVA: 0x0068426C File Offset: 0x0068246C
		internal void EnsureSPDistributedItemsContainersInfo()
		{
			try
			{
				foreach (SPDistributedItemsContainerInfo spdistributedItemsContainerInfo in SPDistributedItemsContainerInfoCollection.SPDistributedItemsContainers)
				{
					this.AddSPDistributedItemsContainerInfo(spdistributedItemsContainerInfo);
					SPDistributedCacheClusterConfigHelper.EnsureSPDistributedItemContainer(this._cacheConfigStorageLocation, spdistributedItemsContainerInfo, this._enableHA);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20063495U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in EnsureSPDistributedItemsContainersInfo - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DAD RID: 69037 RVA: 0x00684304 File Offset: 0x00682504
		private void CreateFirstCacheHostAndCaches(string hostName, string serviceAccount)
		{
			try
			{
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = new SPDistributedCacheHostInfo(hostName, 22233, 22234, 22235, 22236, serviceAccount, SPDistributedCacheHostStatus.DOWN, this);
				SPDistributedCacheClusterConfigHelper.CreateSPDistributedCacheHost(this._cacheConfigStorageLocation, spdistributedCacheHostInfo);
				this.AddSPDistributedCacheHostInfo(spdistributedCacheHostInfo);
				this.EnsureSPDistributedItemsContainersInfo();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(262982U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in CreateFirstCacheHostAndCaches - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x1700534E RID: 21326
		// (get) Token: 0x06010DAE RID: 69038 RVA: 0x00684384 File Offset: 0x00682584
		// (set) Token: 0x06010DAF RID: 69039 RVA: 0x006843B9 File Offset: 0x006825B9
		public SPDistributedCacheHostInfoCollection CacheHostsInfoCollection
		{
			get
			{
				if (this._cachehostsInfo == null)
				{
					ULS.SendTraceTag(1951627U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.VerboseEx, "Creating new SPDistributedCacheHostInfoCollection");
					this._cachehostsInfo = new SPDistributedCacheHostInfoCollection(this);
				}
				return this._cachehostsInfo;
			}
			internal set
			{
				this._cachehostsInfo = value;
			}
		}

		// Token: 0x06010DB0 RID: 69040 RVA: 0x006843C4 File Offset: 0x006825C4
		internal void CreateSPDistributedCacheHost(string hostName, string serviceAccount)
		{
			try
			{
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = new SPDistributedCacheHostInfo(hostName, 22233, 22234, 22235, 22236, serviceAccount, SPDistributedCacheHostStatus.DOWN, this);
				SPDistributedCacheClusterConfigHelper.CreateSPDistributedCacheHost(this._cacheConfigStorageLocation, spdistributedCacheHostInfo);
				this.AddSPDistributedCacheHostInfo(spdistributedCacheHostInfo);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83337U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occured in CreateSPDistributedCacheHost - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DB1 RID: 69041 RVA: 0x00684440 File Offset: 0x00682640
		internal void AddSPDistributedCacheHostInfo(SPDistributedCacheHostInfo cacheHostInfo)
		{
			this.CacheHostsInfoCollection.Add(cacheHostInfo);
		}

		// Token: 0x06010DB2 RID: 69042 RVA: 0x00684450 File Offset: 0x00682650
		internal void RemoveSPDistributedCacheHost(string hostName, bool bForce, bool bRemoveLocalServer)
		{
			try
			{
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = this.GetSPDistributedCacheHostInfo(hostName);
				if (spdistributedCacheHostInfo != null)
				{
					this.RemoveSPDistributedCacheHostInfo(spdistributedCacheHostInfo);
					SPDistributedCacheClusterConfigHelper.RemoveSPDistributedCacheHost(this._cacheConfigStorageLocation, spdistributedCacheHostInfo, bForce, bRemoveLocalServer);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83338U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Error occurred in RemoveSPDistributedCacheHost - Exception {0}.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010DB3 RID: 69043 RVA: 0x006844C0 File Offset: 0x006826C0
		internal SPDistributedCacheHostInfo GetSPDistributedCacheHostInfo(string hostName)
		{
			return this.CacheHostsInfoCollection[hostName];
		}

		// Token: 0x06010DB4 RID: 69044 RVA: 0x006844CE File Offset: 0x006826CE
		internal void RemoveSPDistributedCacheHostInfo(SPDistributedCacheHostInfo cacheHostInfo)
		{
			this.CacheHostsInfoCollection.Remove(cacheHostInfo.Id);
		}

		// Token: 0x1700534F RID: 21327
		// (get) Token: 0x06010DB5 RID: 69045 RVA: 0x006844E1 File Offset: 0x006826E1
		// (set) Token: 0x06010DB6 RID: 69046 RVA: 0x00684516 File Offset: 0x00682716
		internal SPDistributedItemsContainerCollection DistributedItemsContainersInfo
		{
			get
			{
				if (this._itemsContainersInfo == null)
				{
					ULS.SendTraceTag(1951628U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.VerboseEx, "Creating new SPDistributedItemsContainerCollection");
					this._itemsContainersInfo = new SPDistributedItemsContainerCollection(this);
				}
				return this._itemsContainersInfo;
			}
			set
			{
				this._itemsContainersInfo = value;
			}
		}

		// Token: 0x06010DB7 RID: 69047 RVA: 0x0068451F File Offset: 0x0068271F
		internal void AddSPDistributedItemsContainerInfo(SPDistributedItemsContainerInfo itemsContainerInfo)
		{
			this.DistributedItemsContainersInfo.Ensure(itemsContainerInfo);
		}

		// Token: 0x06010DB8 RID: 69048 RVA: 0x0068452E File Offset: 0x0068272E
		internal void RemovePDistributedItemsContainerInfo(SPDistributedItemsContainerInfo itemsContainerInfo)
		{
			this.DistributedItemsContainersInfo.Remove(itemsContainerInfo.Id);
		}

		// Token: 0x06010DB9 RID: 69049 RVA: 0x00684541 File Offset: 0x00682741
		internal SPDistributedItemsContainerInfo GetSPDistributedItemsContainerInfo(string name)
		{
			return this.DistributedItemsContainersInfo[name];
		}

		// Token: 0x17005350 RID: 21328
		// (get) Token: 0x06010DBA RID: 69050 RVA: 0x0068454F File Offset: 0x0068274F
		// (set) Token: 0x06010DBB RID: 69051 RVA: 0x00684557 File Offset: 0x00682757
		internal string ClusterSize
		{
			get
			{
				return this._clusterSize;
			}
			set
			{
				this._clusterSize = value;
			}
		}

		// Token: 0x17005351 RID: 21329
		// (get) Token: 0x06010DBC RID: 69052 RVA: 0x00684560 File Offset: 0x00682760
		// (set) Token: 0x06010DBD RID: 69053 RVA: 0x00684568 File Offset: 0x00682768
		internal bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
			set
			{
				this._isInitialized = value;
			}
		}

		// Token: 0x17005352 RID: 21330
		// (get) Token: 0x06010DBE RID: 69054 RVA: 0x00684571 File Offset: 0x00682771
		internal bool HAEnabled
		{
			get
			{
				return this._enableHA;
			}
		}

		// Token: 0x17005353 RID: 21331
		// (get) Token: 0x06010DBF RID: 69055 RVA: 0x00684579 File Offset: 0x00682779
		// (set) Token: 0x06010DC0 RID: 69056 RVA: 0x00684581 File Offset: 0x00682781
		public bool IsDataCacheSecurityEnabled
		{
			get
			{
				return this._isDataCacheSecurityEnabled;
			}
			internal set
			{
				this._isDataCacheSecurityEnabled = value;
			}
		}

		// Token: 0x17005354 RID: 21332
		// (get) Token: 0x06010DC1 RID: 69057 RVA: 0x0068458C File Offset: 0x0068278C
		public byte[] SecretKey
		{
			get
			{
				byte[] array;
				try
				{
					if (this._secretCredentialSettings == null)
					{
						this._secretCredentialSettings = (SPSecureDBCredential)SPFarm.Local.GetObject("DistributedCache", base.Parent.Id, typeof(SPSecureDBCredential));
					}
					array = ((this._secretCredentialSettings == null) ? null : SPDistributedCacheUtils.StringToBytes(this._secretCredentialSettings.Password));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6615248U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheClusterInfo while fetching the SecretKey - Exception {0}.", new object[] { ex.ToString() });
					array = null;
				}
				return array;
			}
		}

		// Token: 0x06010DC2 RID: 69058 RVA: 0x00684638 File Offset: 0x00682838
		public void Dispose()
		{
		}

		// Token: 0x0400AD4B RID: 44363
		private SPDistributedCacheHostInfoCollection _cachehostsInfo;

		// Token: 0x0400AD4C RID: 44364
		private SPDistributedItemsContainerCollection _itemsContainersInfo;

		// Token: 0x0400AD4D RID: 44365
		[Persisted]
		private SPDistributedCacheClusterConfigStorageLocation _cacheConfigStorageLocation;

		// Token: 0x0400AD4E RID: 44366
		[Persisted]
		private string _clusterSize;

		// Token: 0x0400AD4F RID: 44367
		[Persisted]
		private bool _enableHA;

		// Token: 0x0400AD50 RID: 44368
		[Persisted]
		private bool _isInitialized;

		// Token: 0x0400AD51 RID: 44369
		[Persisted]
		private bool _isDataCacheSecurityEnabled = true;

		// Token: 0x0400AD52 RID: 44370
		private SPSecureDBCredential _secretCredentialSettings;
	}
}
