using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AbsBlobStore.Migration;

public class MigrationProvisioning
{
	private static DecryptionInfo ContainerMetadataBlobEncryptionInfo = new DecryptionInfo(Convert.FromBase64String("4r2XKQ5hDcMsrIJiJ95HhkBNo2BNmNmV1Dv5j2ug+uI="), Convert.FromBase64String("zcYXePnICRC28MXTGM9n4w=="));

	private static Random _rnd = new Random();

	private readonly MigrationConfig _config;

	private readonly Guid _tenantID;

	private static readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

	public MigrationProvisioning(MigrationConfig config, Guid tenantID)
	{
		_config = config;
		_tenantID = tenantID;
	}

	private ProvisioningResourcePool GetResourceProvisioningPool(DateTime date, ProvisionedResourceType type)
	{
		string poolId = MigProvUtils.GetPoolId(date);
		MigrationProvisioningPool value = null;
		ProvisioningResourcePool value2 = null;
		if (_config.ProvisioningPools.TryGetValue(poolId, out value) && value.ResourcePools.TryGetValue(type, out value2) && value2.ContainerPairs != null && value2.ContainerPairs.Count > 0)
		{
			return value2;
		}
		if (value == null)
		{
			Log.WriteTag(17962012u, Log.Tag.Migration, Log.Level.Error, "Could not retrieve pool for id {0}", poolId);
		}
		else if (value2 == null)
		{
			Log.WriteTag(17962013u, Log.Tag.Migration, Log.Level.Error, "Could not retrieve pool for type {0}", type);
		}
		else
		{
			Log.WriteTag(17962014u, Log.Tag.Migration, Log.Level.Error, "No container pairs found for pool {0}, type {1}.", poolId, type);
		}
		return null;
	}

	public ProvisionedMigrationContainersInfo ProvisionContainer(DateTime currDate, int maxAttempts)
	{
		//IL_0090: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		ProvisioningResourcePool resourceProvisioningPool = GetResourceProvisioningPool(currDate, ProvisionedResourceType.MigrationContainers);
		if (resourceProvisioningPool == null)
		{
			throw new InvalidOperationException("No SAS containers available for container provisioning");
		}
		BlobStoreCapacityConfig blobStoreCapacityConfig = GenerateCapacityConfig(resourceProvisioningPool);
		int containerSASBlobsToUsePerDay = _config.ContainerSASBlobsToUsePerDay;
		SPOContainerEncryptionInfo sPOContainerEncryptionInfo = new SPOContainerEncryptionInfo();
		checked
		{
			for (int i = 0; i < maxAttempts; i++)
			{
				int index = blobStoreCapacityConfig?.GetRandomStorageAccountGroupIndex() ?? _rnd.Next(resourceProvisioningPool.ContainerPairs.Count);
				ProvisioningSASContainerInfo primary = resourceProvisioningPool.ContainerPairs[index].Primary;
				IList<ProvisionedMigrationContainersInfo> list = null;
				try
				{
					int sasNumber = _rnd.Next(containerSASBlobsToUsePerDay);
					list = GetContainerProvisioningInfos(currDate, sasNumber, primary);
				}
				catch (StorageException ex)
				{
					StorageException ex2 = ex;
					Log.WriteTag(18200594u, Log.Tag.Migration, Log.Level.Warning, "Attempt #{0} to allocate container failed. Error : {1}", i, ex2);
					continue;
				}
				List<int> unusedIndices = Enumerable.Range(0, list.Count).ToList();
				int num = 0;
				while (num < list.Count && i < maxAttempts)
				{
					int randomPackageIndex = GetRandomPackageIndex(unusedIndices);
					ProvisionedMigrationContainersInfo provisionedMigrationContainersInfo = list[randomPackageIndex];
					Uri uri = primary.Credentials[ProvisionedPermissionType.ResourceCreation];
					Uri uri2 = new Uri(uri.GetLeftPart(UriPartial.Authority));
					CloudBlobClient client = new CloudBlobClient(uri2, new StorageCredentials(uri.Query), (DelegatingHandler)null);
					if (!CreateContainer(provisionedMigrationContainersInfo.DataContainer, client, sPOContainerEncryptionInfo, currDate) || !CreateContainer(provisionedMigrationContainersInfo.MetadataContainer, client, sPOContainerEncryptionInfo, currDate))
					{
						Log.WriteTag(17962015u, Log.Tag.Migration, Log.Level.Warning, "Attempt #{0} to allocate container failed.", i);
						num++;
						i++;
						continue;
					}
					provisionedMigrationContainersInfo.EncryptionKey = sPOContainerEncryptionInfo.GetKey();
					return provisionedMigrationContainersInfo;
				}
			}
			return null;
		}
	}

