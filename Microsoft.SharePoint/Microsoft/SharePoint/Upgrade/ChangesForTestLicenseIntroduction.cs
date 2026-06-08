using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030CA RID: 12490
	[TargetSchemaVersion("15.0.19.0")]
	internal class ChangesForTestLicenseIntroduction : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B75 RID: 39797
		// (get) Token: 0x0601E405 RID: 123909 RVA: 0x00A78088 File Offset: 0x00A76288
		public override string Description
		{
			get
			{
				return "Changes required by the introduction of the test licenses";
			}
		}

		// Token: 0x0601E406 RID: 123910 RVA: 0x00A7808F File Offset: 0x00A7628F
		public override void Upgrade()
		{
			base.Log.DebugTag(2458207U, string.Format(CultureInfo.InvariantCulture, "Adding the column IsTestLicense to the table AM_Licenses.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n                ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD\r\n                    [IsTestLicense] bit NOT NULL DEFAULT 0;\r\n            ");
		}

		// Token: 0x040192EC RID: 103148
		private const string AddNewColumnToLicensesTable = "\r\n                ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD\r\n                    [IsTestLicense] bit NOT NULL DEFAULT 0;\r\n            ";
	}
}
