using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DataRowTimephasedInterval : ITimephasedIntervalData
{
	private struct DataRowTimephasedIntervalColumnNames
	{
		internal string DateColumn;

		internal string ValueColumn;
	}

	private static Dictionary<Type, DataRowTimephasedIntervalColumnNames> _columnNameMap = GetStaticColumnNameMap();

	private DataRow _row;

	private DataRowTimephasedIntervalColumnNames _columnNames;

	public DateTime Date => (DateTime)_row[_columnNames.DateColumn];

	public double Value
	{
		get
		{
			if (!_row.IsNull(_columnNames.ValueColumn))
			{
				return System.Convert.ToDouble(_row[_columnNames.ValueColumn]);
			}
			return 0.0;
		}
	}

	private static Dictionary<Type, DataRowTimephasedIntervalColumnNames> GetStaticColumnNameMap()
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		Dictionary<Type, DataRowTimephasedIntervalColumnNames> dictionary = new Dictionary<Type, DataRowTimephasedIntervalColumnNames>();
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.CapacityDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.CapacityData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.CapacityData.CapacityColumn.ColumnName
		});
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.CapacitySumDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.CapacitySumData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.CapacitySumData.CapacityColumn.ColumnName
		});
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.AssignmentByProjectDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.AssignmentByProjectData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.AssignmentByProjectData.AssignmentWorkColumn.ColumnName
		});
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.AssignmentByResourceData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.AssignmentByResourceData.AssignmentWorkColumn.ColumnName
		});
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.TimesheetDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.TimesheetData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.TimesheetData.TimesheetWorkColumn.ColumnName
		});
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.ResourceAssignmentData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.ResourceAssignmentData.AssignmentWorkColumn.ColumnName
		});
		dictionary.Add(typeof(ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow), new DataRowTimephasedIntervalColumnNames
		{
			DateColumn = reportingResourceCapacityPlanningDataSet.ResourceProjectData.TimeByDayColumn.ColumnName,
			ValueColumn = reportingResourceCapacityPlanningDataSet.ResourceProjectData.WorkColumn.ColumnName
		});
		return dictionary;
	}

	internal DataRowTimephasedInterval(DataRow row)
	{
		if (!_columnNameMap.TryGetValue(row.GetType(), out _columnNames))
		{
			throw new ArgumentException("Unsupported DataRow type: " + row.GetType().Name);
		}
		_row = row;
	}
}
