using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal static class DataExtensions
{
	public static string WhereAny<T>(this string sql, string column, IList<T> values)
	{
		sql = values.Take(1).Aggregate(sql, (string current, T tenant) => current + $" WHERE {column} = '{tenant}'");
		sql = values.Skip(1).Aggregate(sql, (string current, T tenant) => current + $" OR {column} = '{tenant}'");
		return sql;
	}
}
