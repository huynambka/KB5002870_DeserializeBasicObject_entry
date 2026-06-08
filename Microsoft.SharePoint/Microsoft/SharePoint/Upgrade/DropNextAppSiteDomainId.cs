using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032FD RID: 13053
	[TargetSchemaVersion("15.0.4.0")]
	internal class DropNextAppSiteDomainId : SPSubscriptionSettingsDatabaseAction
	{
		// Token: 0x17009E9C RID: 40604
		// (get) Token: 0x0601EB1E RID: 125726 RVA: 0x00A8B9E9 File Offset: 0x00A89BE9
		public override string Description
		{
			get
			{
				return "Drop the NextAppSiteDomainId from the Subscription table.";
			}
		}

		// Token: 0x0601EB1F RID: 125727 RVA: 0x00A8B9F0 File Offset: 0x00A89BF0
		public override void Upgrade()
		{
			base.Log.DebugTag(2462039U, string.Format(CultureInfo.InvariantCulture, "Attempting drop the NextAppSiteDomainId from the Subscription table....", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n        IF EXISTS (\r\n            SELECT 1 FROM sysobjects \r\n            JOIN syscolumns ON sysobjects.id = syscolumns.id \r\n            WHERE sysobjects.name='Subscription' AND syscolumns.name = 'NextAppSiteDomainId')\r\n        BEGIN\r\n            ALTER TABLE [dbo].[Subscription] DROP COLUMN NextAppSiteDomainId\r\n        END");
			base.Log.DebugTag(2462040U, string.Format(CultureInfo.InvariantCulture, "Successfully dropped the NextAppSiteDomainId from the Subscription table....", new object[0]));
		}

		// Token: 0x04019394 RID: 103316
		private const string DropNextAppSiteDomainIdColumnDefinition = "\r\n        IF EXISTS (\r\n            SELECT 1 FROM sysobjects \r\n            JOIN syscolumns ON sysobjects.id = syscolumns.id \r\n            WHERE sysobjects.name='Subscription' AND syscolumns.name = 'NextAppSiteDomainId')\r\n        BEGIN\r\n            ALTER TABLE [dbo].[Subscription] DROP COLUMN NextAppSiteDomainId\r\n        END";
	}
}
