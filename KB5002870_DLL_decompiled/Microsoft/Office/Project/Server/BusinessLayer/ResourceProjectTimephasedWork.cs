using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceProjectTimephasedWork : TimephasedWork, ITimephasedWork, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	public string Name { get; private set; }

	public Guid Id { get; private set; }

	internal ResourceProjectTimephasedWork(IEnumerable<ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow> assignmentRows, Guid id, string name)
		: base(assignmentRows.Select((ReportingResourceCapacityPlanningDataSet.ResourceProjectDataRow row) => new DataRowTimephasedInterval(row)))
	{
		Id = id;
		Name = name;
	}
}
