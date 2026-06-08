using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Usage
{
	// Token: 0x02000C42 RID: 3138
	internal static class SPUsageUtility
	{
		// Token: 0x060086F1 RID: 34545 RVA: 0x003BF7BC File Offset: 0x003BD9BC
		internal static void CreateTableValuedFunction(string tableName, string column, string parameters, string indexName, string indexFilter)
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_CreateTVFHelper";
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = tableName;
				sqlCommand.Parameters.Add(new SqlParameter("@Column", SqlDbType.NVarChar)).Value = column;
				sqlCommand.Parameters.Add(new SqlParameter("@InputParameters", SqlDbType.NVarChar)).Value = parameters;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexFilter", SqlDbType.NVarChar)).Value = indexFilter;
				try
				{
					SqlSession sqlSession = SPUsageApplication.DefaultApplication.UsageDatabase.SqlSession;
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17618594U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create TVF for {0} - Column : {1} , IndexName : {2} - failed with {3}.", new object[] { tableName, column, indexName, ex.Message });
				}
			}
		}
	}
}
