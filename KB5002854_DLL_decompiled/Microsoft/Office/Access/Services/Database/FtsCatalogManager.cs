using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal static class FtsCatalogManager
{
	public static bool HasFullTextCatalog(SecureSqlConnection connection)
	{
		int num = 0;
		if (!DataHost.ServerIsSQLAzure(connection))
		{
			using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Constant("SELECT COUNT(*) FROM sys.fulltext_catalogs");
			num = (int)secureSqlCommand.ExecuteScalarLogged();
		}
		return num > 0;
	}

	public static void CreateFulltextCatalogDuringProvisioningIfSupported(SecureSqlConnection connection, int lcid, bool addIndexes)
	{
		CreateFulltextCatalogIfSupported(connection, lcid, null, addIndexes);
	}

	public static void CreateFulltextCatalogIfSupported(SecureSqlConnection connection, int lcid, Application app, bool addIndexes)
	{
		if (DataHost.IsFulltextInstalled(connection) && DataHost.ServerSupportsFulltextForLanguage(connection, lcid))
		{
			CreateFullTextCatalog(connection);
			if (app != null)
			{
				app.FullTextEnabled = true;
			}
			if (addIndexes)
			{
				CreateFullTextIndexesOnExistingDatabase(connection, lcid);
			}
		}
		else
		{
			ULS.SendTraceTag(2220419u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "FTS is not available on the server for language {0}.", lcid);
		}
	}

	public static void DropFulltextCatalogIfPresent(SecureSqlConnection connection)
	{
		ULS.SendTraceTag(2220420u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "About to drop all FTS indexes and the FTS catalog if present.");
		if (DataHost.IsFulltextInstalled(connection))
		{
			using (DataSet dataSet = new DataSet())
			{
				dataSet.Locale = CultureInfo.InvariantCulture;
				using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
				{
					secureSqlCommand.CommandType = CommandType.Text;
					secureSqlCommand.CommandText = SqlString.Constant("SELECT [sys].[schemas].[name] AS [Schema], [sys].[objects].[name] AS [TableName]\nFROM [sys].[fulltext_indexes]\nINNER JOIN [sys].[objects] ON [sys].[objects].[object_id] = [sys].[fulltext_indexes].[object_id]\nINNER JOIN [sys].[schemas] ON [sys].[schemas].[schema_id] = [sys].[objects].[schema_id]");
					secureSqlCommand.FillLogged(dataSet);
				}
				using SecureSqlCommand secureSqlCommand2 = connection.CreateCommand();
				string text = "DROP FULLTEXT INDEX ON {0}\n";
				SqlString sqlString = SqlString.Constant("IF EXISTS(SELECT 1 FROM [sys].[fulltext_catalogs] WHERE [name] = 'AccessFTCatalog') DROP FULLTEXT CATALOG [AccessFTCatalog]");
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder((text.Length + 128) * dataSet.Tables[0].Rows.Count + sqlString.Length);
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					sqlStringBuilder.AppendFormat(text, SqlString.QualifiedIdentifier(row["Schema"].ToString(), row["TableName"].ToString()));
				}
				sqlStringBuilder.Append(sqlString);
				secureSqlCommand2.CommandType = CommandType.Text;
				secureSqlCommand2.CommandText = sqlStringBuilder.ToString();
				secureSqlCommand2.ExecuteNonQueryLogged();
			}
			ULS.SendTraceTag(2220421u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The app is now FTS-free.");
		}
		else
		{
			ULS.SendTraceTag(2220422u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "FTS not installed on server.");
		}
	}

	public static SqlString TryCreateFulltextIndex(string tableName, string primaryConstraintName, IEnumerable<Column> columns)
	{
		ULS.SendTraceTag(2220423u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Ensuring FTS indexes exist.");
		IEnumerable<SqlString> textColumnNames = null;
		if (columns != null)
		{
			textColumnNames = from column in columns
				where column.SqlType == SqlDbType.NVarChar
				select SqlString.Identifier(column.Name);
		}
		return SqlScript.Statement(SqlScript.IfNotExistsClause(FTSIndexOnTableCondition(tableName)), CreateFulltextIndexCommand(tableName, primaryConstraintName, textColumnNames, ContextScope.Current.Application.Culture.LCID));
	}

	public static IEnumerable<SqlString> TryAlterFulltextIndexes(TableSchemaDiff diff)
	{
		ULS.SendTraceTag(2220424u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Updating FTS indexes to account for schema change.");
		IList<SqlString> list = new List<SqlString>();
		if (diff.KeyConstraintDropped && diff.KeyConstraintAdded)
		{
			list.Add(TryCreateFulltextIndex(diff.TableName, diff.AddedKeyConstraintName, null));
		}
		TryAlterFullTextIndexStatement(TableSchemaDiff.SqlAction.ADD, diff.TableName, diff.AddFullTextColumns, list);
		return list;
	}

	public static IEnumerable<SqlString> TryDropFulltextIndexes(TableSchemaDiff diff)
	{
		ULS.SendTraceTag(2220425u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Dropping FTS indexes on columns that are going away.");
		IList<SqlString> list = new List<SqlString>();
		if (diff.KeyConstraintDropped)
		{
			list.Add(SqlScript.Statement(SqlScript.IfExistsClause(FTSIndexOnTableCondition(diff.TableName)), SqlScript.DropFullTextIndexClause("Access", diff.TableName)));
		}
		TryAlterFullTextIndexStatement(TableSchemaDiff.SqlAction.DROP, diff.TableName, diff.DropFullTextColumns, list);
		return list;
	}

	public static IEnumerable<SqlString> TryUndoDropFulltextIndexes(TableSchemaDiff diff)
	{
		ULS.SendTraceTag(2220426u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Undoing FTS index drop.");
		IList<SqlString> list = new List<SqlString>();
		if (diff.KeyConstraintDropped)
		{
			list.Add(TryCreateFulltextIndex(diff.TableName, TableSchemaDiff.KeyConstraintName(diff.DropConstraints), null));
		}
		TryAlterFullTextIndexStatement(TableSchemaDiff.SqlAction.ADD, diff.TableName, diff.DropFullTextColumns, list);
		return list;
	}

	private static void CreateFullTextCatalog(SecureSqlConnection connection)
	{
		ULS.SendTraceTag(2220427u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Creating full-text catalog.");
		SqlString format = SqlString.ReadSqlScript("ProvisionFulltextIndex.sql");
		SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(connection);
		SqlString script = SqlString.Format(format);
		sqlScriptBatcher.ExecuteScript(script);
		ULS.SendTraceTag(2220428u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Full-text catalog created.");
	}

	private static void CreateFullTextIndexesOnExistingDatabase(SecureSqlConnection connection, int lcid)
	{
		ULS.SendTraceTag(2220429u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Creating full-text indexes on database.");
		using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Constant("SELECT [sys].[tables].[object_id] AS [TableID], [sys].[tables].[name] AS [TableName], [sys].[key_constraints].[name] AS [PrimaryKeyIndex]\nFROM [sys].[tables]\nINNER JOIN [sys].[schemas] ON [sys].[schemas].[schema_id] = [sys].[tables].[schema_id]\nINNER JOIN [sys].[key_constraints] ON [sys].[key_constraints].[parent_object_id] = [sys].[tables].[object_id]\nWHERE [sys].[schemas].[name] = 'Access' AND [sys].[key_constraints].[type] = 'PK'");
			using DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			secureSqlCommand.FillLogged(dataSet);
			ULS.SendTraceTag(2220430u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Found {0} user tables in database.", dataSet.Tables[0].Rows.Count);
			string text = "SELECT [sys].[columns].[name] AS [ColumnName]\nFROM [sys].[columns]\nINNER JOIN [sys].[types] ON [sys].[types].[system_type_id] = [sys].[columns].[system_type_id]\nINNER JOIN [sys].[schemas] ON [sys].[schemas].[schema_id] = [sys].[types].[schema_id]\nWHERE [sys].[columns].[object_id] = {0} AND [sys].[schemas].[name] = 'sys' AND [sys].[types].[name] = 'nvarchar'\n";
			SqlString sqlString = SqlString.Constant("@tableID");
			SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(dataSet.Tables[0].Rows.Count * (text.Length + sqlString.Length));
			using SecureSqlCommand secureSqlCommand2 = connection.CreateCommand();
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				SqlString sqlString2 = sqlString + SqlString.ValueAsConstant(i);
				sqlStringBuilder.AppendFormat(text, sqlString2);
				secureSqlCommand2.Parameters.Add(sqlString2.ToString(), SqlDbType.Int).Value = dataSet.Tables[0].Rows[i]["TableID"];
			}
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand2.CommandText = sqlStringBuilder.ToString();
			using DataSet dataSet2 = new DataSet();
			dataSet2.Locale = CultureInfo.InvariantCulture;
			secureSqlCommand2.FillLogged(dataSet2);
			if (dataSet2.Tables.Count != dataSet.Tables[0].Rows.Count)
			{
				ULS.SendTraceTag(2220431u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "Text fields on {0} tables were queried for, but only {1} results were returned.", dataSet.Tables[0].Rows.Count, dataSet2.Tables.Count);
				throw new ProvisioningException("Did not receive text fields for all user tables.");
			}
			secureSqlCommand.CommandType = CommandType.Text;
			SqlString empty = SqlString.Empty;
			for (int j = 0; j < dataSet2.Tables.Count; j++)
			{
				ULS.SendTraceTag(2220432u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "User table #{0} has {1} columns of type nvarchar.", j, dataSet2.Tables[j].Rows.Count);
				List<SqlString> list = new List<SqlString>();
				foreach (DataRow row in dataSet2.Tables[j].Rows)
				{
					list.Add(SqlString.Identifier(row["ColumnName"].ToString()));
				}
				empty += CreateFulltextIndexCommand(dataSet.Tables[0].Rows[j]["TableName"].ToString(), dataSet.Tables[0].Rows[j]["PrimaryKeyIndex"].ToString(), list, lcid);
				if (j < dataSet2.Tables.Count - 1)
				{
					empty += SqlString.LineBreak;
				}
			}
			if (empty.Length > 0)
			{
				using SecureSqlCommand secureSqlCommand3 = connection.CreateCommand();
				secureSqlCommand3.CommandText = empty;
				secureSqlCommand3.ExecuteNonQueryLogged();
			}
		}
		ULS.SendTraceTag(2220433u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Done creating FTS indexes on database.");
	}

	private static SqlString CreateFulltextIndexCommand(string tableName, string primaryConstraintName, IEnumerable<SqlString> textColumnNames, int lcid)
	{
		SqlString sqlString = SqlString.Empty;
		if (textColumnNames != null && textColumnNames.Any())
		{
			sqlString = SqlScript.EncloseInParens(GetFullTextColumnScripts(textColumnNames, lcid).SeparateBy(",\r\n\t"));
		}
		return SqlScript.Statement(SqlScript.CreateFullTextIndexClause("Access", tableName), sqlString) + SqlString.LineBreak + SqlScript.KeyIndexClause(primaryConstraintName) + SqlString.LineBreak + SqlString.Constant("WITH CHANGE_TRACKING AUTO, STOPLIST = OFF");
	}

	private static SqlString GetSqlObjectIdOfTable(string tableName)
	{
		return SqlString.Constant("SELECT SqlObjectId FROM [AccessSystem].[ObjectSelect] WHERE ObjectName = ") + SqlString.Value(tableName) + SqlString.Constant(" AND TypeDescription = ") + SqlString.Value("U");
	}

	private static SqlString FTSIndexOnTableCondition(string tableName)
	{
		return SqlString.Constant("SELECT 1 FROM sys.fulltext_indexes WHERE object_id = ") + SqlScript.EncloseInParens(GetSqlObjectIdOfTable(tableName));
	}

	private static void TryAlterFullTextIndexStatement(TableSchemaDiff.SqlAction sqlAction, string tableName, IEnumerable<Column> columns, ICollection<SqlString> scripts)
	{
		SqlString sqlObjectIdOfTable = GetSqlObjectIdOfTable(tableName);
		foreach (Column column in columns)
		{
			SqlString value = SqlString.Constant("SELECT column_id FROM sys.columns WHERE object_id = ") + SqlScript.EncloseInParens(sqlObjectIdOfTable) + SqlString.Constant("AND name = ") + SqlString.Value(column.OldName());
			SqlString condition = SqlString.Constant("SELECT 1 FROM sys.fulltext_index_columns WHERE object_id = ") + SqlScript.EncloseInParens(sqlObjectIdOfTable) + SqlString.Constant(" AND column_id = ") + SqlScript.EncloseInParens(value);
			switch (sqlAction)
			{
			case TableSchemaDiff.SqlAction.ADD:
			{
				SqlString sqlString = SqlString.Identifier(column.Name);
				if (!SqlString.IsNullOrEmpty(sqlString))
				{
					scripts.Add(SqlScript.Statement(SqlScript.IfNotExistsClause(condition), SqlScript.AlterFullTextIndexClause("Access", tableName), SqlScript.AddClause(sqlString)));
				}
				break;
			}
			case TableSchemaDiff.SqlAction.DROP:
			{
				SqlString sqlString = SqlString.Identifier(column.OldName());
				if (!SqlString.IsNullOrEmpty(sqlString))
				{
					scripts.Add(SqlScript.Statement(SqlScript.IfExistsClause(condition), SqlScript.AlterFullTextIndexClause("Access", tableName), SqlScript.DropClause(sqlString)));
				}
				break;
			}
			default:
				ULS.SendTraceTag(2220434u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TsqlWriter.TryAlterFullTextIndexStatement: Invalid action '{0}' specified for creating the FTS script.", sqlAction);
				throw new InvalidOperationException();
			}
		}
	}

	private static IEnumerable<SqlString> GetFullTextColumnScripts(IEnumerable<SqlString> columnNames, int lcid)
	{
		return columnNames.Select((SqlString columnName) => columnName + SqlString.Constant(" LANGUAGE ") + SqlString.ValueAsConstant(lcid));
	}

	private static string OldName(this Column column)
	{
		if (SqlIdentifierComparer.Comparer.Equals(column.ID, column.Name) || string.IsNullOrEmpty(column.ID))
		{
			return column.Name;
		}
		return column.ID;
	}
}
