using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.DatabaseProvider
{
	// Token: 0x02001D5E RID: 7518
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IDatabaseProvider
	{
		// Token: 0x06012976 RID: 76150
		string GetServerName(Guid serverReferenceId);

		// Token: 0x06012977 RID: 76151
		ServerContext GetAvailableServer(SqlAuthenticationMode authMode, PackageSource source);

		// Token: 0x06012978 RID: 76152
		DatabaseContext GetReservedDatabase(SqlAuthenticationMode authMode, PackageSource source);

		// Token: 0x06012979 RID: 76153
		ProvisionedDatabaseContext ProvisionDatabase(DatabaseContext databaseContext, Stream dacFile);

		// Token: 0x0601297A RID: 76154
		void UnprovisionDatabase(DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate);

		// Token: 0x0601297B RID: 76155
		void RecycleDatabase(DatabaseContext databaseContext);

		// Token: 0x0601297C RID: 76156
		void RestoreDatabase(DatabaseContext databaseContext);

		// Token: 0x0601297D RID: 76157
		void ExecuteDacIncrementalUpgrade(DatabaseContext databaseContext, string loginName, Stream dacFile);

		// Token: 0x0601297E RID: 76158
		ProvisionedDatabaseContext CopyDatabase(DatabaseContext originalDatabaseContext, string copyDatabaseName);

		// Token: 0x0601297F RID: 76159
		byte CheckCopyStatus(DatabaseContext originalDatabaseContext, DatabaseContext copyDatabaseContext);

		// Token: 0x06012980 RID: 76160
		void RenameDatabase(DatabaseContext currentDatabaseContext, string newDatabaseName);

		// Token: 0x06012981 RID: 76161
		bool DatabaseExists(DatabaseContext databaseContext);

		// Token: 0x06012982 RID: 76162
		void SetReadWrite(DatabaseContext databaseContext, DatabaseReadWriteState readWriteState);

		// Token: 0x06012983 RID: 76163
		void SetEnableDisableDatabase(DatabaseContext databaseContext, DatabaseEnableDisableState enableDisableState);

		// Token: 0x06012984 RID: 76164
		void UpdateDatabaseConfiguration(DatabaseContext databaseContext, string databaseSize);
	}
}
