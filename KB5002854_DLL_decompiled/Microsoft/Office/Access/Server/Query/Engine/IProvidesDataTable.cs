using System.Data;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal interface IProvidesDataTable
{
	DataTable GetDataTable(ExecutionContext executionContext, BranchContext branchContext);
}
