using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.3")]
internal class UpdateClusterConfigurationInSPDistributedCache : SPServerAction
{
	public override string Description => "Change cluster SecurityMode and ProtectionLevel of DistributedCache service";

	public override void Upgrade()
	{
		SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
		string text = Path.Combine(Path.GetTempPath(), $"CacheConfig_{Guid.NewGuid():N}.xml");
		try
		{
			SPServer localOrThrow = SPServer.LocalOrThrow;
			if (localOrThrow.Role != SPServerRole.DistributedCache && localOrThrow.Role != SPServerRole.WebFrontEndWithDistributedCache && localOrThrow.Role != SPServerRole.SingleServer && localOrThrow.Role != SPServerRole.SingleServerFarm && localOrThrow.Role != SPServerRole.Custom)
			{
				base.Log.InfoTag(509162574u, "DistributedCache service doesn't exist on local server");
				return;
			}
			SPDistributedCacheClusterConfigHelper.UpdateRemoteAccessRegistryKeyPermission();
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			if (local == null)
			{
				base.Log.ErrorTag(509162573u, "SPDistributedCacheClusterInfoManager is null");
				throw new InvalidOperationException("SPDistributedCacheClusterInfoManager is null.");
			}
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (sPDistributedCacheClusterInfo == null)
			{
				base.Log.ErrorTag(509162572u, "SPDistributedCacheClusterInfo is null");
				throw new InvalidOperationException("SPDistributedCacheClusterInfo is null");
			}
			SPVelocityPowerShellWrapper.ExportCacheClusterConfig(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, text);
			XElement xElement = XElement.Load(text);
			IEnumerable<string> source = from x in xElement.Descendants("securityProperties")
				select (string)x.Attribute("mode");
			IEnumerable<string> source2 = from x in xElement.Descendants("securityProperties")
				select (string)x.Attribute("protectionLevel");
			if (string.IsNullOrEmpty(source.FirstOrDefault()) && string.IsNullOrEmpty(source2.FirstOrDefault()))
			{
				base.Log.InfoTag(509162571u, "Security mode and protectionLevel are correct already");
				return;
			}
			SPVelocityPowerShellWrapper.StopCacheCluster(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
			SPVelocityPowerShellWrapper.SetCacheClusterSecurity(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, "Transport", "EncryptAndSign");
			SPVelocityPowerShellWrapper.StartCacheCluster(sPDistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, sPDistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
		}
		catch (CmdletInvocationException)
		{
			base.Log.WarningTag(507912833u, "The service can't be started, either because it is disabled or because it has no enabled devices associated with it.");
		}
		catch (Exception ex2)
		{
			base.Log.ErrorTag(509162570u, "Failed updating SecurityMode and ProtectionLevel in cluster. [Exception={0}]", ex2.ToString());
		}
		finally
		{
			if (text != null)
			{
				File.Delete(text);
			}
		}
	}
}
