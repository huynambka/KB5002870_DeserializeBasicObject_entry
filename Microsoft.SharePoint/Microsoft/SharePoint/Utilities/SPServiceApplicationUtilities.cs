using System;
using System.Collections;
using System.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FAF RID: 8111
	internal static class SPServiceApplicationUtilities
	{
		// Token: 0x06014017 RID: 81943 RVA: 0x007BE844 File Offset: 0x007BCA44
		internal static SPPartitionOptions GetPartitionOptions(SPServiceApplication application)
		{
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			SPPartitionOptions sppartitionOptions = SPPartitionOptions.UnPartitioned;
			Hashtable properties = application.Properties;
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

		// Token: 0x06014018 RID: 81944 RVA: 0x007BE8A8 File Offset: 0x007BCAA8
		internal static void SetPartitionOptions(SPServiceApplication application, SPPartitionOptions partitionOptions)
		{
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			Hashtable properties = application.Properties;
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

		// Token: 0x06014019 RID: 81945 RVA: 0x007BE909 File Offset: 0x007BCB09
		internal static Guid ResolvePartitionId(SPServiceApplication serviceApplication, Guid rawPartitionId)
		{
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			SPServiceApplicationUtilities.DemandPartitionAccess(serviceApplication, rawPartitionId);
			return rawPartitionId;
		}

		// Token: 0x0601401A RID: 81946 RVA: 0x007BE928 File Offset: 0x007BCB28
		private static void DemandPartitionAccess(SPServiceApplication serviceApplication, Guid partitionId)
		{
			if (Guid.Empty == partitionId)
			{
				throw new SecurityException();
			}
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions(serviceApplication);
			if ((partitionOptions == SPPartitionOptions.UnPartitioned && SPServiceApplicationUtilities.DefaultPartitionId != partitionId) || (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions && SPServiceApplicationUtilities.DefaultPartitionId == partitionId))
			{
				throw new SecurityException();
			}
		}

		// Token: 0x0601401B RID: 81947 RVA: 0x007BE978 File Offset: 0x007BCB78
		internal static Guid GetRawPartitionId(SPServiceApplication serviceApplication, Guid siteSubscriptionId)
		{
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions(serviceApplication);
			return SPServiceApplicationUtilities.GetRawPartitionId(partitionOptions, siteSubscriptionId);
		}

		// Token: 0x0601401C RID: 81948 RVA: 0x007BE9A8 File Offset: 0x007BCBA8
		internal static Guid GetRawPartitionId(SPPartitionOptions partitionOptions, Guid siteSubscriptionId)
		{
			Guid guid = siteSubscriptionId;
			if (Guid.Empty == siteSubscriptionId || partitionOptions == SPPartitionOptions.UnPartitioned)
			{
				guid = SPServiceApplicationUtilities.DefaultPartitionId;
			}
			return guid;
		}

		// Token: 0x0400D1A4 RID: 53668
		private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

		// Token: 0x0400D1A5 RID: 53669
		internal static readonly Guid DefaultPartitionId = new Guid("0C37852B-34D0-418e-91C6-2AC25AF4BE5B");
	}
}
