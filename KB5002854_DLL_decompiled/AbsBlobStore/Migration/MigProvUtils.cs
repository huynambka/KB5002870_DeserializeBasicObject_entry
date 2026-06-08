using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AbsBlobStore.Migration;

public static class MigProvUtils
{
	private class ProvisionedResourceMetadataInfo
	{
		public Guid TenantID { get; set; }

		public string Hash { get; set; }

		public string Salt { get; set; }

		public bool IsValidKey(byte[] key)
		{
			using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
			sHA256CryptoServiceProvider.Initialize();
			byte[] first = Convert.FromBase64String(Salt);
			byte[] inArray = sHA256CryptoServiceProvider.ComputeHash(first.Concat(key).ToArray());
			string text = Convert.ToBase64String(inArray);
			return Hash == text;
		}
	}

	internal const string EncryptionKeyHashKey = "EncHash";

	internal const string EncryptionSaltHashKey = "EncSalt";

	internal const string TenantIdKey = "TenantID";

	internal const string ProvisionedTimestampKey = "ProvisionedTimestamp";

	internal const string QueueUniqueIDKey = "guid";

	internal const string ReadSasPolicyId = "C97A5AED-EA6B-44B0-B9A7-25AFB3006F1F";

	internal const int DaysBeforeContainerSasExpiry = 4;

	public const int DaysBeforeContainerDeleted = 8;

	internal const int DaysBeforeQueueSasExpiry = 21;

	public const int DaysBeforeQueueDeleted = 42;

	internal const string ContainerMetadataBlobId = "96c0f515-3d72-4ffc-b4dc-6f8873828662";

	private const string ResourceNameMonthPattern = "yyyyMM";

	private const string ResourceNameDatePattern = "yyyyMMdd";

	private const string SasBlobPathDatePattern = "yyyyMM/dd";

	public const ulong DefaultMaxContainerSize = 536870912000uL;

	public const ulong DefaultMaxBlobCount = 500000uL;

	public static DateTime GetProvisioningDate(string resourcePath, int farmSubscriptionId, ProvisionResourcePrefixType resourceType)
	{
		if (string.IsNullOrWhiteSpace(resourcePath))
		{
			throw new ArgumentException("resourcePath is null or empty", "resourcePath");
		}
		string resourcePrefix = GetResourcePrefix(resourceType, farmSubscriptionId);
		if (!resourcePath.StartsWith(resourcePrefix, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Resource path does not match with farm subscription and resource type", "resourcePath");
		}
		resourcePath = resourcePath.Replace(resourcePrefix, string.Empty);
		return DateTime.ParseExact(resourcePath.Substring(0, "yyyyMMdd".Length), "yyyyMMdd", CultureInfo.InvariantCulture);
	}

	public static string GetResourceKey(DateTime date, int number)
	{
		string text = date.Date.ToString("yyyyMM/dd", CultureInfo.InvariantCulture);
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1:D8}", new object[2] { text, number });
	}

	public static Uri GetResourceSasUri(AbsServiceType serviceType, ProvisionedResourceType type, string accountName, string resourceName, string sas)
	{
		UriBuilder uriBuilder = new UriBuilder(GetAccountSasUri(serviceType, type, accountName, sas));
		uriBuilder.Path = resourceName;
		return uriBuilder.Uri;
	}

