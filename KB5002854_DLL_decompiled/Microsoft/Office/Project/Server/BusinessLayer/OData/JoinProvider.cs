using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class JoinProvider
{
	private Dictionary<string, List<SqlJoinReference>> joinsMap = new Dictionary<string, List<SqlJoinReference>>();

	protected JoinProvider()
	{
	}

	public static JoinProvider GetInstance()
	{
		return new JoinProvider();
	}

	public void AppendJoinToPath(string joinPathKey, SqlJoinReference join)
	{
		if (!joinsMap.TryGetValue(joinPathKey, out var value))
		{
			value = new List<SqlJoinReference>();
			joinsMap.Add(joinPathKey, value);
		}
		value.Add(join);
	}

	public bool TryGetJoinsPath(string joinPathKey, out List<SqlJoinReference> joinsPath)
	{
		return joinsMap.TryGetValue(joinPathKey, out joinsPath);
	}
}
