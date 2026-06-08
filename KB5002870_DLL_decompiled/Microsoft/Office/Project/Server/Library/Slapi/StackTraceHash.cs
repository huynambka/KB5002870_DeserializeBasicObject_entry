using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class StackTraceHash : SPSimpleUsageEvent
{
	internal string StackTrace;

	internal string HashValue;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("StackTrace", StackTrace);
			dictionary.Add("HashValue", HashValue);
			return dictionary;
		}
	}

	public StackTraceHash(string pStackTrace, string pHashValue)
	{
		StackTrace = pStackTrace;
		HashValue = pHashValue;
	}

	internal StackTraceHash()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("StackTraceHash", PropertyDictionary);
	}

	public static void WriteLog(string pStackTrace, string pHashValue)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("StackTrace", pStackTrace);
		dictionary.Add("HashValue", pHashValue);
		SPSimpleUsageEventLog.WriteLog("StackTraceHash", dictionary);
	}
}
