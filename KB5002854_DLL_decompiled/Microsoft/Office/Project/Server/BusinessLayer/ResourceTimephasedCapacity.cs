using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceTimephasedCapacity : IResourceCapacity, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private ReportingResourceCapacityPlanningDataSet.CapacityDataRow _row;

	private IEnumerable<ITimephasedIntervalData> _capacityData;

	public Guid ResourceUid
	{
		get
		{
			if (_row == null)
			{
				return Guid.Empty;
			}
			return _row.ResourceUID;
		}
	}

	public string ResourceName
	{
		get
		{
			if (_row == null || _row.IsResourceNameNull())
			{
				return string.Empty;
			}
			return _row.ResourceName;
		}
	}

	internal ResourceTimephasedCapacity(IEnumerable<ReportingResourceCapacityPlanningDataSet.CapacityDataRow> capacityRows)
	{
		_row = capacityRows.FirstOrDefault();
		if (_row == null)
		{
			throw new ArgumentException("capacityRows must be non-null and non-empty");
		}
		_capacityData = capacityRows.Select((Func<ReportingResourceCapacityPlanningDataSet.CapacityDataRow, ITimephasedIntervalData>)((ReportingResourceCapacityPlanningDataSet.CapacityDataRow row) => new DataRowTimephasedInterval(row)));
	}

	internal ResourceTimephasedCapacity(ReportingResourceCapacityPlanningDataSet.CapacitySumDataDataTable capacitySumTable)
	{
		_capacityData = capacitySumTable.Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacitySumDataRow>().Select((Func<ReportingResourceCapacityPlanningDataSet.CapacitySumDataRow, ITimephasedIntervalData>)((ReportingResourceCapacityPlanningDataSet.CapacitySumDataRow row) => new DataRowTimephasedInterval(row))).ToArray();
	}

	public IEnumerator<ITimephasedIntervalData> GetEnumerator()
	{
		return _capacityData.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