	public ProvisionedMigrationQueueInfo ProvisionQueue(DateTime currDate, int maxAttempts)
	{
		//IL_0089: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		ProvisioningResourcePool resourceProvisioningPool = GetResourceProvisioningPool(currDate, ProvisionedResourceType.JobQueue);
		if (resourceProvisioningPool == null)
		{
			throw new InvalidOperationException("No SAS containers available for queue provisioning");
		}
		BlobStoreCapacityConfig blobStoreCapacityConfig = GenerateCapacityConfig(resourceProvisioningPool);
		int queueSASBlobsToUsePerDay = _config.QueueSASBlobsToUsePerDay;
		checked
		{
			for (int i = 0; i < maxAttempts; i++)
			{
				int index = blobStoreCapacityConfig?.GetRandomStorageAccountGroupIndex() ?? _rnd.Next(resourceProvisioningPool.ContainerPairs.Count);
				ProvisioningSASContainerInfo primary = resourceProvisioningPool.ContainerPairs[index].Primary;
				IList<ProvisionedMigrationQueueInfo> list = null;
				try
				{
					int sasNumber = _rnd.Next(queueSASBlobsToUsePerDay);
					list = GetQueueProvisioningInfos(currDate, sasNumber, primary);
				}
				catch (StorageException ex)
				{
					StorageException ex2 = ex;
					Log.WriteTag(18200595u, Log.Tag.Migration, Log.Level.Warning, "Attempt #{0} to allocate queue failed. Error : {1}", i, ex2);
					continue;
				}
				List<int> unusedIndices = Enumerable.Range(0, list.Count).ToList();
				int num = 0;
				while (num < list.Count && i < maxAttempts)
				{
					int randomPackageIndex = GetRandomPackageIndex(unusedIndices);
					ProvisionedMigrationQueueInfo provisionedMigrationQueueInfo = list[randomPackageIndex];
					Uri uri = primary.Credentials[ProvisionedPermissionType.ResourceCreation];
					Uri uri2 = new Uri(uri.GetLeftPart(UriPartial.Authority));
					CloudQueueClient client = new CloudQueueClient(uri2, new StorageCredentials(uri.Query), (DelegatingHandler)null);
					if (!CreateQueue(provisionedMigrationQueueInfo.JobQueue, client, currDate))
					{
						Log.WriteTag(17962016u, Log.Tag.Migration, Log.Level.Warning, "Attempt #{0} to allocate queue failed.", i);
						num++;
						i++;
						continue;
					}
					return provisionedMigrationQueueInfo;
				}
			}
			return null;
		}
	}

	private BlobStoreCapacityConfig GenerateCapacityConfig(ProvisioningResourcePool resourcePool)
	{
		if (_config.CapacityMetrics == null || _config.CapacityMetrics.Count < resourcePool.ContainerPairs.Count)
		{
			return null;
		}
		return new BlobStoreCapacityConfig(_config.CapacityMetrics, resourcePool.StorageAccountGroups, 527765581332480uL);
	}

	private bool CreateContainer(ResourceSaSInfo resourceInfo, CloudBlobClient client, SPOContainerEncryptionInfo encryptInfo, DateTime currDate)
	{
		try
		{
			CloudBlobContainer containerReference = client.GetContainerReference(resourceInfo.ResourceName);
			containerReference.Metadata["EncHash"] = encryptInfo.Hash;
			containerReference.Metadata["EncSalt"] = encryptInfo.Salt;
			containerReference.Metadata["TenantID"] = _tenantID.ToString("D");
			containerReference.Metadata["ProvisionedTimestamp"] = currDate.ToString("G", CultureInfo.InvariantCulture);
			IDictionary<string, string> metadata = containerReference.Metadata;
			containerReference.Create((BlobRequestOptions)null, (OperationContext)null);
			Uri resourceSasUri = MigProvUtils.GetResourceSasUri(_config.AzureServiceType, ProvisionedResourceType.MigrationContainers, resourceInfo.AccountName, resourceInfo.ResourceName, resourceInfo.SasToken);
			WriteMetadata(resourceSasUri, metadata);
			return true;
		}
		catch (Exception ex)
		{
			if (!MigProvUtils.IsStorageConflictException(ex))
			{
				Log.WriteTag(17962017u, Log.Tag.Migration, Log.Level.Warning, "Unexpected Exception in CreateContainer while creating [{0}]: {1}", resourceInfo.ResourceName, ex);
			}
			else
			{
				Log.WriteTag(17962018u, Log.Tag.Migration, Log.Level.Info, "Container {0} has already been created.", resourceInfo.ResourceName);
			}
		}
		return false;
	}

