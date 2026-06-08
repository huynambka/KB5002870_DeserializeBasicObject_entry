namespace Microsoft.AnalysisServices;

internal class MeasureGroupBody : ProcessableMajorObjectBody
{
	public TranslationCollection translations;

	public MeasureGroupType type;

	public MeasureCollection measures;

	public DataAggregationMode dataAggregation = DataAggregationMode.DataAndCacheAggregatable;

	public MeasureGroupBinding source;

	public StorageMode storageMode;

	public string storageLocation;

	public bool ignoreUnrelatedDimensions = true;

	public ProactiveCaching proactiveCaching;

	public long estimatedRows;

	public ErrorConfiguration errorConfiguration;

	public long estimatedSize;

	public ProcessingMode processingMode;

	public MeasureGroupDimensionCollection dimensions;

	public PartitionCollection partitions;

	public string aggregationPrefix;

	public int processingPriority;

	public AggregationDesignCollection aggregationDesigns;

	public ShardingMode shardedMode;

	public MeasureGroupBody(MeasureGroup parent)
		: base((ProcessableMajorObject)(object)parent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)parent);
		dimensions = new MeasureGroupDimensionCollection(parent);
		measures = new MeasureCollection(parent);
		partitions = new PartitionCollection(parent);
		aggregationDesigns = new AggregationDesignCollection(parent);
	}
}
