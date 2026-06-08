using System;
using System.Globalization;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal class SiteSearchQueryPropertiesTemplateBuilder : IQueryPropertiesTemplateBuilder
{
	public static readonly string UriScheme = "sitesearch";

	private static readonly string[] WhiteListProperties = new string[13]
	{
		"QueryText", "QueryTemplate", "SortList", "StartRow", "RefinementFilters", "ClientFunction", "ClientFunctionDetails", "Culture", "RankingModelId", "TrimDuplicatesIncludeId",
		"ReorderingRules", "EnableQueryRules", "HiddenConstraints"
	};

	void IQueryPropertiesTemplateBuilder.CheckPermissions()
	{
		SPWeb web = SPContext.Current.Web;
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)196608))
		{
			throw new SearchQueryException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Query_NoRightsToCreateQueryPropertiesTemplateFromUrlFormat), new object[1] { web.Url }));
		}
	}

	QueryPropertiesTemplate IQueryPropertiesTemplateBuilder.BuildTemplate()
	{
		ResultScriptWebPart resultScriptWebPart = new ResultScriptWebPart();
		try
		{
			RefinementScriptWebPart refinementScriptWebPart = new RefinementScriptWebPart();
			try
			{
				refinementScriptWebPart.QueryGroupName = QueryGroup.DefaultName;
				resultScriptWebPart.QueryGroupName = QueryGroup.DefaultName;
				ScriptApplicationManager current = ScriptApplicationManager.GetCurrent(null);
				current.RegisterScriptWebPart(resultScriptWebPart);
				current.RegisterScriptWebPart(refinementScriptWebPart);
				resultScriptWebPart.DataProvider.ClientType = "SiteSearch";
				resultScriptWebPart.DataProvider.Properties["ClientFunction"] = "AllResults";
				KeywordQuery keywordQuery = current.CreateTemplateQuery(QueryGroup.DefaultName);
				QueryProperties queryProperties = keywordQuery.Properties as QueryProperties;
				queryProperties["ClientFunction"] = "AllResults";
				return new QueryPropertiesTemplate(WhiteListProperties, queryProperties);
			}
			finally
			{
				((IDisposable)refinementScriptWebPart)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)resultScriptWebPart)?.Dispose();
		}
	}

	internal static string CreateQueryPropertiesTemplateUrl()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2]
		{
			UriScheme,
			QueryPropertiesTemplateBuilderFactory.WebRootPseudoHost
		});
	}
}
