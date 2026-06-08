using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C8 RID: 12488
	[TargetSchemaVersion("15.0.17.0")]
	internal class LicensingUserKeyPersistence : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B73 RID: 39795
		// (get) Token: 0x0601E3FE RID: 123902 RVA: 0x00A77FAB File Offset: 0x00A761AB
		public override string Description
		{
			get
			{
				return "Schema changes introduced for using user key claims token for user comparison for app licensing.";
			}
		}

		// Token: 0x0601E3FF RID: 123903 RVA: 0x00A77FB4 File Offset: 0x00A761B4
		public override void Upgrade()
		{
			base.Log.DebugTag(2458205U, string.Format(CultureInfo.InvariantCulture, "Adding the necessary columns to support user keys and changing the indexes accordingly.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, LicensingUserKeyPersistence.EnsureChangesSql);
			base.ExecuteDataDefinitionMethod(this.SqlSession, LicensingUserKeyPersistence.EnsureChangesSql2);
			base.ExecuteDataDefinitionMethod(this.SqlSession, LicensingUserKeyPersistence.EnsureChangesSql3);
		}

		// Token: 0x040192E8 RID: 103144
		private static string EnsureChangesSql = "\r\n\r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ADD\r\n                    [PurchaserSPKey] nvarchar(255) NULL\r\n\r\n            ALTER TABLE [dbo].[AM_UserAssignments] \r\n                ADD\r\n                    [UserKey] nvarchar(255) NULL\r\n\r\n            ALTER TABLE [dbo].[AM_LicenseDirectors] \r\n                ADD\r\n                    [LicenseDirectorKey] nvarchar(255) NULL\r\n            ";

		// Token: 0x040192E9 RID: 103145
		private static string EnsureChangesSql2 = "\r\n\r\n            UPDATE AM_Licenses\r\n            SET PurchaserSPKey = PurchaserSPIdentity;\r\n\r\n            UPDATE AM_UserAssignments\r\n            SET UserKey = UserIdentity;\r\n\r\n            UPDATE AM_LicenseDirectors\r\n            SET LicenseDirectorKey = LicenseDirectorIdentity;\r\n\r\n            ALTER TABLE [dbo].[AM_Licenses] \r\n                ALTER COLUMN [PurchaserSPKey] nvarchar(255) NOT NULL\r\n\r\n            ALTER TABLE [dbo].[AM_UserAssignments] \r\n                ALTER COLUMN [UserKey] nvarchar(255) NOT NULL\r\n\r\n            ALTER TABLE [dbo].[AM_LicenseDirectors] \r\n                ALTER COLUMN [LicenseDirectorKey] nvarchar(255) NOT NULL";

		// Token: 0x040192EA RID: 103146
		private static string EnsureChangesSql3 = "\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_UserAssignments_CompositePartitionKey_LicenseId_UserIdentity]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_UserAssignments] DROP CONSTRAINT [AM_UserAssignments_CompositePartitionKey_LicenseId_UserIdentity]\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_LicenseDirectors_LicenseDirectorIdentity_CompositePartitionKey_LicenseId]'))\r\n            BEGIN\r\n               ALTER TABLE [dbo].[AM_LicenseDirectors] DROP CONSTRAINT [AM_LicenseDirectors_LicenseDirectorIdentity_CompositePartitionKey_LicenseId]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_UserAssignments_CompositePartitionKey_LicenseId_UserKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_UserAssignments] ADD CONSTRAINT [AM_UserAssignments_CompositePartitionKey_LicenseId_UserKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [LicenseId], [UserKey])\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey_LicenseId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_LicenseDirectors] ADD CONSTRAINT [AM_LicenseDirectors_LicenseDirectorKey_CompositePartitionKey_LicenseId] PRIMARY KEY CLUSTERED ([LicenseDirectorKey], [CompositePartitionKey], [LicenseId])\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_UserIdentity]') AND type = 'IF')\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_UserAssignments_CompositePartitionKey_LicenseId_UserIdentity]\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_LicenseDirectors_LicenseDirectorIdentity_CompositePartitionKey_LicenseId]') AND type = 'IF')\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_LicenseDirectors_LicenseDirectorIdentity_CompositePartitionKey_LicenseId]\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_LicenseDirectors_LicenseDirectorIdentity_Range_CompositePartitionKey]') AND type = 'IF')\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_LicenseDirectors_LicenseDirectorIdentity_Range_CompositePartitionKey]\r\n            END\r\n            ";
	}
}
