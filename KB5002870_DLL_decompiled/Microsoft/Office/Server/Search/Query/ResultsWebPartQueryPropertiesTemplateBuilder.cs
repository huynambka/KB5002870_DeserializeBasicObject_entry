using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Query;

internal class ResultsWebPartQueryPropertiesTemplateBuilder : IQueryPropertiesTemplateBuilder
{
	private Uri webPartUri;

	private static readonly string GroupNameQueryStringKey = "groupname";

	public static readonly string UriScheme = "querygroup";

	private static readonly string[] WhitelistProperties = new string[19]
	{
		"QueryText", "SortList", "StartRow", "RefinementFilters", "Culture", "ClientFunction", "ClientFunctionDetails", "RankingModelId", "TrimDuplicatesIncludeId", "ReorderingRules",
		"EnableQueryRules", "HiddenConstraints", "ListId", "ListItemId", "TermId", "TermSetId", "TermStoreId", "ResultsUrl", "Refiners"
	};

	public ResultsWebPartQueryPropertiesTemplateBuilder(Uri webPartUri)
	{
		this.webPartUri = webPartUri;
	}

	void IQueryPropertiesTemplateBuilder.CheckPermissions()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		SPListItem listItem = web.GetListItem(web.Url + webPartUri.AbsolutePath);
		if (listItem == null || !((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)131072))
		{
			throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Query_NoRightsToCreateQueryPropertiesTemplateFromUrlFormat), new object[1] { webPartUri.ToString() }));
		}
	}

	QueryPropertiesTemplate IQueryPropertiesTemplateBuilder.BuildTemplate()
	{
		string text = webPartUri.AbsolutePath.TrimStart('/');
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(webPartUri.Query);
		string queryGroupName = nameValueCollection[GroupNameQueryStringKey];
		SPLimitedWebPartManager limitedWebPartManager = SPContext.Current.Web.GetLimitedWebPartManager(text, PersonalizationScope.Shared);
		IEnumerable<DisplayScriptWebPart> enumerable = from wp in ((IEnumerable)limitedWebPartManager.WebParts).OfType<DisplayScriptWebPart>()
			where string.Compare(wp.QueryGroupName, queryGroupName, StringComparison.Ordinal) == 0
			select wp;
		ScriptApplicationManager current = ScriptApplicationManager.GetCurrent(null);
		foreach (DisplayScriptWebPart item in enumerable)
		{
			current.RegisterScriptWebPart(item);
		}
		KeywordQuery keywordQuery = current.CreateTemplateQuery(queryGroupName);
		QueryProperties properties = keywordQuery.Properties as QueryProperties;
		return new QueryPropertiesTemplate(WhitelistProperties, properties);
	}

	public static string CreateQueryPropertiesTemplateUrl(ResultScriptWebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}?{3}={4}", UriScheme, QueryPropertiesTemplateBuilderFactory.WebRootPseudoHost, SPContext.Current.ListItem.Url, GroupNameQueryStringKey, SPHttpUtility.UrlKeyValueEncode(webPart.QueryGroupName));
	}
}
