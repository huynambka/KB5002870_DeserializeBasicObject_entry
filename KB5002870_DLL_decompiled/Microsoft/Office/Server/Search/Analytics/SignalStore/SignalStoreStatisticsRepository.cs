using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreStatisticsRepository : ISignalStoreStatisticsRepository
{
	private IEnumerable<ISignalStorePartition> SignalStorePartitions { get; set; }

	public SignalStoreStatisticsRepository(IEnumerable<ISignalStorePartition> signalStorePartitions)
	{
		SignalStorePartitions = signalStorePartitions;
	}

	public IList<DataTable> GetResultTables(string tableName, string query)
	{
		List<DataTable> list = new List<DataTable>();
		foreach (ISignalStorePartition signalStorePartition in SignalStorePartitions)
		{
			using SqlCommand query2 = new SqlCommand(query);
			DataTable dataTable = new DataTable(signalStorePartition.GetDatabaseName() + "-" + tableName);
			using (IDataReader reader = signalStorePartition.ExecuteReader(query2))
			{
				dataTable.Load(reader);
			}
			list.Add(dataTable);
		}
		return list;
	}
}
