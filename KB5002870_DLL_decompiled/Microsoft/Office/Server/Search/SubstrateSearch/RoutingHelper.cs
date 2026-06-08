using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class RoutingHelper
{
	private const string ForceLocalEvaluationParameter = "ForceLocalEvaluation";

	internal static bool IsNotSupportedBy3SApi()
	{
		if (KillSwitchControl.SubstrateSearchDisableSkipAppOnly)
		{
			return false;
		}
		bool isRegularIntranetUser = true;
		if (IdentityHelper.IsRegularIntranetUser(out isRegularIntranetUser) && !isRegularIntranetUser)
		{
			return true;
		}
		if (IdentityHelper.IsAppOnlyQuery())
		{
			return true;
		}
		return false;
	}

	internal static bool IsGraphQuery(QueryProperties properties)
	{
		bool flag = properties.ContainsKey("GraphQuery");
		bool flag2 = properties.SourceId == Source.GraphSourceId;
		if (flag || flag2)
		{
			return true;
		}
		return false;
	}

	internal static bool IsSubstrateRoutedQuery(QueryProperties properties)
	{
		return properties.ContainsKey("3SRouted");
	}

	internal static bool IsSubstrateEchoedQuery(QueryProperties properties)
	{
		return properties.ContainsKey("3SEcho");
	}

	internal static bool IsNotSupportedByLss(QueryProperties properties)
	{
		bool flag = IsXRankQuery(properties);
		bool flag2 = IsFqlQuery(properties);
		bool flag3 = flag || flag2;
		if (flag3)
		{
			ULS.SendTraceTag(36577417u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Query not supported by LSS: XRank={0}, FQL:{1}", flag, flag2);
		}
		return flag3;
	}

	internal static bool IsFqlQuery(QueryProperties properties)
	{
		if (properties is KeywordQueryProperties keywordQueryProperties)
		{
			return keywordQueryProperties.EnableFQL;
		}
		return false;
	}

	internal static bool IsXRankQuery(QueryProperties properties)
	{
		if (properties != null)
		{
			if (properties.QueryText == null || !properties.QueryText.Contains(" XRANK("))
			{
				if (properties.QueryTemplate != null)
				{
					return properties.QueryTemplate.Contains(" XRANK(");
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool IsLocalEvaluationRequested(QueryProperties properties)
	{
		string originalResultsUrl = GetOriginalResultsUrl(properties);
		if (!string.IsNullOrWhiteSpace(originalResultsUrl) && Uri.TryCreate(originalResultsUrl, UriKind.Absolute, out var result) && !string.IsNullOrWhiteSpace(result.Query))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(result.Query);
			return nameValueCollection["ForceLocalEvaluation"] != null;
		}
		return false;
	}

	internal static bool IsExcludedClientTypeFromSubstrateSearchForwarding(QueryProperties properties)
	{
		if (!string.IsNullOrWhiteSpace(properties.ClientType) && !properties.ClientType.Equals("CSOM", StringComparison.OrdinalIgnoreCase) && !properties.ClientType.Equals("OM", StringComparison.OrdinalIgnoreCase))
		{
			return properties.ClientType.Equals("ObjectModel", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static bool IsMultiGeoQuery(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (IsGraphQuery(properties))
		{
			return false;
		}
		if (IsLocalEvaluationRequested(properties))
		{
			return false;
		}
		if (IsExcludedClientTypeFromSubstrateSearchForwarding(properties))
		{
			return false;
		}
		bool? flag = IsEnableMultiGeoSearchRequested(properties);
		if (flag.HasValue)
		{
			return flag.Value;
		}
		bool? flag2 = IsCrossGeoQueryRequested(properties);
		if (flag2.HasValue)
		{
			return flag2.Value;
		}
		if (IsMultiGeoAutoForwardingEnabled(properties, snapshot, context))
		{
			return true;
		}
		return false;
	}

	internal static bool IsPri0MultiGeoQueryClientTypes(QueryProperties properties)
	{
		if (properties.ClientType != null)
		{
			return SubstrateAppConstants.MultiGeo.MultiGeoClientTypes.Contains(properties.ClientType);
		}
		return false;
	}

	internal static bool IsEnterpriseSearchCenterClient(QueryProperties properties, SPContext context)
	{
		bool flag = properties.ClientType != null && properties.ClientType.Equals("EnterpriseSearchCenter", StringComparison.OrdinalIgnoreCase);
		bool flag2 = context != null && context.Web != null && context.Web.WebTemplate != null && context.Web.WebTemplate.Equals("SRCHCEN", StringComparison.OrdinalIgnoreCase);
		if (flag2 && properties.ClientType != null && properties.ClientType.StartsWith("SPHome", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	private static bool IsMultiGeoAutoForwardingEnabled(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context)
	{
		if (IsEnterpriseSearchCenterClient(properties, context))
		{
			return true;
		}
		if ((FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchQueryWithExtendedClientTypes) || FlightHelper.IsFeatureEnabled(snapshot, ExpFeatureId.SubstrateSearchMultiGeoGA)) && IsPri0MultiGeoQueryClientTypes(properties))
		{
			return true;
		}
		return false;
	}

	private static bool? IsCrossGeoQueryRequested(QueryProperties properties)
	{
		return RestHelper.GetQueryBoolPropertyValue(properties, "CrossGeoQuery");
	}

	private static bool? IsEnableMultiGeoSearchRequested(QueryProperties properties)
	{
		return RestHelper.GetQueryBoolPropertyValue(properties, "EnableMultiGeoSearch");
	}

	private static string GetOriginalResultsUrl(QueryProperties properties)
	{
		if (properties.TryGetValue("OriginalResultsUrl", out var value))
		{
			string text = value as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		if (KillSwitchControl.SubstrateSearchReferer)
		{
			return null;
		}
		return ContextHelper.GetReferer();
	}
}
