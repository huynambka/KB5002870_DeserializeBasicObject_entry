using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class EntitlementsUpgradePart1 : AppManagementServiceDatabaseAction
{
	private static string EnsureChangesSql = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_DeploymentIds]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_DeploymentIds]\r\n                (\r\n                    [CompositePartitionKey] varbinary(17) NOT NULL,\r\n                    [DeploymentId] uniqueidentifier NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_DeploymentIds_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_DeploymentIds] ADD CONSTRAINT [AM_DeploymentIds_CompositePartitionKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n\r\n            ";

	public override string Description => "Schema changes introduced by the Entitlements (Licensing) changes.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458185u, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the Entitlements (Licensing) changes."));
		ExecuteDataDefinitionMethod(SqlSession, EnsureChangesSql);
	}
}
