using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C7 RID: 12487
	[TargetSchemaVersion("15.0.16.0")]
	internal class FixForBugs2417253And2322788 : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B72 RID: 39794
		// (get) Token: 0x0601E3FA RID: 123898 RVA: 0x00A77F0D File Offset: 0x00A7610D
		public override string Description
		{
			get
			{
				return "Schema and one-time upgrades required for fixes of the bugs 2417253 and 2322788";
			}
		}

		// Token: 0x0601E3FB RID: 123899 RVA: 0x00A77F14 File Offset: 0x00A76114
		public override void Upgrade()
		{
			base.Log.DebugTag(2458203U, string.Format(CultureInfo.InvariantCulture, "Dropping the now unused stored procedure proc_AM_BulkGetAppNamesAndIconURLs so that it does notprevent the dropping of dbo.tvpCompositePartitionKeyList in the upgrader script", new object[0]));
			base.Log.DebugTag(2458204U, string.Format(CultureInfo.InvariantCulture, "Changing the AM_Licenses schema, adding the field OmexLicenseType since it has tobe surfaced, populating the previous license records with some sensible values for the new field.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, FixForBugs2417253And2322788.EnsureChangesSql);
			base.ExecuteDataDefinitionMethod(this.SqlSession, FixForBugs2417253And2322788.EnsureChangesSql2);
		}

		// Token: 0x040192E6 RID: 103142
		private static string EnsureChangesSql = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_AM_BulkGetAppNamesAndIconURLs' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_AM_BulkGetAppNamesAndIconURLs]\r\n\r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD \r\n                    [OmexLicenseType] tinyint NULL;\r\n            ";

		// Token: 0x040192E7 RID: 103143
		private static string EnsureChangesSql2 = "\r\n            UPDATE [dbo].[AM_Licenses]\r\n            SET [OmexLicenseType] = 0 /*Free*/\r\n            FROM [dbo].[AM_Licenses]\r\n            WHERE [LicenseType] = 1; /*PerpetualAllUsers*/\r\n\r\n            UPDATE [dbo].[AM_Licenses]\r\n            SET [OmexLicenseType] = 1 /*Paid*/\r\n            FROM [dbo].[AM_Licenses]\r\n            WHERE [LicenseType] = 0; /*PerpetualMultiUser*/\r\n\r\n            UPDATE [dbo].[AM_Licenses]\r\n            SET [OmexLicenseType] = 2 /*Trial*/\r\n            FROM [dbo].[AM_Licenses]\r\n            WHERE [LicenseType] = 2 OR /*TrialMultiUser*/\r\n                [LicenseType] = 3; /*TrialAllUsers*/\r\n\r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ALTER COLUMN \r\n                    [OmexLicenseType] tinyint NOT NULL;\r\n            ";
	}
}
