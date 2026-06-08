using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

internal class RequestQueryInfo : IRequestQueryInfo
{
	private class QueryParamInfo
	{
		public bool IsDefault { get; set; }

		public HashSet<string> RequestedProperties { get; set; }
	}

	private Dictionary<string, QueryParamInfo> expandsQueryOptions = new Dictionary<string, QueryParamInfo>(StringComparer.OrdinalIgnoreCase);

	private RequestQueryInfo(RESTfulQuery restfulQuery)
	{
		InitExpandOptions(restfulQuery);
	}

	public bool IsExpandPropertyRequested(string expandQueryName, string expandQueryValue)
	{
		expandsQueryOptions.TryGetValue(expandQueryName, out var value);
		if (value != null)
		{
			if (!value.IsDefault)
			{
				if (value.RequestedProperties != null)
				{
					return value.RequestedProperties.Contains(expandQueryValue);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal void InitExpandOptions(RESTfulQuery restfulQuery)
	{
		if (restfulQuery == null)
		{
			return;
		}
		RESTfulQuery rESTfulQuery = restfulQuery.CreateQueryForProperty("formats");
		if (rESTfulQuery.Expand != null)
		{
			expandsQueryOptions = new Dictionary<string, QueryParamInfo> { 
			{
				"formats",
				new QueryParamInfo
				{
					IsDefault = (rESTfulQuery.Select == null)
				}
			} };
			if (rESTfulQuery.Select != null && rESTfulQuery.Select.Properties != null)
			{
				expandsQueryOptions["formats"].RequestedProperties = new HashSet<string>(rESTfulQuery.Select.Properties.Keys, StringComparer.OrdinalIgnoreCase);
			}
		}
	}

	public static IRequestQueryInfo GetQueryRequests(RESTfulQuery restfulQuery)
	{
		return new RequestQueryInfo(restfulQuery);
	}
}
