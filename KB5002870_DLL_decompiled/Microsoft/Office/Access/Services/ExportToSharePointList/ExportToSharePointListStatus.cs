namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal enum ExportToSharePointListStatus
{
	Unknown = 0,
	Created = 1,
	Created_PrepareFields = 2,
	ExportStarted = 3,
	ExportStarted_AppData = 4,
	ExportDataCompleted = 5,
	ExportDataCompleted_SwitchIndex = 6,
	ExportWrapupCompleted = 7,
	ExportFinished = 8,
	ExportFinishedWithError = 9,
	ExportFailed = 98,
	WorkItemReadyToCleanUp = 99
}
