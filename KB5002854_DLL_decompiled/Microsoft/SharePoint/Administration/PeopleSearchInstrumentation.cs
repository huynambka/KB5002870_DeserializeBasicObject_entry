using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

public class PeopleSearchInstrumentation : SPSimpleUsageEvent
{
	internal string SubFeature;

	internal string AnalysisResult;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SubFeature", SubFeature);
			dictionary.Add("AnalysisResult", AnalysisResult);
			return dictionary;
		}
	}

	public PeopleSearchInstrumentation(string pSubFeature, string pAnalysisResult)
	{
		SubFeature = pSubFeature;
		AnalysisResult = pAnalysisResult;
	}

	internal PeopleSearchInstrumentation()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PeopleSearchInstrumentation", PropertyDictionary);
	}

	public static void WriteLog(string pSubFeature, string pAnalysisResult)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SubFeature", pSubFeature);
		dictionary.Add("AnalysisResult", pAnalysisResult);
		SPSimpleUsageEventLog.WriteLog("PeopleSearchInstrumentation", dictionary);
	}
}
