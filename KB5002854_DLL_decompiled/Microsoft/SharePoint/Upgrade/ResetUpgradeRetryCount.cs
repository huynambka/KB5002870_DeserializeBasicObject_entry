using System.Data;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class ResetUpgradeRetryCount : SPContentDatabaseAction2
{
	private const string strResetUpgradeRetryCount = "\r\n                UPDATE \r\n                    SiteUpgradeSessions\r\n                SET \r\n                    RetryCount = 0\r\n                WHERE\r\n                    UpgradeStatus = 2\r\n            ";

	public override string Description => "reset failed site upgrade retry count";

	public override void Upgrade()
	{
		using SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                UPDATE \r\n                    SiteUpgradeSessions\r\n                SET \r\n                    RetryCount = 0\r\n                WHERE\r\n                    UpgradeStatus = 2\r\n            ");
		sqlCommand.CommandType = CommandType.Text;
		SqlSession.ExecuteNonQuery(sqlCommand);
	}
}
