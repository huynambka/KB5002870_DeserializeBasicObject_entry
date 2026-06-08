using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search;

[Guid("0FF1CE16-017A-0000-0000-000000000000")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface IManagedSqlSession
{
	void CreateSession(string connString);

	void CreateTransactionalSession(string connString);

	void CommitTransaction();

	void RollbackTransaction();

	void InitCommand(string cmdText, bool isStoredProcedure);

	void InitBulkInsert(string tableName, bool keepIdentityOnInsert);

	void BindParameterByName(string name, object value, int iVarType, int direction, int sizeInElements);

	void InsertRow(object[] row);

	void ExecuteNonQuery();

	void ExecuteReader();

	void ExecuteBulkInsert();

	object[] GetNextRow();

	void CloseReader();

	object GetParameterValue(string paramName);

	object GetReturnParameterValue();

	void CloseCommand();

	void Dispose();
}
