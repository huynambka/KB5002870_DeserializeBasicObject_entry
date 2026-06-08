using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class SssPerfCounterWrapper
{
	private static object lockObject = new object();

	private static Dictionary<POIDBase, Dictionary<string, int>> instances = new Dictionary<POIDBase, Dictionary<string, int>>(2);

	public static int GetCounterInstanceHandle(POIDBase poid, string instanceName)
	{
		lock (lockObject)
		{
			if (!instances.ContainsKey(poid))
			{
				int num = ULS.PerfmonInstanceCreate(poid, instanceName);
				if (num >= 0)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>(5);
					dictionary.Add(instanceName, num);
					instances.Add(poid, dictionary);
				}
				return num;
			}
			if (!instances[poid].ContainsKey(instanceName))
			{
				int num2 = ULS.PerfmonInstanceCreate(poid, instanceName);
				if (num2 >= 0)
				{
					instances[poid].Add(instanceName, num2);
				}
				return num2;
			}
			return instances[poid][instanceName];
		}
	}

	public static void IncrementCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName)
	{
		if (!string.IsNullOrEmpty(instanceName))
		{
			int counterInstanceHandle = GetCounterInstanceHandle(poid, instanceName);
			ULS.PerfmonInstanceEvent(counterInstanceHandle, pcid);
		}
	}

	public static void IncrementCounter(PCIDBase pcid)
	{
		ULS.PerfmonEvent(pcid);
	}
}
