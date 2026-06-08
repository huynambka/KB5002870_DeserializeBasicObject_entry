using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

public class SPDataAccessPermissionManager : SPDatabaseObjectPermissionManager
{
	private string strFormatGrantPermissionToFunction = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nDECLARE @type char(2)\r\nSET @objname = '{0}'\r\n\r\nSELECT @type = SO.type \r\nFROM \r\n    sys.objects AS SO\r\nINNER JOIN \r\n    sys.schemas AS SS\r\nON \r\n    SO.schema_id = SS.schema_id\r\nWHERE \r\n    SO.name=@objname AND SS.name = '{1}'\r\n    \r\nIF @type = 'IF' \r\nBEGIN\r\n  SET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n  EXEC sp_executesql @query\r\n\r\n  SET @query = 'GRANT SELECT, UPDATE, DELETE ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n  EXEC sp_executesql @query\r\nEND\r\nELSE IF @type = 'TF'\r\nBEGIN\r\n    SET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n    EXEC sp_executesql @query\r\n    \r\n    SET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n    EXEC sp_executesql @query\r\nEND\r\nELSE IF @type = 'FN' OR @type = 'P'\r\nBEGIN\r\n    SET @query = 'GRANT EXECUTE ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n    EXEC sp_executesql @query\r\nEND";

	private string strFormatGrantPermissionToTable = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nSET @objname = '{0}'\r\n\r\nSET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\nEXEC sp_executesql @query\r\n\r\nSET @query = 'GRANT SELECT,INSERT ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\nEXEC sp_executesql @query";

	private string strFormatGrantPermissionToTVF = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nSET @objname = '{0}'\r\n\r\nSET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\nEXEC sp_executesql @query\r\n\r\nSET @query = 'GRANT SELECT, UPDATE, DELETE ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\nEXEC sp_executesql @query";

	private string strFormatGrantPermissionToUserType = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nSET @objname = '{0}'\r\n\r\nSET @query = 'GRANT EXECUTE ON TYPE::[{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\nEXEC sp_executesql @query\r\n\r\nSET @query = 'GRANT EXECUTE ON TYPE::[{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\nEXEC sp_executesql @query";

	private string SchemaName { get; set; }

	internal SPDataAccessPermissionManager(string schemaName)
	{
		SchemaName = schemaName;
	}

	public override string GetGrantPermissionScript(string name, DatabaseObjectType objType, string schemaName)
	{
		string text = null;
		string result = null;
		if (DatabaseObjectType.Function == objType || DatabaseObjectType.Procedure == objType)
		{
			text = strFormatGrantPermissionToFunction;
		}
		else if (DatabaseObjectType.TVF == objType)
		{
			text = strFormatGrantPermissionToTVF;
		}
		else if (DatabaseObjectType.UserDefinedType == objType)
		{
			text = strFormatGrantPermissionToUserType;
		}
		else if (objType == DatabaseObjectType.Table)
		{
			text = strFormatGrantPermissionToTable;
		}
		if (text != null)
		{
			result = string.Format(CultureInfo.InvariantCulture, text, new object[2] { name, schemaName });
		}
		return result;
	}
}
