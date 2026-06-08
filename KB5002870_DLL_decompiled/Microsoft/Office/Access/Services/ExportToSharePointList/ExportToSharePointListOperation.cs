namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal enum ExportToSharePointListOperation
{
	Unknown = 0,
	PrepareSharePointLists = 1,
	PrepareSharePointFields = 2,
	PerformImageExport = 3,
	PerformDataExport = 4,
	PerformLookupWrapup = 5,
	PerformIndexWrapup = 6,
	CompleteExportWithFailure = 7,
	FinishExport = 8,
	NoOperation = 98
}
