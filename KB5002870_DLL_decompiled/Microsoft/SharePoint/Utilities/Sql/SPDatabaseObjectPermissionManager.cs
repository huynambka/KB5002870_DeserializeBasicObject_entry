namespace Microsoft.SharePoint.Utilities.Sql;

public abstract class SPDatabaseObjectPermissionManager
{
	public abstract string GetGrantPermissionScript(string name, DatabaseObjectType objType, string schemaName);
}
