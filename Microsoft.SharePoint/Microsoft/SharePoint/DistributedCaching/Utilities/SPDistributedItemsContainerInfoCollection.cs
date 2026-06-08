using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A48 RID: 6728
	internal sealed class SPDistributedItemsContainerInfoCollection
	{
		// Token: 0x1700534C RID: 21324
		// (get) Token: 0x06010DA3 RID: 69027 RVA: 0x006838BC File Offset: 0x00681ABC
		internal static IList<SPDistributedItemsContainerInfo> SPDistributedItemsContainers
		{
			get
			{
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = SPDistributedCacheClusterInfoManager.Local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				string text = SPFarm.Local.Id.ToString();
				List<SPDistributedItemsContainerInfo> list = new List<SPDistributedItemsContainerInfo>();
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedDefaultCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedDefaultCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedLogonTokenCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedLogonTokenCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedActivityFeedCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedActivityFeedCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedBouncerCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedBouncerCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedServerToAppServerAccessTokenCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedServerToAppServerAccessTokenCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedAccessCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.HAEnabled, SPDistributedCacheContainerType.DistributedAccessCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedFileLockThrottlerCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedFileLockThrottlerCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedSearchCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedSearchCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedSecurityTrimmingCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedSecurityTrimmingCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedActivityFeedLMTCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.NoEviction, SPDistributedCacheContainerType.DistributedActivityFeedLMTCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedViewStateCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedViewStateCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedSharedWithUserCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedSharedWithUserCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedUnifiedGroupsCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedUnifiedGroupsCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedResourceTallyCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedResourceTallyCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedHealthScoreCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedHealthScoreCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedStopgapCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedStopgapCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedEdgeHeaderCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedEdgeHeaderCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedUnifiedAuditCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedUnifiedAuditCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedFileStorePerformanceTraceCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedFileStorePerformanceTraceCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedDbLevelFailoverCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedDbLevelFailoverCache, spdistributedCacheClusterInfo));
				list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPDistributedCacheContainerType.DistributedUnifiedAppsCache.ToString(),
					text
				}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedUnifiedAppsCache, spdistributedCacheClusterInfo));
				if (!SPKillSwitch.IsActivated(new Guid("ea641181-63b3-4720-a176-26a9543c7d64"), "8/17/2017", "SPOAuthTokenDistributedCache"))
				{
					list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
					{
						SPDistributedCacheContainerType.DistributedSPOAuthTokenCache.ToString(),
						text
					}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedSPOAuthTokenCache, spdistributedCacheClusterInfo));
				}
				if (!SPKillSwitch.IsActivated(new Guid("232C57A1-63C0-4BB1-A75B-8C2439B52E42"), "10/06/2017", "SPCertificateValidatorCache"))
				{
					list.Add(new SPDistributedItemsContainerInfo(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
					{
						SPDistributedCacheContainerType.DistributedSPCertificateValidatorCache.ToString(),
						text
					}), SPDistributedItemsContainerAttributes.Default, SPDistributedCacheContainerType.DistributedSPCertificateValidatorCache, spdistributedCacheClusterInfo));
				}
				return list;
			}
		}
	}
}
