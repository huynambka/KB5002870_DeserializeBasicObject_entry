using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003334 RID: 13108
	internal abstract class SPWssDatabaseSprocsSequence : SPDatabaseSprocsSequence
	{
		// Token: 0x17009EE7 RID: 40679
		// (get) Token: 0x0601EC6D RID: 126061 RVA: 0x00A99130 File Offset: 0x00A97330
		public override Version TargetBuildVersion
		{
			get
			{
				return SPUtility.CurrentBuildVersion;
			}
		}

		// Token: 0x17009EE8 RID: 40680
		// (get) Token: 0x0601EC6E RID: 126062 RVA: 0x00A99138 File Offset: 0x00A97338
		protected override string DatabaseConnectionString
		{
			get
			{
				string databaseConnectionString = base.Database.DatabaseConnectionString;
				if (databaseConnectionString == null)
				{
					string text = "Could not detect any database connection string";
					base.Log.ErrorTag(3465763U, text);
					throw new SPUpgradeException(text);
				}
				return databaseConnectionString;
			}
		}
	}
}
