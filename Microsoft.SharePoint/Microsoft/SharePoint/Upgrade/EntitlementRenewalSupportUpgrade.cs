using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C3 RID: 12483
	[TargetSchemaVersion("15.0.12.0")]
	internal class EntitlementRenewalSupportUpgrade : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B6E RID: 39790
		// (get) Token: 0x0601E3EC RID: 123884 RVA: 0x00A77DD9 File Offset: 0x00A75FD9
		public override string Description
		{
			get
			{
				return "Schema changes introduced for supporting entitlement renewal system.";
			}
		}

		// Token: 0x0601E3ED RID: 123885 RVA: 0x00A77DE0 File Offset: 0x00A75FE0
		public override void Upgrade()
		{
			base.Log.DebugTag(2458199U, string.Format(CultureInfo.InvariantCulture, "Changing the AM_Licenses schema, adding the fields RetryRenewalAfter and IsPending, removing the fieldRenewalDeniedCount, for entitlement renewal system to work correctly.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, EntitlementRenewalSupportUpgrade.EnsureChangesSql);
		}

		// Token: 0x040192E2 RID: 103138
		private static string EnsureChangesSql = "\r\n            ALTER TABLE [dbo].[AM_Licenses] DROP COLUMN [RenewalDeniedCount]\r\n            \r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD \r\n                    [RetryRenewalAfter] datetime NOT NULL,\r\n                    [IsPending] bit NOT NULL\r\n            ";
	}
}