	public static Uri GetAccountSasUri(AbsServiceType serviceType, ProvisionedResourceType type, string accountName, string sas)
	{
		if (string.IsNullOrWhiteSpace(accountName))
		{
			throw new ArgumentNullException("accountName");
		}
		if (string.IsNullOrWhiteSpace(sas))
		{
			throw new ArgumentNullException("sas");
		}
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		switch (type)
		{
		case ProvisionedResourceType.MigrationContainers:
			uriBuilder.Host = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				accountName,
				Utils.GetAzureBlobEndpointSuffix(serviceType)
			});
			break;
		case ProvisionedResourceType.JobQueue:
			uriBuilder.Host = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				accountName,
				Utils.GetAzureQueueEndpointSuffix(serviceType)
			});
			break;
		default:
			throw new ArgumentOutOfRangeException("type");
		}
		uriBuilder.Query = sas.TrimStart('?');
		return uriBuilder.Uri;
	}

	public static string GetResourcePrefix(ProvisionResourcePrefixType prefixType, int farmSubscriptionId)
	{
		string text = farmSubscriptionId.ToString(CultureInfo.InvariantCulture);
		return prefixType switch
		{
			ProvisionResourcePrefixType.FileContainer => text + "pf", 
			ProvisionResourcePrefixType.MetadataContainer => text + "pm", 
			ProvisionResourcePrefixType.JobQueue => text + "pq", 
			_ => throw new ArgumentOutOfRangeException("prefixType"), 
		};
	}

	public static string GetResourceDatePrefix(ProvisionResourcePrefixType prefixType, int farmSubscriptionId, DateTime date)
	{
		string resourcePrefix = GetResourcePrefix(prefixType, farmSubscriptionId);
		string text = date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		return resourcePrefix + text;
	}

	internal static string GetResourceMonthPrefix(ProvisionResourcePrefixType prefixType, int farmSubscriptionId, DateTime month)
	{
		string resourcePrefix = GetResourcePrefix(prefixType, farmSubscriptionId);
		string text = month.ToString("yyyyMM", CultureInfo.InvariantCulture);
		return resourcePrefix + text;
	}

	public static string GenerateResourceName(ProvisionResourcePrefixType prefixType, int farmSubscriptionId, DateTime date)
	{
		string resourcePrefix = GetResourcePrefix(prefixType, farmSubscriptionId);
		string text = date.Date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}-{2:N}", new object[3]
		{
			resourcePrefix,
			text,
			Rand.RandomValue<Guid>(new object[0])
		});
	}

	public static string GetPoolId(DateTime date)
	{
		return date.ToString("yyyyMM", CultureInfo.InvariantCulture);
	}

	public static string GetProvisionedResourceUriForLog(string resourceUriWithSas)
	{
		if (string.IsNullOrEmpty(resourceUriWithSas))
		{
			return string.Empty;
		}
		return new Uri(resourceUriWithSas).ForLog();
	}

	public static string GetSasContainerName(ProvisionedResourceType type, int farmSubscriptionId, DateTime date)
	{
		string text = farmSubscriptionId + ((type == ProvisionedResourceType.MigrationContainers) ? "mc" : "mq");
		string text2 = date.ToString("yyyyMM", CultureInfo.InvariantCulture);
		return text + text2;
	}

	public static string GetDebugQueueName(int farmSubscriptionId)
	{
		return farmSubscriptionId + "-dbg";
	}

	public static string GetJobQueueName(int farmSubscriptionId)
	{
		return farmSubscriptionId + "-job";
	}

	internal static bool IsStorageConflictException(Exception e)
	{
		StorageException ex = (StorageException)(object)((e is StorageException) ? e : null);
		if (ex != null && ((Exception)(object)ex).InnerException is WebException { Response: HttpWebResponse { StatusCode: HttpStatusCode.Conflict } })
		{
			return true;
		}
		return false;
	}

	public static SPOResourceMetadataResult CheckSPOResourceMetadata(Guid tenantID, Uri contentSas, Uri metadataSas, byte[] key, Uri queueSas, MigrationConfig config, DateTime month)
	{
		if (tenantID == Guid.Empty)
		{
			throw new ArgumentNullException("tenantID");
		}
		if (config == null)
		{
			Log.WriteTag(17962004u, Log.Tag.Migration, Log.Level.Error, "Could not access AbsHostRuntimeConfig");
			throw new ArgumentNullException("config");
		}
		if (config.ProvisioningPools == null)
		{
			Log.WriteTag(17962005u, Log.Tag.Migration, Log.Level.Error, "Could not access MigrationProvisioningPools");
			return SPOResourceMetadataResult.None;
		}
		string poolId = GetPoolId(month);
		ProvisionedResourceMetadataInfo provisionedResourceMetadataInfo = FetchMetadataInfoForContainer(config, poolId, contentSas);
		ProvisionedResourceMetadataInfo provisionedResourceMetadataInfo2 = FetchMetadataInfoForContainer(config, poolId, metadataSas);
		if (provisionedResourceMetadataInfo == null && provisionedResourceMetadataInfo2 == null)
		{
			Log.WriteTag(17962006u, Log.Tag.Migration, Log.Level.Info, "Valid customer container used.");
			return SPOResourceMetadataResult.ValidCustomerResource;
		}
		if (key == null)
		{
			Log.WriteTag(17962007u, Log.Tag.Migration, Log.Level.Warning, "Key was null when using SPOContainer.");
			return SPOResourceMetadataResult.InvalidSPOResource;
		}
		if (contentSas.Host != metadataSas.Host)
		{
			Log.WriteTag(17962008u, Log.Tag.Migration, Log.Level.Warning, "Only one of the passed-in containers was an SPOContainer. Content:[{0}], Metadata:[{1}]", contentSas.Host, metadataSas.Host);
			return SPOResourceMetadataResult.InvalidSPOResource;
		}
		if (provisionedResourceMetadataInfo == null || provisionedResourceMetadataInfo2 == null)
		{
			Log.WriteTag(20023245u, Log.Tag.Migration, Log.Level.Warning, "One more more SPOResources(s) do not have metadata associated. [ContentContainer={0}] [MetadataContainer={1}]", contentSas.ForLog(), metadataSas.ForLog());
			return SPOResourceMetadataResult.InvalidSPOResource;
		}
		if (provisionedResourceMetadataInfo.TenantID == Guid.Empty || provisionedResourceMetadataInfo2.TenantID == Guid.Empty)
		{
			Log.WriteTag(18986183u, Log.Tag.Migration, Log.Level.Warning, "One more more SPOResources(s) do not have tenantID associated. [ContentContainer Tenant={0}] [MetadataContainer Tenant={1}]", provisionedResourceMetadataInfo.TenantID, provisionedResourceMetadataInfo2.TenantID);
			return SPOResourceMetadataResult.InvalidSPOResource;
		}
		ProvisionedResourceMetadataInfo provisionedResourceMetadataInfo3 = ((queueSas == null) ? null : FetchMetadataInfoForQueue(config, poolId, queueSas));
		if (provisionedResourceMetadataInfo.TenantID != tenantID || provisionedResourceMetadataInfo2.TenantID != tenantID || (provisionedResourceMetadataInfo3 != null && provisionedResourceMetadataInfo3.TenantID != tenantID))
		{
			Log.WriteTag(18711906u, Log.Tag.Migration, Log.Level.Warning, "One more more SPOResources(s) from other tenant provided. [ContentContainer Tenant={0}] [MetadataContainer Tenant={1}] [Queue Tenant={2}]", provisionedResourceMetadataInfo.TenantID, provisionedResourceMetadataInfo2.TenantID, provisionedResourceMetadataInfo3.TenantID);
			return SPOResourceMetadataResult.InvalidSPOResource;
		}
		if (provisionedResourceMetadataInfo.Hash != provisionedResourceMetadataInfo2.Hash || !provisionedResourceMetadataInfo.IsValidKey(key))
		{
			Log.WriteTag(17962011u, Log.Tag.Migration, Log.Level.Warning, "Provided SPOContainers did not match the key. Content:[{0}], Metadata:[{1}]", contentSas.ForLog(), metadataSas.ForLog());
			return SPOResourceMetadataResult.InvalidSPOResource;
		}
		Log.WriteTag(17962010u, Log.Tag.Migration, Log.Level.Info, "Valid SPOContainers were provided. Content:[{0}], Metadata:[{1}]", contentSas.ForLog(), metadataSas.ForLog());
		return SPOResourceMetadataResult.ValidSPOResource;
	}

	private static ProvisionedResourceMetadataInfo FetchMetadataInfoForContainer(MigrationConfig config, string poolId, Uri contentSas)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		IDictionary<string, string> dictionary = null;
		if (config.TryGetSpecialSASs(poolId, ProvisionedResourceType.MigrationContainers, contentSas.Host, out var sasUri))
		{
			Uri uri = new Uri(sasUri.GetLeftPart(UriPartial.Authority));
			CloudBlobClient val = new CloudBlobClient(uri, new StorageCredentials(sasUri.Query), (DelegatingHandler)null);
			CloudBlobContainer containerReference = val.GetContainerReference(contentSas.GetResourceName());
			containerReference.FetchAttributes((AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
			dictionary = containerReference.Metadata;
		}
		else
		{
			new CloudBlobContainer(contentSas);
			dictionary = MigrationProvisioning.ReadMetadata(contentSas);
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			return null;
		}
		string value = null;
		string value2 = null;
		string value3 = null;
		dictionary.TryGetValue("TenantID", out value);
		dictionary.TryGetValue("EncHash", out value2);
		dictionary.TryGetValue("EncSalt", out value3);
		ProvisionedResourceMetadataInfo provisionedResourceMetadataInfo = new ProvisionedResourceMetadataInfo();
		provisionedResourceMetadataInfo.TenantID = (string.IsNullOrWhiteSpace(value) ? Guid.Empty : Guid.Parse(value));
		provisionedResourceMetadataInfo.Hash = value2;
		provisionedResourceMetadataInfo.Salt = value3;
		return provisionedResourceMetadataInfo;
	}

	private static ProvisionedResourceMetadataInfo FetchMetadataInfoForQueue(MigrationConfig config, string poolId, Uri queueSas)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (!config.TryGetSpecialSASs(poolId, ProvisionedResourceType.JobQueue, queueSas.Host, out var sasUri))
		{
			return null;
		}
		Uri uri = new Uri(sasUri.GetLeftPart(UriPartial.Authority));
		CloudQueueClient val = new CloudQueueClient(uri, new StorageCredentials(sasUri.Query), (DelegatingHandler)null);
		CloudQueue queueReference = val.GetQueueReference(queueSas.GetResourceName());
		queueReference.FetchAttributes((QueueRequestOptions)null, (OperationContext)null);
		string value = null;
		queueReference.Metadata.TryGetValue("TenantID", out value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		ProvisionedResourceMetadataInfo provisionedResourceMetadataInfo = new ProvisionedResourceMetadataInfo();
		provisionedResourceMetadataInfo.TenantID = (string.IsNullOrWhiteSpace(value) ? Guid.Empty : Guid.Parse(value));
		return provisionedResourceMetadataInfo;
	}
}
