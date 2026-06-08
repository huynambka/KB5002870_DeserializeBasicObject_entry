using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ModifiedSignalsToSignalStore : SPSimpleUsageEvent
{
	internal int NumberOfEntriesFilteredOut;

	internal int NumberOfSignalsSucceeded;

	internal int NumberOfSignalsFailed;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("NumberOfEntriesFilteredOut", NumberOfEntriesFilteredOut);
			dictionary.Add("NumberOfSignalsSucceeded", NumberOfSignalsSucceeded);
			dictionary.Add("NumberOfSignalsFailed", NumberOfSignalsFailed);
			return dictionary;
		}
	}

	public ModifiedSignalsToSignalStore(int pNumberOfEntriesFilteredOut, int pNumberOfSignalsSucceeded, int pNumberOfSignalsFailed)
	{
		NumberOfEntriesFilteredOut = pNumberOfEntriesFilteredOut;
		NumberOfSignalsSucceeded = pNumberOfSignalsSucceeded;
		NumberOfSignalsFailed = pNumberOfSignalsFailed;
	}

	internal ModifiedSignalsToSignalStore()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ModifiedSignalsToSignalStore", PropertyDictionary);
	}

	public static void WriteLog(int pNumberOfEntriesFilteredOut, int pNumberOfSignalsSucceeded, int pNumberOfSignalsFailed)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("NumberOfEntriesFilteredOut", pNumberOfEntriesFilteredOut);
		dictionary.Add("NumberOfSignalsSucceeded", pNumberOfSignalsSucceeded);
		dictionary.Add("NumberOfSignalsFailed", pNumberOfSignalsFailed);
		SPSimpleUsageEventLog.WriteLog("ModifiedSignalsToSignalStore", dictionary);
	}
}
