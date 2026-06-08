using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SuiteSearchImpressionBlock : SPSimpleUsageEvent
{
	internal string PageImpressionId;

	internal string BlockIndex;

	internal string BlockType;

	internal string Latency;

	internal string SourcePageImpressionId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageImpressionId", PageImpressionId);
			dictionary.Add("BlockIndex", BlockIndex);
			dictionary.Add("BlockType", BlockType);
			dictionary.Add("Latency", Latency);
			dictionary.Add("SourcePageImpressionId", SourcePageImpressionId);
			return dictionary;
		}
	}

	public SuiteSearchImpressionBlock(string pPageImpressionId, string pBlockIndex, string pBlockType, string pLatency, string pSourcePageImpressionId)
	{
		PageImpressionId = pPageImpressionId;
		BlockIndex = pBlockIndex;
		BlockType = pBlockType;
		Latency = pLatency;
		SourcePageImpressionId = pSourcePageImpressionId;
	}

	internal SuiteSearchImpressionBlock()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionBlock", PropertyDictionary);
	}

	public static void WriteLog(string pPageImpressionId, string pBlockIndex, string pBlockType, string pLatency, string pSourcePageImpressionId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PageImpressionId", pPageImpressionId);
		dictionary.Add("BlockIndex", pBlockIndex);
		dictionary.Add("BlockType", pBlockType);
		dictionary.Add("Latency", pLatency);
		dictionary.Add("SourcePageImpressionId", pSourcePageImpressionId);
		SPSimpleUsageEventLog.WriteLog("SuiteSearchImpressionBlock", dictionary);
	}
}
