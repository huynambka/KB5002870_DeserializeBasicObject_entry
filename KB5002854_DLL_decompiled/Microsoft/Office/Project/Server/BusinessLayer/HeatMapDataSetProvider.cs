using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class HeatMapDataSetProvider : GridDataSetProvider
{
	internal HeatMapDataSetProvider(CapacityPlanningDataProvider dataProvider)
		: base(dataProvider)
	{
	}

	protected override DataSet CreateDatasetStructure()
	{
		DataSet dataSet = base.CreateDatasetStructure();
		DataColumn[] columns = base.DataProvider.Intervals.Select((TimephasedPeriod interval) => GridDataSetProvider.BuildTimephasedColumn("Hidden" + interval.Index)).ToArray();
		dataSet.Tables[1].Columns.AddRange(columns);
		return dataSet;
	}

	protected override void AddRowsForResource(IResourceCapacity capacityData, ITimephasedWorkCollection workCollection)
	{
		if (workCollection != null)
		{
			foreach (ITimephasedWork item in workCollection)
			{
				DataRow dataRow = CreateTimephasedRow(add: true, item.Name, workCollection.Name, "ProjectGroup", item.Id, workCollection.Id, string.Empty);
				if (!AddTimephasedDataToRow(dataRow, item))
				{
					dataRow["ProjectName"] = string.Empty;
				}
				AddCapacityDataToHiddenColumns(dataRow, capacityData);
			}
			return;
		}
		DataRow row = CreateTimephasedRow(add: true, string.Empty, capacityData.ResourceName, "ResourceGroup", Guid.Empty, capacityData.ResourceUid, string.Empty);
		AddCapacityDataToHiddenColumns(row, capacityData);
	}

	private void AddCapacityDataToHiddenColumns(DataRow row, IResourceCapacity capacityData)
	{
		foreach (ITimephasedIntervalData capacityDatum in capacityData)
		{
			TimephasedPeriod timephasedPeriodByDate = base.DataProvider.GetTimephasedPeriodByDate(capacityDatum.Date);
			row["Hidden" + timephasedPeriodByDate.Index] = (base.DataProvider.IsFTE ? capacityDatum.Value : (capacityDatum.Value * (double)WorkConverter.WorkUnitsPerMinute * 60.0));
		}
	}
}
