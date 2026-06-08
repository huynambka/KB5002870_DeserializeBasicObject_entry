using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal interface ISignalStorePartition
{
	string DatabaseConnectionString { get; }

	bool IsValid { get; }

	void ExecuteNonQuery(SqlCommand query);

	IDataReader ExecuteReader(SqlCommand query);

	int ExecuteNonQueryWithTimeout(SqlCommand command, int timeoutInSeconds);

	string GetDatabaseName();
}
