using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.26.0")]
internal class AppManagementDropIndexOnLicenseTypeAndCompositePartitionKey : AppManagementServiceDatabaseAction
{
	private const string dropIndex = "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AM_Licenses]') AND name = 'AM_Licenses_LicenseType_CompositePartitionKey')\r\n            BEGIN\r\n                DROP INDEX [AM_Licenses_LicenseType_CompositePartitionKey] ON [dbo].[AM_Licenses]\r\n            END\r\n            ";

	public override string Description => "Drop the index AM_Licenses_LicenseType_CompositePartitionKey.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458244u, string.Format(CultureInfo.InvariantCulture, "Drop the index AM_Licenses_LicenseType_CompositePartitionKey"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AM_Licenses]') AND name = 'AM_Licenses_LicenseType_CompositePartitionKey')\r\n            BEGIN\r\n                DROP INDEX [AM_Licenses_LicenseType_CompositePartitionKey] ON [dbo].[AM_Licenses]\r\n            END\r\n            ");
	}
}
