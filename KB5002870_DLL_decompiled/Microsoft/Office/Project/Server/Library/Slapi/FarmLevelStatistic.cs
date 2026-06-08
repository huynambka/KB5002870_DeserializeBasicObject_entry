using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class FarmLevelStatistic : SPSimpleUsageEvent
{
	internal string AnalysisRun;

	internal string StatisticName;

	internal string SignalType;

	internal int Value;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("AnalysisRun", AnalysisRun);
			dictionary.Add("StatisticName", StatisticName);
			dictionary.Add("SignalType", SignalType);
			dictionary.Add("Value", Value);
			return dictionary;
		}
	}

	public FarmLevelStatistic(string pAnalysisRun, string pStatisticName, string pSignalType, int pValue)
	{
		AnalysisRun = pAnalysisRun;
		StatisticName = pStatisticName;
		SignalType = pSignalType;
		Value = pValue;
	}

	internal FarmLevelStatistic()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("FarmLevelStatistic", PropertyDictionary);
	}

	public static void WriteLog(string pAnalysisRun, string pStatisticName, string pSignalType, int pValue)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("AnalysisRun", pAnalysisRun);
		dictionary.Add("StatisticName", pStatisticName);
		dictionary.Add("SignalType", pSignalType);
		dictionary.Add("Value", pValue);
		SPSimpleUsageEventLog.WriteLog("FarmLevelStatistic", dictionary);
	}
}
