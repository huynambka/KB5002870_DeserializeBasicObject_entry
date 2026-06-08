using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class EventPipelineUsage : SPSimpleUsageEvent
{
	internal string UsageReceiverName;

	internal int NumberOfEntriesReceived;

	internal int NumberOfEntriesFilteredOut;

	internal int NumberOfEntriesToSend;

	internal int NumberOfAnonEntries;

	internal string ExceptionType;

	internal long TotalMilliseconds;

	internal int MaxEntryLatencySeconds;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("UsageReceiverName", UsageReceiverName);
			dictionary.Add("NumberOfEntriesReceived", NumberOfEntriesReceived);
			dictionary.Add("NumberOfEntriesFilteredOut", NumberOfEntriesFilteredOut);
			dictionary.Add("NumberOfEntriesToSend", NumberOfEntriesToSend);
			dictionary.Add("NumberOfAnonEntries", NumberOfAnonEntries);
			dictionary.Add("ExceptionType", ExceptionType);
			dictionary.Add("TotalMilliseconds", TotalMilliseconds);
			dictionary.Add("MaxEntryLatencySeconds", MaxEntryLatencySeconds);
			return dictionary;
		}
	}

	public EventPipelineUsage(string pUsageReceiverName, int pNumberOfEntriesReceived, int pNumberOfEntriesFilteredOut, int pNumberOfEntriesToSend, int pNumberOfAnonEntries, string pExceptionType, long pTotalMilliseconds, int pMaxEntryLatencySeconds)
	{
		UsageReceiverName = pUsageReceiverName;
		NumberOfEntriesReceived = pNumberOfEntriesReceived;
		NumberOfEntriesFilteredOut = pNumberOfEntriesFilteredOut;
		NumberOfEntriesToSend = pNumberOfEntriesToSend;
		NumberOfAnonEntries = pNumberOfAnonEntries;
		ExceptionType = pExceptionType;
		TotalMilliseconds = pTotalMilliseconds;
		MaxEntryLatencySeconds = pMaxEntryLatencySeconds;
	}

	internal EventPipelineUsage()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("EventPipelineUsage", PropertyDictionary);
	}

	public static void WriteLog(string pUsageReceiverName, int pNumberOfEntriesReceived, int pNumberOfEntriesFilteredOut, int pNumberOfEntriesToSend, int pNumberOfAnonEntries, string pExceptionType, long pTotalMilliseconds, int pMaxEntryLatencySeconds)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("UsageReceiverName", pUsageReceiverName);
		dictionary.Add("NumberOfEntriesReceived", pNumberOfEntriesReceived);
		dictionary.Add("NumberOfEntriesFilteredOut", pNumberOfEntriesFilteredOut);
		dictionary.Add("NumberOfEntriesToSend", pNumberOfEntriesToSend);
		dictionary.Add("NumberOfAnonEntries", pNumberOfAnonEntries);
		dictionary.Add("ExceptionType", pExceptionType);
		dictionary.Add("TotalMilliseconds", pTotalMilliseconds);
		dictionary.Add("MaxEntryLatencySeconds", pMaxEntryLatencySeconds);
		SPSimpleUsageEventLog.WriteLog("EventPipelineUsage", dictionary);
	}
}
