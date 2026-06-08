namespace Microsoft.AnalysisServices;

internal class PartitionBody : ProcessableMajorObjectBody
{
	public PartitionType type;

	public ProactiveCaching proactiveCaching;

	public TabularBinding source;

	public int processingPriority;

	public string aggregationPrefix;

	public StorageMode storageMode;

	public StorageMode currentStorageMode;

	public ProcessingMode processingMode;

	public ErrorConfiguration errorConfiguration;

	public string storageLocation;

	public string remoteDataSourceID;

	public string slice;

	public long estimatedSize;

	public long estimatedRows;

	public string aggregationDesignID;

	public AggregationInstanceCollection aggregationInstances;

	public DataSourceViewBinding aggregationInstanceSource;

	public int stringStoresCompatibilityLevel = 1050;

	public int currentStringStoresCompatibilityLevel = 1050;

	public DirectQueryUsage directQueryUsage;

	public PartitionBody(Partition parent)
		: base((ProcessableMajorObject)(object)parent)
	{
		aggregationInstances = new AggregationInstanceCollection(parent);
	}
}
