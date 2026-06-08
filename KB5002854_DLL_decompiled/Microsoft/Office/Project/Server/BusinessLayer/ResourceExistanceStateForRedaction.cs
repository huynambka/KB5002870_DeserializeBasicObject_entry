namespace Microsoft.Office.Project.Server.BusinessLayer;

internal enum ResourceExistanceStateForRedaction : byte
{
	NotFound,
	ExistsInResourcesTable,
	ExistsInOtherTable
}
