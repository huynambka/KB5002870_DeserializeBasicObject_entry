using System;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class Schema
{
	public static SqlSchema GetSchema(string database)
	{
		return database switch
		{
			"Content" => SPSqlSchema.SchemaLatest, 
			"Config" => SPConfigDBSqlSchema.Schema, 
			"SiteMap" => SPSiteMapDBSqlSchema.SchemaLatest, 
			"AppMng" => SPAppManagementSqlSchema.SchemaLatest, 
			"TimerService" => SPTimerServiceDBSqlSchema.SchemaLatest, 
			_ => throw new InvalidOperationException("Unknown database"), 
		};
	}
}
