using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

public class SignalStoreUsageStatistics
{
	public static IList<DataTable> Create(ISignalStoreStatisticsRepository db, IEnumerable<Tuple<string, string>> tableNameQueries)
	{
		return tableNameQueries.SelectMany((Tuple<string, string> tableNameQuery) => db.GetResultTables(tableNameQuery.Item1, tableNameQuery.Item2)).ToList();
	}
}
