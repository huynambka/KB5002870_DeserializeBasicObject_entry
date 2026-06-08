using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class WriteInfeedEntries
{
	internal static class InfeedEntryTable
	{
		public const string Id = "Id";

		public const string TenantId = "TenantId";

		public const string Actor = "Actor";

		public const string Timestamp = "Timestamp";

		public const string PartitionBucket = "PartitionBucket";

		public const string Data = "Data";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Id", Type.GetType("System.Int64"));
			dataTable.Columns.Add("TenantId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("Actor", Type.GetType("System.String"));
			dataTable.Columns.Add("Timestamp", Type.GetType("System.DateTime"));
			dataTable.Columns.Add("PartitionBucket", Type.GetType("System.Int16"));
			dataTable.Columns.Add("Data", Type.GetType("System.Byte[]"));
			return dataTable;
		}

		public static void CopyToDataTable(DataTable table, SqlDataReader reader)
		{
			DataRow dataRow = table.NewRow();
			dataRow["Id"] = reader["Id"];
			dataRow["TenantId"] = reader["TenantId"];
			dataRow["Actor"] = reader["Actor"];
			dataRow["Timestamp"] = reader["Timestamp"];
			dataRow["PartitionBucket"] = reader["PartitionBucket"];
			dataRow["Data"] = reader["Data"];
			table.Rows.Add(dataRow);
		}
	}

	public const string StoredProcedureName = "proc_MSS_UpsertInfeedEntries";

	public const string ParameterName_InfeedEntries = "@InfeedEntries";
}
