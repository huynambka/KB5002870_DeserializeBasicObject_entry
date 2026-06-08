using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B9 RID: 12473
	[TargetSchemaVersion("15.0.2.0")]
	internal class EntitlementsUpgradePart1 : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B64 RID: 39780
		// (get) Token: 0x0601E3C9 RID: 123849 RVA: 0x00A77A2B File Offset: 0x00A75C2B
		public override string Description
		{
			get
			{
				return "Schema changes introduced by the Entitlements (Licensing) changes.";
			}
		}

		// Token: 0x0601E3CA RID: 123850 RVA: 0x00A77A32 File Offset: 0x00A75C32
		public override void Upgrade()
		{
			base.Log.DebugTag(2458185U, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the Entitlements (Licensing) changes.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, EntitlementsUpgradePart1.EnsureChangesSql);
		}

		// Token: 0x040192D8 RID: 103128
		private static string EnsureChangesSql = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_DeploymentIds]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_DeploymentIds]\r\n                (\r\n                    [CompositePartitionKey] varbinary(17) NOT NULL,\r\n                    [DeploymentId] uniqueidentifier NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_DeploymentIds_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_DeploymentIds] ADD CONSTRAINT [AM_DeploymentIds_CompositePartitionKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n\r\n            ";
	}
}
