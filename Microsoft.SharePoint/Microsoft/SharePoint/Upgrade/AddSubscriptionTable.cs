using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032FB RID: 13051
	[TargetSchemaVersion("15.0.2.0")]
	internal class AddSubscriptionTable : SPSubscriptionSettingsDatabaseAction
	{
		// Token: 0x17009E9A RID: 40602
		// (get) Token: 0x0601EB17 RID: 125719 RVA: 0x00A8B894 File Offset: 0x00A89A94
		public override string Description
		{
			get
			{
				return "Create the Subscription table";
			}
		}

		// Token: 0x0601EB18 RID: 125720 RVA: 0x00A8B89C File Offset: 0x00A89A9C
		public override void Upgrade()
		{
			base.Log.DebugTag(2458577U, string.Format(CultureInfo.InvariantCulture, "Attempting to add the Subscription table...", new object[0]));
			string text = 48.ToString(CultureInfo.InvariantCulture);
			string text2 = 3.ToString(CultureInfo.InvariantCulture);
			string text3 = string.Format(CultureInfo.InvariantCulture, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Subscription]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[Subscription]\r\n                (\r\n                    [SubscriptionId] [uniqueidentifier] NOT NULL,\r\n                    [Name] [nvarchar]({0}) NOT NULL,\r\n                    [NextAppSiteDomainId] [binary]({1}) NOT NULL,\r\n\r\n                    CONSTRAINT [SUBSCRIPTION_PK] PRIMARY KEY CLUSTERED ([SubscriptionId])\r\n                )\r\n            END\r\n            \r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[Subscription]') AND name = 'IX_SUBSCRIPTION_NAME')\r\n            BEGIN\r\n                CREATE UNIQUE NONCLUSTERED INDEX [IX_SUBSCRIPTION_NAME] ON [dbo].[Subscription]([Name])\r\n            END", new object[] { text, text2 });
			base.ExecuteDataDefinitionMethod(this.SqlSession, text3);
			base.Log.DebugTag(2458578U, string.Format(CultureInfo.InvariantCulture, "Successfully added the Subscription table.", new object[0]));
		}

		// Token: 0x04019392 RID: 103314
		private const string SubScriptionTableDefinitionFormat = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Subscription]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[Subscription]\r\n                (\r\n                    [SubscriptionId] [uniqueidentifier] NOT NULL,\r\n                    [Name] [nvarchar]({0}) NOT NULL,\r\n                    [NextAppSiteDomainId] [binary]({1}) NOT NULL,\r\n\r\n                    CONSTRAINT [SUBSCRIPTION_PK] PRIMARY KEY CLUSTERED ([SubscriptionId])\r\n                )\r\n            END\r\n            \r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[Subscription]') AND name = 'IX_SUBSCRIPTION_NAME')\r\n            BEGIN\r\n                CREATE UNIQUE NONCLUSTERED INDEX [IX_SUBSCRIPTION_NAME] ON [dbo].[Subscription]([Name])\r\n            END";
	}
}
