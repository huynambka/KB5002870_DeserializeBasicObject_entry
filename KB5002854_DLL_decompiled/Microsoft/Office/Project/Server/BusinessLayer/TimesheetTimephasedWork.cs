using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetTimephasedWork : TimephasedWork, ITimesheetWork, ITimephasedWork, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private string _timesheetNameFmtStr = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_TIMESHEET_NAME");

	private ReportingResourceCapacityPlanningDataSet.TimesheetDataRow _row;

	public string Name { get; private set; }

	public Guid Id => _row.TimesheetUID;

	public DateTime TimesheetStart => _row.StartDate;

	public DateTime TimesheetEnd => _row.EndDate;

	internal TimesheetTimephasedWork(IEnumerable<ReportingResourceCapacityPlanningDataSet.TimesheetDataRow> timesheetRows, TextConverter textConv, int index)
		: base(timesheetRows.Select((ReportingResourceCapacityPlanningDataSet.TimesheetDataRow row) => new DataRowTimephasedInterval(row)))
	{
		_row = timesheetRows.First();
		Name = string.Format(_timesheetNameFmtStr, index, textConv.Date.ToString(TimesheetStart, DateFormatType.ShortDate), textConv.Date.ToString(TimesheetEnd, DateFormatType.ShortDate));
	}
}
