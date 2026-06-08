using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class AnalyticsExport
{
	private static int commandTimeout = 1800;

	internal static void ExportQueryTerms(string userName, Guid tenantId, DateTime startTime, StringBuilder result, LinksStoreCollection linksStores)
	{
		List<SqlSession> list = new List<SqlSession>();
		foreach (LinksStore item in (IEnumerable<LinksStore>)linksStores)
		{
			list.Add(((SearchDatabase)item.Database).SqlSession);
		}
		result.AppendLine("QueryTime, QueryText");
		int num = 0;
		foreach (SqlSession item2 in list)
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryTermsForUser");
			sqlCommand.CommandTimeout = commandTimeout;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@TenantId", SqlDbType.UniqueIdentifier)).Value = tenantId;
			sqlCommand.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar)).Value = userName;
			sqlCommand.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime)).Value = startTime;
			using SqlDataReader sqlDataReader = item2.ExecuteReader(sqlCommand);
			num += ProcessDatabaseExport(sqlDataReader, result);
		}
		result.AppendLine("Total rows: " + num);
		result.AppendLine("Filters:");
		result.AppendLine(userName);
		result.AppendLine(tenantId.ToString());
		result.AppendLine(startTime.ToString());
	}

	internal static void ExportPersonalQueries(string userName, Guid tenantId, DateTime startTime, StringBuilder result, SqlSession session)
	{
		result.AppendLine();
		result.AppendLine("SearchTime, QueryTerm, ClickedUrl");
		int num = 0;
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetPersonalFavoriteQueries"))
		{
			sqlCommand.CommandTimeout = commandTimeout;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@tenantId", SqlDbType.UniqueIdentifier)).Value = tenantId;
			sqlCommand.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar)).Value = userName;
			sqlCommand.Parameters.Add(new SqlParameter("@SearchTime", SqlDbType.DateTime)).Value = startTime;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			num += ProcessDatabaseExport(sqlDataReader, result);
		}
		result.AppendLine("Total rows: " + num);
		result.AppendLine("Filters:");
		result.AppendLine(userName);
		result.AppendLine(tenantId.ToString());
		result.AppendLine(startTime.ToString());
	}

	internal static int ProcessDatabaseExport(IDataReader sqlDataReader, StringBuilder result)
	{
		if (sqlDataReader == null || result == null)
		{
			return 0;
		}
		int num = 0;
		int fieldCount = sqlDataReader.FieldCount;
		while (sqlDataReader.Read())
		{
			for (int i = 0; i < fieldCount; i++)
			{
				result.Append(sqlDataReader.GetValue(i));
				if (i < fieldCount - 1)
				{
					result.Append(",");
				}
			}
			result.Append(Environment.NewLine);
			num++;
		}
		return num;
	}
}
