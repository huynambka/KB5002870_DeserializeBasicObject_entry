using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030CB RID: 12491
	[TargetSchemaVersion("15.0.20.0")]
	internal class AppPrincipalEndpointAuthorityUpdate : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B76 RID: 39798
		// (get) Token: 0x0601E408 RID: 123912 RVA: 0x00A780CF File Offset: 0x00A762CF
		public override string Description
		{
			get
			{
				return "Alter the size of Realm column for app principal table.";
			}
		}

		// Token: 0x0601E409 RID: 123913 RVA: 0x00A780D8 File Offset: 0x00A762D8
		public override void Upgrade()
		{
			base.Log.DebugTag(2458208U, string.Format(CultureInfo.InvariantCulture, "Alter Realm column size in AM_AppPrincipals table.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppPrincipalEndpointAuthorityUpdate.s_sql);
			base.Log.DebugTag(2458209U, string.Format(CultureInfo.InvariantCulture, "Remove http:// or https:// from Realm column in AM_AppPrincipals table", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppPrincipalEndpointAuthorityUpdate.s_sql2);
		}

		// Token: 0x040192ED RID: 103149
		private static string s_sql = "\r\n            ALTER TABLE [dbo].[AM_AppPrincipals] \r\n                ALTER COLUMN [Realm] nvarchar(4000) NULL\r\n            ";

		// Token: 0x040192EE RID: 103150
		private static string s_sql2 = "\r\n            UPDATE [dbo].[AM_AppPrincipals]\r\n            SET Realm = REPLACE(REPLACE(Realm, N'http://', N''), N'https://', N'')\r\n            ";
	}
}
