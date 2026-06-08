using System;
using System.Collections;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FAE RID: 8110
	internal static class SPServiceApplicationProxyUtilities
	{
		// Token: 0x06014014 RID: 81940 RVA: 0x007BE74C File Offset: 0x007BC94C
		internal static SPPartitionOptions GetPartitionOptions(SPServiceApplicationProxy applicationProxy)
		{
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			SPPartitionOptions sppartitionOptions = SPPartitionOptions.UnPartitioned;
			Hashtable properties = applicationProxy.Properties;
			if (properties != null)
			{
				if (!properties.ContainsKey("Microsoft.SharePoint.Utilities.SPPartitionOptions"))
				{
					throw new SPException(SPResource.GetString("UnableToGetPartitionOptions", new object[0]));
				}
				sppartitionOptions = (SPPartitionOptions)properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"];
			}
			return sppartitionOptions;
		}

		// Token: 0x06014015 RID: 81941 RVA: 0x007BE7B0 File Offset: 0x007BC9B0
		internal static void SetPartitionOptions(SPServiceApplicationProxy applicationProxy, SPPartitionOptions partitionOptions)
		{
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			Hashtable properties = applicationProxy.Properties;
			if (properties == null)
			{
				throw new SPException(SPResource.GetString("UnableToStorePartitionOptions", new object[0]));
			}
			if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription)
			{
				throw new NotSupportedException("PartitionMode");
			}
			properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"] = partitionOptions;
		}

		// Token: 0x06014016 RID: 81942 RVA: 0x007BE814 File Offset: 0x007BCA14
		internal static Guid GetRawPartitionId(SPServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
		{
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions(applicationProxy);
			return SPServiceApplicationUtilities.GetRawPartitionId(partitionOptions, siteSubscriptionId);
		}

		// Token: 0x0400D1A3 RID: 53667
		private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";
	}
}
