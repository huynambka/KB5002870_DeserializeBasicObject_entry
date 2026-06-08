using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class WriteBuzzCountItems
{
	internal static class BuzzCountItemTable
	{
		public const string Id = "Id";

		public const string Url = "Url";

		public const string TenantId = "TenantId";

		public const string Views = "Views";

		public const string Likes = "Likes";

		public const string Comments = "Comments";

		public const string Timestamp = "Timestamp";

		public const string Tags = "Tags";

		public const string PartialUpdateHash = "PartialUpdateHash";

		public const string PartitionBucket = "PartitionBucket";

		public const string UrlTenantIdHash = "UrlTenantIdHash";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Id", Type.GetType("System.Int64"));
			dataTable.Columns.Add("Url", Type.GetType("System.String"));
			dataTable.Columns.Add("TenantId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("Views", Type.GetType("System.Int64"));
			dataTable.Columns.Add("Likes", Type.GetType("System.Int64"));
			dataTable.Columns.Add("Comments", Type.GetType("System.Int64"));
			dataTable.Columns.Add("Timestamp", Type.GetType("System.DateTime"));
			dataTable.Columns.Add("Tags", Type.GetType("System.Byte[]"));
			dataTable.Columns.Add("PartialUpdateHash", Type.GetType("System.Int32"));
			dataTable.Columns.Add("PartitionBucket", Type.GetType("System.Int16"));
			dataTable.Columns.Add("UrlTenantIdHash", Type.GetType("System.Byte[]"));
			return dataTable;
		}

		public static void CopyToDataTable(DataTable table, SqlDataReader reader)
		{
			DataRow dataRow = table.NewRow();
			dataRow["Id"] = reader["Id"];
			dataRow["Url"] = reader["Url"];
			dataRow["TenantId"] = reader["TenantId"];
			dataRow["Views"] = reader["Views"];
			dataRow["Likes"] = reader["Likes"];
			dataRow["Comments"] = reader["Comments"];
			dataRow["Timestamp"] = reader["Timestamp"];
			dataRow["Tags"] = reader["Tags"];
			dataRow["PartialUpdateHash"] = reader["PartialUpdateHash"];
			dataRow["PartitionBucket"] = reader["PartitionBucket"];
			table.Rows.Add(dataRow);
		}
	}

	public const string StoredProcedureName = "proc_MSS_UpsertBuzzCountsItems";

	public const string ParameterName_BuzzCountsItems = "@BuzzCountsItems";
}
