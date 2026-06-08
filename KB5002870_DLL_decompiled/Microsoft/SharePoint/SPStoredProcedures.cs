using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint;

internal static class SPStoredProcedures
{
	private static ConcurrentDictionary<string, Dictionary<string, List<StoredProcedureParameterInfo>>> s_procs = new ConcurrentDictionary<string, Dictionary<string, List<StoredProcedureParameterInfo>>>();

	public static List<StoredProcedureParameterInfo> GetParameters(string proc, out bool found)
	{
		foreach (KeyValuePair<string, Dictionary<string, List<StoredProcedureParameterInfo>>> s_proc in s_procs)
		{
			found = s_proc.Value.TryGetValue(proc, out var value);
			if (found)
			{
				return value;
			}
		}
		found = false;
		return null;
	}

	public static void Add(string database, Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		database = database.ToUpperInvariant();
		s_procs.TryAdd(database, procs);
	}
}
