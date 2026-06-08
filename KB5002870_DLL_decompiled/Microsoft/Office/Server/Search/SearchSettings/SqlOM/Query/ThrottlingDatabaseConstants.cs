using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Throttling;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;

internal static class ThrottlingDatabaseConstants
{
	internal const string StoredProcedure_GetQueryThrottlingSetting = "proc_MSS_GetQueryThrottlingSetting";

	internal const string StoredProcedure_UpdateQueryThrottlingSetting = "proc_MSS_UpdateQueryThrottlingSetting";

	internal const string StoredProcedure_DeleteQueryThrottlingSetting = "proc_MSS_DeleteQueryThrottlingSetting";

	internal const string StoredProcedure_DeleteExactQueryThrottlingSetting = "proc_MSS_DeleteExactQueryThrottlingSetting";

	internal const string StoredProcedure_GetQueryThrottlingSettingsOverridenTenants = "proc_MSS_GetQueryThrottlingSettingsOverridenTenants";

	internal const string StoredProcedure_GetQueryThrottlingSettings = "proc_MSS_GetQueryThrottlingSettings";

	internal const string ParameterName_TenantId = "TenantId";

	internal const string ParameterName_SettingName = "SettingName";

	internal const string ParameterName_Value = "Value";

	internal const string ParameterName_ReturnValue = "ReturnValue";

	internal const string ParameterName_LastUpdateTime = "LastUpdateTime";

	internal const string SettingName_LatencyGoal = "LatencyGoal";

	internal const string SettingName_LatencyMultiplier = "LatencyMultiplier";

	internal const string SettingName_CpuTheshold = "CpuThreshold";

	internal const string SettingName_LoadThreshold = "LoadThreshold";

	internal const string SettingName_ExclusionRulePrefix = "Exclude:";

	internal const string SettingName_ExclusionRuleGroupPrefix = "[ExclusionRuleBegin]";

	internal const string SettingName_ExclusionRuleOperatorPrefix = "=";

	internal const string SettingName_ExclusionRuleComplexOperatorExpression = "(={eop:(?:equals|contains|startswith|endswith|regex)})";

	internal const string SettingName_ExclusionRuleGroupFormat = "[ExclusionRuleBegin]{0}[ExclusionRuleEnd]";

	internal const string SettingName_ExclusionRuleGroupExpression = "\\[ExclusionRuleBegin\\](.*?)\\[ExclusionRuleEnd\\]";

	internal const string SettingName_ExclusionRuleFormat = "Exclude:{0}{1}{2}";

	internal const int ReadOverridenTenants_TenantId = 0;

	private static Dictionary<string, string> MatchableProperties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "PartitionId", "PartitionId" },
		{ "SiteId", "SiteId" },
		{ "SourceId", "SourceId" },
		{ "QueryTemplate", "QueryTemplate" },
		{ "QueryText", "QueryText" },
		{ "OriginalQueryText", "OriginalQueryText" },
		{ "ClientType", "ClientType" },
		{ "GraphQuery", "GraphQuery" },
		{ "User", "User" },
		{ "WebId", "WebId" }
	};

	private static Dictionary<string, string> AllowedOperators = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "=", "=" },
		{ "equals", "={eop:equals}" },
		{ "contains", "={eop:contains}" },
		{ "startswith", "={eop:startswith}" },
		{ "endswith", "={eop:endswith}" },
		{ "regex", "={eop:regex}" }
	};

	internal static string GetLatencyMultiplierSettingName(QueryThrottlingTier tier)
	{
		return string.Format("{0}-{1}", "LatencyMultiplier", tier.ToString());
	}

	internal static string GetWildcardLatencyMultiplierSettingName()
	{
		return string.Format("{0}%", "LatencyMultiplier");
	}

	internal static string GetCanonicalPropertyName(string property)
	{
		if (string.IsNullOrWhiteSpace(property))
		{
			throw new ArgumentException("Name of property to match in query exclusion rule must be non-null and non-whitespace");
		}
		if (!MatchableProperties.TryGetValue(property, out var value))
		{
			throw new ArgumentException($"The specified property name cannot be used in query exclusion rules. Provided Property : {property}");
		}
		return value;
	}

	internal static string GetCanonicalOperatorName(string exclusionOperator)
	{
		if (string.IsNullOrWhiteSpace(exclusionOperator))
		{
			throw new ArgumentException("Name of operator to match in query exclusion rule must be non-null and non-whitespace");
		}
		if (!AllowedOperators.TryGetValue(exclusionOperator, out var value))
		{
			throw new ArgumentException($"The specified operator name cannot be used in query exclusion rules. Provided Operator : {exclusionOperator}");
		}
		return value;
	}

	internal static string GetExclusionRuleSettingName(string property, string exclusionOperator, string value)
	{
		return $"Exclude:{property}{exclusionOperator}{value}";
	}

	internal static string GetExclusionGroupSettingName(string property, string exclusionOperator, string value)
	{
		string exclusionRuleSettingName = GetExclusionRuleSettingName(property, exclusionOperator, value);
		return $"[ExclusionRuleBegin]{exclusionRuleSettingName}[ExclusionRuleEnd]";
	}
}
