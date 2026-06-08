using System.Data;
using System.Data.Common;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public static class DataSourceUtilities
{
	public class SupportedProviderInvariantNames
	{
		public const string SqlDataProviderInvariantName = "System.Data.SqlClient";

		public const string SqlCEDataProviderInvariantName = "Microsoft.SqlServerCe.Client";

		public const string OracleDataProviderInvariantName = "System.Data.OracleClient";

		public const string OdbcDataProviderInvariantName = "System.Data.Odbc";

		public const string OleDbDataProviderInvariantName = "System.Data.OleDb";

		public const string NativeOleDbDataProviderInvariantName = "System.Data.OleDb(Native)";

		private SupportedProviderInvariantNames()
		{
		}
	}

	public static void GetDbProviderNameAndVersion(DbConnection connection, out string providerName, out string providerVersion)
	{
		providerName = null;
		providerVersion = null;
		if (connection != null && connection.State == ConnectionState.Open)
		{
			DataTable dataTable = null;
			try
			{
				dataTable = connection.GetSchema("DataSourceInformation");
			}
			catch
			{
				if (connection is OleDbConnection)
				{
					providerName = (connection as OleDbConnection).Provider;
				}
				providerVersion = connection.ServerVersion;
			}
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				DataColumn dataColumn = dataTable.Columns["DataSourceProductName"];
				DataColumn dataColumn2 = dataTable.Columns["DataSourceProductVersion"];
				if (dataColumn != null)
				{
					providerName = dataTable.Rows[0][dataColumn].ToString();
				}
				if (dataColumn2 != null)
				{
					providerVersion = dataTable.Rows[0][dataColumn2].ToString();
				}
			}
		}
		if (providerName != null && providerVersion == null)
		{
			providerVersion = string.Empty;
		}
	}
}
