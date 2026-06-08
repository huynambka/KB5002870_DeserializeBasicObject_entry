using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003111 RID: 12561
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.33.0")]
	internal class SetAutoUpdateStats : SPContentDatabaseAction
	{
		// Token: 0x17009BE0 RID: 39904
		// (get) Token: 0x0601E4D6 RID: 124118 RVA: 0x00A79256 File Offset: 0x00A77456
		public override string Description
		{
			get
			{
				return "Ensure auto_create_stats off and auto_update_stats_async on.";
			}
		}

		// Token: 0x0601E4D7 RID: 124119 RVA: 0x00A79260 File Offset: 0x00A77460
		public override void Upgrade()
		{
			if (!base.IsSqlAzure)
			{
				SqlSession sqlSession = new SqlSession(base.ConnectionString, null);
				using (SqlCommand sqlCommand = new SqlCommand("\r\nDECLARE @cmd nvarchar(max)\r\nSET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\nEXEC (@cmd)"))
				{
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
		}

		// Token: 0x04019302 RID: 103170
		private const string sqlSetAutoUpdateAsync = "\r\nDECLARE @cmd nvarchar(max)\r\nSET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\nEXEC (@cmd)";
	}
}
