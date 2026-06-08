using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DataTableMapping : ICloneable, IDiffable
{
	private List<DataColumnMapping> columnMappings = new List<DataColumnMapping>();

	private DataColumnMapping masterTimeColumn;

	private DateAggregationTypes dateAggregationType;

	private int calendarStartMonth;

	[XmlArray]
	public List<DataColumnMapping> ColumnMappings => columnMappings;

	[XmlAttribute]
	public DateAggregationTypes DateAggregationType
	{
		get
		{
			return dateAggregationType;
		}
		set
		{
			dateAggregationType = value;
		}
	}

	[XmlElement]
	public DataColumnMapping MasterTimeColumn
	{
		get
		{
			return masterTimeColumn;
		}
		set
		{
			masterTimeColumn = value;
		}
	}

	[XmlAttribute]
	public int CalendarStartMonth
	{
		get
		{
			return calendarStartMonth;
		}
		set
		{
			calendarStartMonth = value;
		}
	}

	public DataTableMapping(DataTableMapping dataTableMapping)
	{
		masterTimeColumn = dataTableMapping.masterTimeColumn;
		calendarStartMonth = dataTableMapping.calendarStartMonth;
		dateAggregationType = dataTableMapping.dateAggregationType;
		if (dataTableMapping.columnMappings == null)
		{
			return;
		}
		foreach (DataColumnMapping columnMapping in dataTableMapping.columnMappings)
		{
			DataColumnMapping item = new DataColumnMapping(columnMapping);
			columnMappings.Add(item);
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DataTableMapping dataTableMapping))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("DataTableMapping_CalendarStartMonth", Helper.GetCurrentUICulture()), CalendarStartMonth, dataTableMapping.CalendarStartMonth);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataTableMapping_DateAggregationType", Helper.GetCurrentUICulture()), DateAggregationType, dataTableMapping.DateAggregationType);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataTableMapping_MasterTimeColumn", Helper.GetCurrentUICulture()), MasterTimeColumn, dataTableMapping.MasterTimeColumn);
		Helper.GetNameDelegate getNameDelegate = (object o) => (o != null) ? o.ToString() : "";
		diffCollection.AddRange(Helper.CheckGenericCollectionDiff(ColumnMappings, dataTableMapping.ColumnMappings, getNameDelegate));
		return diffCollection;
	}

	public virtual object Clone()
	{
		return new DataTableMapping(this);
	}

	public DataTableMapping()
	{
		dateAggregationType = DateAggregationTypes.Year;
		calendarStartMonth = 0;
		masterTimeColumn = null;
	}
}
