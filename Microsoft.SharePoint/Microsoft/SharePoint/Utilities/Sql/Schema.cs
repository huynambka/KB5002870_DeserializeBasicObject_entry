using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034AB RID: 13483
	internal class Schema
	{
		// Token: 0x0601F6F4 RID: 128756 RVA: 0x00ACFC04 File Offset: 0x00ACDE04
		public static SqlSchema GetSchema(string database)
		{
			if (database == "Content")
			{
				return SPSqlSchema.SchemaLatest;
			}
			if (database == "Config")
			{
				return SPConfigDBSqlSchema.Schema;
			}
			if (database == "SiteMap")
			{
				return SPSiteMapDBSqlSchema.SchemaLatest;
			}
			if (database == "AppMng")
			{
				return SPAppManagementSqlSchema.SchemaLatest;
			}
			if (database == "TimerService")
			{
				return SPTimerServiceDBSqlSchema.SchemaLatest;
			}
			throw new InvalidOperationException("Unknown database");
		}
	}
}
