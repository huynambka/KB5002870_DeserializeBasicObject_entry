namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class PermissionRecord<T>
{
	public T Permission { get; protected set; }

	public PermissionOperation Operation { get; protected set; }

	public bool AllowGrant { get; protected set; }

	public char OperationSymbol => Operation.GetOperationSymbol(AllowGrant);

	protected PermissionRecord()
	{
	}
}
