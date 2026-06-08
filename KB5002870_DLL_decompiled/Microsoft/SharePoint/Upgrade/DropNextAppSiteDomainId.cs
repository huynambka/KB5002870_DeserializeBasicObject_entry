using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class DropNextAppSiteDomainId : SPSubscriptionSettingsDatabaseAction
{
	private const string DropNextAppSiteDomainIdColumnDefinition = "\r\n        IF EXISTS (\r\n            SELECT 1 FROM sysobjects \r\n            JOIN syscolumns ON sysobjects.id = syscolumns.id \r\n            WHERE sysobjects.name='Subscription' AND syscolumns.name = 'NextAppSiteDomainId')\r\n        BEGIN\r\n            ALTER TABLE [dbo].[Subscription] DROP COLUMN NextAppSiteDomainId\r\n        END";

	public override string Description => "Drop the NextAppSiteDomainId from the Subscription table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2462039u, string.Format(CultureInfo.InvariantCulture, "Attempting drop the NextAppSiteDomainId from the Subscription table...."));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n        IF EXISTS (\r\n            SELECT 1 FROM sysobjects \r\n            JOIN syscolumns ON sysobjects.id = syscolumns.id \r\n            WHERE sysobjects.name='Subscription' AND syscolumns.name = 'NextAppSiteDomainId')\r\n        BEGIN\r\n            ALTER TABLE [dbo].[Subscription] DROP COLUMN NextAppSiteDomainId\r\n        END");
		base.Log.DebugTag(2462040u, string.Format(CultureInfo.InvariantCulture, "Successfully dropped the NextAppSiteDomainId from the Subscription table...."));
	}
}
