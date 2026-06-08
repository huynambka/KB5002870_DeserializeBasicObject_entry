using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A53 RID: 6739
	[Guid("33201818-9DFF-4168-99A4-6A2C40EC7387")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheService : SPWindowsService
	{
		// Token: 0x06010E53 RID: 69203 RVA: 0x0068B0D8 File Offset: 0x006892D8
		public SPDistributedCacheService()
		{
		}

		// Token: 0x06010E54 RID: 69204 RVA: 0x0068B0E0 File Offset: 0x006892E0
		public SPDistributedCacheService(string name, SPFarm farm)
			: base(name, farm)
		{
			SPProcessIdentity processIdentity = base.ProcessIdentity;
			SPProcessIdentity processIdentity2 = farm.TimerService.ProcessIdentity;
			processIdentity.ManagedAccount = processIdentity2.ManagedAccount;
			processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
			this.AutoProvision = true;
		}

		// Token: 0x17005368 RID: 21352
		// (get) Token: 0x06010E55 RID: 69205 RVA: 0x0068B127 File Offset: 0x00689327
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("DistributedCacheServiceTypeName", new object[0]);
			}
		}

		// Token: 0x17005369 RID: 21353
		// (get) Token: 0x06010E56 RID: 69206 RVA: 0x0068B139 File Offset: 0x00689339
		public override string Description
		{
			get
			{
				return SPResource.GetString("DistributedCacheServiceDescription", new object[0]);
			}
		}

		// Token: 0x1700536A RID: 21354
		// (get) Token: 0x06010E57 RID: 69207 RVA: 0x0068B14B File Offset: 0x0068934B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("DistributedCacheServiceDisplayName", new object[0]);
			}
		}

		// Token: 0x1700536B RID: 21355
		// (get) Token: 0x06010E58 RID: 69208 RVA: 0x0068B15D File Offset: 0x0068935D
		internal SPDistributedCacheClusterInfoManager SPDistributedCacheClusterInfoManager
		{
			get
			{
				return SPDistributedCacheClusterInfoManager.Local;
			}
		}

		// Token: 0x06010E59 RID: 69209 RVA: 0x0068B164 File Offset: 0x00689364
		internal void SetInitialServiceCredentials()
		{
			SPProcessIdentity processIdentity = base.ProcessIdentity;
			SPProcessIdentity processIdentity2 = SPFarm.Local.TimerService.ProcessIdentity;
			processIdentity.ManagedAccount = processIdentity2.ManagedAccount;
			processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
			processIdentity.Update();
			processIdentity.Deploy();
		}

		// Token: 0x06010E5A RID: 69210 RVA: 0x0068B1AC File Offset: 0x006893AC
		public override void Provision()
		{
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x06010E5B RID: 69211 RVA: 0x0068B1BC File Offset: 0x006893BC
		internal void EnsureSPDistributedCacheClusterInfoInConfigDB()
		{
			try
			{
				ULS.SendTraceTag(1442117U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering SPDistributedCacheService::EnsureSPDistributedCacheClusterInfoInConfigDB.");
				string databaseConnectionString = base.ConfigurationDatabase.DatabaseConnectionString;
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				if (!(spdistributedCacheClusterInfo != null))
				{
					local.EnsureSPDistributedCacheClusterInfoInConfigDB(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName, databaseConnectionString, "SPDistributedCacheClusterProvider");
					ULS.SendTraceTag(1442118U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed SPDistributedCacheService::EnsureSPDistributedCacheClusterInfoInConfigDB.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442119U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheService::EnsureSPDistributedCacheClusterInfoInConfigDB. Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x06010E5C RID: 69212 RVA: 0x0068B38C File Offset: 0x0068958C
		internal void EnsureSPDistributedCacheHost(int cacheSizeInMB = 0)
		{
			base.RunWithConcurrencyRetries(delegate
			{
				try
				{
					ULS.SendTraceTag(262986U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering SPDistributedCacheService::EnsureSPDistributedCacheCluster.");
					SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
					SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
					SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
					if (spdistributedCacheClusterInfo != null)
					{
						bool flag = local.IsSPDistributedCacheClusterInitialized(spdistributedCacheClusterInfo.CacheConfigStorageLocation);
						if (!flag)
						{
							spdistributedCacheClusterInfo.InitializeCluster();
						}
						SPDistributedCacheClusterConfigHelper.UpdateCacheHostAllowedVersions(spdistributedCacheClusterInfo.CacheConfigStorageLocation);
						if (!flag)
						{
							spdistributedCacheClusterInfo.EnsureSPDistributedCacheHost(SPServer.Local.Name.ToUpperInvariant(), true, this.ProcessIdentity.Username, 0);
						}
						else
						{
							spdistributedCacheClusterInfo.EnsureSPDistributedCacheHost(SPServer.Local.Name.ToUpperInvariant(), false, this.ProcessIdentity.Username, cacheSizeInMB);
						}
					}
					ULS.SendTraceTag(262988U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "successfully executed SPDistributedCacheService::EnsureSPDistributedCacheCluster.");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(262989U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheService::EnsureSPDistributedCacheCluster. Exception '{0}'", new object[] { ex.ToString() });
					throw;
				}
			});
		}

		// Token: 0x06010E5D RID: 69213 RVA: 0x0068B3C0 File Offset: 0x006895C0
		protected internal override void OnPasswordChange(SPManagedAccount.EventType eventType)
		{
			try
			{
				ULS.SendTraceTag(1442120U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering OnPasswordChange.");
				SPServer local = SPServer.Local;
				SPDistributedCacheServiceInstance value = local.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>();
				if (value == null)
				{
					ULS.SendTraceTag(8978447U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Skipping OnPasswordChange. SPDistributedCacheServiceInstance is not provisioned on '{0}'.", new object[] { local.Name.ToUpperInvariant() });
				}
				else
				{
					SPDistributedCacheClusterInfoManager spdistributedCacheClusterInfoManager = SPDistributedCacheClusterInfoManager.Local;
					SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = spdistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
					SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
					if (spdistributedCacheHostInfo == null)
					{
						ULS.SendTraceTag(1442121U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in OnPasswordChange. cacheHostInfo is null for host '{0}'.", new object[] { SPServer.Local.Name.ToUpperInvariant() });
						throw new InvalidOperationException("cacheHostInfo is null");
					}
					bool flag = true;
					if (value.Status == SPObjectStatus.Disabled || value.Status == SPObjectStatus.Offline)
					{
						flag = false;
					}
					value.Stop();
					spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
					spdistributedCacheHostInfo.Update();
					base.ProcessIdentity.Provision();
					if (flag)
					{
						spdistributedCacheClusterInfoManager = SPDistributedCacheClusterInfoManager.Local;
						spdistributedCacheClusterInfo = spdistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
						spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
						value.Start();
						spdistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
						spdistributedCacheHostInfo.Update();
						ULS.SendTraceTag(1442122U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting OnPasswordChange.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442123U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in OnPasswordChange. Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
			base.OnPasswordChange(eventType);
		}

		// Token: 0x06010E5E RID: 69214 RVA: 0x0068B588 File Offset: 0x00689788
		public override void UpdateCredentials(string formerUsername)
		{
			if (string.IsNullOrEmpty(formerUsername) || SPUtility.StsCompareStrings(formerUsername, base.ProcessIdentity.Username))
			{
				return;
			}
			base.UpdateCredentials(formerUsername);
		}

		// Token: 0x06010E5F RID: 69215 RVA: 0x0068B5B0 File Offset: 0x006897B0
		internal override void ProvisionCredentials()
		{
			try
			{
				ULS.SendTraceTag(1442124U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering ProvisionCredentials.");
				SPServer local = SPServer.Local;
				SPDistributedCacheServiceInstance value = local.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>();
				if (value == null)
				{
					ULS.SendTraceTag(8978448U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Skipping ProvisionCredentials. SPDistributedCacheServiceInstance is not provisioned on '{0}'.", new object[] { local.Name.ToUpperInvariant() });
				}
				else
				{
					string username = base.ProcessIdentity.Username;
					SPDistributedCacheClusterConfigHelper.HandleDistributedCacheHostStop(SPServer.Local.Name.ToUpperInvariant());
					SPDistributedCacheClusterInfoManager local2 = SPDistributedCacheClusterInfoManager.Local;
					SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local2.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
					SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
					if (spdistributedCacheHostInfo == null)
					{
						ULS.SendTraceTag(1442125U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in ProvisionCredentials. cacheHostInfo is null for host '{0}'.", new object[] { SPServer.Local.Name.ToUpperInvariant() });
						throw new InvalidOperationException("cacheHostInfo is null");
					}
					base.ProcessIdentity.Provision();
					SPVelocityPowerShellWrapper.UnregisterCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.HostName);
					SPVelocityPowerShellWrapper.RemoveCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
					spdistributedCacheHostInfo.ServiceAccount = username;
					SPVelocityPowerShellWrapper.RegisterCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, spdistributedCacheHostInfo.ServiceAccount, spdistributedCacheHostInfo.CachePort, spdistributedCacheHostInfo.ClusterPort, spdistributedCacheHostInfo.ArbitrationPort, spdistributedCacheHostInfo.ReplicationPort, spdistributedCacheHostInfo.HostName, spdistributedCacheHostInfo.CacheSizeInMB);
					SPVelocityPowerShellWrapper.AddCacheHost(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, username);
					local2.Update();
					SPDistributedCacheClusterConfigHelper.HandleDistributedCacheHostStart(SPServer.Local.Name.ToUpperInvariant(), true);
					ULS.SendTraceTag(1442126U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting ProvisionCredentials.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442127U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in ProvisionCredentials. Exception '{0}'", new object[] { ex.ToString() });
				throw;
			}
		}
	}
}
