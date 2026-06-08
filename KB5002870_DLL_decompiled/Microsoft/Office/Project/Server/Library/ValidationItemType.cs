using System;

namespace Microsoft.Office.Project.Server.Library;

[Flags]
public enum ValidationItemType
{
	ProjectData = 1,
	ProjectWssData = 2,
	Resource = 4,
	User = 8,
	CustomField = 0x10,
	ReportingTimetable = 0x20,
	Timesheet = 0x40,
	TimesheetClass = 0x80,
	TimesheetStatus = 0x100,
	TimesheetPeriod = 0x200,
	TimesheetPeriodStatus = 0x400,
	LookupTable = 0x800,
	Calendar = 0x1000,
	WorkflowPhases = 0x2000,
	WorkflowStages = 0x4000,
	EnterpriseProjectTypes = 0x8000,
	ProjectWorkflowStatusData = 0x10000,
	TimesheetCustomField = 0x20000,
	CommitData = 0x40000,
	All = 0xFFFFFF
}
