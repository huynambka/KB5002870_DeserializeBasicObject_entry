using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDatabaseAction : SPAction
{
	private const int DefaultScriptCommandTimeout = 0;

	protected internal abstract ISqlSession SqlSession { get; }

	protected SPDatabaseSequence SPDatabaseSequence => base.SPSequence as SPDatabaseSequence;

	protected virtual ISchemaUpgradeAction SchemaUpgradeActionDelegate => null;

	protected internal void ExecuteSql(string sql)
	{
		ExecuteSql(sql, 0);
	}

	protected internal void ExecuteSql(string sql, int commandTimeout)
	{
		if (sql == null)
		{
			throw new ArgumentNullException("sql");
		}
		using StringReader textReader = new StringReader(sql);
		SqlSession.ExecuteScript(textReader, commandTimeout);
	}

	internal void ExecuteSql(StreamReader sqlReader, int commandTimeout)
	{
		if (sqlReader == null)
		{
			throw new ArgumentNullException("sqlReader");
		}
		SqlSession.ExecuteScript(sqlReader, commandTimeout);
	}

	public override void Commit()
	{
		if (SqlSession != null)
		{
			SqlSession.Commit();
		}
	}

	public override void Rollback()
	{
		if (SqlSession != null)
		{
			SqlSession.Rollback();
		}
	}

	public override void Dispose()
	{
		try
		{
			if (SqlSession != null)
			{
				SqlSession.Dispose();
			}
		}
		finally
		{
			base.Dispose();
		}
	}

	protected void DropProc(string sprocName)
	{
		DropProc(sprocName, "dbo");
	}

	internal void DropProc(string sprocName, string schemaName)
	{
		base.Log.DebugTag(2458308u, string.Format(CultureInfo.InvariantCulture, "Dropping stored procedure " + schemaName + "." + sprocName + "."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE name = N'" + sprocName + "' AND type = N'P') DROP PROCEDURE [{0}].[" + sprocName + "]", new object[1] { schemaName }));
	}

	protected void DropIndex(string tableName, string indexName)
	{
		DropIndex(tableName, indexName, "dbo");
	}

	internal void DropIndex(string tableName, string indexName, string schemaName)
	{
		base.Log.DebugTag(2458309u, string.Format(CultureInfo.InvariantCulture, "Dropping index " + schemaName + "." + tableName + "." + indexName));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'[{0}].[" + tableName + "]')AND name = N'" + indexName + "') DROP INDEX [{0}].[" + tableName + "].[" + indexName + "]", new object[1] { schemaName }));
	}

	protected void DropFunction(string functionName)
	{
		DropFunction(functionName, "dbo");
	}

	internal void DropFunction(string functionName, string schemaName)
	{
		base.Log.DebugTag(2458310u, string.Format(CultureInfo.InvariantCulture, "Dropping function " + schemaName + "." + functionName + "."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[" + functionName + "]') AND (OBJECTPROPERTY(id, N'IsScalarFunction') = 1 OR OBJECTPROPERTY(id, N'IsTableFunction') = 1 OR OBJECTPROPERTY(id, N'IsInlineFunction') = 1)) DROP FUNCTION [{0}].[" + functionName + "]", new object[1] { schemaName }));
	}

	protected void DropTrigger(string trigName)
	{
		DropTrigger(trigName, "dbo");
	}

	internal void DropTrigger(string trigName, string schemaName)
	{
		base.Log.DebugTag(2458311u, string.Format(CultureInfo.InvariantCulture, "Dropping trigger " + schemaName + "." + trigName + "."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[" + trigName + "]') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER [{0}].[" + trigName + "]", new object[1] { schemaName }));
	}

	protected void DropTable(string tableName)
	{
		DropTable(tableName, "dbo");
	}

	internal void DropTable(string tableName, string schemaName)
	{
		base.Log.DebugTag(2458312u, string.Format(CultureInfo.InvariantCulture, "Dropping table " + schemaName + "." + tableName + "."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[" + tableName + "]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE [{0}].[" + tableName + "]", new object[1] { schemaName }));
	}

	protected void DropConstraint(string tableName, string constraintName)
	{
		DropConstraint(tableName, constraintName, "dbo");
	}

	internal void DropConstraint(string tableName, string constraintName, string schemaName)
	{
		base.Log.DebugTag(2458313u, string.Format(CultureInfo.InvariantCulture, "Dropping constraint " + schemaName + "." + tableName + "." + constraintName));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[" + constraintName + "]') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE [{0}].[" + tableName + "] DROP CONSTRAINT [" + constraintName + "]", new object[1] { schemaName }));
	}

	protected void DropAllFKs()
	{
		DropAllFKs("dbo");
	}

	internal void DropAllFKs(string schemaName)
	{
		base.Log.DebugTag(2458314u, string.Format(CultureInfo.InvariantCulture, "Dropping all foreign key constraints."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @fkname sysname, @tblname sysname\r\nDECLARE @dropfkey nvarchar(max)   \r\nDECLARE fkeys CURSOR LOCAL FORWARD_ONLY READ_ONLY FOR\r\nSELECT name, object_name(parent_object_id) FROM sys.objects WHERE OBJECTPROPERTY(object_id, N'IsForeignKey') = 1\r\nOPEN fkeys\r\nFETCH NEXT FROM fkeys INTO @fkname, @tblname\r\nWHILE @@FETCH_STATUS = 0\r\nBEGIN\r\n    SET @dropfkey = 'ALTER TABLE [{0}].['+@tblname+'] DROP CONSTRAINT ['+@fkname+']'\r\n    EXEC sp_executesql @dropfkey\r\n    FETCH NEXT FROM fkeys INTO @fkname, @tblname\r\nEND\r\nCLOSE fkeys\r\nDEALLOCATE fkeys", new object[1] { schemaName }));
	}

	protected virtual void DropColumn(string tableName, string columnName)
	{
		DropColumn(tableName, columnName, "dbo");
	}

	internal virtual void DropColumn(string tableName, string columnName, string schemaName)
	{
		base.Log.DebugTag(2458315u, string.Format(CultureInfo.InvariantCulture, "Dropping column " + schemaName + "." + tableName + "." + columnName));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT syscolumns.name FROM sysobjects, syscolumns WHERE syscolumns.name = '" + columnName + "' AND sysobjects.id = object_id(N'[{0}].[" + tableName + "]') AND OBJECTPROPERTY(sysobjects.id, N'IsUserTable') = 1 AND sysobjects.id = syscolumns.id) ALTER TABLE [{0}].[" + tableName + "] DROP COLUMN [" + columnName + "]", new object[1] { schemaName }));
	}

	protected void DropColumnWithDefaultConstraint(string tableName, string columnName)
	{
		DropColumnWithDefaultConstraint(tableName, columnName, "dbo");
	}

	internal void DropColumnWithDefaultConstraint(string tableName, string columnName, string schemaName)
	{
		DropDefaultConstraint(tableName, columnName, schemaName);
		DropColumn(tableName, columnName, schemaName);
	}

	protected void DropDefaultConstraint(string tableName, string columnName)
	{
		DropDefaultConstraint(tableName, columnName, "dbo");
	}

	internal void DropDefaultConstraint(string tableName, string columnName, string schemaName)
	{
		base.Log.DebugTag(2458316u, string.Format(CultureInfo.InvariantCulture, "Dropping default constraint on " + schemaName + "." + tableName + "." + columnName));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "\r\n                DECLARE @DFConstraintName nvarchar(128);\r\n                SELECT @DFConstraintName = SysConstraints.name \r\n                FROM sys.objects AS SysConstraints\r\n                    INNER JOIN sys.columns AS SysColumns\r\n                        ON SysConstraints.object_id = SysColumns.default_object_id\r\n                    INNER JOIN sys.objects AS SysTables\r\n                        ON SysColumns.object_id = SysTables.object_id\r\n                WHERE SysColumns.name = '" + columnName + "'\r\n                    AND SysTables.name = '" + tableName + "'\r\n                    AND OBJECTPROPERTY(SysTables.object_id, N'IsUserTable') = 1 \r\n                IF (@DFConstraintName IS NOT NULL) \r\n                BEGIN     \r\n                    DECLARE @cmd nvarchar(512);\r\n                    SET @cmd = N'ALTER TABLE [{0}].[" + tableName + "] DROP CONSTRAINT [' + @DFConstraintName + N']';\r\n                    EXEC sp_executesql @cmd;\r\n                END", new object[1] { schemaName }));
	}

	protected void DropView(string viewName)
	{
		DropView(viewName, "dbo");
	}

	internal void DropView(string viewName, string schemaName)
	{
		base.Log.DebugTag(2458317u, string.Format(CultureInfo.InvariantCulture, "Dropping view " + schemaName + "." + viewName + "."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[" + viewName + "]') AND OBJECTPROPERTY(id, N'IsView') = 1) DROP VIEW [{0}].[" + viewName + "]", new object[1] { schemaName }));
	}

	protected void DropType(string typeName)
	{
		DropType(typeName, "dbo");
	}

	internal void DropType(string typeName, string schemaName)
	{
		base.Log.DebugTag(2458318u, string.Format(CultureInfo.InvariantCulture, "Dropping type " + schemaName + "." + typeName + "."));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sys.types WHERE name=N'" + typeName + "')DROP TYPE [{0}].[" + typeName + "]", new object[1] { schemaName }));
	}

	protected void DropStatistics(string tableName, string statisticsName)
	{
		DropStatistics(tableName, statisticsName, "dbo");
	}

	internal void DropStatistics(string tableName, string statisticsName, string schemaName)
	{
		string text = schemaName + "." + tableName + "." + statisticsName;
		base.Log.DebugTag(2458319u, string.Format(CultureInfo.InvariantCulture, "Dropping statistics " + text));
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS\r\n                (\r\n                    SELECT TOP (1)\r\n                        1\r\n                    FROM\r\n                        sys.stats\r\n                    WHERE\r\n                        name = N'" + statisticsName + "' AND\r\n                        object_id = object_id(N'[{0}].[" + tableName + "]'))\r\n                BEGIN\r\n                      DROP STATISTICS " + text + "\r\n                END", new object[1] { schemaName }));
	}

	public override void Upgrade()
	{
		ISchemaUpgradeAction schemaUpgradeActionDelegate = SchemaUpgradeActionDelegate;
		if (schemaUpgradeActionDelegate == null)
		{
			return;
		}
		if (schemaUpgradeActionDelegate is CompositeSchemaUpgradeAction { ChildUpgradeActions: var childUpgradeActions })
		{
			foreach (ISchemaUpgradeAction schemaAction in childUpgradeActions)
			{
				Upgrade(schemaAction);
			}
		}
		else
		{
			Upgrade(schemaUpgradeActionDelegate);
		}
	}

	private void Upgrade(ISchemaUpgradeAction schemaAction)
	{
		SPDatabaseSequence sPDatabaseSequence = (SPDatabaseSequence)base.SPSequence;
		SqlSchema currentSqlSchema = sPDatabaseSequence.CurrentSqlSchema;
		string text = null;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			schemaAction.UpdateSchema(currentSqlSchema, stringWriter);
			text = stringWriter.ToString();
		}
		base.Log.DebugTag(4764173u, string.Format(CultureInfo.InvariantCulture, "UpgradeScript: {0}", new object[1] { text }));
		if (!string.IsNullOrEmpty(text))
		{
			using (StringReader textReader = new StringReader(text))
			{
				SqlSession.ExecuteScript(textReader, 0);
			}
		}
	}
}
