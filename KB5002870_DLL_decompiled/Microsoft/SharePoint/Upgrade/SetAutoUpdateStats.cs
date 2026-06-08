using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.33.0")]
internal class SetAutoUpdateStats : SPContentDatabaseAction
{
	private const string sqlSetAutoUpdateAsync = "\r\nDECLARE @cmd nvarchar(max)\r\nSET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\nEXEC (@cmd)";

	public override string Description => "Ensure auto_create_stats off and auto_update_stats_async on.";

	public override void Upgrade()
	{
		if (!base.IsSqlAzure)
		{
			SqlSession sqlSession = new SqlSession(base.ConnectionString);
			using SqlCommand command = new SqlCommand("\r\nDECLARE @cmd nvarchar(max)\r\nSET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\nEXEC (@cmd)");
			sqlSession.ExecuteNonQuery(command);
		}
	}
}
