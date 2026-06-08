using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.12.0")]
internal class EntitlementRenewalSupportUpgrade : AppManagementServiceDatabaseAction
{
	private static string EnsureChangesSql = "\r\n            ALTER TABLE [dbo].[AM_Licenses] DROP COLUMN [RenewalDeniedCount]\r\n            \r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD \r\n                    [RetryRenewalAfter] datetime NOT NULL,\r\n                    [IsPending] bit NOT NULL\r\n            ";

	public override string Description => "Schema changes introduced for supporting entitlement renewal system.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458199u, string.Format(CultureInfo.InvariantCulture, "Changing the AM_Licenses schema, adding the fields RetryRenewalAfter and IsPending, removing the fieldRenewalDeniedCount, for entitlement renewal system to work correctly."));
		ExecuteDataDefinitionMethod(SqlSession, EnsureChangesSql);
	}
}
