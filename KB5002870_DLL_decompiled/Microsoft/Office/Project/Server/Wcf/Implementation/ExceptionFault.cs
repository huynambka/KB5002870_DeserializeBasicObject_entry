using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal class ExceptionFault
{
	private Dictionary<string, ExceptionMap[]> faultMap = new Dictionary<string, ExceptionMap[]>();

	internal ExceptionFault(BaseServerFaultMap serverFaultMap)
	{
		if (serverFaultMap != null)
		{
			faultMap = new Dictionary<string, ExceptionMap[]>();
			FaultMapEntry[] faultMapEntries = serverFaultMap.GetFaultMapEntries();
			foreach (FaultMapEntry faultMapEntry in faultMapEntries)
			{
				faultMap.Add(faultMapEntry.Action, faultMapEntry.MappedExceptions);
			}
		}
	}

	internal ExceptionMap[] GetServerFaults(string action)
	{
		if (string.IsNullOrEmpty(action))
		{
			throw new ArgumentNullException("action");
		}
		if (!faultMap.ContainsKey(action))
		{
			return null;
		}
		return faultMap[action];
	}

	internal ExceptionMap GetServerFault(string action, Exception exception)
	{
		if (string.IsNullOrEmpty(action))
		{
			throw new ArgumentNullException("action");
		}
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		if (!faultMap.ContainsKey(action))
		{
			return null;
		}
		ExceptionMap[] array = faultMap[action];
		ExceptionMap[] array2 = array;
		foreach (ExceptionMap exceptionMap in array2)
		{
			if (exceptionMap.ExceptionType == exception.GetType())
			{
				return exceptionMap;
			}
		}
		return null;
	}
}
