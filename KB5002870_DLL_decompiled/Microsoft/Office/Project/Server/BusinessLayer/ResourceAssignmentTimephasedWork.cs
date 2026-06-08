using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceAssignmentTimephasedWork : TimephasedWork, ITimephasedWork, IEnumerable<ITimephasedIntervalData>, IEnumerable, IAssignmentWithUtilization
{
	public string Name { get; private set; }

	public Guid Id { get; private set; }

	public int UtilizationSetting { get; private set; }

	internal ResourceAssignmentTimephasedWork(IEnumerable<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> assignmentRows, Guid id, string name)
		: base(assignmentRows.Select((ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow row) => new DataRowTimephasedInterval(row)))
	{
		Id = id;
		Name = name;
		UtilizationSetting = (int)assignmentRows.First().UtilSetting;
	}
}
