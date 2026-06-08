using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class StackTraceLog : SPSimpleUsageEvent
{
	internal string StackTraceHash;

	internal string Location;

	internal string Operation;

	internal string Info1;

	internal string Info2;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("StackTraceHash", StackTraceHash);
			dictionary.Add("Location", Location);
			dictionary.Add("Operation", Operation);
			dictionary.Add("Info1", Info1);
			dictionary.Add("Info2", Info2);
			return dictionary;
		}
	}

	public StackTraceLog(string pStackTraceHash, string pLocation, string pOperation, string pInfo1, string pInfo2)
	{
		StackTraceHash = pStackTraceHash;
		Location = pLocation;
		Operation = pOperation;
		Info1 = pInfo1;
		Info2 = pInfo2;
	}

	internal StackTraceLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("StackTraceLog", PropertyDictionary);
	}

	public static void WriteLog(string pStackTraceHash, string pLocation, string pOperation, string pInfo1, string pInfo2)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("StackTraceHash", pStackTraceHash);
		dictionary.Add("Location", pLocation);
		dictionary.Add("Operation", pOperation);
		dictionary.Add("Info1", pInfo1);
		dictionary.Add("Info2", pInfo2);
		SPSimpleUsageEventLog.WriteLog("StackTraceLog", dictionary);
	}
}
