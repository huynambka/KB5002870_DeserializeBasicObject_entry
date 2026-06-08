namespace Microsoft.Office.Server.Data.Sql;

public abstract class SPDatabaseObjectPermissionManager
{
	public abstract string GetGrantPermissionScript(string name, DatabaseObjectType objType, string schemaName);
}
