namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class SqlDatabasePermission : SqlPermissionInfo
{
	public static readonly SqlDatabasePermission Alter = new SqlDatabasePermission("ALTER", "AL");

	public static readonly SqlDatabasePermission CreateTable = new SqlDatabasePermission("CREATE TABLE", "CRTB");

	public static readonly SqlDatabasePermission CreateType = new SqlDatabasePermission("CREATE TYPE", "CRTY");

	public static readonly SqlDatabasePermission CreateView = new SqlDatabasePermission("CREATE VIEW", "CRVW");

	public static readonly SqlDatabasePermission CreateFunction = new SqlDatabasePermission("CREATE FUNCTION", "CRFN");

	public static readonly SqlDatabasePermission CreateProcedure = new SqlDatabasePermission("CREATE PROCEDURE", "CRPR");

	public static readonly SqlDatabasePermission CreateRole = new SqlDatabasePermission("CREATE ROLE", "CRRL");

	public static readonly SqlDatabasePermission CreateSchema = new SqlDatabasePermission("CREATE SCHEMA", "CRSM");

	public static readonly SqlDatabasePermission Delete = new SqlDatabasePermission("DELETE", "DL");

	public static readonly SqlDatabasePermission Execute = new SqlDatabasePermission("EXECUTE", "EX");

	public static readonly SqlDatabasePermission Insert = new SqlDatabasePermission("INSERT", "IN");

	public static readonly SqlDatabasePermission Select = new SqlDatabasePermission("SELECT", "SL");

	public static readonly SqlDatabasePermission Update = new SqlDatabasePermission("UPDATE", "UP");

	public static readonly SqlDatabasePermission ViewDefinition = new SqlDatabasePermission("VIEW DEFINITION", "VW");

	public static readonly SqlDatabasePermission References = new SqlDatabasePermission("REFERENCES", "RF");

	public static readonly SqlDatabasePermission ViewDatabaseState = new SqlDatabasePermission("VIEW DATABASE STATE", "VWDS");

	public static readonly SqlDatabasePermission Showplan = new SqlDatabasePermission("SHOWPLAN", "SPLN");

	private SqlDatabasePermission(string sqlString, string permissionType)
		: base(sqlString, permissionType)
	{
	}
}
