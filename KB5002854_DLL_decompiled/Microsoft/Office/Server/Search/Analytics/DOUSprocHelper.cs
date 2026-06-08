using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

internal class DOUSprocHelper
{
	private IEnumerable<ISignalStorePartition> LinksStores { get; set; }

	public DOUSprocHelper(IEnumerable<ISignalStorePartition> linksStores)
	{
		LinksStores = linksStores;
	}

	internal void CreateDOUSprocs()
	{
		foreach (ISignalStorePartition linksStore in LinksStores)
		{
			TryCreateSignalStoreSqlObj(linksStore, "proc_MSS_RecreatedAnalyticsSprocsAfterDOU", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_RecreatedAnalyticsSprocsAfterDOU') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_RecreatedAnalyticsSprocsAfterDOU]\r\n                AS\r\n                BEGIN\r\n                    SELECT 1\r\n                END\r\n            ')");
		}
	}

	private static void TryCreateSignalStoreSqlObj(ISignalStorePartition linksStore, string sqlObjectName, string sqlCommandText)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sqlCommandText;
				linksStore.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(22157402u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Analytics DOU: {0} successfully created.", new object[1] { sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(22157403u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Analytics DOU: Creation of {0} not successful. Catching exception: {1}", new object[2] { sqlObjectName, ex }));
			throw;
		}
	}

	internal bool DOUSprocExists()
	{
		using (IEnumerator<ISignalStorePartition> enumerator = LinksStores.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ISignalStorePartition current = enumerator.Current;
				using (SqlCommand sqlCommand = new SqlCommand("\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_RecreatedAnalyticsSprocsAfterDOU') AND type = 'P')\r\n            SELECT 1\r\n            ELSE\r\n            SELECT 0\r\n            "))
				{
					sqlCommand.CommandType = CommandType.Text;
					using IDataReader dataReader = current.ExecuteReader(sqlCommand);
					if (!dataReader.Read())
					{
						return false;
					}
					int @int = dataReader.GetInt32(0);
					if (@int == 1)
					{
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}
}
