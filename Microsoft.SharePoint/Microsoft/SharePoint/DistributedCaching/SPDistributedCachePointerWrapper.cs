using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A44 RID: 6724
	internal sealed class SPDistributedCachePointerWrapper : IDisposable
	{
		// Token: 0x06010D81 RID: 68993 RVA: 0x00682F50 File Offset: 0x00681150
		internal SPDistributedCachePointerWrapper(SPDistributedCacheContainerType containerType)
		{
			this._containerType = containerType;
			this.InitializeDataCacheFactory();
		}

		// Token: 0x1700533F RID: 21311
		// (get) Token: 0x06010D82 RID: 68994 RVA: 0x00682F65 File Offset: 0x00681165
		internal DataCache DataCachePointer
		{
			get
			{
				return this._dc;
			}
		}

		// Token: 0x17005340 RID: 21312
		// (get) Token: 0x06010D83 RID: 68995 RVA: 0x00682F6D File Offset: 0x0068116D
		internal SPDistributedCacheClientConfigurationSettings CacheClientSettings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x06010D84 RID: 68996 RVA: 0x00682FA4 File Offset: 0x006811A4
		private void InitializeDataCacheFactory()
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
					if (local == null)
					{
						ULS.SendTraceTag(1951630U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfoManager is null.");
						throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfoManager is null.");
					}
					SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
					if (spdistributedCacheClusterInfo == null)
					{
						ULS.SendTraceTag(1951631U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheClientFactory::InitializeDataCacheFactory - SPDistributedCacheClusterInfo is null.");
						throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfo is null.");
					}
					this._settings = local.GetSPDistributedCacheClientConfigurationSettings(this._containerType);
					SPDistributedCacheHostInfoCollection cacheHostsInfoCollection = spdistributedCacheClusterInfo.CacheHostsInfoCollection;
					if (cacheHostsInfoCollection == null || cacheHostsInfoCollection.Count == 0)
					{
						ULS.SendTraceTag(1951632U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts are present in the farm.");
						throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts present in the farm.");
					}
					List<DataCacheServerEndpoint> list = new List<DataCacheServerEndpoint>();
					foreach (SPDistributedCacheHostInfo spdistributedCacheHostInfo in cacheHostsInfoCollection)
					{
						ULS.SendTraceTag(1951633U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "cache host Name: '{0}' Running status '{1}'", new object[] { spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CacheHostStatus });
						if (spdistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
						{
							list.Add(new DataCacheServerEndpoint(spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort));
							ULS.SendTraceTag(554434U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient is currently using cache host '{0}'", new object[] { spdistributedCacheHostInfo.HostName });
						}
					}
					if (list.Count == 0)
					{
						ULS.SendTraceTag(7905424U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts are present or running in the farm.");
						throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts are present or running in the farm.");
					}
					DataCacheFactoryConfiguration dataCacheFactoryConfiguration = new DataCacheFactoryConfiguration();
					if (SPServer.LocalServerRole == SPServerRole.SingleServer)
					{
						ULS.SendTraceTag(7905425U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
						dataCacheFactoryConfiguration.DataCacheServiceAccountType = DataCacheServiceAccountType.SystemAccount;
					}
					else
					{
						dataCacheFactoryConfiguration.DataCacheServiceAccountType = DataCacheServiceAccountType.DomainAccount;
					}
					dataCacheFactoryConfiguration.Servers = list;
					dataCacheFactoryConfiguration.ChannelOpenTimeout = this._settings.ChannelOpenTimeOut;
					ULS.SendTraceTag(1951634U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient ChannelOpenTimeout '{0}'.", new object[] { dataCacheFactoryConfiguration.ChannelOpenTimeout });
					dataCacheFactoryConfiguration.RequestTimeout = this._settings.RequestTimeout;
					ULS.SendTraceTag(1951635U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient RequestTimeout '{0}'.", new object[] { dataCacheFactoryConfiguration.RequestTimeout });
					dataCacheFactoryConfiguration.MaxConnectionsToServer = this._settings.MaxConnectionsToServer;
					ULS.SendTraceTag(1951636U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient MaxConnectionsToServer '{0}'.", new object[] { dataCacheFactoryConfiguration.MaxConnectionsToServer });
					dataCacheFactoryConfiguration.TransportProperties.ChannelInitializationTimeout = this._settings.ChannelInitializationTimeout;
					dataCacheFactoryConfiguration.TransportProperties.ConnectionBufferSize = this._settings.ConnectionBufferSize;
					dataCacheFactoryConfiguration.TransportProperties.MaxBufferPoolSize = this._settings.MaxBufferPoolSize;
					dataCacheFactoryConfiguration.TransportProperties.MaxBufferSize = this._settings.MaxBufferSize;
					dataCacheFactoryConfiguration.TransportProperties.MaxOutputDelay = this._settings.MaxOutputDelay;
					dataCacheFactoryConfiguration.TransportProperties.ReceiveTimeout = this._settings.ReceiveTimeout;
					ULS.SendTraceTag(1951637U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient TransportProperties- ChannelInitializationTimeout '{0}', ConnectionBufferSize '{1}', \r\n                                MaxBufferPoolSize '{2}', MaxBufferSize '{3}', MaxOutputDelay '{4}',ReceiveTimeout '{5}'.", new object[]
					{
						dataCacheFactoryConfiguration.TransportProperties.ChannelInitializationTimeout,
						dataCacheFactoryConfiguration.TransportProperties.ConnectionBufferSize,
						dataCacheFactoryConfiguration.TransportProperties.MaxBufferPoolSize,
						dataCacheFactoryConfiguration.TransportProperties.MaxBufferSize,
						dataCacheFactoryConfiguration.TransportProperties.MaxOutputDelay,
						dataCacheFactoryConfiguration.TransportProperties.ReceiveTimeout
					});
					ULS.SendTraceTag(7905426U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "IsDataCacheSecurityEnabled '{0}'.", new object[] { spdistributedCacheClusterInfo.IsDataCacheSecurityEnabled });
					string text = Path.Combine(Path.GetTempPath(), string.Format("CacheConfig_{0:N}.xml", Guid.NewGuid()));
					DataCacheSecurityMode dataCacheSecurityMode = DataCacheSecurityMode.Transport;
					DataCacheProtectionLevel dataCacheProtectionLevel = DataCacheProtectionLevel.EncryptAndSign;
					try
					{
						SPVelocityPowerShellWrapper.ExportCacheClusterConfig(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, text);
						XElement xelement = XElement.Load(text);
						IEnumerable<string> enumerable = from x in xelement.Descendants("securityProperties")
							select (string)x.Attribute("mode");
						IEnumerable<string> enumerable2 = from x in xelement.Descendants("securityProperties")
							select (string)x.Attribute("protectionLevel");
						if (string.Compare(enumerable.FirstOrDefault<string>(), "None", true) == 0)
						{
							dataCacheSecurityMode = DataCacheSecurityMode.None;
						}
						if (string.Compare(enumerable2.FirstOrDefault<string>(), "Sign", true) == 0)
						{
							dataCacheProtectionLevel = DataCacheProtectionLevel.Sign;
						}
						else if (string.Compare(enumerable2.FirstOrDefault<string>(), "None", true) == 0)
						{
							dataCacheProtectionLevel = DataCacheProtectionLevel.None;
						}
						DataCacheSecurity dataCacheSecurity = new DataCacheSecurity(dataCacheSecurityMode, dataCacheProtectionLevel);
						dataCacheFactoryConfiguration.SecurityProperties = dataCacheSecurity;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(509736593U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Exception in getting cache cluster security config - Exception '{0}'.", new object[] { ex.ToString() });
					}
					finally
					{
						if (text != null)
						{
							File.Delete(text);
						}
					}
					dataCacheFactoryConfiguration.LocalCacheProperties = new DataCacheLocalCacheProperties();
					dataCacheFactoryConfiguration.NotificationProperties = new DataCacheNotificationProperties(10000L, TimeSpan.FromSeconds(5.0));
					this._dcf = new DataCacheFactory(dataCacheFactoryConfiguration);
					this._dc = this._dcf.GetCache(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
					{
						this._containerType.ToString(),
						SPFarm.Local.Id.ToString()
					}));
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1951638U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Exception in SPDistributedCachePointerWrapper::InitializeDataCacheFactory for usage '{0}' - Exception '{1}'.", new object[]
				{
					this._containerType,
					ex2.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010D85 RID: 68997 RVA: 0x00683658 File Offset: 0x00681858
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._dcf.Dispose();
				this._dcf = null;
			}
		}

		// Token: 0x06010D86 RID: 68998 RVA: 0x0068366F File Offset: 0x0068186F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400AD3A RID: 44346
		private DataCacheFactory _dcf;

		// Token: 0x0400AD3B RID: 44347
		private DataCache _dc;

		// Token: 0x0400AD3C RID: 44348
		private SPDistributedCacheContainerType _containerType;

		// Token: 0x0400AD3D RID: 44349
		private SPDistributedCacheClientConfigurationSettings _settings;
	}
}
