using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200335A RID: 13146
	[ActionBaseType(typeof(SPUsageDatabaseAction))]
	[BackwardsCompatibleSchemaVersion("15.0.0.0")]
	[Guid("04F20331-7F05-48cb-A033-4A516B55B5B9")]
	[TargetSchemaVersion("16.0.1.1")]
	[TargetUpgradableObject(typeof(SPUsageDatabase))]
	internal sealed class SPUsageDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009F50 RID: 40784
		// (get) Token: 0x0601ED42 RID: 126274 RVA: 0x00A9D228 File Offset: 0x00A9B428
		private SPUsageDatabase UsageDatabase
		{
			get
			{
				return base.UpgradableObject as SPUsageDatabase;
			}
		}

		// Token: 0x17009F51 RID: 40785
		// (get) Token: 0x0601ED43 RID: 126275 RVA: 0x00A9D235 File Offset: 0x00A9B435
		protected override string DatabaseConnectionString
		{
			get
			{
				return this.UsageDatabase.DatabaseConnectionString;
			}
		}

		// Token: 0x17009F52 RID: 40786
		// (get) Token: 0x0601ED44 RID: 126276 RVA: 0x00A9D242 File Offset: 0x00A9B442
		internal static SqlFile SqlFileProvisionUpgrade
		{
			get
			{
				return SqlFile.UsageDatabaseUpgrade;
			}
		}

		// Token: 0x0601ED45 RID: 126277 RVA: 0x00A9D248 File Offset: 0x00A9B448
		public override void Upgrade()
		{
			try
			{
				base.Upgrade();
				base.Log.DebugTag(2459668U, "Executing database upgrade script.");
				SPUtility.ExecuteSqlFile(base.SqlSession, SPUsageDatabaseSequence.SqlFileProvisionUpgrade, this.ExecuteSqlFileTimeOut);
			}
			catch
			{
				throw;
			}
		}
	}
}
