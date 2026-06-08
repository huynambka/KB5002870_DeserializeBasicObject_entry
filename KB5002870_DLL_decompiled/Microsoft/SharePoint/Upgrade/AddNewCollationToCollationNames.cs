using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.156.1")]
internal class AddNewCollationToCollationNames : SPContentDatabaseAction
{
	private const string checkNewCollation = "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'{0}'";

	private const string fmtAddNVPTable = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sysobjects WHERE id = object_id(N'[dbo].[NameValuePair_{0}]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n    DROP TABLE NameValuePair_{0}\r\nEND\r\n\r\nDECLARE @Name NVARCHAR(128)='SupportForNewGBCollation'\r\nBEGIN TRAN\r\nCREATE TABLE [dbo].[NameValuePair_{0}](\r\n    SiteId uniqueidentifier NOT NULL,\r\n    WebId uniqueidentifier NOT NULL,\r\n    ListId uniqueidentifier NOT NULL,\r\n    ItemId int NOT NULL,\r\n    Level tinyint DEFAULT 1 NOT NULL,\r\n    FieldId uniqueidentifier NOT NULL,\r\n    Value nvarchar(255) COLLATE {0}\r\n)\r\n\r\nEXEC proc_SetDatabaseInformation @Name, N'1'\r\nCOMMIT TRAN\r\n";

	private static string newCollationName = "Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8";

	public override string Description => "Add a new collation to CollationNames table.";

	public override void Upgrade()
	{
		string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'{0}'", new object[1] { newCollationName });
		string sqlscript = string.Format(CultureInfo.InvariantCulture, "\r\nIF EXISTS (SELECT TOP 1 1 FROM sysobjects WHERE id = object_id(N'[dbo].[NameValuePair_{0}]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n    DROP TABLE NameValuePair_{0}\r\nEND\r\n\r\nDECLARE @Name NVARCHAR(128)='SupportForNewGBCollation'\r\nBEGIN TRAN\r\nCREATE TABLE [dbo].[NameValuePair_{0}](\r\n    SiteId uniqueidentifier NOT NULL,\r\n    WebId uniqueidentifier NOT NULL,\r\n    ListId uniqueidentifier NOT NULL,\r\n    ItemId int NOT NULL,\r\n    Level tinyint DEFAULT 1 NOT NULL,\r\n    FieldId uniqueidentifier NOT NULL,\r\n    Value nvarchar(255) COLLATE {0}\r\n)\r\n\r\nEXEC proc_SetDatabaseInformation @Name, N'1'\r\nCOMMIT TRAN\r\n", new object[1] { newCollationName });
		try
		{
			bool flag = false;
			using (SqlDataReader sqlDataReader = SqlSession.ExecuteReader(new SqlCommand(cmdText)))
			{
				flag = sqlDataReader.HasRows;
			}
			if (flag)
			{
				ExecuteDataDefinitionMethod(SqlSession, sqlscript);
			}
		}
		catch
		{
			string sqlscript2 = "\r\nDECLARE @Name NVARCHAR(128)='SupportForNewGBCollation'\r\nEXEC proc_SetDatabaseInformation @Name, N'0'";
			try
			{
				ExecuteDataDefinitionMethod(SqlSession, sqlscript2);
			}
			catch (SqlException ex)
			{
				ULS.SendExceptionTag(538296537u, ULSCat.msoulscat_WSS_General, ex, "New Collation Support Upgrade Action Update DatabaseInformation Table", ex.Message);
			}
		}
	}
}
