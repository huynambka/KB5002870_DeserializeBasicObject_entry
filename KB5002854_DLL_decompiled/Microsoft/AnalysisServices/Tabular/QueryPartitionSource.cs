using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public class QueryPartitionSource : PartitionSource
{
	private CrossLink<Partition, DataSource> standaloneDataSourceLink;

	private string standaloneQuery;

	internal override PartitionSourceType Type => PartitionSourceType.Query;

	private CrossLink<Partition, DataSource> DataSourceLink
	{
		get
		{
			if (base.Partition != null)
			{
				return base.Partition.body.DataSourceID;
			}
			return standaloneDataSourceLink;
		}
	}

	public DataSource DataSource
	{
		get
		{
			return DataSourceLink.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(DataSource, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(base.Partition, "Source.DataSource", typeof(DataSource), DataSource, value);
				DataSource dataSource = DataSource;
				DataSourceLink.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(base.Partition, "Source.DataSource", typeof(DataSource), dataSource, value);
			}
		}
	}

	public string Query
	{
		get
		{
			if (base.Partition != null)
			{
				return base.Partition.body.QueryDefinition;
			}
			return standaloneQuery;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(Query, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(base.Partition, "Source.Query", typeof(string), Query, value);
				string query = Query;
				if (base.Partition != null)
				{
					base.Partition.body.QueryDefinition = value;
				}
				else
				{
					standaloneQuery = value;
				}
				ObjectChangeTracker.RegisterPropertyChanged(base.Partition, "Source.Query", typeof(string), query, value);
			}
		}
	}

	public QueryPartitionSource()
	{
		standaloneDataSourceLink = new CrossLink<Partition, DataSource>(null, "DataSource");
	}

	internal override void MoveDataToPartition(Partition partition)
	{
		partition.DataSource = standaloneDataSourceLink.Object;
		partition.QueryDefinition = standaloneQuery;
		standaloneDataSourceLink.Object = null;
		standaloneQuery = null;
	}

	internal override void LoadDataFromPartition(Partition partition)
	{
		standaloneDataSourceLink.Object = partition.DataSource;
		standaloneQuery = partition.QueryDefinition;
	}

	internal override IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames()
	{
		yield return new CustomizedPropertyName("DataSourceID", "Source.DataSource");
		yield return new CustomizedPropertyName("QueryDefinition", "Source.Query");
	}
}
