using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030BE RID: 12478
	[TargetSchemaVersion("15.0.7.0")]
	internal class AppManagementAddRealmToAppPrincipals : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B69 RID: 39785
		// (get) Token: 0x0601E3DA RID: 123866 RVA: 0x00A77BA6 File Offset: 0x00A75DA6
		public override string Description
		{
			get
			{
				return "Add Realm column to AM_AppPrincipals table.";
			}
		}

		// Token: 0x0601E3DB RID: 123867 RVA: 0x00A77BAD File Offset: 0x00A75DAD
		public override void Upgrade()
		{
			base.Log.DebugTag(2458190U, string.Format(CultureInfo.InvariantCulture, "Add Realm to AM_AppPrincipals table", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                           WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'Realm')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD Realm nvarchar(255) NULL\r\n            END\r\n            ");
		}

		// Token: 0x040192DD RID: 103133
		private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                           WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'Realm')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD Realm nvarchar(255) NULL\r\n            END\r\n            ";
	}
}
