using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C5 RID: 12485
	[TargetSchemaVersion("15.0.14.0")]
	internal class AppManagementAddTenantScopedDeploymentData : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B70 RID: 39792
		// (get) Token: 0x0601E3F3 RID: 123891 RVA: 0x00A77E73 File Offset: 0x00A76073
		public override string Description
		{
			get
			{
				return "Add tenant scoped deployment data to AM_AppPrincipals table.";
			}
		}

		// Token: 0x0601E3F4 RID: 123892 RVA: 0x00A77E7A File Offset: 0x00A7607A
		public override void Upgrade()
		{
			base.Log.DebugTag(2458201U, string.Format(CultureInfo.InvariantCulture, "Changing the AM_AppPrincipals tablle to add AppInstanceId and DeploymentData column.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppManagementAddTenantScopedDeploymentData.s_sql);
		}

		// Token: 0x040192E4 RID: 103140
		private static string s_sql = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'AppInstanceId')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD AppInstanceId uniqueidentifier NULL\r\n            END    \r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'DeploymentData')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD DeploymentData nvarchar(max) NULL\r\n            END            \r\n            ";
	}
}
