using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003350 RID: 13136
	[TargetUpgradableObject(typeof(SPSiteMapDatabase))]
	[TargetSchemaVersion("16.0.7.0")]
	[BackwardsCompatibleSchemaVersion("16.0.0.0")]
	[ActionBaseType(typeof(SPSiteMapDatabaseAction))]
	[Guid("2AB5DA25-9A32-4148-9C4B-8B6FD7222E6A")]
	[Phase(0)]
	internal sealed class SPSiteMapDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009F3B RID: 40763
		// (get) Token: 0x0601ED14 RID: 126228 RVA: 0x00A9C584 File Offset: 0x00A9A784
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPSiteMapDBSqlSchema.SchemaBase.Copy();
			}
		}

		// Token: 0x17009F3C RID: 40764
		// (get) Token: 0x0601ED15 RID: 126229 RVA: 0x00A9C595 File Offset: 0x00A9A795
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPSiteMapDBSqlSchema.SchemaLatest;
			}
		}

		// Token: 0x17009F3D RID: 40765
		// (get) Token: 0x0601ED16 RID: 126230 RVA: 0x00A9C59C File Offset: 0x00A9A79C
		private SPSiteMapDatabase SiteMapDatabase
		{
			get
			{
				return base.UpgradableObject as SPSiteMapDatabase;
			}
		}

		// Token: 0x17009F3E RID: 40766
		// (get) Token: 0x0601ED17 RID: 126231 RVA: 0x00A9C5A9 File Offset: 0x00A9A7A9
		protected override string DatabaseConnectionString
		{
			get
			{
				return this.SiteMapDatabase.DatabaseConnectionString;
			}
		}

		// Token: 0x040195C7 RID: 103879
		internal const string SiteMapTVFsForOrphanCheck = "16.0.3.0";

		// Token: 0x040195C8 RID: 103880
		internal const string SiteMapVersionColumn = "16.0.4.0";

		// Token: 0x040195C9 RID: 103881
		internal const string AddIndexOnVersionColumnSiteMapTable = "16.0.5.0";

		// Token: 0x040195CA RID: 103882
		internal const string AddIndexOnVersionColumnExtensionMapTable = "16.0.6.0";

		// Token: 0x040195CB RID: 103883
		internal const string AddMovedSitesTable = "16.0.7.0";
	}
}
