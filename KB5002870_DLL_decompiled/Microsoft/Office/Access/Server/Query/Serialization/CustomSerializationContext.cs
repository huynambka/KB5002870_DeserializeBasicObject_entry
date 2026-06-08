using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomSerializationContext
{
	internal const int InvalidCustomSerializationID = -1;

	private Dictionary<int, object> m_graphMap = new Dictionary<int, object>();

	private Dictionary<object, int> m_instanceIdMap = new Dictionary<object, int>();

	internal int GetInstanceId(object graph)
	{
		if (m_instanceIdMap.TryGetValue(graph, out var value))
		{
			return value;
		}
		return -1;
	}

	internal object GetObject(int key)
	{
		if (key > -1 && key < m_graphMap.Count && m_graphMap.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	internal int RememberObject(object graph)
	{
		int count = m_graphMap.Count;
		m_graphMap.Add(count, graph);
		m_instanceIdMap.Add(graph, count);
		return count;
	}
}
