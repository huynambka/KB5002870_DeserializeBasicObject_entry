using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class EntitlementsUpgradePart2 : AppManagementServiceDatabaseAction
{
	private static string EnsureChangesSql = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_ProductOAuthRegistration]\r\n                (\r\n                    [CompositePartitionKey] varbinary(33) NOT NULL,\r\n                    [AppId] uniqueidentifier NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration_CompositePartitionKey_AppId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ADD CONSTRAINT [AM_ProductOAuthRegistration_CompositePartitionKey_AppId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppId])\r\n            END\r\n            ";

	public override string Description => "Schema changes introduced by the Entitlements (Licensing) changes.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458188u, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the Entitlements (Licensing) changes."));
		ExecuteDataDefinitionMethod(SqlSession, EnsureChangesSql);
	}
}
