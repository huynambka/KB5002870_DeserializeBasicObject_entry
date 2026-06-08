using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SuiteSearchSmiley : SPSimpleUsageEvent
{
	internal string PageImpressionId;

	internal string SmileyType;

	internal string Message;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageImpressionId", PageImpressionId);
			dictionary.Add("SmileyType", SmileyType);
			dictionary.Add("Message", Message);
			return dictionary;
		}
	}

	public SuiteSearchSmiley(string pPageImpressionId, string pSmileyType, string pMessage)
	{
		PageImpressionId = pPageImpressionId;
		SmileyType = pSmileyType;
		Message = pMessage;
	}

	internal SuiteSearchSmiley()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SuiteSearchSmiley", PropertyDictionary);
	}

	public static void WriteLog(string pPageImpressionId, string pSmileyType, string pMessage)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PageImpressionId", pPageImpressionId);
		dictionary.Add("SmileyType", pSmileyType);
		dictionary.Add("Message", pMessage);
		SPSimpleUsageEventLog.WriteLog("SuiteSearchSmiley", dictionary);
	}
}
