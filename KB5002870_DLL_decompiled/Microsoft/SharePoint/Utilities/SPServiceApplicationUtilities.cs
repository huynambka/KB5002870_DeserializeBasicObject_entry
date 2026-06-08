using System;
using System.Collections;
using System.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal static class SPServiceApplicationUtilities
{
	private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

	internal static readonly Guid DefaultPartitionId = new Guid("0C37852B-34D0-418e-91C6-2AC25AF4BE5B");

	internal static SPPartitionOptions GetPartitionOptions(SPServiceApplication application)
	{
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		SPPartitionOptions result = SPPartitionOptions.UnPartitioned;
		Hashtable properties = application.Properties;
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

	internal static void SetPartitionOptions(SPServiceApplication application, SPPartitionOptions partitionOptions)
	{
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		Hashtable properties = application.Properties;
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

	internal static Guid ResolvePartitionId(SPServiceApplication serviceApplication, Guid rawPartitionId)
	{
		if (null == serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		DemandPartitionAccess(serviceApplication, rawPartitionId);
		return rawPartitionId;
	}

	private static void DemandPartitionAccess(SPServiceApplication serviceApplication, Guid partitionId)
	{
		if (Guid.Empty == partitionId)
		{
			throw new SecurityException();
		}
		SPPartitionOptions partitionOptions = GetPartitionOptions(serviceApplication);
		if ((partitionOptions == SPPartitionOptions.UnPartitioned && DefaultPartitionId != partitionId) || (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions && DefaultPartitionId == partitionId))
		{
			throw new SecurityException();
		}
	}

	internal static Guid GetRawPartitionId(SPServiceApplication serviceApplication, Guid siteSubscriptionId)
	{
		if (null == serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		SPPartitionOptions partitionOptions = GetPartitionOptions(serviceApplication);
		return GetRawPartitionId(partitionOptions, siteSubscriptionId);
	}

	internal static Guid GetRawPartitionId(SPPartitionOptions partitionOptions, Guid siteSubscriptionId)
	{
		Guid result = siteSubscriptionId;
		if (Guid.Empty == siteSubscriptionId || partitionOptions == SPPartitionOptions.UnPartitioned)
		{
			result = DefaultPartitionId;
		}
		return result;
	}
}
