using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003112 RID: 12562
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.34.0")]
	internal class DropAutoCreatedStats : SPContentDatabaseAction
	{
		// Token: 0x17009BE1 RID: 39905
		// (get) Token: 0x0601E4D9 RID: 124121 RVA: 0x00A792BC File Offset: 0x00A774BC
		public override string Description
		{
			get
			{
				return "Drop auto-created statistics.";
			}
		}

		// Token: 0x0601E4DA RID: 124122 RVA: 0x00A792C3 File Offset: 0x00A774C3
		public override void Upgrade()
		{
			if (!base.IsSqlAzure)
			{
				base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n    DECLARE @objectid int\r\n    DECLARE @indexid int\r\n    DECLARE @command varchar(8000)\r\n    DECLARE @baseCommand varchar(8000)\r\n    DECLARE @schemaname sysname\r\n    DECLARE @objectname sysname\r\n    DECLARE @statname sysname\r\n    DECLARE @indexname sysname\r\n    DECLARE @currentDdbId int\r\n    DECLARE @bNeedFullScan bit \r\n    SELECT @currentDdbId = DB_ID()\r\n    SELECT @bNeedFullScan = 0\r\n\r\n    -- Get all auto-created stats (for non-system tables 'S')\r\n    DECLARE statsToDrop CURSOR FORWARD_ONLY READ_ONLY FOR \r\n    SELECT\r\n        quotename(o.name),\r\n        quotename(s.name),\r\n        quotename(SCHEMA_NAME(o.schema_id))\r\n    FROM \r\n        sys.stats AS s\r\n    INNER JOIN \r\n        sys.objects AS o\r\n    ON \r\n        o.object_id = s.object_id\r\n    WHERE \r\n        (s.auto_created = 1) AND\r\n        o.type <> 'S' \r\n\r\n    -- Loop through the stats we want to drop.\r\n    OPEN statsToDrop\r\n    FETCH NEXT\r\n    FROM\r\n        statsToDrop\r\n    INTO \r\n        @objectname, \r\n        @statname,\r\n        @schemaname\r\n    WHILE @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @command = N'DROP STATISTICS ' + @schemaname + '.' + @objectname + '.' + @statname;\r\n        EXEC (@command)\r\n\r\n        FETCH NEXT\r\n        FROM\r\n            statsToDrop\r\n        INTO \r\n            @objectname, \r\n            @statname,\r\n            @schemaname\r\n        END\r\n    CLOSE statsToDrop\r\n    DEALLOCATE statsToDrop\r\n");
			}
		}

		// Token: 0x04019303 RID: 103171
		private const string sqlDropAutoStats = "\r\n    DECLARE @objectid int\r\n    DECLARE @indexid int\r\n    DECLARE @command varchar(8000)\r\n    DECLARE @baseCommand varchar(8000)\r\n    DECLARE @schemaname sysname\r\n    DECLARE @objectname sysname\r\n    DECLARE @statname sysname\r\n    DECLARE @indexname sysname\r\n    DECLARE @currentDdbId int\r\n    DECLARE @bNeedFullScan bit \r\n    SELECT @currentDdbId = DB_ID()\r\n    SELECT @bNeedFullScan = 0\r\n\r\n    -- Get all auto-created stats (for non-system tables 'S')\r\n    DECLARE statsToDrop CURSOR FORWARD_ONLY READ_ONLY FOR \r\n    SELECT\r\n        quotename(o.name),\r\n        quotename(s.name),\r\n        quotename(SCHEMA_NAME(o.schema_id))\r\n    FROM \r\n        sys.stats AS s\r\n    INNER JOIN \r\n        sys.objects AS o\r\n    ON \r\n        o.object_id = s.object_id\r\n    WHERE \r\n        (s.auto_created = 1) AND\r\n        o.type <> 'S' \r\n\r\n    -- Loop through the stats we want to drop.\r\n    OPEN statsToDrop\r\n    FETCH NEXT\r\n    FROM\r\n        statsToDrop\r\n    INTO \r\n        @objectname, \r\n        @statname,\r\n        @schemaname\r\n    WHILE @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @command = N'DROP STATISTICS ' + @schemaname + '.' + @objectname + '.' + @statname;\r\n        EXEC (@command)\r\n\r\n        FETCH NEXT\r\n        FROM\r\n            statsToDrop\r\n        INTO \r\n            @objectname, \r\n            @statname,\r\n            @schemaname\r\n        END\r\n    CLOSE statsToDrop\r\n    DEALLOCATE statsToDrop\r\n";
	}
}
