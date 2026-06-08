namespace Microsoft.ProjectServer.Client;

public enum ProjectType
{
	MinRequestValue = 0,
	NotSpecified = -1,
	Project = 0,
	Template = 1,
	Global = 2,
	ResGlobal = 3,
	LightWeightProject = 4,
	InsertedProject = 5,
	MasterProject = 6,
	TimesheetAdminProject = 7,
	NewProject = 100,
	NewTemplate = 101,
	NewGlobal = 102,
	NewResGlobal = 103,
	InactiveProject = 1000,
	InactiveTemplate = 1001,
	InactiveGlobal = 1002,
	NewOffset = 100,
	InactiveOffset = 1000,
	MaxRequestValue = 101
}
