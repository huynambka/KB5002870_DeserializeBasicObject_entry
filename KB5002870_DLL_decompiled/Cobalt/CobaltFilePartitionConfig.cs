using Cobalt.BlobStorage;

namespace Cobalt;

public class CobaltFilePartitionConfig
{
	public FilePartitionId? PartitionId { get; set; }

	public HostBlobStore HostBlobStore { get; set; }

	public BlobStore MrtStore { get; set; }

	public CobaltFilePartition.Schema Schema { get; set; }

	public bool IsNewFile { get; set; }

	public bool? cellSchemaIsGenericFda { get; set; }

	public CellStorageConfig CellStorageConfig { get; set; }

	public bool ComputeDataHashes { get; set; }

	public HostMetadataStore MetadataStore { get; set; }

	public CobaltFilePartitionConfig()
	{
		Schema = CobaltFilePartition.Schema.ShreddedCobalt;
	}
}
