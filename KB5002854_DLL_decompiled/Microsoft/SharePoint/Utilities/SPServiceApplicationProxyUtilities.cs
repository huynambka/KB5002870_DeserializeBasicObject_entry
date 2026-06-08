using System;
using System.Collections;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal static class SPServiceApplicationProxyUtilities
{
	private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

	internal static SPPartitionOptions GetPartitionOptions(SPServiceApplicationProxy applicationProxy)
	{
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		SPPartitionOptions result = SPPartitionOptions.UnPartitioned;
		Hashtable properties = applicationProxy.Properties;
		if (properties != null)
		{
			if (!properties.ContainsKey("Microsoft.SharePoint.Utilities.SPPartitionOptions"))
			{
				throw new SPException(SPResource.GetString("UnableToGetPartitionOptions"));
			}
			result = (SPPartitionOptions)properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"];
		}
		return result;
	}

	internal static void SetPartitionOptions(SPServiceApplicationProxy applicationProxy, SPPartitionOptions partitionOptions)
	{
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		Hashtable properties = applicationProxy.Properties;
		if (properties != null)
		{
			if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription)
			{
				throw new NotSupportedException("PartitionMode");
			}
			properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"] = partitionOptions;
			return;
		}
		throw new SPException(SPResource.GetString("UnableToStorePartitionOptions"));
	}

	internal static Guid GetRawPartitionId(SPServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
	{
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		SPPartitionOptions partitionOptions = GetPartitionOptions(applicationProxy);
		return SPServiceApplicationUtilities.GetRawPartitionId(partitionOptions, siteSubscriptionId);
	}
}
