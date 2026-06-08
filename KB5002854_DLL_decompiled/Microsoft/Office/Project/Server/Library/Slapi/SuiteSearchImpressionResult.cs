using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SuiteSearchImpressionResult : SPSimpleUsageEvent
{
	internal string PageImpressionId;

	internal string BlockIndex;

	internal string ChangedDate;

	internal string ResultId;

	internal string ResultPosition;

	internal string ResultType;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageImpressionId", PageImpressionId);
			dictionary.Add("BlockIndex", BlockIndex);
			dictionary.Add("ChangedDate", ChangedDate);
			dictionary.Add("ResultId", ResultId);
			dictionary.Add("ResultPosition", ResultPosition);
			dictionary.Add("ResultType", ResultType);
			return dictionary;
		}
	}

	public SuiteSearchImpressionResult(string pPageImpressionId, string pBlockIndex, string pChangedDate, string pResultId, string pResultPosition, string pResultType)
	{
		PageImpressionId = pPageImpressionId;
		BlockIndex = pBlockIndex;
		ChangedDate = pChangedDate;
		ResultId = pResultId;
		ResultPosition = pResultPosition;
		ResultType = pResultType;
	}

	internal SuiteSearchImpressionResult()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionResult", PropertyDictionary);
	}

	public static void WriteLog(string pPageImpressionId, string pBlockIndex, string pChangedDate, string pResultId, string pResultPosition, string pResultType)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PageImpressionId", pPageImpressionId);
		dictionary.Add("BlockIndex", pBlockIndex);
		dictionary.Add("ChangedDate", pChangedDate);
		dictionary.Add("ResultId", pResultId);
		dictionary.Add("ResultPosition", pResultPosition);
		dictionary.Add("ResultType", pResultType);
		SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionResult", dictionary);
	}
}
