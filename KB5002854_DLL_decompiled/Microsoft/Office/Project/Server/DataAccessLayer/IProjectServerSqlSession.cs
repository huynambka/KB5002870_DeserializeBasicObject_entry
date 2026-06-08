using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public interface IProjectServerSqlSession
{
	bool IsSqlAzure { get; }

	string ConnectionStringForLogging { get; }

	int MaxRecommendedCommandTextLength { get; set; }

	DataSet ExecuteStoredProcedureDataSet(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters);

	IProjectServerDataReader ExecuteStoredProcedureDataReader(string schemaQualifiedStoredProcedureName, CommandBehavior behavior, params SqlParameter[] parameters);

	int ExecuteStoredProcedureNonQuery(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters);

	int ExecuteStoredProcedureReturnVal(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters);

	object ExecuteStoredProcedureScalar(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters);

	IProjectServerDataReader ExecuteCommandDataReader(SqlCommand command, CommandBehavior behavior = CommandBehavior.Default);

	int ExecuteCommandNonQuery(SqlCommand command);

	object ExecuteCommandScalar(SqlCommand command);

	void ExecuteScript(TextReader textReader);

	void FillTypedDataSet(DataSet typedDataSet, string[] tableNames, SqlCommand command, bool enforceConstraints);

	void FillDataTable(SqlCommand command, DataTable dataTable);

	void TestConnection();

	IProjectServerTransactionedSqlSession GetTransactionedSqlSession(string transactionName, IsolationLevel isolation = IsolationLevel.ReadCommitted);
}
