namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public class QueryPartitionSourceOverride : PartitionSourceOverride
{
	private QueryPartitionSource replacementQueryPartitionSource;

	public string Query
	{
		get
		{
			return replacementQueryPartitionSource.Query;
		}
		set
		{
			replacementQueryPartitionSource.Query = value;
		}
	}

	public DataSource DataSource
	{
		get
		{
			return replacementQueryPartitionSource.DataSource;
		}
		set
		{
			replacementQueryPartitionSource.DataSource = value;
		}
	}

	internal ObjectPath DataSourcePath { get; set; }

	public QueryPartitionSourceOverride()
	{
		replacementQueryPartitionSource = new QueryPartitionSource();
	}

	internal override PartitionSource GetReplacementPartitionSource()
	{
		return replacementQueryPartitionSource;
	}
}
