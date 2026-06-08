using System;
using System.Collections.Generic;
using System.Linq;

namespace AbsBlobStore.Migration;

public class MigrationConfig : IEquatable<MigrationConfig>
{
	private object _logObject;

	private Dictionary<string, Uri> _containerSpecialSASs;

	public Dictionary<string, ulong> CapacityMetrics { get; private set; }

	public Dictionary<string, MigrationProvisioningPool> ProvisioningPools { get; private set; }

	public Uri DebugQueue { get; private set; }

	public Uri JobQueue { get; private set; }

	public int ContainerSASBlobsToUsePerDay { get; private set; }

	public int QueueSASBlobsToUsePerDay { get; private set; }

	public AbsServiceType AzureServiceType { get; private set; }

	public IReadOnlyCollection<string> StorageAccountEndpoints { get; private set; }

	internal object LogObject => _logObject ?? (_logObject = new
	{
		CapacityMetrics = ((CapacityMetrics == null) ? null : CapacityMetrics.Select((KeyValuePair<string, ulong> capMat) => new
		{
			Account = capMat.Key,
			FilledSizeInBytes = capMat.Value
		}).ToList()),
		ContainerSASBlobsToUsePerDay = ContainerSASBlobsToUsePerDay,
		QueueSASBlobsToUsePerDay = QueueSASBlobsToUsePerDay,
		ProvisioningPools = ProvisioningPools.Values.Select((MigrationProvisioningPool p) => p.LogObject).ToList(),
		AzureServiceType = AzureServiceType,
		StorageAccountEndpoints = StorageAccountEndpoints,
		DebugQueue = ((DebugQueue == null) ? null : DebugQueue.ForLog()),
		JobQueue = ((JobQueue == null) ? null : JobQueue.ForLog())
	});

	public MigrationConfig(int containerSASBlobsToUsePerDay, int queueSASBlobsToUsePerDay, Dictionary<string, MigrationProvisioningPool> provisioningPools, Uri migrationDebugQueue, Uri migrationJobQueue, Dictionary<string, ulong> capacityMetrics)
	{
		if (provisioningPools == null || provisioningPools.Count == 0)
		{
			throw new ArgumentNullException("provisioningPools");
		}
		ContainerSASBlobsToUsePerDay = containerSASBlobsToUsePerDay;
		QueueSASBlobsToUsePerDay = queueSASBlobsToUsePerDay;
		CapacityMetrics = capacityMetrics;
		ProvisioningPools = provisioningPools;
		DebugQueue = migrationDebugQueue;
		JobQueue = migrationJobQueue;
		Dictionary<string, Uri> dictionary = new Dictionary<string, Uri>();
		SortedSet<string> sortedSet = new SortedSet<string>();
		foreach (MigrationProvisioningPool value in ProvisioningPools.Values)
		{
			foreach (ProvisioningResourcePool value2 in value.ResourcePools.Values)
			{
				foreach (ProvisioningSASContainerPair containerPair in value2.ContainerPairs)
				{
					Uri uri = containerPair.Primary.Credentials[ProvisionedPermissionType.MetadataRead];
					string metadataReadSASKey = GetMetadataReadSASKey(value.Id, value2.ResourceType, uri.Host);
					dictionary[metadataReadSASKey] = uri;
					sortedSet.Add(uri.Host);
					Uri uri2 = containerPair.DR.Credentials[ProvisionedPermissionType.MetadataRead];
					string metadataReadSASKey2 = GetMetadataReadSASKey(value.Id, value2.ResourceType, uri2.Host);
					dictionary[metadataReadSASKey2] = uri2;
					sortedSet.Add(uri2.Host);
				}
			}
		}
		AzureServiceType = Utils.GetAbsServiceTypeFromUri(dictionary.First().Value);
		_containerSpecialSASs = dictionary;
		StorageAccountEndpoints = sortedSet.ToList().AsReadOnly();
	}

	internal bool TryGetSpecialSASs(string poolId, ProvisionedResourceType resourceType, string host, out Uri sasUri)
	{
		string metadataReadSASKey = GetMetadataReadSASKey(poolId, resourceType, host);
		return _containerSpecialSASs.TryGetValue(metadataReadSASKey, out sasUri);
	}

	private static string GetMetadataReadSASKey(string poolId, ProvisionedResourceType resourceType, string host)
	{
		return string.Join("_", poolId, resourceType, host);
	}

	public bool Equals(MigrationConfig other)
	{
		if (other != null && AzureServiceType == other.AzureServiceType && StorageAccountEndpoints.SequenceEqual(other.StorageAccountEndpoints) && ((CapacityMetrics == null && other.CapacityMetrics == null) || CapacityMetrics.SequenceEqual(other.CapacityMetrics)) && ContainerSASBlobsToUsePerDay == other.ContainerSASBlobsToUsePerDay && ((ProvisioningPools == null && other.ProvisioningPools == null) || ProvisioningPools.Values.SequenceEqual(other.ProvisioningPools.Values)))
		{
			return QueueSASBlobsToUsePerDay == other.QueueSASBlobsToUsePerDay;
		}
		return false;
	}
}
