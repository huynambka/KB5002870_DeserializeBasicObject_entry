namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal abstract class SqlPermissionInfo
{
	private string _sqlString;

	public string Type { get; private set; }

	protected SqlPermissionInfo(string sqlString, string permissionType)
	{
		_sqlString = sqlString;
		Type = permissionType;
	}

	public override string ToString()
	{
		return _sqlString;
	}

	public static implicit operator string(SqlPermissionInfo permission)
	{
		return permission._sqlString;
	}
}
