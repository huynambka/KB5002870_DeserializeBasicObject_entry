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

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A54 RID: 6740
	[Guid("30EFB1A4-9647-48FE-B47F-FA74ECF48B05")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x06010E60 RID: 69216 RVA: 0x0068B7F4 File Offset: 0x006899F4
		public SPDistributedCacheServiceInstance()
		{
		}

		// Token: 0x06010E61 RID: 69217 RVA: 0x0068B7FC File Offset: 0x006899FC
		public SPDistributedCacheServiceInstance(string hostName, string name, SPServer server, SPDistributedCacheService service)
			: base(name, server, service)
		{
			this.m_HostName = hostName;
		}

		// Token: 0x06010E62 RID: 69218 RVA: 0x0068B810 File Offset: 0x00689A10
		private bool ShouldStopSPDistributedCacheService(SPDistributedCacheClusterInfo cacheClusterInfo)
		{
			SPDistributedCacheClusterConfigStorageLocation cacheConfigStorageLocation = cacheClusterInfo.CacheConfigStorageLocation;
			int countOfRunningCacheHosts = SPVelocityPowerShellWrapper.GetCountOfRunningCacheHosts(cacheConfigStorageLocation.Provider, cacheConfigStorageLocation.ConnectionString);
			if (cacheClusterInfo.HAEnabled)
			{
				return countOfRunningCacheHosts > 3;
			}
			return countOfRunningCacheHosts > 1;
		}

		// Token: 0x06010E63 RID: 69219 RVA: 0x0068B850 File Offset: 0x00689A50
		internal void EnsureCacheHost(int cacheSizeInMB = 0)
		{
			SPDistributedCacheService spdistributedCacheService = (SPDistributedCacheService)base.Service;
			if (spdistributedCacheService != null)
			{
				spdistributedCacheService.EnsureSPDistributedCacheHost(cacheSizeInMB);
				return;
			}
			ULS.SendTraceTag(263000U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::EnsureCacheHost. SPDistributedCacheService is null");
		}

		// Token: 0x06010E64 RID: 69220 RVA: 0x0068B890 File Offset: 0x00689A90
		internal void RemoveSPDistributedCacheHost(bool bForce)
		{
			ULS.SendTraceTag(528738U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Removing sharepoint distributed cache host instance '{0}'.", new object[] { this.m_HostName });
			try
			{
				SPDistributedCacheService spdistributedCacheService = (SPDistributedCacheService)base.Service;
				SPDistributedCacheClusterInfoManager spdistributedCacheClusterInfoManager = spdistributedCacheService.SPDistributedCacheClusterInfoManager;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = spdistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				if (spdistributedCacheClusterInfo != null)
				{
					bool flag = false;
					if (string.Equals(SPServer.Local.Name, this.m_HostName, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
					spdistributedCacheClusterInfo.RemoveSPDistributedCacheHost(this.m_HostName, bForce, flag);
					ULS.SendTraceTag(528739U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully Removed sharepoint distributed cache host instance'{0}'.", new object[] { this.m_HostName });
				}
				else
				{
					ULS.SendTraceTag(528768U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while removing a sharepoint distributed cache host instance. cacheClusterInfo is Null");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(528769U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while removing a sharepoint distributed cache host instance '{0}' , Exception '{1}'", new object[]
				{
					this.m_HostName,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010E65 RID: 69221 RVA: 0x0068B9A8 File Offset: 0x00689BA8
		internal void SetCredentials()
		{
			(base.Service as SPWindowsService).ProcessIdentity.Provision();
		}

		// Token: 0x06010E66 RID: 69222 RVA: 0x0068B9C0 File Offset: 0x00689BC0
		internal static bool ShouldRegisterAsDistributedCacheHost(bool skipRegisterAsDistributedCacheHost, SPServerRole? serverRole)
		{
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				return serverRole == SPServerRole.DistributedCache || serverRole == SPServerRole.SingleServerFarm || serverRole == SPServerRole.WebFrontEndWithDistributedCache || ((serverRole == SPServerRole.Custom || serverRole == null) && !skipRegisterAsDistributedCacheHost);
			}
			return !skipRegisterAsDistributedCacheHost;
		}

		// Token: 0x06010E67 RID: 69223 RVA: 0x0068BA4C File Offset: 0x00689C4C
		internal static void ChangeClusterSize(string provider, string connectionString)
		{
			try
			{
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				SPDistributedCacheHostInfoCollection cacheHostsInfoCollection = spdistributedCacheClusterInfo.CacheHostsInfoCollection;
				Collection<ClusterInfo> cacheClusterInfo = SPVelocityPowerShellWrapper.GetCacheClusterInfo(provider, connectionString);
				ClusterInfo clusterInfo = cacheClusterInfo[0];
				string text;
				string text2;
				if (cacheHostsInfoCollection.Count >= 1 && cacheHostsInfoCollection.Count <= 5 && !clusterInfo.Size.Equals("small", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "small";
					text2 = "32";
				}
				else if (cacheHostsInfoCollection.Count >= 6 && cacheHostsInfoCollection.Count <= 15 && !clusterInfo.Size.Equals("medium", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "medium";
					text2 = "256";
				}
				else
				{
					if (cacheHostsInfoCollection.Count < 16 || clusterInfo.Size.Equals("large", StringComparison.InvariantCultureIgnoreCase))
					{
						return;
					}
					text = "large";
					text2 = "1024";
				}
				spdistributedCacheClusterInfo.ClusterSize = text;
				spdistributedCacheClusterInfo.Update(true);
				local.UpdateSPDistributedCacheClusterInfo(spdistributedCacheClusterInfo);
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
				ULS.SendTraceTag(539333145U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::ChangeClusterSize, Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E68 RID: 69224 RVA: 0x0068BC2C File Offset: 0x00689E2C
		public override void Provision()
		{
			try
			{
				ULS.SendTraceTag(263001U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Start Provisioning SPDistributedCacheServiceInstance...");
				SPDistributedCacheClusterConfigHelper.TryEnablingBackgroundGC();
				SPDistributedCacheService spdistributedCacheService = (SPDistributedCacheService)base.Service;
				if (spdistributedCacheService == null)
				{
					ULS.SendTraceTag(262991U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::Provision. SPDistributedCacheService is null.");
				}
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(this.m_HostName);
				if (spdistributedCacheHostInfo == null)
				{
					ULS.SendTraceTag(1442128U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::Provision. cacheHostInfo is null for host '{0}'.", new object[] { this.m_HostName });
					throw new InvalidOperationException("cacheHostInfo is null");
				}
				SPDistributedCacheServiceInstance.ChangeClusterSize(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
				if (spdistributedCacheHostInfo.CacheHostStatus != SPDistributedCacheHostStatus.UP)
				{
					ulong num;
					if (!SPKernel32.TotalAvailablePhysicalMemory(out num))
					{
						ULS.SendTraceTag(1442129U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::Provision() ,The system doesn't have enough available memory");
					}
					else
					{
						SPWindowsServiceInstance.Enable(SPConstants.CacheServiceName, true);
						num /= 1048576UL;
						if (num <= (ulong)(spdistributedCacheHostInfo.CacheSizeInMB + 100U))
						{
							ULS.SendTraceTag(1442130U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::Provision() Available memory is '{0}' MB, needed memory'{1}' MB", new object[]
							{
								num,
								spdistributedCacheHostInfo.CacheSizeInMB + 100U
							});
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "A failure occurred SPDistributedCacheServiceInstance::Provision() Available memory is '{0}' MB, needed memory'{1}' MB", new object[]
							{
								num,
								spdistributedCacheHostInfo.CacheSizeInMB + 100U
							}));
						}
						base.Provision();
						spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
						spdistributedCacheHostInfo.Update();
					}
					ULS.SendTraceTag(263002U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "End Provisioning SPDistributedCacheServiceInstance...");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1094981U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::Provision() , Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E69 RID: 69225 RVA: 0x0068BE40 File Offset: 0x0068A040
		public override void Unprovision()
		{
			try
			{
				ULS.SendTraceTag(263003U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Start UnProvisioning SPDistributedCacheServiceInstance...");
				this.UnProvisionInternal(false);
				ULS.SendTraceTag(263004U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "End UnProvisioning SPDistributedCacheServiceInstance...");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1094982U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::UnProvision() , Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E6A RID: 69226 RVA: 0x0068BEBC File Offset: 0x0068A0BC
		internal void UnProvisionInternal(bool isGraceFulShutDown)
		{
			try
			{
				ULS.SendTraceTag(2376594U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Start SPDistributedCacheServiceInstance UnprovisionInternal... isGraceFulShutDown '{0}'", new object[] { isGraceFulShutDown });
				SPDistributedCacheService spdistributedCacheService = (SPDistributedCacheService)base.Service;
				if (spdistributedCacheService == null)
				{
					ULS.SendTraceTag(2376595U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::UnprovisionInternal. SPDistributedCacheService is null.");
					throw new InvalidOperationException("SPDistributedCacheService is null");
				}
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(this.m_HostName);
				if (spdistributedCacheHostInfo == null)
				{
					ULS.SendTraceTag(2376596U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheServiceInstance::UnprovisionInternal. cacheHostInfo is null for host '{0}'.", new object[] { this.m_HostName });
					throw new InvalidOperationException("cacheHostInfo is null");
				}
				SPDistributedCacheServiceInstance.ChangeClusterSize(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
				if (spdistributedCacheHostInfo.CacheHostStatus != SPDistributedCacheHostStatus.DOWN)
				{
					if (isGraceFulShutDown)
					{
						if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
						{
							throw new SPException("This operation requires machine Administrator permissions on the server.");
						}
						SPVelocityPowerShellWrapper.StopCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CachePort);
						ULS.SendTraceTag(2376597U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCacheServiceInstance::UnprovisionInternal() is doing Graceful shutdown.");
					}
					else
					{
						base.Stop();
						ULS.SendTraceTag(2376598U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCacheServiceInstance::UnprovisionInternal() is doing NON Graceful shutdown...");
					}
					base.Unprovision();
					spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
					spdistributedCacheHostInfo.Update();
					ULS.SendTraceTag(2376599U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "End SPDistributedCacheServiceInstance::UnprovisionInternal()... isGraceFulShutDown '{0}'", new object[] { isGraceFulShutDown });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2376600U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::UnprovisionInternal()... isGraceFulShutDown '{0}' , isGraceFulShutDown, Exception '{1}'", new object[]
				{
					isGraceFulShutDown,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E6B RID: 69227 RVA: 0x0068C0B8 File Offset: 0x0068A2B8
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.DistributedCache == serverRole;
		}

		// Token: 0x1700536C RID: 21356
		// (get) Token: 0x06010E6C RID: 69228 RVA: 0x0068C0C4 File Offset: 0x0068A2C4
		internal string HostName
		{
			get
			{
				return this.m_HostName;
			}
		}

		// Token: 0x1700536D RID: 21357
		// (get) Token: 0x06010E6D RID: 69229 RVA: 0x0068C0CC File Offset: 0x0068A2CC
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("DistributedCacheServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x1700536E RID: 21358
		// (get) Token: 0x06010E6E RID: 69230 RVA: 0x0068C0DE File Offset: 0x0068A2DE
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("DistributedCacheServiceInstanceDisplayName", new object[0]);
			}
		}

		// Token: 0x1700536F RID: 21359
		// (get) Token: 0x06010E6F RID: 69231 RVA: 0x0068C0F0 File Offset: 0x0068A2F0
		public override string Description
		{
			get
			{
				return SPResource.GetString("DistributedCacheServiceInstanceDescription", new object[0]);
			}
		}

		// Token: 0x17005370 RID: 21360
		// (get) Token: 0x06010E70 RID: 69232 RVA: 0x0068C102 File Offset: 0x0068A302
		// (set) Token: 0x06010E71 RID: 69233 RVA: 0x0068C10A File Offset: 0x0068A30A
		internal uint PreviousTotalEvictedObjects
		{
			get
			{
				return this._previousTotalEvictedObjects;
			}
			set
			{
				this._previousTotalEvictedObjects = value;
			}
		}

		// Token: 0x06010E72 RID: 69234 RVA: 0x0068C114 File Offset: 0x0068A314
		public override bool IsReadyForRoleConversion(SPServerRole newRole, out IEnumerable<string> errorMessages)
		{
			errorMessages = new List<string>();
			SPDistributedCacheService value = SPFarm.Local.Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
			string text = "Remove-SPDistributedCacheServiceInstance";
			string text2 = "Add-SPDistributedCacheServiceInstance -Role " + newRole;
			if (!value.AutoProvision || !base.ShouldProvisionInternal(newRole))
			{
				errorMessages = new List<string> { SPResource.GetString("ServerRoleConversion_DCServiceInstanceNotRemoved", new object[] { text }) };
				return false;
			}
			if (value.AutoProvision && base.ShouldProvisionInternal(newRole) && !this.HasValidCacheSize(newRole))
			{
				List<string> list = new List<string>();
				string @string = SPResource.GetString("ServerRoleConversion_DCServiceInstanceReConfigure", new object[] { text, text2, "https://go.microsoft.com/fwlink/?LinkId=824051" });
				list.Add(@string);
				errorMessages = list;
				return false;
			}
			return true;
		}

		// Token: 0x06010E73 RID: 69235 RVA: 0x0068C1EC File Offset: 0x0068A3EC
		internal bool HasValidCacheSize(SPServerRole newRole)
		{
			bool flag;
			try
			{
				if (newRole != SPServerRole.DistributedCache && newRole != SPServerRole.WebFrontEndWithDistributedCache && newRole != SPServerRole.SingleServerFarm)
				{
					flag = true;
				}
				else
				{
					double num = 5.0;
					double num2 = 40.0;
					SPDistributedCacheService spdistributedCacheService = (SPDistributedCacheService)base.Service;
					if (spdistributedCacheService == null)
					{
						flag = false;
					}
					else
					{
						SPDistributedCacheClusterInfoManager spdistributedCacheClusterInfoManager = spdistributedCacheService.SPDistributedCacheClusterInfoManager;
						if (spdistributedCacheClusterInfoManager == null)
						{
							flag = false;
						}
						else
						{
							SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = spdistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
							if (spdistributedCacheClusterInfo == null)
							{
								flag = false;
							}
							else
							{
								SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(this.m_HostName);
								if (spdistributedCacheHostInfo == null)
								{
									flag = false;
								}
								else
								{
									uint cacheSizeInMB = spdistributedCacheHostInfo.CacheSizeInMB;
									ulong totalPhysicalMemoryInBytes = spdistributedCacheHostInfo.TotalPhysicalMemoryInBytes;
									if (cacheSizeInMB == 0U || totalPhysicalMemoryInBytes == 0UL)
									{
										flag = false;
									}
									else
									{
										double num3 = cacheSizeInMB / (totalPhysicalMemoryInBytes / 1048576.0) * 100.0;
										if (newRole == SPServerRole.DistributedCache && num3 >= num2 - 1.0 && num3 <= num2 + 1.0)
										{
											flag = true;
										}
										else if (newRole != SPServerRole.DistributedCache && num3 >= num - 1.0 && num3 <= num + 1.0)
										{
											flag = true;
										}
										else
										{
											flag = false;
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19804555U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred SPDistributedCacheServiceInstance::HasValidCacheSize() , Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
			return flag;
		}

		// Token: 0x0400AD64 RID: 44388
		[Persisted]
		private string m_HostName;

		// Token: 0x0400AD65 RID: 44389
		[Persisted]
		private uint _previousTotalEvictedObjects;
	}
}
