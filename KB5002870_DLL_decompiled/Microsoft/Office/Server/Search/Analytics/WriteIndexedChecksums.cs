using System;
using System.Data;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class WriteIndexedChecksums
{
	internal static class IndexedChecksumTable
	{
		public const string IndexedChecksum = "IndexedChecksum";

		public const string Id = "Id";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Id", Type.GetType("System.Int64"));
			dataTable.Columns.Add("IndexedChecksum", Type.GetType("System.Int32"));
			return dataTable;
		}
	}

	public const string StoredProcedureName = "proc_MSS_UpdateSearchAnalyticsChecksums";

	public const string ParameterName_IndexedChecksum = "@IndexedChecksums";
}
