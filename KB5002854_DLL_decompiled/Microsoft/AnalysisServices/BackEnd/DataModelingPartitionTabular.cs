using System;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingPartitionTabular : DataModelingPartition
{
	private Partition tabularPartition;

	public DataViewType DataView
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return tabularPartition.DataView;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			tabularPartition.DataView = value;
		}
	}

	public override string ID => ((NamedMetadataObject)tabularPartition).Name;

	internal Partition TabularPartition => tabularPartition;

	public override string Description
	{
		get
		{
			return tabularPartition.Description;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override long EstimatedRows
	{
		get
		{
			throw new TabularNotImplementedException("Partition.EstimatedRows");
		}
	}

	public override long EstimatedSize
	{
		get
		{
			throw new TabularNotImplementedException("Partition.EstimatedSize");
		}
	}

	public override DateTime LastProcessed => tabularPartition.RefreshedTime;

	public override AnalysisState State
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected I4, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			ObjectState state = tabularPartition.State;
			switch (state - 1)
			{
			default:
				if ((int)state != 8)
				{
					break;
				}
				return (AnalysisState)1;
			case 2:
				return (AnalysisState)2;
			case 0:
				return (AnalysisState)0;
			case 1:
				break;
			}
			Util.DebugVerify(condition: false);
			return (AnalysisState)2;
		}
	}

	public string ErrorMessage => tabularPartition.ErrorMessage;

	public PartitionSourceType SourceType => tabularPartition.SourceType;

	protected override string GetName()
	{
		return ((NamedMetadataObject)tabularPartition).Name;
	}

	protected override void SetNameInMetadata(string name)
	{
		((NamedMetadataObject)tabularPartition).Name = name;
	}

	protected override string GetQuery()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if ((int)tabularPartition.SourceType == 1)
		{
			result = ((QueryPartitionSource)tabularPartition.Source).Query;
		}
		return result;
	}

	protected override void SetQueryInMetadata(string value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((QueryPartitionSource)tabularPartition.Source).Query = value;
	}

	protected override string GetDataSourceID()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DataSource dataSource = ((QueryPartitionSource)tabularPartition.Source).DataSource;
		if (dataSource != null)
		{
			return ((NamedMetadataObject)dataSource).Name;
		}
		return string.Empty;
	}

	protected override void SetDataSourceIDInMetadata(string value)
	{
		DataModelingDataSourceTabular dataModelingDataSourceTabular = (DataModelingDataSourceTabular)base.Table.Sandbox.DataSources.GetDataSourceByID(value);
		tabularPartition.GetQueryPartitionSource().DataSource = dataModelingDataSourceTabular?.TabularDataSource;
	}

	protected override DirectQueryUsage GetQueryUsage()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if ((int)tabularPartition.Mode == 0)
		{
			return (DirectQueryUsage)1;
		}
		if ((int)tabularPartition.Mode == 1)
		{
			return (DirectQueryUsage)2;
		}
		return (DirectQueryUsage)0;
	}

	protected override void SetQueryUsageInMetadata(DirectQueryUsage directQueryUsage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ModeType mode = (((int)directQueryUsage == 1) ? ((ModeType)0) : (((int)directQueryUsage != 2) ? ((ModeType)2) : ((ModeType)1)));
		tabularPartition.Mode = mode;
	}

	public override void AddToParent()
	{
		Util.DebugVerify(tabularPartition.Table == null);
		((MetadataObjectCollection<Partition, Table>)(object)((DataModelingTableTabular)base.Table).Table.Partitions).Add(tabularPartition);
	}

	public override void Drop()
	{
		if (tabularPartition.Table != null)
		{
			((MetadataObjectCollection<Partition, Table>)(object)tabularPartition.Table.Partitions).Remove(tabularPartition);
		}
	}

	public override void ScheduleUpdate()
	{
	}

	internal DataModelingPartitionTabular(DataModelingTableTabular table, string name, string queryString)
		: base(table, null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		Partition val = new Partition();
		QueryPartitionSource val2 = new QueryPartitionSource();
		val2.Query = queryString;
		val.Source = (PartitionSource)(object)val2;
		((NamedMetadataObject)val).Name = name;
		tabularPartition = val;
	}

	protected override void WriteToAnnotation(DataModelingQueryPropertiesAnnotation obj)
	{
		DataModelingQueryPropertiesAnnotation.WriteToAnnotation(tabularPartition.Annotations, obj);
	}

	private static DataModelingQueryPropertiesAnnotation GetPartitionProp(Partition partition)
	{
		return DataModelingQueryPropertiesAnnotation.LoadFromAnnotations(partition.Annotations);
	}

	internal DataModelingPartitionTabular(DataModelingTable table, Partition partition)
		: base(table, GetPartitionProp(partition))
	{
		tabularPartition = partition;
	}
}
