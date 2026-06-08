using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030CC RID: 12492
	[TargetSchemaVersion("15.0.21.0")]
	internal class AppPrincipalEndpointAuthorityUpgrade2 : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B77 RID: 39799
		// (get) Token: 0x0601E40C RID: 123916 RVA: 0x00A7816F File Offset: 0x00A7636F
		public override string Description
		{
			get
			{
				return "Fix the Realm value of app principals.";
			}
		}

		// Token: 0x0601E40D RID: 123917 RVA: 0x00A78176 File Offset: 0x00A76376
		public override void Upgrade()
		{
			base.Log.DebugTag(2458210U, string.Format(CultureInfo.InvariantCulture, "Fix value of Realm column in AM_AppPrincipals table.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppPrincipalEndpointAuthorityUpgrade2.s_sql);
		}

		// Token: 0x040192EF RID: 103151
		private static string s_sql = "\r\n            UPDATE [dbo].[AM_AppPrincipals]\r\n            SET Realm = CASE WHEN RIGHT(Realm, 1) = N'/' THEN LEFT(Realm, LEN(Realm)-1) ELSE Realm END\r\n            ";
	}
}
