using System;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingPartition : IDataModelingObject, IDisposable
{
	private DataModelingTable table;

	private DataModelingQueryPropertiesAnnotation partitionMetadata;

	public abstract string ID { get; }

	public string Name
	{
		get
		{
			return GetName();
		}
		set
		{
			string name = GetName();
			SetNameInMetadata(value);
			OnPropertyChanged(() => Name, name);
		}
	}

	public abstract string Description { get; set; }

	public abstract long EstimatedRows { get; }

	public abstract long EstimatedSize { get; }

	public abstract DateTime LastProcessed { get; }

	public abstract AnalysisState State { get; }

	public string Query
	{
		get
		{
			return GetQuery();
		}
		set
		{
			string query = GetQuery();
			SetQueryInMetadata(value);
			OnPropertyChanged(() => Query, query);
		}
	}

	public string DataSourceID
	{
		get
		{
			return GetDataSourceID();
		}
		set
		{
			string dataSourceID = GetDataSourceID();
			SetDataSourceIDInMetadata(value);
			OnPropertyChanged(() => Query, dataSourceID);
		}
	}

	public DataModelingTable Table => table;

	public DataModelingQueryPropertiesAnnotation PartitionMetadata => partitionMetadata;

	public DirectQueryUsage QueryUsage
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GetQueryUsage();
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			DirectQueryUsage queryUsage = GetQueryUsage();
			SetQueryUsageInMetadata(value);
			OnPropertyChanged(() => QueryUsage, queryUsage);
		}
	}

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	protected abstract string GetName();

	protected abstract void SetNameInMetadata(string name);

	protected abstract string GetQuery();

	protected abstract void SetQueryInMetadata(string value);

	protected abstract string GetDataSourceID();

	protected abstract void SetDataSourceIDInMetadata(string value);

	protected abstract DirectQueryUsage GetQueryUsage();

	protected abstract void SetQueryUsageInMetadata(DirectQueryUsage value);

	protected abstract void WriteToAnnotation(DataModelingQueryPropertiesAnnotation obj);

	private void PartitionMetadata_PropertyChanged(DataModelingQueryPropertiesAnnotation obj)
	{
		WriteToAnnotation(obj);
		OnPropertyChanged(() => PartitionMetadata, null);
	}

	private void OnPropertyChanged(Expression<Func<object>> property, object oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(NotifyHelper.Name<object>(property), oldValue));
		}
	}

	protected DataModelingPartition(DataModelingTable table, DataModelingQueryPropertiesAnnotation partitionProp)
	{
		this.table = table;
		if (partitionProp != null)
		{
			partitionMetadata = partitionProp;
		}
		else
		{
			partitionMetadata = new DataModelingQueryPropertiesAnnotation();
		}
		partitionMetadata.PropertyChanged += PartitionMetadata_PropertyChanged;
	}

	public abstract void AddToParent();

	public abstract void Drop();

	public abstract void ScheduleUpdate();

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
