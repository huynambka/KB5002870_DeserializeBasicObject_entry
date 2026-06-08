using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.10.0")]
internal class EntitlementsM3FirstCheckInUpgrade : AppManagementServiceDatabaseAction
{
	private static string EnsureChangesSql = "\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo]\r\n                ADD \r\n                    [IconUrl] nvarchar(255) NULL,\r\n                    [ProviderName] nvarchar(255) NOT NULL\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] DROP COLUMN [RemovalTime]\r\n            \r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AM_Licenses]') AND name = 'AM_Licenses_LicenseType_CompositePartitionKey_PurchaserIdentity')\r\n            BEGIN\r\n                DROP INDEX [AM_Licenses_LicenseType_CompositePartitionKey_PurchaserIdentity] ON [dbo].[AM_Licenses]\r\n            END\r\n\r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD \r\n                    [PurchaserSPIdentity] nvarchar(255) NOT NULL,\r\n                    [LicenseAcquisitionDate] datetime NOT NULL,\r\n                    [TokenExpiryDate] datetime NOT NULL,\r\n                    [RenewalDeniedCount] tinyint NOT NULL,\r\n                    [ContentMarket] nvarchar(10) NOT NULL,\r\n                    [BillingMarket] nvarchar(2) NOT NULL,\r\n                    [RawXMLEntitlementToken] nvarchar(512) NOT NULL\r\n            \r\n            CREATE UNIQUE NONCLUSTERED INDEX [AM_Licenses_CompositePartitionKey_PurchaserIdentity] ON [dbo].[AM_Licenses] ([CompositePartitionKey], [PurchaserIdentity])\r\n            \r\n            CREATE NONCLUSTERED INDEX [AM_Licenses_LicenseType_CompositePartitionKey] ON [dbo].[AM_Licenses] ([LicenseType], [CompositePartitionKey])\r\n            ";

	public override string Description => "Schema changes introduced for the first check-in of SP Entitlements (Licensing) M3 FC development work.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458193u, string.Format(CultureInfo.InvariantCulture, "Changing the AM_LicensedAppInfo schema, adding the field IconUrl and ProviderName and removing the field RemovalTime"));
		base.Log.DebugTag(2458194u, string.Format(CultureInfo.InvariantCulture, "Changing the AM_Licenses table, splitting the non clustered unique index on <LicenseType, CompositePartitionKey, PurchaserIdentity> into a non clustered unique index on <CompositePartitionKey, PurchaserIdentity> and a non clustered non unique index on <LicenseType, CompositePartitionKey> (the related TVFs are modified accordingly)"));
		base.Log.DebugTag(2458195u, string.Format(CultureInfo.InvariantCulture, "Changing the AM_Licenses schema, adding fields PurchaserSPIdentity, LicenseAcquisitionDate, TokenExpiryDate, Signature, RenewalDeniedCount, ContentMarket, BillingMarket and RawXMLEntitlementToken"));
		ExecuteDataDefinitionMethod(SqlSession, EnsureChangesSql);
	}
}