	private static void WriteMetadata(Uri containerUri, IDictionary<string, string> metadata)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CloudBlockBlob blockBlobReference = new CloudBlobContainer(containerUri).GetBlockBlobReference("96c0f515-3d72-4ffc-b4dc-6f8873828662");
		byte[] bytes = Encoding.UTF8.GetBytes(_serializer.Serialize(metadata));
		using (MemoryStream clearStream = new MemoryStream(bytes))
		{
			using MemoryStream memoryStream = new MemoryStream(bytes.Length);
			AbsCrypto.EncryptAsync(clearStream, memoryStream, ContainerMetadataBlobEncryptionInfo).GetAwaiter().GetResult();
			blockBlobReference.UploadFromStream((Stream)memoryStream, (AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
		}
		blockBlobReference.CreateSnapshot((IDictionary<string, string>)null, (AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
	}

	internal static IDictionary<string, string> ReadMetadata(Uri containerUri)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CloudBlockBlob blockBlobReference = new CloudBlobContainer(containerUri).GetBlockBlobReference("96c0f515-3d72-4ffc-b4dc-6f8873828662");
			using MemoryStream memoryStream = new MemoryStream();
			((CloudBlob)blockBlobReference).DownloadToStream((Stream)memoryStream, (AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
			using MemoryStream memoryStream2 = new MemoryStream(checked((int)memoryStream.Length));
			AbsCrypto.DecryptAsync(memoryStream, ContainerMetadataBlobEncryptionInfo, memoryStream2).GetAwaiter().GetResult();
			string input = Encoding.UTF8.GetString(memoryStream2.ToArray());
			return _serializer.Deserialize<IDictionary<string, string>>(input);
		}
		catch (Exception ex)
		{
			Log.WriteTag(20023246u, Log.Tag.Migration, Log.Level.Warning, "Exception while fetching metadata dictionary for [Container={0}]: {1}", containerUri.ForLog(), ex);
		}
		return null;
	}

	private bool CreateQueue(ResourceSaSInfo resourceInfo, CloudQueueClient client, DateTime currDate)
	{
		try
		{
			CloudQueue queueReference = client.GetQueueReference(resourceInfo.ResourceName);
			queueReference.Metadata["guid"] = Guid.NewGuid().ToString();
			queueReference.Metadata["TenantID"] = _tenantID.ToString("D");
			queueReference.Metadata["ProvisionedTimestamp"] = currDate.ToString("G", CultureInfo.InvariantCulture);
			queueReference.Create((QueueRequestOptions)null, (OperationContext)null);
			return true;
		}
		catch (Exception ex)
		{
			if (!MigProvUtils.IsStorageConflictException(ex))
			{
				Log.WriteTag(17962019u, Log.Tag.Migration, Log.Level.Warning, "Unexpected Exception in CreateQueue while creating [{0}]: {1}", resourceInfo.ResourceName, ex);
			}
			else
			{
				Log.WriteTag(17962048u, Log.Tag.Migration, Log.Level.Info, "Queue {0} has already been created.", resourceInfo.ResourceName);
			}
			return false;
		}
	}

	private IList<ProvisionedMigrationContainersInfo> GetContainerProvisioningInfos(DateTime date, int sasNumber, ProvisioningSASContainerInfo containerInfo)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			CloudBlobContainer val = new CloudBlobContainer(containerInfo.Credentials[ProvisionedPermissionType.SASRead]);
			string resourceKey = MigProvUtils.GetResourceKey(date, sasNumber);
			string input = val.GetBlockBlobReference(resourceKey).DownloadText((Encoding)null, (AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
			return _serializer.Deserialize<List<ProvisionedMigrationContainersInfo>>(input);
		}
		catch (Exception ex)
		{
			Log.WriteTag(17962049u, Log.Tag.Migration, Log.Level.Warning, "GetContainerProvisioningInfo failed with date={0} and sasNumber={1} on account {2}, ex: {3}.", date, sasNumber, containerInfo.Credentials[ProvisionedPermissionType.SASRead], ex);
			throw;
		}
	}

	private IList<ProvisionedMigrationQueueInfo> GetQueueProvisioningInfos(DateTime date, int sasNumber, ProvisioningSASContainerInfo containerInfo)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			CloudBlobContainer val = new CloudBlobContainer(containerInfo.Credentials[ProvisionedPermissionType.SASRead]);
			string resourceKey = MigProvUtils.GetResourceKey(date, sasNumber);
			string input = val.GetBlockBlobReference(resourceKey).DownloadText((Encoding)null, (AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
			return _serializer.Deserialize<List<ProvisionedMigrationQueueInfo>>(input);
		}
		catch (Exception ex)
		{
			Log.WriteTag(17962050u, Log.Tag.Migration, Log.Level.Warning, "GetQueueProvisioningInfo failed with date={0} and sasNumber={1} on account {2}, ex: {3}.", date, sasNumber, containerInfo.Credentials[ProvisionedPermissionType.SASRead], ex);
			throw;
		}
	}

	private static int GetRandomPackageIndex(List<int> unusedIndices)
	{
		int index = _rnd.Next(unusedIndices.Count);
		int result = unusedIndices[index];
		unusedIndices.RemoveAt(index);
		return result;
	}
}
