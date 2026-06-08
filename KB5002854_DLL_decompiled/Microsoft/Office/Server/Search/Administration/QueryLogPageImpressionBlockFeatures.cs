using System;
using Microsoft.Office.Server.Search.ClickPredict;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Administration;

public class QueryLogPageImpressionBlockFeatures
{
	[FeatureFunction(1, "BlockId")]
	public static Guid BlockId(QueryLogPageImpressionBlock data)
	{
		return data.BlockId;
	}

	[FeatureFunction(2, "BlockPosition")]
	public static int BlockPosition(QueryLogPageImpressionBlock data)
	{
		return data.BlockPosition;
	}

	[FeatureFunction(3, "NumResults")]
	public static int NumResults(QueryLogPageImpressionBlock data)
	{
		return data.NumResults;
	}

	[FeatureFunction(4, "ExternalNovelOrDupe")]
	public static int ExternalNovelOrDupe(QueryLogPageImpressionBlock data)
	{
		return (int)data.ExternalNovelOrDupe;
	}

	[FeatureFunction(5, "QueryConditionRuleType")]
	public static int QueryConditionRuleType(QueryLogPageImpressionBlock data)
	{
		return data.QueryConditionRuleType;
	}

	[FeatureFunction(6, "QueryHash")]
	public static int QueryHash(QueryLogPageImpressionBlock data)
	{
		return data.QueryHash;
	}

	public static int FeatureIDFromName(string name)
	{
		return name switch
		{
			"Bias" => 0, 
			"BlockId" => 1, 
			"BlockPosition" => 2, 
			"NumResults" => 3, 
			"ExternalNovelOrDupe" => 4, 
			"QueryConditionRuleType" => 5, 
			"QueryHash" => 6, 
			_ => throw new Exception("Unknown QueryLogPageImpressionBlock FeatureName: " + name), 
		};
	}

	public static string FeatureNameFromID(int ID)
	{
		return ID switch
		{
			0 => "Bias", 
			1 => "BlockId", 
			2 => "BlockPosition", 
			3 => "NumResults", 
			4 => "ExternalNovelOrDupe", 
			5 => "QueryConditionRuleType", 
			6 => "QueryHash", 
			_ => throw new Exception("Unknown QueryLogPageImpressionBlock FeatureID: " + ID), 
		};
	}
}
