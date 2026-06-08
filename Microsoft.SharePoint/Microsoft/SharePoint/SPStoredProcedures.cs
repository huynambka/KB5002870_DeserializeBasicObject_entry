using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x02002704 RID: 9988
	internal static class SPStoredProcedures
	{
		// Token: 0x06018118 RID: 98584 RVA: 0x00919CF4 File Offset: 0x00917EF4
		public static List<StoredProcedureParameterInfo> GetParameters(string proc, out bool found)
		{
			foreach (KeyValuePair<string, Dictionary<string, List<StoredProcedureParameterInfo>>> keyValuePair in SPStoredProcedures.s_procs)
			{
				List<StoredProcedureParameterInfo> list;
				found = keyValuePair.Value.TryGetValue(proc, out list);
				if (found)
				{
					return list;
				}
			}
			found = false;
			return null;
		}

		// Token: 0x06018119 RID: 98585 RVA: 0x00919D58 File Offset: 0x00917F58
		public static void Add(string database, Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			database = database.ToUpperInvariant();
			SPStoredProcedures.s_procs.TryAdd(database, procs);
		}

		// Token: 0x0400F50A RID: 62730
		private static ConcurrentDictionary<string, Dictionary<string, List<StoredProcedureParameterInfo>>> s_procs = new ConcurrentDictionary<string, Dictionary<string, List<StoredProcedureParameterInfo>>>();
	}
}
