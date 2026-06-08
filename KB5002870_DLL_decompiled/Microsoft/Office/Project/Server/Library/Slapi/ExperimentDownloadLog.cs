using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ExperimentDownloadLog : SPSimpleUsageEvent
{
	internal string ExperimentName;

	internal bool Success;

	internal bool Cumulative;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ExperimentName", ExperimentName);
			dictionary.Add("Success", Success);
			dictionary.Add("Cumulative", Cumulative);
			return dictionary;
		}
	}

	public ExperimentDownloadLog(string pExperimentName, bool pSuccess, bool pCumulative)
	{
		ExperimentName = pExperimentName;
		Success = pSuccess;
		Cumulative = pCumulative;
	}

	internal ExperimentDownloadLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ExperimentDownloadLog", PropertyDictionary);
	}

	public static void WriteLog(string pExperimentName, bool pSuccess, bool pCumulative)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ExperimentName", pExperimentName);
		dictionary.Add("Success", pSuccess);
		dictionary.Add("Cumulative", pCumulative);
		SPSimpleUsageEventLog.WriteLog("ExperimentDownloadLog", dictionary);
	}
}
