using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032EC RID: 13036
	[TargetSchemaVersion("16.0.7.3")]
	internal class UpdateClusterConfigurationInSPDistributedCache : SPServerAction
	{
		// Token: 0x17009E85 RID: 40581
		// (get) Token: 0x0601EAEC RID: 125676 RVA: 0x00A8B0C7 File Offset: 0x00A892C7
		public override string Description
		{
			get
			{
				return "Change cluster SecurityMode and ProtectionLevel of DistributedCache service";
			}
		}

		// Token: 0x0601EAED RID: 125677 RVA: 0x00A8B0FC File Offset: 0x00A892FC
		public override void Upgrade()
		{
			SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
			string text = Path.Combine(Path.GetTempPath(), string.Format("CacheConfig_{0:N}.xml", Guid.NewGuid()));
			try
			{
				SPServer localOrThrow = SPServer.LocalOrThrow;
				if (localOrThrow.Role != SPServerRole.DistributedCache && localOrThrow.Role != SPServerRole.WebFrontEndWithDistributedCache && localOrThrow.Role != SPServerRole.SingleServer && localOrThrow.Role != SPServerRole.SingleServerFarm && localOrThrow.Role != SPServerRole.Custom)
				{
					base.Log.InfoTag(509162574U, "DistributedCache service doesn't exist on local server");
				}
				else
				{
					SPDistributedCacheClusterConfigHelper.UpdateRemoteAccessRegistryKeyPermission();
					SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
					if (local == null)
					{
						base.Log.ErrorTag(509162573U, "SPDistributedCacheClusterInfoManager is null");
						throw new InvalidOperationException("SPDistributedCacheClusterInfoManager is null.");
					}
					SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
					if (spdistributedCacheClusterInfo == null)
					{
						base.Log.ErrorTag(509162572U, "SPDistributedCacheClusterInfo is null");
						throw new InvalidOperationException("SPDistributedCacheClusterInfo is null");
					}
					SPVelocityPowerShellWrapper.ExportCacheClusterConfig(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, text);
					XElement xelement = XElement.Load(text);
					IEnumerable<string> enumerable = from x in xelement.Descendants("securityProperties")
						select (string)x.Attribute("mode");
					IEnumerable<string> enumerable2 = from x in xelement.Descendants("securityProperties")
						select (string)x.Attribute("protectionLevel");
					if (string.IsNullOrEmpty(enumerable.FirstOrDefault<string>()) && string.IsNullOrEmpty(enumerable2.FirstOrDefault<string>()))
					{
						base.Log.InfoTag(509162571U, "Security mode and protectionLevel are correct already");
					}
					else
					{
						SPVelocityPowerShellWrapper.StopCacheCluster(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
						SPVelocityPowerShellWrapper.SetCacheClusterSecurity(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString, "Transport", "EncryptAndSign");
						SPVelocityPowerShellWrapper.StartCacheCluster(spdistributedCacheClusterInfo.CacheConfigStorageLocation.Provider, spdistributedCacheClusterInfo.CacheConfigStorageLocation.ConnectionString);
					}
				}
			}
			catch (CmdletInvocationException)
			{
				base.Log.WarningTag(507912833U, "The service can't be started, either because it is disabled or because it has no enabled devices associated with it.");
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(509162570U, "Failed updating SecurityMode and ProtectionLevel in cluster. [Exception={0}]", new object[] { ex.ToString() });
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
}
