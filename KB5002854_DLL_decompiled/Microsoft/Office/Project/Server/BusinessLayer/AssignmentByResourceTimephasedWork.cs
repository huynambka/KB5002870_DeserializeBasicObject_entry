using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AssignmentByResourceTimephasedWork : TimephasedWork, ITimephasedWork, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow _row;

	public string Name => _row.ResourceName;

	public Guid Id => _row.ResourceUID;

	internal AssignmentByResourceTimephasedWork(IEnumerable<ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow> assignmentRows)
		: base(assignmentRows.Select((ReportingResourceCapacityPlanningDataSet.AssignmentByResourceDataRow row) => new DataRowTimephasedInterval(row)))
	{
		_row = assignmentRows.First();
	}
}
