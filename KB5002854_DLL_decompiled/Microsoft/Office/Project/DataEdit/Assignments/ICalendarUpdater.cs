using Microsoft.Office.Project.DataEdit.Tasks;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal interface ICalendarUpdater
{
	void UpdateCalendars();

	AssnCntr GetUpdatedAssnCntr();

	TaskCntr GetUpdatedTaskCntr();
}
