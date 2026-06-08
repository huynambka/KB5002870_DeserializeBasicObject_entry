using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public class OverrideCollection
{
	private List<DataSourceOverride> dataSourceOverrides = new List<DataSourceOverride>();

	private List<PartitionOverride> partitionOverrides = new List<PartitionOverride>();

	private List<ColumnOverride> columnOverrides = new List<ColumnOverride>();

	private MetadataObject scopeObject;

	public MetadataObject Scope
	{
		get
		{
			return scopeObject;
		}
		set
		{
			if (value != null && !ObjectTreeHelper.SupportsRefresh(value.ObjectType))
			{
				throw new ArgumentException(TomSR.Exception_OverridesScopeObjectDoesntSupportRefresh(Utils.GetUserFriendlyNameOfObjectType(value.ObjectType)), "Scope");
			}
			scopeObject = value;
		}
	}

	internal ObjectPath ScopePath { get; set; }

	public ICollection<DataSourceOverride> DataSources => dataSourceOverrides;

	public ICollection<PartitionOverride> Partitions => partitionOverrides;

	public ICollection<ColumnOverride> Columns => columnOverrides;

	internal OverrideCollection Clone()
	{
		OverrideCollection overrideCollection = new OverrideCollection();
		overrideCollection.Scope = Scope;
		foreach (DataSourceOverride dataSourceOverride in dataSourceOverrides)
		{
			overrideCollection.DataSources.Add(dataSourceOverride);
		}
		foreach (ColumnOverride columnOverride in columnOverrides)
		{
			overrideCollection.Columns.Add(columnOverride);
		}
		foreach (PartitionOverride partitionOverride in partitionOverrides)
		{
			overrideCollection.Partitions.Add(partitionOverride);
		}
		return overrideCollection;
	}
}
