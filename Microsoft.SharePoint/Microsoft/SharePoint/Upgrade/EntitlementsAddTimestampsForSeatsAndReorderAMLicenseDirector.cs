using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C2 RID: 12482
	[TargetSchemaVersion("15.0.11.0")]
	internal class EntitlementsAddTimestampsForSeatsAndReorderAMLicenseDirectorsIndices : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B6D RID: 39789
		// (get) Token: 0x0601E3E8 RID: 123880 RVA: 0x00A77D31 File Offset: 0x00A75F31
		public override string Description
		{
			get
			{
				return "Schema changes introduced for the second check-in of SP Entitlements (Licensing) M3 FC development work.";
			}
		}

		// Token: 0x0601E3E9 RID: 123881 RVA: 0x00A77D38 File Offset: 0x00A75F38
		public override void Upgrade()
		{
			base.Log.DebugTag(2458196U, string.Format(CultureInfo.InvariantCulture, "Changing the AM_UserAssignments schema, adding the field AssignmentDate", new object[0]));
			base.Log.DebugTag(2458197U, string.Format(CultureInfo.InvariantCulture, "Dropping the primary key constraint of the AM_LicenseDirectors table along with the associated TVFs, to replace it with the new one, AM_LicenseDirectors_LicenseDirectorIdentity_CompositePartitionKey_LicenseId in appmngup.sql", new object[0]));
			base.Log.DebugTag(2458198U, string.Format(CultureInfo.InvariantCulture, "Reducing the size of the PurchaserIdentity column in the table AM_Licenses frm 255 to 16. We are not concernedabout data truncation, since that column has been being populated by 16 character long values since long before SharePoint 15 dogfooding began.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, EntitlementsAddTimestampsForSeatsAndReorderAMLicenseDirectorsIndices.EnsureChangesSql);
		}

		// Token: 0x040192E1 RID: 103137
		private static string EnsureChangesSql = "\r\n            ALTER TABLE [dbo].[AM_UserAssignments] ADD [AssignmentDate] datetime NOT NULL\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE \r\n                object_id = object_id(N'[dbo].[AM_LicenseDirectors_CompositePartitionKey_LicenseId_LicenseDirectorIdentity]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_LicenseDirectors] \r\n                    DROP CONSTRAINT AM_LicenseDirectors_CompositePartitionKey_LicenseId_LicenseDirectorIdentity\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AM_Licenses]') \r\n                AND name = 'AM_Licenses_CompositePartitionKey_PurchaserIdentity')\r\n            BEGIN\r\n                DROP INDEX [AM_Licenses_CompositePartitionKey_PurchaserIdentity] ON [dbo].[AM_Licenses]\r\n            END\r\n\r\n            ALTER TABLE [dbo].[AM_Licenses] ALTER COLUMN [PurchaserIdentity] nvarchar(16) NOT NULL\r\n            ";
	}
}
