using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.ApplicationServer.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

internal sealed class SPDistributedCachePointerWrapper : IDisposable
{
	private DataCacheFactory _dcf;

	private DataCache _dc;

	private SPDistributedCacheContainerType _containerType;

	private SPDistributedCacheClientConfigurationSettings _settings;

	internal DataCache DataCachePointer => _dc;

	internal SPDistributedCacheClientConfigurationSettings CacheClientSettings => _settings;

	internal SPDistributedCachePointerWrapper(SPDistributedCacheContainerType containerType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_containerType = containerType;
		InitializeDataCacheFactory();
	}

	private void InitializeDataCacheFactory()
	{
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Expected O, but got Unknown
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Expected O, but got Unknown
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected O, but got Unknown
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1951630u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfoManager is null.");
					throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfoManager is null.");
				}
				SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				if ((SPPersistedObject)(object)sPDistributedCacheClusterInfo == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1951631u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheClientFactory::InitializeDataCacheFactory - SPDistributedCacheClusterInfo is null.");
					throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfo is null.");
				}
				_settings = local.GetSPDistributedCacheClientConfigurationSettings(_containerType);
				SPDistributedCacheHostInfoCollection cacheHostsInfoCollection = sPDistributedCacheClusterInfo.CacheHostsInfoCollection;
				if (cacheHostsInfoCollection == null || ((SPPersistedObjectCollection<SPDistributedCacheHostInfo>)(object)cacheHostsInfoCollection).Count == 0)
				{
					ULS.SendTraceTag(1951632u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts are present in the farm.");
					throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts present in the farm.");
				}
				List<DataCacheServerEndpoint> list = new List<DataCacheServerEndpoint>();
				foreach (SPDistributedCacheHostInfo item in (SPPersistedObjectCollection<SPDistributedCacheHostInfo>)(object)cacheHostsInfoCollection)
				{
					ULS.SendTraceTag(1951633u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "cache host Name: '{0}' Running status '{1}'", item.HostName, item.CacheHostStatus);
					if ((int)item.CacheHostStatus == 0)
					{
						list.Add(new DataCacheServerEndpoint(item.HostName, item.CachePort));
						ULS.SendTraceTag(554434u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient is currently using cache host '{0}'", item.HostName);
					}
				}
				if (list.Count == 0)
				{
					ULS.SendTraceTag(7905424u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts are present or running in the farm.");
					throw new InvalidOperationException("SPDistributedCachePointerWrapper::InitializeDataCacheFactory - No cache hosts are present or running in the farm.");
				}
				DataCacheFactoryConfiguration val = new DataCacheFactoryConfiguration();
				if ((int)SPServer.LocalServerRole == 3)
				{
					ULS.SendTraceTag(7905425u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					val.DataCacheServiceAccountType = (DataCacheServiceAccountType)0;
				}
				else
				{
					val.DataCacheServiceAccountType = (DataCacheServiceAccountType)1;
				}
				val.Servers = list;
				val.ChannelOpenTimeout = _settings.ChannelOpenTimeOut;
				ULS.SendTraceTag(1951634u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient ChannelOpenTimeout '{0}'.", val.ChannelOpenTimeout);
				val.RequestTimeout = _settings.RequestTimeout;
				ULS.SendTraceTag(1951635u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient RequestTimeout '{0}'.", val.RequestTimeout);
				val.MaxConnectionsToServer = _settings.MaxConnectionsToServer;
				ULS.SendTraceTag(1951636u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient MaxConnectionsToServer '{0}'.", val.MaxConnectionsToServer);
				val.TransportProperties.ChannelInitializationTimeout = _settings.ChannelInitializationTimeout;
				val.TransportProperties.ConnectionBufferSize = _settings.ConnectionBufferSize;
				val.TransportProperties.MaxBufferPoolSize = _settings.MaxBufferPoolSize;
				val.TransportProperties.MaxBufferSize = _settings.MaxBufferSize;
				val.TransportProperties.MaxOutputDelay = _settings.MaxOutputDelay;
				val.TransportProperties.ReceiveTimeout = _settings.ReceiveTimeout;
				ULS.SendTraceTag(1951637u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheClient TransportProperties- ChannelInitializationTimeout '{0}', ConnectionBufferSize '{1}', \r\n                                MaxBufferPoolSize '{2}', MaxBufferSize '{3}', MaxOutputDelay '{4}',ReceiveTimeout '{5}'.", val.TransportProperties.ChannelInitializationTimeout, val.TransportProperties.ConnectionBufferSize, val.TransportProperties.MaxBufferPoolSize, val.TransportProperties.MaxBufferSize, val.TransportProperties.MaxOutputDelay, val.TransportProperties.ReceiveTimeout);
				ULS.SendTraceTag(7905426u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "IsDataCacheSecurityEnabled '{0}'.", sPDistributedCacheClusterInfo.IsDataCacheSecurityEnabled);
				string text = Path.Combine(Path.GetTempPath(), $"CacheConfig_{Guid.NewGuid():N}.xml");
				DataCacheSecurityMode val2 = (DataCacheSecurityMode)1;
				DataCacheProtectionLevel val3 = (DataCacheProtectionLevel)2;
				try
				{
					SPVelocityPowerShellWrapper.ExportCacheClusterConfig(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, text);
					XElement xElement = XElement.Load(text);
					IEnumerable<string> source = from x in xElement.Descendants("securityProperties")
						select (string)x.Attribute("mode");
					IEnumerable<string> source2 = from x in xElement.Descendants("securityProperties")
						select (string)x.Attribute("protectionLevel");
					if (string.Compare(source.FirstOrDefault(), "None", ignoreCase: true) == 0)
					{
						val2 = (DataCacheSecurityMode)0;
					}
					if (string.Compare(source2.FirstOrDefault(), "Sign", ignoreCase: true) == 0)
					{
						val3 = (DataCacheProtectionLevel)1;
					}
					else if (string.Compare(source2.FirstOrDefault(), "None", ignoreCase: true) == 0)
					{
						val3 = (DataCacheProtectionLevel)0;
					}
					DataCacheSecurity securityProperties = new DataCacheSecurity(val2, val3);
					val.SecurityProperties = securityProperties;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(509736593u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Exception in getting cache cluster security config - Exception '{0}'.", ex.ToString());
				}
				finally
				{
					if (text != null)
					{
						File.Delete(text);
					}
				}
				val.LocalCacheProperties = new DataCacheLocalCacheProperties();
				val.NotificationProperties = new DataCacheNotificationProperties(10000L, TimeSpan.FromSeconds(5.0));
				_dcf = new DataCacheFactory(val);
				_dc = _dcf.GetCache(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					((object)_containerType).ToString(),
					((SPPersistedObject)SPFarm.Local).Id.ToString()
				}));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1951638u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected Exception in SPDistributedCachePointerWrapper::InitializeDataCacheFactory for usage '{0}' - Exception '{1}'.", _containerType, ex2.ToString());
			throw;
		}
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			_dcf.Dispose();
			_dcf = null;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
