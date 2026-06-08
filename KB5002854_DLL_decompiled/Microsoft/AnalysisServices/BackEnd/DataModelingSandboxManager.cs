using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingSandboxManager
{
	private static Dictionary<string, DataModelingSandbox> sandboxDictionary = new Dictionary<string, DataModelingSandbox>(StringComparer.Ordinal);

	internal static DataModelingSandbox FromWorkbookFullName(string workbookFullName)
	{
		DataModelingSandbox value = null;
		lock (sandboxDictionary)
		{
			sandboxDictionary.TryGetValue(workbookFullName, out value);
			return value;
		}
	}

	internal static void RegisterSandbox(string workbookFullName, DataModelingSandbox sandbox)
	{
		if (workbookFullName != null && sandbox != null)
		{
			lock (sandboxDictionary)
			{
				sandboxDictionary[workbookFullName] = sandbox;
			}
		}
	}

	internal static void UpdateSandbox(string workbookFullName, DataModelingSandbox sandbox)
	{
		lock (sandboxDictionary)
		{
			foreach (string key in sandboxDictionary.Keys)
			{
				if (sandboxDictionary[key].Equals(sandbox))
				{
					sandboxDictionary.Remove(key);
					sandboxDictionary.Add(workbookFullName, sandbox);
					break;
				}
			}
		}
	}

	internal static void UnRegisterSandbox(string workbookFullName)
	{
		lock (sandboxDictionary)
		{
			sandboxDictionary.Remove(workbookFullName);
		}
	}

	internal static void UnRegisterAll()
	{
		lock (sandboxDictionary)
		{
			sandboxDictionary.Clear();
		}
	}
}
