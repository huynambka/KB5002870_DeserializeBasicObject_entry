using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F1 RID: 12529
	internal abstract class SPContentDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009BA2 RID: 39842
		// (get) Token: 0x0601E475 RID: 124021 RVA: 0x00A7895C File Offset: 0x00A76B5C
		public SPWebApplication WebApplication
		{
			get
			{
				SPContentDatabase spcontentDatabase = base.UpgradableObject as SPContentDatabase;
				if (spcontentDatabase.WebApplication != null)
				{
					return spcontentDatabase.WebApplication;
				}
				return spcontentDatabase.UpgradeContext[typeof(SPWebApplication)] as SPWebApplication;
			}
		}

		// Token: 0x17009BA3 RID: 39843
		// (get) Token: 0x0601E476 RID: 124022 RVA: 0x00A789A4 File Offset: 0x00A76BA4
		internal bool IsSqlAzure
		{
			get
			{
				SPContentDatabase spcontentDatabase = base.UpgradableObject as SPContentDatabase;
				return spcontentDatabase.IsSqlAzure;
			}
		}

		// Token: 0x0601E477 RID: 124023 RVA: 0x00A789C4 File Offset: 0x00A76BC4
		internal override void DropColumn(string tableName, string columnName, string schemaName)
		{
			base.DropColumn(tableName, columnName, schemaName);
			base.Log.DebugTag(2453968U, string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { "Dropping all FNs and TVFs due to dropping column ", schemaName, ".", tableName, ".", columnName }), new object[0]));
			base.SPDatabaseSequence.DropAllFNs(schemaName);
			base.SPDatabaseSequence.DropAllTVFs(schemaName);
		}
	}
}
