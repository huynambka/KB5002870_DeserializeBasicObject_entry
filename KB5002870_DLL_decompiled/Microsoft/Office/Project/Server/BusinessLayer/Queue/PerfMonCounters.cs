using System.Collections.Generic;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class PerfMonCounters
{
	private Dictionary<string, int> _counterTable = new Dictionary<string, int>();

	public void Add(string key, POID counterObj, string name)
	{
		int value = ULS.PerfmonInstanceCreate(counterObj, name);
		_counterTable.Add(key, value);
	}

	public void Update(string key, PCID counterProperty, int value)
	{
		int instanceHandle = _counterTable[key];
		ULS.PerfmonInstanceSet(instanceHandle, counterProperty, value);
	}

	public void Remove(string key)
	{
		int instanceHandle = _counterTable[key];
		ULS.PerfmonInstanceClose(instanceHandle);
		_counterTable.Remove(key);
	}

	public void RemoveAll()
	{
		foreach (string key in _counterTable.Keys)
		{
			int instanceHandle = _counterTable[key];
			ULS.PerfmonInstanceClose(instanceHandle);
		}
		_counterTable.Clear();
	}
}
