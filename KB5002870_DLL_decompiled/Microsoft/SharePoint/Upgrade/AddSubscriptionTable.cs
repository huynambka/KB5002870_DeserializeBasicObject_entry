using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class AddSubscriptionTable : SPSubscriptionSettingsDatabaseAction
{
	private const string SubScriptionTableDefinitionFormat = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Subscription]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[Subscription]\r\n                (\r\n                    [SubscriptionId] [uniqueidentifier] NOT NULL,\r\n                    [Name] [nvarchar]({0}) NOT NULL,\r\n                    [NextAppSiteDomainId] [binary]({1}) NOT NULL,\r\n\r\n                    CONSTRAINT [SUBSCRIPTION_PK] PRIMARY KEY CLUSTERED ([SubscriptionId])\r\n                )\r\n            END\r\n            \r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[Subscription]') AND name = 'IX_SUBSCRIPTION_NAME')\r\n            BEGIN\r\n                CREATE UNIQUE NONCLUSTERED INDEX [IX_SUBSCRIPTION_NAME] ON [dbo].[Subscription]([Name])\r\n            END";

	public override string Description => "Create the Subscription table";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458577u, string.Format(CultureInfo.InvariantCulture, "Attempting to add the Subscription table..."));
		string text = 48.ToString(CultureInfo.InvariantCulture);
		string text2 = 3.ToString(CultureInfo.InvariantCulture);
		string sqlscript = string.Format(CultureInfo.InvariantCulture, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Subscription]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[Subscription]\r\n                (\r\n                    [SubscriptionId] [uniqueidentifier] NOT NULL,\r\n                    [Name] [nvarchar]({0}) NOT NULL,\r\n                    [NextAppSiteDomainId] [binary]({1}) NOT NULL,\r\n\r\n                    CONSTRAINT [SUBSCRIPTION_PK] PRIMARY KEY CLUSTERED ([SubscriptionId])\r\n                )\r\n            END\r\n            \r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[Subscription]') AND name = 'IX_SUBSCRIPTION_NAME')\r\n            BEGIN\r\n                CREATE UNIQUE NONCLUSTERED INDEX [IX_SUBSCRIPTION_NAME] ON [dbo].[Subscription]([Name])\r\n            END", new object[2] { text, text2 });
		ExecuteDataDefinitionMethod(SqlSession, sqlscript);
		base.Log.DebugTag(2458578u, string.Format(CultureInfo.InvariantCulture, "Successfully added the Subscription table."));
	}
}
