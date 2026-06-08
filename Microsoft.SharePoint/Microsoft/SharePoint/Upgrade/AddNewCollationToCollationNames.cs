using System;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B1 RID: 12721
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.156.1")]
	internal class AddNewCollationToCollationNames : SPContentDatabaseAction
	{
		// Token: 0x17009D1B RID: 40219
		// (get) Token: 0x0601E6B6 RID: 124598 RVA: 0x00A7A145 File Offset: 0x00A78345
		public override string Description
		{
			get
			{
				return "Add a new collation to CollationNames table.";
			}
		}

		// Token: 0x0601E6B7 RID: 124599 RVA: 0x00A7A14C File Offset: 0x00A7834C
		public override void Upgrade()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'{0}'", new object[] { AddNewCollationToCollationNames.newCollationName });
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\nIF EXISTS (SELECT TOP 1 1 FROM sysobjects WHERE id = object_id(N'[dbo].[NameValuePair_{0}]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n    DROP TABLE NameValuePair_{0}\r\nEND\r\n\r\nDECLARE @Name NVARCHAR(128)='SupportForNewGBCollation'\r\nBEGIN TRAN\r\nCREATE TABLE [dbo].[NameValuePair_{0}](\r\n    SiteId uniqueidentifier NOT NULL,\r\n    WebId uniqueidentifier NOT NULL,\r\n    ListId uniqueidentifier NOT NULL,\r\n    ItemId int NOT NULL,\r\n    Level tinyint DEFAULT 1 NOT NULL,\r\n    FieldId uniqueidentifier NOT NULL,\r\n    Value nvarchar(255) COLLATE {0}\r\n)\r\n\r\nEXEC proc_SetDatabaseInformation @Name, N'1'\r\nCOMMIT TRAN\r\n", new object[] { AddNewCollationToCollationNames.newCollationName });
			try
			{
				bool flag = false;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(new SqlCommand(text)))
				{
					flag = sqlDataReader.HasRows;
				}
				if (flag)
				{
					base.ExecuteDataDefinitionMethod(this.SqlSession, text2);
				}
			}
			catch
			{
				string text3 = "\r\nDECLARE @Name NVARCHAR(128)='SupportForNewGBCollation'\r\nEXEC proc_SetDatabaseInformation @Name, N'0'";
				try
				{
					base.ExecuteDataDefinitionMethod(this.SqlSession, text3);
				}
				catch (SqlException ex)
				{
					ULS.SendExceptionTag(538296537U, ULSCat.msoulscat_WSS_General, ex, "New Collation Support Upgrade Action Update DatabaseInformation Table", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x04019304 RID: 103172
		private const string checkNewCollation = "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'{0}'";

		// Token: 0x04019305 RID: 103173
		private const string fmtAddNVPTable = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sysobjects WHERE id = object_id(N'[dbo].[NameValuePair_{0}]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n    DROP TABLE NameValuePair_{0}\r\nEND\r\n\r\nDECLARE @Name NVARCHAR(128)='SupportForNewGBCollation'\r\nBEGIN TRAN\r\nCREATE TABLE [dbo].[NameValuePair_{0}](\r\n    SiteId uniqueidentifier NOT NULL,\r\n    WebId uniqueidentifier NOT NULL,\r\n    ListId uniqueidentifier NOT NULL,\r\n    ItemId int NOT NULL,\r\n    Level tinyint DEFAULT 1 NOT NULL,\r\n    FieldId uniqueidentifier NOT NULL,\r\n    Value nvarchar(255) COLLATE {0}\r\n)\r\n\r\nEXEC proc_SetDatabaseInformation @Name, N'1'\r\nCOMMIT TRAN\r\n";

		// Token: 0x04019306 RID: 103174
		private static string newCollationName = "Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8";
	}
}
