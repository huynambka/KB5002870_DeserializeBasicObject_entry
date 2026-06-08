using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D1 RID: 12497
	[TargetSchemaVersion("15.0.26.0")]
	internal class AppManagementDropIndexOnLicenseTypeAndCompositePartitionKey : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B7C RID: 39804
		// (get) Token: 0x0601E41E RID: 123934 RVA: 0x00A78348 File Offset: 0x00A76548
		public override string Description
		{
			get
			{
				return "Drop the index AM_Licenses_LicenseType_CompositePartitionKey.";
			}
		}

		// Token: 0x0601E41F RID: 123935 RVA: 0x00A7834F File Offset: 0x00A7654F
		public override void Upgrade()
		{
			base.Log.DebugTag(2458244U, string.Format(CultureInfo.InvariantCulture, "Drop the index AM_Licenses_LicenseType_CompositePartitionKey", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AM_Licenses]') AND name = 'AM_Licenses_LicenseType_CompositePartitionKey')\r\n            BEGIN\r\n                DROP INDEX [AM_Licenses_LicenseType_CompositePartitionKey] ON [dbo].[AM_Licenses]\r\n            END\r\n            ");
		}

		// Token: 0x040192F5 RID: 103157
		private const string dropIndex = "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AM_Licenses]') AND name = 'AM_Licenses_LicenseType_CompositePartitionKey')\r\n            BEGIN\r\n                DROP INDEX [AM_Licenses_LicenseType_CompositePartitionKey] ON [dbo].[AM_Licenses]\r\n            END\r\n            ";
	}
}
