using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class WriteFollowsItems
{
	internal static class FollowsTable
	{
		public const string Actor = "Actor";

		public const string TenantId = "TenantId";

		public const string Data = "Data";

		public const string PartitionBucket = "PartitionBucket";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Actor", Type.GetType("System.String"));
			dataTable.Columns.Add("TenantId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("Data", Type.GetType("System.Byte[]"));
			dataTable.Columns.Add("PartitionBucket", Type.GetType("System.Int16"));
			return dataTable;
		}

		public static void AddToDataTable(DataTable table, FollowsItem item)
		{
			DataRow dataRow = table.NewRow();
			dataRow[0] = item.Actor;
			dataRow[1] = item.TenantId;
			dataRow[2] = item.Data;
			dataRow[3] = item.PartitionBucket;
			table.Rows.Add(dataRow);
		}

		public static void CopyToDataTable(DataTable table, SqlDataReader reader)
		{
			DataRow dataRow = table.NewRow();
			dataRow["Actor"] = reader["Actor"];
			dataRow["TenantId"] = reader["TenantId"];
			dataRow["Data"] = reader["Data"];
			dataRow["PartitionBucket"] = reader["PartitionBucket"];
			table.Rows.Add(dataRow);
		}
	}

	public const string StoredProcedureName = "proc_MSS_UpsertFollowsItems_v2";

	public const string ParameterName_Items = "@Items";
}
