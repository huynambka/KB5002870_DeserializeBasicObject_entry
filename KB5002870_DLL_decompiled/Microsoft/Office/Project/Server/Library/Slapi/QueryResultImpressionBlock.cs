using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class QueryResultImpressionBlock : SPSimpleUsageEvent
{
	internal Guid BlockId;

	internal int BlockIndex;

	internal int BlockType;

	internal int QueryConditionRuleType;

	internal string TotalResultCount;

	internal string PageImpressionId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("BlockId", BlockId);
			dictionary.Add("BlockIndex", BlockIndex);
			dictionary.Add("BlockType", BlockType);
			dictionary.Add("QueryConditionRuleType", QueryConditionRuleType);
			dictionary.Add("TotalResultCount", TotalResultCount);
			dictionary.Add("PageImpressionId", PageImpressionId);
			return dictionary;
		}
	}

	public QueryResultImpressionBlock(Guid pBlockId, int pBlockIndex, int pBlockType, int pQueryConditionRuleType, string pTotalResultCount, string pPageImpressionId)
	{
		BlockId = pBlockId;
		BlockIndex = pBlockIndex;
		BlockType = pBlockType;
		QueryConditionRuleType = pQueryConditionRuleType;
		TotalResultCount = pTotalResultCount;
		PageImpressionId = pPageImpressionId;
	}

	internal QueryResultImpressionBlock()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("QueryResultImpressionBlock", PropertyDictionary);
	}

	public static void WriteLog(Guid pBlockId, int pBlockIndex, int pBlockType, int pQueryConditionRuleType, string pTotalResultCount, string pPageImpressionId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("BlockId", pBlockId);
		dictionary.Add("BlockIndex", pBlockIndex);
		dictionary.Add("BlockType", pBlockType);
		dictionary.Add("QueryConditionRuleType", pQueryConditionRuleType);
		dictionary.Add("TotalResultCount", pTotalResultCount);
		dictionary.Add("PageImpressionId", pPageImpressionId);
		SPSimpleUsageEventLog.WriteLog("QueryResultImpressionBlock", dictionary);
	}
}
