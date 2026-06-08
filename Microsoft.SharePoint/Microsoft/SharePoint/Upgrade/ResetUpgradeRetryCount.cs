using System;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B4 RID: 12724
	[TargetSchemaVersion("16.0.2.0")]
	internal class ResetUpgradeRetryCount : SPContentDatabaseAction2
	{
		// Token: 0x17009D1F RID: 40223
		// (get) Token: 0x0601E6C2 RID: 124610 RVA: 0x00A7A61C File Offset: 0x00A7881C
		public override string Description
		{
			get
			{
				return "reset failed site upgrade retry count";
			}
		}

		// Token: 0x0601E6C3 RID: 124611 RVA: 0x00A7A624 File Offset: 0x00A78824
		public override void Upgrade()
		{
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                UPDATE \r\n                    SiteUpgradeSessions\r\n                SET \r\n                    RetryCount = 0\r\n                WHERE\r\n                    UpgradeStatus = 2\r\n            "))
			{
				sqlCommand.CommandType = CommandType.Text;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0401930B RID: 103179
		private const string strResetUpgradeRetryCount = "\r\n                UPDATE \r\n                    SiteUpgradeSessions\r\n                SET \r\n                    RetryCount = 0\r\n                WHERE\r\n                    UpgradeStatus = 2\r\n            ";
	}
}
