using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Access.Services.Database;

internal class SqlTable : DatabaseTable
{
	private readonly SqlDatabase m_database;

	private SecureSqlConnection DatabaseConnection => m_database.Connection;

	public override IDatabase Database => m_database;

	internal SqlTable(SqlDatabase database, string tableName)
		: base(tableName)
	{
		m_database = database;
	}

	protected override void AddDataInternal(DataTable data)
	{
		SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(DatabaseConnection.ConnectionString);
		sqlBulkCopy.DestinationTableName = base.Name;
		SqlBulkCopy sqlBulkCopy2 = sqlBulkCopy;
		sqlBulkCopy2.WriteToServer(data);
	}

	protected override DataTable GetDataInternal(IDictionary<string, object> filters, IList<string> columns, CultureInfo culture)
	{
		SqlString sqlString = ((columns == null) ? SqlString.Constant("*") : SqlString.Format(columns.Select(SqlString.Identifier).SeparateBy(", ")));
		DataTable dataTable = new DataTable();
		dataTable.Locale = culture;
		DataTable dataTable2 = dataTable;
		using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("Select {0} FROM {1} {2}", sqlString, SqlString.Identifier(base.Name), GetConditionalClause(filters));
		dataTable2.Load(secureSqlCommand.ExecuteReaderLogged());
		return dataTable2;
	}

	protected override void DeleteDataInternal(IDictionary<string, object> filters)
	{
		using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("DELETE FROM {0} {1}", SqlString.Identifier(base.Name), GetConditionalClause(filters));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	protected override void UpdateDataInternal(IDictionary<string, object> filters, IDictionary<string, object> columns)
	{
		SqlString sqlString = columns.Select((KeyValuePair<string, object> pair) => SqlString.Format("{0} = {1}", SqlString.Identifier(pair.Key), SqlString.Value(pair.Value))).SeparateBy(", ");
		using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("UPDATE {0} SET {1} {2}", SqlString.Identifier(base.Name), sqlString, GetConditionalClause(filters));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	protected override void CreateIndexInternal(string indexName, string column, bool clustered)
	{
		using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("CREATE {0} INDEX {1} ON {2} ({3})", SqlString.Constant(clustered ? "CLUSTERED" : "NONCLUSTERED"), SqlString.Identifier(indexName), SqlString.Identifier(base.Name), SqlString.Identifier(column));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	protected override int CountRowsInternal(IDictionary<string, object> filters)
	{
		using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("SELECT COUNT(*) FROM {0} {1}", SqlString.Identifier(base.Name), GetConditionalClause(filters));
		return (int)secureSqlCommand.ExecuteScalarLogged();
	}

	internal static SqlString GetConditionalClause(IDictionary<string, object> conditions)
	{
		if (conditions == null || conditions.Count == 0)
		{
			return SqlString.Empty;
		}
		SqlString sqlString = conditions.Select((KeyValuePair<string, object> pair) => SqlString.Format("{0} = {1}", SqlString.Identifier(pair.Key), SqlString.Value(pair.Value))).SeparateBy(" AND ");
		return SqlString.Format("Where {0}", sqlString);
	}
}
