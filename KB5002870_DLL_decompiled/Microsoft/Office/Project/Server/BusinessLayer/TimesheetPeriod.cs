using System;
using System.Data;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetPeriod
{
	private DataRow PeriodRow { get; set; }

	public TimesheetEnum.PeriodState PeriodState => (TimesheetEnum.PeriodState)PeriodRow.Field<byte>("WPRD_STATE_ENUM");

	public Guid PeriodUid => PeriodRow.Field<Guid>("WPRD_UID");

	public string Name => PeriodRow.Field<string>("WPRD_NAME");

	public DateTime Start => PeriodRow.Field<DateTime>("WPRD_START_DATE");

	public DateTime Finish => PeriodRow.Field<DateTime>("WPRD_FINISH_DATE");

	public TimesheetPeriod(DataRow period)
	{
		PeriodRow = period;
	}
}
