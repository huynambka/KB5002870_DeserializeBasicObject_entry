using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class WriteTagsItems
{
	internal static class TagsTable
	{
		public const string Url = "Url";

		public const string TenantId = "TenantId";

		public const string Data = "Data";

		public const string PartitionBucket = "PartitionBucket";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Url", Type.GetType("System.String"));
			dataTable.Columns.Add("TenantId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("Data", Type.GetType("System.Byte[]"));
			dataTable.Columns.Add("PartitionBucket", Type.GetType("System.Int16"));
			return dataTable;
		}

		public static void AddToDataTable(DataTable table, TagsItem item)
		{
			DataRow dataRow = table.NewRow();
			dataRow[0] = item.Url;
			dataRow[1] = item.TenantId;
			dataRow[2] = item.Data;
			dataRow[3] = item.PartitionBucket;
			table.Rows.Add(dataRow);
		}

		public static void CopyToDataTable(DataTable table, SqlDataReader reader)
		{
			DataRow dataRow = table.NewRow();
			dataRow["Url"] = reader["Url"];
			dataRow["TenantId"] = reader["TenantId"];
			dataRow["Data"] = reader["Data"];
			dataRow["PartitionBucket"] = reader["PartitionBucket"];
			table.Rows.Add(dataRow);
		}
	}

	public const string StoredProcedureName = "proc_MSS_UpsertTagsItems_v2";

	public const string ParameterName_Items = "@Items";
}
