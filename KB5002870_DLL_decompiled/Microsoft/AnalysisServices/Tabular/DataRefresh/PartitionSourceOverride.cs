namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public abstract class PartitionSourceOverride
{
	internal PartitionSourceOverride()
	{
	}

	internal abstract PartitionSource GetReplacementPartitionSource();
}
