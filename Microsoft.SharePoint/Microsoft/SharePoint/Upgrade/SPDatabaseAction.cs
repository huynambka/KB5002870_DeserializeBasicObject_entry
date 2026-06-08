using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B5 RID: 12469
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDatabaseAction : SPAction
	{
		// Token: 0x17009B5C RID: 39772
		// (get) Token: 0x0601E397 RID: 123799
		protected internal abstract ISqlSession SqlSession { get; }

		// Token: 0x17009B5D RID: 39773
		// (get) Token: 0x0601E398 RID: 123800 RVA: 0x00A76E63 File Offset: 0x00A75063
		protected SPDatabaseSequence SPDatabaseSequence
		{
			get
			{
				return base.SPSequence as SPDatabaseSequence;
			}
		}

		// Token: 0x0601E399 RID: 123801 RVA: 0x00A76E70 File Offset: 0x00A75070
		protected internal void ExecuteSql(string sql)
		{
			this.ExecuteSql(sql, 0);
		}

		// Token: 0x0601E39A RID: 123802 RVA: 0x00A76E7C File Offset: 0x00A7507C
		protected internal void ExecuteSql(string sql, int commandTimeout)
		{
			if (sql == null)
			{
				throw new ArgumentNullException("sql");
			}
			using (StringReader stringReader = new StringReader(sql))
			{
				this.SqlSession.ExecuteScript(stringReader, commandTimeout);
			}
		}

		// Token: 0x0601E39B RID: 123803 RVA: 0x00A76EC8 File Offset: 0x00A750C8
		internal void ExecuteSql(StreamReader sqlReader, int commandTimeout)
		{
			if (sqlReader == null)
			{
				throw new ArgumentNullException("sqlReader");
			}
			this.SqlSession.ExecuteScript(sqlReader, commandTimeout);
		}

		// Token: 0x0601E39C RID: 123804 RVA: 0x00A76EE5 File Offset: 0x00A750E5
		public override void Commit()
		{
			if (this.SqlSession != null)
			{
				this.SqlSession.Commit();
			}
		}

		// Token: 0x0601E39D RID: 123805 RVA: 0x00A76EFA File Offset: 0x00A750FA
		public override void Rollback()
		{
			if (this.SqlSession != null)
			{
				this.SqlSession.Rollback();
			}
		}

		// Token: 0x0601E39E RID: 123806 RVA: 0x00A76F10 File Offset: 0x00A75110
		public override void Dispose()
		{
			try
			{
				if (this.SqlSession != null)
				{
					this.SqlSession.Dispose();
				}
			}
			finally
			{
				base.Dispose();
			}
		}

		// Token: 0x0601E39F RID: 123807 RVA: 0x00A76F4C File Offset: 0x00A7514C
		protected void DropProc(string sprocName)
		{
			this.DropProc(sprocName, "dbo");
		}

		// Token: 0x0601E3A0 RID: 123808 RVA: 0x00A76F5C File Offset: 0x00A7515C
		internal void DropProc(string sprocName, string schemaName)
		{
			base.Log.DebugTag(2458308U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping stored procedure ", schemaName, ".", sprocName, "." }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysobjects WHERE name = N'", sprocName, "' AND type = N'P') DROP PROCEDURE [{0}].[", sprocName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3A1 RID: 123809 RVA: 0x00A76FFF File Offset: 0x00A751FF
		protected void DropIndex(string tableName, string indexName)
		{
			this.DropIndex(tableName, indexName, "dbo");
		}

		// Token: 0x0601E3A2 RID: 123810 RVA: 0x00A77010 File Offset: 0x00A75210
		internal void DropIndex(string tableName, string indexName, string schemaName)
		{
			base.Log.DebugTag(2458309U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping index ", schemaName, ".", tableName, ".", indexName }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'[{0}].[", tableName, "]')AND name = N'", indexName, "') DROP INDEX [{0}].[", tableName, "].[", indexName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3A3 RID: 123811 RVA: 0x00A770D0 File Offset: 0x00A752D0
		protected void DropFunction(string functionName)
		{
			this.DropFunction(functionName, "dbo");
		}

		// Token: 0x0601E3A4 RID: 123812 RVA: 0x00A770E0 File Offset: 0x00A752E0
		internal void DropFunction(string functionName, string schemaName)
		{
			base.Log.DebugTag(2458310U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping function ", schemaName, ".", functionName, "." }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[", functionName, "]') AND (OBJECTPROPERTY(id, N'IsScalarFunction') = 1 OR OBJECTPROPERTY(id, N'IsTableFunction') = 1 OR OBJECTPROPERTY(id, N'IsInlineFunction') = 1)) DROP FUNCTION [{0}].[", functionName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3A5 RID: 123813 RVA: 0x00A77183 File Offset: 0x00A75383
		protected void DropTrigger(string trigName)
		{
			this.DropTrigger(trigName, "dbo");
		}

		// Token: 0x0601E3A6 RID: 123814 RVA: 0x00A77194 File Offset: 0x00A75394
		internal void DropTrigger(string trigName, string schemaName)
		{
			base.Log.DebugTag(2458311U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping trigger ", schemaName, ".", trigName, "." }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[", trigName, "]') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER [{0}].[", trigName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3A7 RID: 123815 RVA: 0x00A77237 File Offset: 0x00A75437
		protected void DropTable(string tableName)
		{
			this.DropTable(tableName, "dbo");
		}

		// Token: 0x0601E3A8 RID: 123816 RVA: 0x00A77248 File Offset: 0x00A75448
		internal void DropTable(string tableName, string schemaName)
		{
			base.Log.DebugTag(2458312U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping table ", schemaName, ".", tableName, "." }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[", tableName, "]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE [{0}].[", tableName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3A9 RID: 123817 RVA: 0x00A772EB File Offset: 0x00A754EB
		protected void DropConstraint(string tableName, string constraintName)
		{
			this.DropConstraint(tableName, constraintName, "dbo");
		}

		// Token: 0x0601E3AA RID: 123818 RVA: 0x00A772FC File Offset: 0x00A754FC
		internal void DropConstraint(string tableName, string constraintName, string schemaName)
		{
			base.Log.DebugTag(2458313U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping constraint ", schemaName, ".", tableName, ".", constraintName }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[", constraintName, "]') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE [{0}].[", tableName, "] DROP CONSTRAINT [", constraintName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3AB RID: 123819 RVA: 0x00A773AF File Offset: 0x00A755AF
		protected void DropAllFKs()
		{
			this.DropAllFKs("dbo");
		}

		// Token: 0x0601E3AC RID: 123820 RVA: 0x00A773BC File Offset: 0x00A755BC
		internal void DropAllFKs(string schemaName)
		{
			base.Log.DebugTag(2458314U, string.Format(CultureInfo.InvariantCulture, "Dropping all foreign key constraints.", new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @fkname sysname, @tblname sysname\r\nDECLARE @dropfkey nvarchar(max)   \r\nDECLARE fkeys CURSOR LOCAL FORWARD_ONLY READ_ONLY FOR\r\nSELECT name, object_name(parent_object_id) FROM sys.objects WHERE OBJECTPROPERTY(object_id, N'IsForeignKey') = 1\r\nOPEN fkeys\r\nFETCH NEXT FROM fkeys INTO @fkname, @tblname\r\nWHILE @@FETCH_STATUS = 0\r\nBEGIN\r\n    SET @dropfkey = 'ALTER TABLE [{0}].['+@tblname+'] DROP CONSTRAINT ['+@fkname+']'\r\n    EXEC sp_executesql @dropfkey\r\n    FETCH NEXT FROM fkeys INTO @fkname, @tblname\r\nEND\r\nCLOSE fkeys\r\nDEALLOCATE fkeys", new object[] { schemaName }));
		}

		// Token: 0x0601E3AD RID: 123821 RVA: 0x00A7740F File Offset: 0x00A7560F
		protected virtual void DropColumn(string tableName, string columnName)
		{
			this.DropColumn(tableName, columnName, "dbo");
		}

		// Token: 0x0601E3AE RID: 123822 RVA: 0x00A77420 File Offset: 0x00A75620
		internal virtual void DropColumn(string tableName, string columnName, string schemaName)
		{
			base.Log.DebugTag(2458315U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping column ", schemaName, ".", tableName, ".", columnName }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT syscolumns.name FROM sysobjects, syscolumns WHERE syscolumns.name = '", columnName, "' AND sysobjects.id = object_id(N'[{0}].[", tableName, "]') AND OBJECTPROPERTY(sysobjects.id, N'IsUserTable') = 1 AND sysobjects.id = syscolumns.id) ALTER TABLE [{0}].[", tableName, "] DROP COLUMN [", columnName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3AF RID: 123823 RVA: 0x00A774E0 File Offset: 0x00A756E0
		protected void DropColumnWithDefaultConstraint(string tableName, string columnName)
		{
			this.DropColumnWithDefaultConstraint(tableName, columnName, "dbo");
		}

		// Token: 0x0601E3B0 RID: 123824 RVA: 0x00A774EF File Offset: 0x00A756EF
		internal void DropColumnWithDefaultConstraint(string tableName, string columnName, string schemaName)
		{
			this.DropDefaultConstraint(tableName, columnName, schemaName);
			this.DropColumn(tableName, columnName, schemaName);
		}

		// Token: 0x0601E3B1 RID: 123825 RVA: 0x00A77503 File Offset: 0x00A75703
		protected void DropDefaultConstraint(string tableName, string columnName)
		{
			this.DropDefaultConstraint(tableName, columnName, "dbo");
		}

		// Token: 0x0601E3B2 RID: 123826 RVA: 0x00A77514 File Offset: 0x00A75714
		internal void DropDefaultConstraint(string tableName, string columnName, string schemaName)
		{
			base.Log.DebugTag(2458316U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping default constraint on ", schemaName, ".", tableName, ".", columnName }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "\r\n                DECLARE @DFConstraintName nvarchar(128);\r\n                SELECT @DFConstraintName = SysConstraints.name \r\n                FROM sys.objects AS SysConstraints\r\n                    INNER JOIN sys.columns AS SysColumns\r\n                        ON SysConstraints.object_id = SysColumns.default_object_id\r\n                    INNER JOIN sys.objects AS SysTables\r\n                        ON SysColumns.object_id = SysTables.object_id\r\n                WHERE SysColumns.name = '", columnName, "'\r\n                    AND SysTables.name = '", tableName, "'\r\n                    AND OBJECTPROPERTY(SysTables.object_id, N'IsUserTable') = 1 \r\n                IF (@DFConstraintName IS NOT NULL) \r\n                BEGIN     \r\n                    DECLARE @cmd nvarchar(512);\r\n                    SET @cmd = N'ALTER TABLE [{0}].[", tableName, "] DROP CONSTRAINT [' + @DFConstraintName + N']';\r\n                    EXEC sp_executesql @cmd;\r\n                END" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3B3 RID: 123827 RVA: 0x00A775C7 File Offset: 0x00A757C7
		protected void DropView(string viewName)
		{
			this.DropView(viewName, "dbo");
		}

		// Token: 0x0601E3B4 RID: 123828 RVA: 0x00A775D8 File Offset: 0x00A757D8
		internal void DropView(string viewName, string schemaName)
		{
			base.Log.DebugTag(2458317U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping view ", schemaName, ".", viewName, "." }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{0}].[", viewName, "]') AND OBJECTPROPERTY(id, N'IsView') = 1) DROP VIEW [{0}].[", viewName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3B5 RID: 123829 RVA: 0x00A7767B File Offset: 0x00A7587B
		protected void DropType(string typeName)
		{
			this.DropType(typeName, "dbo");
		}

		// Token: 0x0601E3B6 RID: 123830 RVA: 0x00A7768C File Offset: 0x00A7588C
		internal void DropType(string typeName, string schemaName)
		{
			base.Log.DebugTag(2458318U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping type ", schemaName, ".", typeName, "." }), new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "IF EXISTS (SELECT * FROM sys.types WHERE name=N'", typeName, "')DROP TYPE [{0}].[", typeName, "]" }), new object[] { schemaName }));
		}

		// Token: 0x0601E3B7 RID: 123831 RVA: 0x00A7772F File Offset: 0x00A7592F
		protected void DropStatistics(string tableName, string statisticsName)
		{
			this.DropStatistics(tableName, statisticsName, "dbo");
		}

		// Token: 0x0601E3B8 RID: 123832 RVA: 0x00A77740 File Offset: 0x00A75940
		internal void DropStatistics(string tableName, string statisticsName, string schemaName)
		{
			string text = string.Concat(new string[] { schemaName, ".", tableName, ".", statisticsName });
			base.Log.DebugTag(2458319U, string.Format(CultureInfo.InvariantCulture, "Dropping statistics " + text, new object[0]));
			this.ExecuteSql(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "\r\n                IF EXISTS\r\n                (\r\n                    SELECT TOP (1)\r\n                        1\r\n                    FROM\r\n                        sys.stats\r\n                    WHERE\r\n                        name = N'", statisticsName, "' AND\r\n                        object_id = object_id(N'[{0}].[", tableName, "]'))\r\n                BEGIN\r\n                      DROP STATISTICS ", text, "\r\n                END" }), new object[] { schemaName }));
		}

		// Token: 0x17009B5E RID: 39774
		// (get) Token: 0x0601E3B9 RID: 123833 RVA: 0x00A777F7 File Offset: 0x00A759F7
		protected virtual ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0601E3BA RID: 123834 RVA: 0x00A777FC File Offset: 0x00A759FC
		public override void Upgrade()
		{
			ISchemaUpgradeAction schemaUpgradeActionDelegate = this.SchemaUpgradeActionDelegate;
			if (schemaUpgradeActionDelegate != null)
			{
				CompositeSchemaUpgradeAction compositeSchemaUpgradeAction = schemaUpgradeActionDelegate as CompositeSchemaUpgradeAction;
				if (compositeSchemaUpgradeAction != null)
				{
					foreach (ISchemaUpgradeAction schemaUpgradeAction in compositeSchemaUpgradeAction.ChildUpgradeActions)
					{
						this.Upgrade(schemaUpgradeAction);
					}
					return;
				}
				this.Upgrade(schemaUpgradeActionDelegate);
			}
		}

		// Token: 0x0601E3BB RID: 123835 RVA: 0x00A7784C File Offset: 0x00A75A4C
		private void Upgrade(ISchemaUpgradeAction schemaAction)
		{
			SPDatabaseSequence spdatabaseSequence = (SPDatabaseSequence)base.SPSequence;
			SqlSchema currentSqlSchema = spdatabaseSequence.CurrentSqlSchema;
			string text = null;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				schemaAction.UpdateSchema(currentSqlSchema, stringWriter);
				text = stringWriter.ToString();
			}
			base.Log.DebugTag(4764173U, string.Format(CultureInfo.InvariantCulture, "UpgradeScript: {0}", new object[] { text }));
			if (!string.IsNullOrEmpty(text))
			{
				using (StringReader stringReader = new StringReader(text))
				{
					this.SqlSession.ExecuteScript(stringReader, 0);
				}
			}
		}

		// Token: 0x040192D4 RID: 103124
		private const int DefaultScriptCommandTimeout = 0;
	}
}
