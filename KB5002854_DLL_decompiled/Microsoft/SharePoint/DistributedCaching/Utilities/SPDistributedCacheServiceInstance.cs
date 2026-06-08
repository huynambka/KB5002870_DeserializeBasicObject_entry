using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.ApplicationServer.Caching.Configuration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("30EFB1A4-9647-48FE-B47F-FA74ECF48B05")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheServiceInstance : SPWindowsServiceInstance
{
	[Persisted]
	private string m_HostName;

	[Persisted]
	private uint _previousTotalEvictedObjects;

	internal string HostName => m_HostName;

	public override string TypeName => SPResource.GetString("DistributedCacheServiceInstanceTypeName");

	public override string DisplayName => SPResource.GetString("DistributedCacheServiceInstanceDisplayName");

	public override string Description => SPResource.GetString("DistributedCacheServiceInstanceDescription");

	internal uint PreviousTotalEvictedObjects
	{
		get
		{
			return _previousTotalEvictedObjects;
		}
		set
		{
			_previousTotalEvictedObjects = value;
		}
	}

	public SPDistributedCacheServiceInstance()
	{
	}

	public SPDistributedCacheServiceInstance(string hostName, string name, SPServer server, SPDistributedCacheService service)
		: base(name, server, service)
	{
		m_HostName = hostName;
	}

	private bool ShouldStopSPDistributedCacheService(SPDistributedCacheClusterInfo cacheClusterInfo)
	{
		SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation = cacheClusterInfo.CacheConfigStorageLocation;
		int countOfRunningCacheHosts = SPVelocityPowerShellWrapper.GetCountOfRunningCacheHosts(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
		if (cacheClusterInfo.HAEnabled)
		{
			if (countOfRunningCacheHosts > 3)
			{
				return true;
			}
			return false;
		}
		if (countOfRunningCacheHosts > 1)
		{
			return true;
		}
		return false;
	}

	internal void EnsureCacheHost(int cacheSizeInMB = 0)
	{
		SPDistributedCacheService sPDistributedCacheService = (SPDistributedCacheService)base.Service;
		if (sPDistributedCacheService != null)
		{
			sPDistributedCacheService.EnsureSPDistributedCacheHost(cacheSizeInMB);
		}
		else
		{
			ULS.SendTraceTag(263000u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::EnsureCacheHost. SPDistributedCacheService is null");
		}
	}

	internal void RemoveSPDistributedCacheHost(bool bForce)
	{
		ULS.SendTraceTag(528738u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Removing sharepoint distributed cache host instance '{0}'.", m_HostName);
		try
		{
			SPDistributedCacheService sPDistributedCacheService = (SPDistributedCacheService)base.Service;
			SPDistributedCacheClusterInfoManager sPDistributedCacheClusterInfoManager = sPDistributedCacheService.SPDistributedCacheClusterInfoManager;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = sPDistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (sPDistributedCacheClusterInfo != null)
			{
				bool bRemoveLocalServer = false;
				if (string.Equals(SPServer.Local.Name, m_HostName, StringComparison.OrdinalIgnoreCase))
				{
					bRemoveLocalServer = true;
				}
				sPDistributedCacheClusterInfo.RemoveSPDistributedCacheHost(m_HostName, bForce, bRemoveLocalServer);
				ULS.SendTraceTag(528739u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully Removed sharepoint distributed cache host instance'{0}'.", m_HostName);
			}
			else
			{
				ULS.SendTraceTag(528768u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while removing a sharepoint distributed cache host instance. cacheClusterInfo is Null");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(528769u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while removing a sharepoint distributed cache host instance '{0}' , Exception '{1}'", m_HostName, ex.ToString());
		}
	}

	internal void SetCredentials()
	{
		(base.Service as SPWindowsService).ProcessIdentity.Provision();
	}

	internal static bool ShouldRegisterAsDistributedCacheHost(bool skipRegisterAsDistributedCacheHost, SPServerRole? serverRole)
	{
		if (SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			if (serverRole == SPServerRole.DistributedCache || serverRole == SPServerRole.SingleServerFarm || serverRole == SPServerRole.WebFrontEndWithDistributedCache)
			{
				return true;
			}
			if (serverRole == SPServerRole.Custom || !serverRole.HasValue)
			{
				return !skipRegisterAsDistributedCacheHost;
			}
			return false;
		}
		return !skipRegisterAsDistributedCacheHost;
	}

	internal static void ChangeClusterSize(string provider, string connectionString)
	{
		try
		{
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfoCollection cacheHostsInfoCollection = sPDistributedCacheClusterInfo.CacheHostsInfoCollection;
			Collection<ClusterInfo> cacheClusterInfo = SPVelocityPowerShellWrapper.GetCacheClusterInfo(provider, connectionString);
			ClusterInfo val = cacheClusterInfo[0];
			string text = null;
			string text2 = null;
			if (cacheHostsInfoCollection.Count >= 1 && cacheHostsInfoCollection.Count <= 5 && !val.Size.Equals("small", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "small";
				text2 = "32";
			}
			else if (cacheHostsInfoCollection.Count >= 6 && cacheHostsInfoCollection.Count <= 15 && !val.Size.Equals("medium", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "medium";
				text2 = "256";
			}
			else
			{
				if (cacheHostsInfoCollection.Count < 16 || val.Size.Equals("large", StringComparison.InvariantCultureIgnoreCase))
				{
					return;
				}
				text = "large";
				text2 = "1024";
			}
			sPDistributedCacheClusterInfo.ClusterSize = text;
			sPDistributedCacheClusterInfo.Update(ensure: true);
			local.UpdateSPDistributedCacheClusterInfo(sPDistributedCacheClusterInfo);
			string text3 = Path.GetTempPath() + "cluster_config";
			SPVelocityPowerShellWrapper.StopCacheCluster(provider, connectionString);
			SPVelocityPowerShellWrapper.ExportCacheClusterConfig(provider, connectionString, text3);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text3);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/configuration/dataCache");
			xmlNode.Attributes["size"].Value = text;
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/configuration/dataCache/caches");
			xmlNode2.Attributes["partitionCount"].Value = text2;
			xmlDocument.Save(text3);
			SPVelocityPowerShellWrapper.ImportCacheClusterConfig(provider, connectionString, text3);
			SPVelocityPowerShellWrapper.StartCacheCluster(provider, connectionString);
			File.Delete(text3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(539333145u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::ChangeClusterSize, Exception '{0}'", ex.ToString());
			throw;
		}
	}

	public override void Provision()
	{
		try
		{
			ULS.SendTraceTag(263001u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Start Provisioning SPDistributedCacheServiceInstance...");
			SPDistributedCacheClusterConfigHelper.TryEnablingBackgroundGC();
			SPDistributedCacheService sPDistributedCacheService = (SPDistributedCacheService)base.Service;
			if (sPDistributedCacheService == null)
			{
				ULS.SendTraceTag(262991u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::Provision. SPDistributedCacheService is null.");
			}
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(m_HostName);
			if (sPDistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(1442128u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::Provision. cacheHostInfo is null for host '{0}'.", m_HostName);
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			ChangeClusterSize(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
			if (sPDistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
			{
				return;
			}
			if (!SPKernel32.TotalAvailablePhysicalMemory(out var availableRam))
			{
				ULS.SendTraceTag(1442129u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::Provision() ,The system doesn't have enough available memory");
			}
			else
			{
				SPWindowsServiceInstance.Enable(SPConstants.CacheServiceName, autoStart: true);
				availableRam /= 1048576;
				if (availableRam <= sPDistributedCacheHostInfo.CacheSizeInMB + 100)
				{
					ULS.SendTraceTag(1442130u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::Provision() Available memory is '{0}' MB, needed memory'{1}' MB", availableRam, sPDistributedCacheHostInfo.CacheSizeInMB + 100);
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "A failure occurred SPDistributedCacheServiceInstance::Provision() Available memory is '{0}' MB, needed memory'{1}' MB", new object[2]
					{
						availableRam,
						sPDistributedCacheHostInfo.CacheSizeInMB + 100
					}));
				}
				base.Provision();
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
				sPDistributedCacheHostInfo.Update();
			}
			ULS.SendTraceTag(263002u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "End Provisioning SPDistributedCacheServiceInstance...");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1094981u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::Provision() , Exception '{0}'", ex.ToString());
			throw;
		}
	}

	public override void Unprovision()
	{
		try
		{
			ULS.SendTraceTag(263003u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Start UnProvisioning SPDistributedCacheServiceInstance...");
			UnProvisionInternal(isGraceFulShutDown: false);
			ULS.SendTraceTag(263004u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "End UnProvisioning SPDistributedCacheServiceInstance...");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1094982u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::UnProvision() , Exception '{0}'", ex.ToString());
			throw;
		}
	}

	internal void UnProvisionInternal(bool isGraceFulShutDown)
	{
		try
		{
			ULS.SendTraceTag(2376594u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Start SPDistributedCacheServiceInstance UnprovisionInternal... isGraceFulShutDown '{0}'", isGraceFulShutDown);
			SPDistributedCacheService sPDistributedCacheService = (SPDistributedCacheService)base.Service;
			if (sPDistributedCacheService == null)
			{
				ULS.SendTraceTag(2376595u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::UnprovisionInternal. SPDistributedCacheService is null.");
				throw new InvalidOperationException("SPDistributedCacheService is null");
			}
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(m_HostName);
			if (sPDistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(2376596u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::UnprovisionInternal. cacheHostInfo is null for host '{0}'.", m_HostName);
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			ChangeClusterSize(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
			if (sPDistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.DOWN)
			{
				return;
			}
			if (isGraceFulShutDown)
			{
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					throw new SPException("This operation requires machine Administrator permissions on the server.");
				}
				SPVelocityPowerShellWrapper.StopCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CachePort);
				ULS.SendTraceTag(2376597u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCacheServiceInstance::UnprovisionInternal() is doing Graceful shutdown.");
			}
			else
			{
				Stop();
				ULS.SendTraceTag(2376598u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCacheServiceInstance::UnprovisionInternal() is doing NON Graceful shutdown...");
			}
			base.Unprovision();
			sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
			sPDistributedCacheHostInfo.Update();
			ULS.SendTraceTag(2376599u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "End SPDistributedCacheServiceInstance::UnprovisionInternal()... isGraceFulShutDown '{0}'", isGraceFulShutDown);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2376600u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::UnprovisionInternal()... isGraceFulShutDown '{0}' , isGraceFulShutDown, Exception '{1}'", isGraceFulShutDown, ex.ToString());
			throw;
		}
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole)
		{
			return SPServerRole.DistributedCache == serverRole;
		}
		return true;
	}

	public override bool IsReadyForRoleConversion(SPServerRole newRole, out IEnumerable<string> errorMessages)
	{
		errorMessages = new List<string>();
		SPDistributedCacheService value = SPFarm.Local.Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
		string text = "Remove-SPDistributedCacheServiceInstance";
		string text2 = "Add-SPDistributedCacheServiceInstance -Role " + newRole;
		if (!value.AutoProvision || !ShouldProvisionInternal(newRole))
		{
			List<string> list = new List<string>();
			list.Add(SPResource.GetString("ServerRoleConversion_DCServiceInstanceNotRemoved", text));
			errorMessages = list;
			return false;
		}
		if (value.AutoProvision && ShouldProvisionInternal(newRole) && !HasValidCacheSize(newRole))
		{
			List<string> list2 = new List<string>();
			string item = SPResource.GetString("ServerRoleConversion_DCServiceInstanceReConfigure", text, text2, "https://go.microsoft.com/fwlink/?LinkId=824051");
			list2.Add(item);
			errorMessages = list2;
			return false;
		}
		return true;
	}

	internal bool HasValidCacheSize(SPServerRole newRole)
	{
		try
		{
			if (newRole != SPServerRole.DistributedCache && newRole != SPServerRole.WebFrontEndWithDistributedCache && newRole != SPServerRole.SingleServerFarm)
			{
				return true;
			}
			double num = 5.0;
			double num2 = 40.0;
			SPDistributedCacheService sPDistributedCacheService = (SPDistributedCacheService)base.Service;
			if (sPDistributedCacheService == null)
			{
				return false;
			}
			SPDistributedCacheClusterInfoManager sPDistributedCacheClusterInfoManager = sPDistributedCacheService.SPDistributedCacheClusterInfoManager;
			if (sPDistributedCacheClusterInfoManager == null)
			{
				return false;
			}
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = sPDistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (sPDistributedCacheClusterInfo == null)
			{
				return false;
			}
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(m_HostName);
			if (sPDistributedCacheHostInfo == null)
			{
				return false;
			}
			uint cacheSizeInMB = sPDistributedCacheHostInfo.CacheSizeInMB;
			ulong totalPhysicalMemoryInBytes = sPDistributedCacheHostInfo.TotalPhysicalMemoryInBytes;
			double num3 = 0.0;
			if (cacheSizeInMB == 0 || totalPhysicalMemoryInBytes == 0)
			{
				return false;
			}
			num3 = (double)cacheSizeInMB / ((double)totalPhysicalMemoryInBytes / 1048576.0) * 100.0;
			if (newRole == SPServerRole.DistributedCache && num3 >= num2 - 1.0 && num3 <= num2 + 1.0)
			{
				return true;
			}
			if (newRole != SPServerRole.DistributedCache && num3 >= num - 1.0 && num3 <= num + 1.0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19804555u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::HasValidCacheSize() , Exception '{0}'", ex.ToString());
			throw;
		}
	}
}
