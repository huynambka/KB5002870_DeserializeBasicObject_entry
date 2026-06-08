using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class LinksStoreLookupItems
{
	internal static class LinksStoreLookupTable
	{
		public const string Id = "Id";

		public const string FromURL = "FromURL";

		public const string TenantID = "TenantID";

		public const string UrlTenantIdHash = "UrlTenantIdHash";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("TenantID", Type.GetType("System.String"));
			dataTable.Columns.Add("FromURL", Type.GetType("System.String"));
			dataTable.Columns.Add("UrlTenantIdHash", Type.GetType("System.Int64"));
			return dataTable;
		}

		public static void AddToDataTable(DataTable table, Tuple<string, string>[] itemTuples)
		{
			foreach (Tuple<string, string> tuple in itemTuples)
			{
				DataRow dataRow = table.NewRow();
				dataRow[0] = tuple.Item2;
				dataRow[1] = tuple.Item1;
				dataRow[2] = HashTenantItem(tuple);
				table.Rows.Add(dataRow);
			}
		}

		private static long HashTenantItem(Tuple<string, string> itemTuple)
		{
			using SHA1 sHA = SHA1.Create();
			Encoding encoding = Encoding.GetEncoding("utf-16");
			byte[] source = sHA.ComputeHash(encoding.GetBytes(itemTuple.Item2.ToLowerInvariant() + itemTuple.Item1));
			return BitConverter.ToInt64(source.Reverse().ToArray(), 0);
		}
	}

	public const string StoredProcedureName = "proc_MSS_GetTenantItem2IDBatch_v2";

	public const string ParameterName_LinksStoreLookupItem = "@TenantIdLookupBatch";
}
