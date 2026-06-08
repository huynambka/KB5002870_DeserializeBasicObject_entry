namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal enum RefreshEpmStage
{
	Starting,
	PurgeDatabase,
	InitialEpmMessages,
	LookupTables,
	CustomFields,
	Resources,
	Workflow,
	Projects,
	CommitedSolutions,
	TimesheetAssignments,
	Done
}
