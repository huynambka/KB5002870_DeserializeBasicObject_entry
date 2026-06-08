using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CEA RID: 11498
	public class SPDataAccessPermissionManager : SPDatabaseObjectPermissionManager
	{
		// Token: 0x0601BD54 RID: 114004 RVA: 0x00975E83 File Offset: 0x00974083
		internal SPDataAccessPermissionManager(string schemaName)
		{
			this.SchemaName = schemaName;
		}

		// Token: 0x17009130 RID: 37168
		// (get) Token: 0x0601BD55 RID: 114005 RVA: 0x00975EBE File Offset: 0x009740BE
		// (set) Token: 0x0601BD56 RID: 114006 RVA: 0x00975EC6 File Offset: 0x009740C6
		private string SchemaName { get; set; }

		// Token: 0x0601BD57 RID: 114007 RVA: 0x00975ED0 File Offset: 0x009740D0
		public override string GetGrantPermissionScript(string name, DatabaseObjectType objType, string schemaName)
		{
			string text = null;
			string text2 = null;
			if (DatabaseObjectType.Function == objType || DatabaseObjectType.Procedure == objType)
			{
				text = this.strFormatGrantPermissionToFunction;
			}
			else if (DatabaseObjectType.TVF == objType)
			{
				text = this.strFormatGrantPermissionToTVF;
			}
			else if (DatabaseObjectType.UserDefinedType == objType)
			{
				text = this.strFormatGrantPermissionToUserType;
			}
			else if (objType == DatabaseObjectType.Table)
			{
				text = this.strFormatGrantPermissionToTable;
			}
			if (text != null)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, text, new object[] { name, schemaName });
			}
			return text2;
		}

		// Token: 0x040174E2 RID: 95458
		private string strFormatGrantPermissionToFunction = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nDECLARE @type char(2)\r\nSET @objname = '{0}'\r\n\r\nSELECT @type = SO.type \r\nFROM \r\n    sys.objects AS SO\r\nINNER JOIN \r\n    sys.schemas AS SS\r\nON \r\n    SO.schema_id = SS.schema_id\r\nWHERE \r\n    SO.name=@objname AND SS.name = '{1}'\r\n    \r\nIF @type = 'IF' \r\nBEGIN\r\n  SET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n  EXEC sp_executesql @query\r\n\r\n  SET @query = 'GRANT SELECT, UPDATE, DELETE ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n  EXEC sp_executesql @query\r\nEND\r\nELSE IF @type = 'TF'\r\nBEGIN\r\n    SET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n    EXEC sp_executesql @query\r\n    \r\n    SET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n    EXEC sp_executesql @query\r\nEND\r\nELSE IF @type = 'FN' OR @type = 'P'\r\nBEGIN\r\n    SET @query = 'GRANT EXECUTE ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n    EXEC sp_executesql @query\r\nEND";

		// Token: 0x040174E3 RID: 95459
		private string strFormatGrantPermissionToTable = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nSET @objname = '{0}'\r\n\r\nSET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\nEXEC sp_executesql @query\r\n\r\nSET @query = 'GRANT SELECT,INSERT ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\nEXEC sp_executesql @query";

		// Token: 0x040174E4 RID: 95460
		private string strFormatGrantPermissionToTVF = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nSET @objname = '{0}'\r\n\r\nSET @query = 'GRANT SELECT ON [{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\nEXEC sp_executesql @query\r\n\r\nSET @query = 'GRANT SELECT, UPDATE, DELETE ON [{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\nEXEC sp_executesql @query";

		// Token: 0x040174E5 RID: 95461
		private string strFormatGrantPermissionToUserType = "\r\nDECLARE @objname sysname\r\nDECLARE @query NVARCHAR(max)\r\nSET @objname = '{0}'\r\n\r\nSET @query = 'GRANT EXECUTE ON TYPE::[{1}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\nEXEC sp_executesql @query\r\n\r\nSET @query = 'GRANT EXECUTE ON TYPE::[{1}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\nEXEC sp_executesql @query";
	}
}
