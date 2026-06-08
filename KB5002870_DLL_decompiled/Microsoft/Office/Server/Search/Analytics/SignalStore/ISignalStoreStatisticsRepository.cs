using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

public interface ISignalStoreStatisticsRepository
{
	IList<DataTable> GetResultTables(string tableName, string query);
}
