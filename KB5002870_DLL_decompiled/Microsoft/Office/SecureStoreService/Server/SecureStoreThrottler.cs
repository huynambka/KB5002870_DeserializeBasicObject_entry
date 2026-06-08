using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal sealed class SecureStoreThrottler
{
	private const int MaxCertificateLengthDefault = 104857600;

	private const string MaxTargetAppCountPerPartitionSetting = "MaxTargetAppCountPerPartition";

	private const string MaxCertificateLengthSetting = "MaxCertificateLength";

	private SecureStoreServiceApplication secureStoreServiceApplication;

	private int? maxTargetAppCountPerPartition = null;

	private int? maxCertificateLength = null;

	internal static int MaxTargetAppCountForUnpartionedDb => -1;

	internal int GetMaxTargetApplicationCountForPartition(Guid partitionId)
	{
		if (SPServiceApplicationUtilities.DefaultPartitionId == partitionId)
		{
			return MaxTargetAppCountForUnpartionedDb;
		}
		if (!maxTargetAppCountPerPartition.HasValue)
		{
			maxTargetAppCountPerPartition = GetPropertyValue("MaxTargetAppCountPerPartition", MaxTargetAppCountForUnpartionedDb);
		}
		return maxTargetAppCountPerPartition.Value;
	}

	internal int GetServiceApplicationMaxCredentialLength(SecureStoreCredentialType credentialType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		int result = 512;
		if ((int)credentialType == 7)
		{
			if (!maxCertificateLength.HasValue)
			{
				maxCertificateLength = GetPropertyValue("MaxCertificateLength", 104857600);
			}
			result = maxCertificateLength.Value;
		}
		return result;
	}

	internal static int GetClientSideMaxCredentialLength(SecureStoreCredentialType credentialType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		int result = 512;
		if ((int)credentialType == 7)
		{
			result = 32767;
		}
		return result;
	}

	internal static SecureStoreThrottler GetThrottler(SecureStoreServiceApplication serviceApplication)
	{
		return new SecureStoreThrottler(serviceApplication);
	}

	private SecureStoreThrottler(SecureStoreServiceApplication serviceApplication)
	{
		secureStoreServiceApplication = serviceApplication;
	}

	private int GetPropertyValue(string property, int defaultValue)
	{
		SPSiteSubscriptionSettings val = null;
		SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)secureStoreServiceApplication);
		if (SPServiceContext.Current != (SPServiceContext)null && SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions)
		{
			val = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
		}
		int result = default(int);
		if (val != null && val.TryGetAdminProperty(property, ref result))
		{
			return result;
		}
		if (((SPPersistedObject)secureStoreServiceApplication).Properties.ContainsKey(property))
		{
			return (int)((SPPersistedObject)secureStoreServiceApplication).Properties[property];
		}
		return defaultValue;
	}
}
