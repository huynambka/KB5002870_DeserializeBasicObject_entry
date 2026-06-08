using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class GridDataSetProvider
{
	protected const string IntervalPrefix = "interval";

	private DataSet _dataset;

	protected string CapacityUIString { get; private set; }

	protected string AvailabilityUIString { get; private set; }

	protected CapacityPlanningDataProvider DataProvider { get; private set; }

	internal DataSet Data
	{
		get
		{
			if (_dataset == null)
			{
				_dataset = CreateDatasetStructure();
				ProcessData();
			}
			return _dataset.Copy();
		}
	}

	protected DataTable TimephasedTable => _dataset.Tables[1];

	protected DataRow CreateTimephasedRow(bool add, string projectName, string resourceName, string rowType, Guid projUid, Guid resUid, string utilization)
	{
		DataRow dataRow = TimephasedTable.NewRow();
		dataRow[0] = PSUtility.NewSequentialUid();
		dataRow[1] = projectName;
		dataRow[2] = resourceName;
		dataRow[3] = rowType;
		dataRow[4] = projUid;
		dataRow[5] = resUid;
		dataRow[6] = utilization;
		if (add)
		{
			TimephasedTable.Rows.Add(dataRow);
		}
		return dataRow;
	}

	protected bool AddTimephasedDataToRow(DataRow row, IEnumerable<ITimephasedIntervalData> data, DataRow availabilityRow = null)
	{
		bool result = false;
		foreach (ITimephasedIntervalData datum in data)
		{
			TimephasedPeriod timephasedPeriodByDate = DataProvider.GetTimephasedPeriodByDate(datum.Date);
			string columnName = "interval" + timephasedPeriodByDate.Index;
			double num = (row.IsNull(columnName) ? 0.0 : ((double)row[columnName]));
			double num2 = datum.Value;
			if (!DataProvider.IsFTE)
			{
				num2 *= (double)(WorkConverter.WorkUnitsPerMinute * 60);
			}
			if (num2 > 0.0)
			{
				result = true;
				if (availabilityRow != null)
				{
					availabilityRow[columnName] = (double)availabilityRow[columnName] - num2;
				}
			}
			row[columnName] = num + num2;
		}
		return result;
	}

	internal GridDataSetProvider(CapacityPlanningDataProvider dataProvider)
	{
		DataProvider = dataProvider;
		CapacityUIString = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
		AvailabilityUIString = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_AVAILABILITY");
	}

	protected virtual DataSet CreateDatasetStructure()
	{
		DataSet dataSet = new DataSet("CapacityPlanning");
		DataTable datesTable = dataSet.Tables.Add("Dates");
		datesTable.Columns.Add("StartDate", typeof(DateTime));
		datesTable.Columns.Add("EndDate", typeof(DateTime));
		datesTable.Columns.Add("IntervalName", typeof(string));
		DataTable timephasedDataTable = dataSet.Tables.Add("TimephasedData");
		timephasedDataTable.Columns.Add("AssignmentUID", typeof(Guid));
		timephasedDataTable.Columns.Add("ProjectName", typeof(string));
		timephasedDataTable.Columns.Add("ResourceName", typeof(string));
		timephasedDataTable.Columns.Add("RowType", typeof(string));
		timephasedDataTable.Columns.Add("ProjectUID", typeof(Guid));
		timephasedDataTable.Columns.Add("ResourceUID", typeof(Guid));
		timephasedDataTable.Columns.Add("Utilization", typeof(string));
		DataProvider.Intervals.Apply(delegate(TimephasedPeriod interval)
		{
			string text = "interval" + interval.Index;
			datesTable.Rows.Add(interval.Start, interval.End, text);
			timephasedDataTable.Columns.Add(BuildTimephasedColumn(text));
		});
		return dataSet;
	}

	private void ProcessData()
	{
		Dictionary<Guid, ITimephasedWorkCollection> dictionary = DataProvider.WorkCollections.ToDictionary((ITimephasedWorkCollection workColl) => workColl.Id);
		foreach (IResourceCapacity resourceCapacity in DataProvider.ResourceCapacities)
		{
			if (!dictionary.TryGetValue(resourceCapacity.ResourceUid, out var value))
			{
				value = null;
			}
			AddRowsForResource(resourceCapacity, value);
		}
	}

	protected static DataColumn BuildTimephasedColumn(string columnName)
	{
		DataColumn dataColumn = new DataColumn(columnName, typeof(double));
		dataColumn.DefaultValue = 0.0;
		return dataColumn;
	}

	protected abstract void AddRowsForResource(IResourceCapacity capacityData, ITimephasedWorkCollection workCollection);
}
