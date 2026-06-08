using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SignalTypeStatistic : SPSimpleUsageEvent
{
	internal string Type;

	internal int NumberOfSignals;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Type", Type);
			dictionary.Add("NumberOfSignals", NumberOfSignals);
			return dictionary;
		}
	}

	public SignalTypeStatistic(string pType, int pNumberOfSignals)
	{
		Type = pType;
		NumberOfSignals = pNumberOfSignals;
	}

	internal SignalTypeStatistic()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SignalTypeStatistic", PropertyDictionary);
	}

	public static void WriteLog(string pType, int pNumberOfSignals)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Type", pType);
		dictionary.Add("NumberOfSignals", pNumberOfSignals);
		SPSimpleUsageEventLog.WriteLog("SignalTypeStatistic", dictionary);
	}
}
