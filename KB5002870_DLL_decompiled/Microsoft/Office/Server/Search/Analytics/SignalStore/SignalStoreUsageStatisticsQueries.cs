using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal static class SignalStoreUsageStatisticsQueries
{
	private const string NumberOfUsers = "NumberOfUsers";

	private const string NumberOfSignals = "Signals";

	private const string TenantId = "TenantId";

	private const string EdgeType = "EdgeType";

	private const string Ratio = "Ratio";

	internal static readonly string TableSignalStoreStatisticsUsers = SignalStoreSqlScripts.TableNameSignalStoreStatisticsUsers;

	internal static readonly string TableSignalStoreStatistics = SignalStoreSqlScripts.TableNameSignalStoreStatistics;

	public static IEnumerable<Tuple<string, string>> GetIntervalQueries(DateTime from, DateTime to)
	{
		return new Tuple<string, string>[1]
		{
			new Tuple<string, string>("NumberOfSignalsPerType", GetNumberOfSignalsPerEdgeTypeQuery(from, to))
		};
	}

	public static string GetTotalNumberOfUsers()
	{
		return "SELECT COALESCE(SUM(NumberOfUsers), 0) AS NumberOfUsers FROM [dbo].[" + TableSignalStoreStatisticsUsers + "]";
	}

	public static string GetUsersPerTenant(IList<Guid> tenantIds)
	{
		return "SELECT * FROM [dbo].[" + TableSignalStoreStatisticsUsers + "]".WhereAny("TenantId", tenantIds);
	}

	public static string GetTotalNumberOfSignalsPerEdgeType()
	{
		return "SELECT SUM(Signals) AS Signals, EdgeType FROM [dbo].[" + TableSignalStoreStatistics + "] GROUP BY EdgeType";
	}

	public static string GetTotalNumberOfSignals()
	{
		return "SELECT COALESCE(SUM(Signals), 0) AS Signals FROM [dbo].[" + TableSignalStoreStatistics + "]";
	}

	public static string GetNumberOfSignalsPerTenant(IList<Guid> tenantIds)
	{
		return "SELECT SUM(Signals) AS Signals, TenantId FROM [dbo].[" + TableSignalStoreStatistics + "] ".WhereAny("TenantId", tenantIds) + "GROUP BY TenantId";
	}

	public static string GetTotalNumberOfUsersPerEdgeType()
	{
		return "SELECT SUM(NumberOfUsers) AS NumberOfUsers, EdgeType FROM [dbo].[" + TableSignalStoreStatistics + "] GROUP BY EdgeType";
	}

	public static string GetNumberOfUsersAndSignalsPerEdgeTypePerTenant(IList<Guid> tenantIds)
	{
		return "SELECT (SUM(CAST(a.NumberOfUsers AS float)) / SUM(CAST(b.NumberOfUsers AS float))) AS Ratio, EdgeType, a.TenantId , SUM(a.Signals) AS Signals, SUM(a.NumberOfUsers) AS NumberOfUsers FROM ( (SELECT SUM(NumberOfUsers) AS NumberOfUsers, SUM(Signals) as Signals,TenantId, EdgeType FROM [dbo].[" + TableSignalStoreStatistics + "] ".WhereAny("TenantId", tenantIds) + "GROUP BY TenantId, EdgeType) a JOIN [dbo].[" + TableSignalStoreStatisticsUsers + "]  b ON a.TenantId = b.TenantId ) GROUP BY EdgeType, a.TenantId";
	}

	public static string GetNumberOfSignalsPerEdgeTypeQuery(DateTime from, DateTime to)
	{
		return string.Concat("\r\n            BEGIN   \r\n\t            DECLARE @TableNames TABLE ( name nvarchar(30) );\r\n\t            INSERT INTO @TableNames   \r\n\t            SELECT name   \r\n\t            FROM sys.tables   \r\n\t            WHERE (name LIKE N'", SignalStoreSqlScripts.TableNameSignalstorePrefix, SignalStoreSqlScripts.TimeTablePattern, "');   \r\n\t            IF EXISTS(SELECT * FROM @TableNames)   \r\n\t            BEGIN   \r\n\t\t            DECLARE @sql nvarchar(MAX) = 'SELECT COUNT(*) as Signals, EdgeType FROM ('\r\n\t\t            DECLARE @name char(30)   \r\n\t\t            SELECT @name = MIN(name) FROM @TableNames   \r\n\t\t            WHILE @name IS NOT null   \r\n\t\t            BEGIN   \r\n\t\t\t            DECLARE @indexName nvarchar(MAX) = '", SignalStoreSqlScripts.SignalstoreClusteredIndexPrefix, "_' + @name;  \r\n\t\t\t            SET @sql = @sql +'  \r\n\t\t\t\t            SELECT EdgeType, FromNodeExternalId  \r\n\t\t\t\t            FROM dbo.' + quotename(@name) + ' WITH(INDEX(' + @indexName + '), NOLOCK)\r\n\t\t\t\t            WHERE InsertionTime < ''", to, "''\r\n\t\t\t\t            AND InsertionTime > ''", from, "''\r\n\t\t\t\t            UNION ALL'   \r\n\t\t\t            SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name   \r\n\t\t            END   \r\n\t\t            SET @sql = LEFT(@sql, LEN(@sql) - 11) + ') AS tmp'   \r\n\t\t            SET @sql = @sql +  ' GROUP BY EdgeType'  \r\n\t\t            EXEC sp_executesql @sql   \r\n\t            END   \r\n            END");
	}

	internal static IEnumerable<Tuple<string, string>> GetStatisticsQueries(IList<Guid> tenantIds)
	{
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		list.Add(new Tuple<string, string>("TotalNumberOfUsers", GetTotalNumberOfUsers()));
		list.Add(new Tuple<string, string>("UsersPerTenant", GetUsersPerTenant(tenantIds)));
		list.Add(new Tuple<string, string>("TotalNumberOfSignalsPerEdgeType", GetTotalNumberOfSignalsPerEdgeType()));
		list.Add(new Tuple<string, string>("TotalNumberOfUsersAndSignalsPerEdgeTypePerTenant", GetNumberOfUsersAndSignalsPerEdgeTypePerTenant(tenantIds)));
		list.Add(new Tuple<string, string>("TotalNumberOfSignals", GetTotalNumberOfSignals()));
		list.Add(new Tuple<string, string>("TotalNumberOfSignalsPerTenant", GetNumberOfSignalsPerTenant(tenantIds)));
		list.Add(new Tuple<string, string>("TotalNumberOfUsersPerEdgeType", GetTotalNumberOfUsersPerEdgeType()));
		return list;
	}
}
