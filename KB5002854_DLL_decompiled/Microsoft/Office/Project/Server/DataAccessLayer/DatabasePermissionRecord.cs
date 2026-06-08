namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class DatabasePermissionRecord : PermissionRecord<SqlDatabasePermission>
{
	private DatabasePermissionRecord()
	{
	}

	public static DatabasePermissionRecord GetInstance(SqlDatabasePermission permission, PermissionOperation operation, bool allowGrant = false)
	{
		DatabasePermissionRecord databasePermissionRecord = new DatabasePermissionRecord();
		databasePermissionRecord.Permission = permission;
		databasePermissionRecord.Operation = operation;
		databasePermissionRecord.AllowGrant = allowGrant;
		return databasePermissionRecord;
	}
}
