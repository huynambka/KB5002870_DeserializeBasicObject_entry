using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal static class SignalStorePartitionExtensions
{
	public static bool SqlTableExists(this ISignalStorePartition signalStorePartition, string sqlTableName)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'{0}') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) SELECT 0                 \r\n                ELSE SELECT -1                 \r\n                ", new object[1] { sqlTableName });
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			using IDataReader dataReader = signalStorePartition.ExecuteReader(sqlCommand);
			dataReader.Read();
			int @int = dataReader.GetInt32(0);
			if (@int == -1)
			{
				return false;
			}
		}
		return true;
	}

	public static bool SqlSprocExists(this ISignalStorePartition signalStorePartition, string sqlSprocName)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.{0}') AND type = 'P') SELECT 0                 \r\n                ELSE SELECT -1                 \r\n                ", new object[1] { sqlSprocName });
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			using IDataReader dataReader = signalStorePartition.ExecuteReader(sqlCommand);
			dataReader.Read();
			int @int = dataReader.GetInt32(0);
			if (@int == -1)
			{
				return false;
			}
		}
		return true;
	}
}
