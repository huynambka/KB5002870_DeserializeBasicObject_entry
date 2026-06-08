namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingTablePermission
{
	public string AllowedRowsExpression { get; set; }

	public string RoleId { get; internal set; }

	public string Id { get; protected set; }
}
