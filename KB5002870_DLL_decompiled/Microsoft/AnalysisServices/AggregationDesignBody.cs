namespace Microsoft.AnalysisServices;

internal class AggregationDesignBody : MajorObjectBody
{
	public long estimatedRows;

	public AggregationDesignDimensionCollection dimensions;

	public AggregationCollection aggregations;

	public int estimatedPerformanceGain;

	public AggregationDesignBody(AggregationDesign parent)
		: base((MajorObject)(object)parent)
	{
		dimensions = new AggregationDesignDimensionCollection(parent);
		aggregations = new AggregationCollection(parent);
	}
}
