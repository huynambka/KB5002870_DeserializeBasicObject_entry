using System;
using System.Collections;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Utilities;

internal static class SPServiceApplicationProxyUtilities
{
	private const string PartitionOptionsKey = "Microsoft.Office.Server.Utilities.SPPartitionOptions";

	internal static SPPartitionOptions GetPartitionOptions(SPServiceApplicationProxy applicationProxy)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		SPPartitionOptions result = SPPartitionOptions.UnPartitioned;
		Hashtable properties = ((SPPersistedObject)applicationProxy).Properties;
		if (properties != null)
		{
			if (!properties.ContainsKey("Microsoft.Office.Server.Utilities.SPPartitionOptions"))
			{
				throw new SPException(SPResource.GetString("UnableToGetPartitionOptions", new object[0]));
			}
			result = (SPPartitionOptions)properties["Microsoft.Office.Server.Utilities.SPPartitionOptions"];
		}
		return result;
	}

	internal static void SetPartitionOptions(SPServiceApplicationProxy applicationProxy, SPPartitionOptions partitionOptions)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		Hashtable properties = ((SPPersistedObject)applicationProxy).Properties;
		if (properties != null)
		{
			if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription)
			{
				throw new NotSupportedException("PartitionMode");
			}
			properties["Microsoft.Office.Server.Utilities.SPPartitionOptions"] = partitionOptions;
			return;
		}
		throw new SPException(SPResource.GetString("UnableToStorePartitionOptions", new object[0]));
	}

	internal static Guid GetRawPartitionId(SPServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		SPPartitionOptions partitionOptions = GetPartitionOptions(applicationProxy);
		return SPServiceApplicationUtilities.GetRawPartitionId(partitionOptions, siteSubscriptionId);
	}
}
