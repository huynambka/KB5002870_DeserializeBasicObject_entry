using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("33201818-9DFF-4168-99A4-6A2C40EC7387")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheService : SPWindowsService
{
	public override string TypeName => SPResource.GetString("DistributedCacheServiceTypeName");

	public override string Description => SPResource.GetString("DistributedCacheServiceDescription");

	public override string DisplayName => SPResource.GetString("DistributedCacheServiceDisplayName");

	internal SPDistributedCacheClusterInfoManager SPDistributedCacheClusterInfoManager => SPDistributedCacheClusterInfoManager.Local;

	public SPDistributedCacheService()
	{
	}

	public SPDistributedCacheService(string name, SPFarm farm)
		: base(name, farm)
	{
		SPProcessIdentity processIdentity = base.ProcessIdentity;
		SPProcessIdentity processIdentity2 = farm.TimerService.ProcessIdentity;
		processIdentity.ManagedAccount = processIdentity2.ManagedAccount;
		processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
		AutoProvision = true;
	}

	internal void SetInitialServiceCredentials()
	{
		SPProcessIdentity processIdentity = base.ProcessIdentity;
		SPProcessIdentity processIdentity2 = SPFarm.Local.TimerService.ProcessIdentity;
		processIdentity.ManagedAccount = processIdentity2.ManagedAccount;
		processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
		processIdentity.Update();
		processIdentity.Deploy();
	}

	public override void Provision()
	{
		Status = SPObjectStatus.Online;
		Update();
	}

	internal void EnsureSPDistributedCacheClusterInfoInConfigDB()
	{
		try
		{
			ULS.SendTraceTag(1442117u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering SPDistributedCacheService::EnsureSPDistributedCacheClusterInfoInConfigDB.");
			string databaseConnectionString = base.ConfigurationDatabase.DatabaseConnectionString;
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (!(sPDistributedCacheClusterInfo != null))
			{
				local.EnsureSPDistributedCacheClusterInfoInConfigDB(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName, databaseConnectionString, "SPDistributedCacheClusterProvider");
				ULS.SendTraceTag(1442118u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed SPDistributedCacheService::EnsureSPDistributedCacheClusterInfoInConfigDB.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442119u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheService::EnsureSPDistributedCacheClusterInfoInConfigDB. Exception '{0}'", ex.ToString());
			throw;
		}
	}

	internal void EnsureSPDistributedCacheHost(int cacheSizeInMB = 0)
	{
		RunWithConcurrencyRetries(delegate
		{
			try
			{
				ULS.SendTraceTag(262986u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering SPDistributedCacheService::EnsureSPDistributedCacheCluster.");
				SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				if (sPDistributedCacheClusterInfo != null)
				{
					bool flag = local.IsSPDistributedCacheClusterInitialized(sPDistributedCacheClusterInfo.CacheConfigStorageLocation);
					if (!flag)
					{
						sPDistributedCacheClusterInfo.InitializeCluster();
					}
					SPDistributedCacheClusterConfigHelper.UpdateCacheHostAllowedVersions(sPDistributedCacheClusterInfo.CacheConfigStorageLocation);
					if (!flag)
					{
						sPDistributedCacheClusterInfo.EnsureSPDistributedCacheHost(SPServer.Local.Name.ToUpperInvariant(), bNewCluster: true, base.ProcessIdentity.Username);
					}
					else
					{
						sPDistributedCacheClusterInfo.EnsureSPDistributedCacheHost(SPServer.Local.Name.ToUpperInvariant(), bNewCluster: false, base.ProcessIdentity.Username, cacheSizeInMB);
					}
				}
				ULS.SendTraceTag(262988u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "successfully executed SPDistributedCacheService::EnsureSPDistributedCacheCluster.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(262989u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in SPDistributedCacheService::EnsureSPDistributedCacheCluster. Exception '{0}'", ex.ToString());
				throw;
			}
		});
	}

	protected internal override void OnPasswordChange(SPManagedAccount.EventType eventType)
	{
		try
		{
			ULS.SendTraceTag(1442120u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering OnPasswordChange.");
			SPServer local = SPServer.Local;
			SPDistributedCacheServiceInstance value = local.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>();
			if (value == null)
			{
				ULS.SendTraceTag(8978447u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Skipping OnPasswordChange. SPDistributedCacheServiceInstance is not provisioned on '{0}'.", local.Name.ToUpperInvariant());
			}
			else
			{
				SPDistributedCacheClusterInfoManager local2 = SPDistributedCacheClusterInfoManager.Local;
				SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local2.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
				if (sPDistributedCacheHostInfo == null)
				{
					ULS.SendTraceTag(1442121u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in OnPasswordChange. cacheHostInfo is null for host '{0}'.", SPServer.Local.Name.ToUpperInvariant());
					throw new InvalidOperationException("cacheHostInfo is null");
				}
				bool flag = true;
				if (value.Status == SPObjectStatus.Disabled || value.Status == SPObjectStatus.Offline)
				{
					flag = false;
				}
				value.Stop();
				sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.DOWN;
				sPDistributedCacheHostInfo.Update();
				base.ProcessIdentity.Provision();
				if (flag)
				{
					local2 = SPDistributedCacheClusterInfoManager.Local;
					sPDistributedCacheClusterInfo = local2.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
					sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
					value.Start();
					sPDistributedCacheHostInfo.CacheHostStatus = SPDistributedCacheHostStatus.UP;
					sPDistributedCacheHostInfo.Update();
					ULS.SendTraceTag(1442122u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting OnPasswordChange.");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442123u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in OnPasswordChange. Exception '{0}'", ex.ToString());
			throw;
		}
		base.OnPasswordChange(eventType);
	}

	public override void UpdateCredentials(string formerUsername)
	{
		if (!string.IsNullOrEmpty(formerUsername) && !SPUtility.StsCompareStrings(formerUsername, base.ProcessIdentity.Username))
		{
			base.UpdateCredentials(formerUsername);
		}
	}

	internal override void ProvisionCredentials()
	{
		try
		{
			ULS.SendTraceTag(1442124u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Entering ProvisionCredentials.");
			SPServer local = SPServer.Local;
			SPDistributedCacheServiceInstance value = local.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>();
			if (value == null)
			{
				ULS.SendTraceTag(8978448u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Skipping ProvisionCredentials. SPDistributedCacheServiceInstance is not provisioned on '{0}'.", local.Name.ToUpperInvariant());
				return;
			}
			string username = base.ProcessIdentity.Username;
			SPDistributedCacheClusterConfigHelper.HandleDistributedCacheHostStop(SPServer.Local.Name.ToUpperInvariant());
			SPDistributedCacheClusterInfoManager local2 = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local2.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
			if (sPDistributedCacheHostInfo == null)
			{
				ULS.SendTraceTag(1442125u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in ProvisionCredentials. cacheHostInfo is null for host '{0}'.", SPServer.Local.Name.ToUpperInvariant());
				throw new InvalidOperationException("cacheHostInfo is null");
			}
			base.ProcessIdentity.Provision();
			SPVelocityPowerShellWrapper.UnregisterCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.HostName);
			SPVelocityPowerShellWrapper.RemoveCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
			sPDistributedCacheHostInfo.ServiceAccount = username;
			SPVelocityPowerShellWrapper.RegisterCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, sPDistributedCacheHostInfo.ServiceAccount, sPDistributedCacheHostInfo.CachePort, sPDistributedCacheHostInfo.ClusterPort, sPDistributedCacheHostInfo.ArbitrationPort, sPDistributedCacheHostInfo.ReplicationPort, sPDistributedCacheHostInfo.HostName, sPDistributedCacheHostInfo.CacheSizeInMB);
			SPVelocityPowerShellWrapper.AddCacheHost(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, username);
			local2.Update();
			SPDistributedCacheClusterConfigHelper.HandleDistributedCacheHostStart(SPServer.Local.Name.ToUpperInvariant(), bAccountChange: true);
			ULS.SendTraceTag(1442126u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Exiting ProvisionCredentials.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442127u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in ProvisionCredentials. Exception '{0}'", ex.ToString());
			throw;
		}
	}
}
