using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030BC RID: 12476
	[TargetSchemaVersion("15.0.5.0")]
	internal class EntitlementsUpgradePart2 : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B67 RID: 39783
		// (get) Token: 0x0601E3D3 RID: 123859 RVA: 0x00A77B0C File Offset: 0x00A75D0C
		public override string Description
		{
			get
			{
				return "Schema changes introduced by the Entitlements (Licensing) changes.";
			}
		}

		// Token: 0x0601E3D4 RID: 123860 RVA: 0x00A77B13 File Offset: 0x00A75D13
		public override void Upgrade()
		{
			base.Log.DebugTag(2458188U, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the Entitlements (Licensing) changes.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, EntitlementsUpgradePart2.EnsureChangesSql);
		}

		// Token: 0x040192DB RID: 103131
		private static string EnsureChangesSql = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_ProductOAuthRegistration]\r\n                (\r\n                    [CompositePartitionKey] varbinary(33) NOT NULL,\r\n                    [AppId] uniqueidentifier NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration_CompositePartitionKey_AppId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ADD CONSTRAINT [AM_ProductOAuthRegistration_CompositePartitionKey_AppId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppId])\r\n            END\r\n            ";
	}
}
