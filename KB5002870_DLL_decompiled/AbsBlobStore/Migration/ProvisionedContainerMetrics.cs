using System;

namespace AbsBlobStore.Migration;

public class ProvisionedContainerMetrics
{
	public string ContainerPath { get; set; }

	public ulong FilledSizeInBytes { get; set; }

	public ulong BlobCount { get; set; }

	public DateTime ProvisionedTimestamp { get; set; }

	public Guid TenantId { get; set; }
}
