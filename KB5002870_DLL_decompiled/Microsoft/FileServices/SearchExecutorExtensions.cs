using System;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal static class SearchExecutorExtensions
{
	private static Guid SearchQueryTracingKillSwitch = Guid.Parse("a76cf7c6-ba2d-48a1-9d94-4efff50040b7");

	public static ResultTableCollection ExecuteQueryWithTracing(this SearchExecutor searchExecutor, KeywordQuery query)
	{
		if (!FeatureHelper.Instance.IsKilled(SearchQueryTracingKillSwitch, "20180108", "SearchQueryTracingKillSwitch"))
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null && RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor { QueryStrings: not null } restRequestProcessor && restRequestProcessor.QueryStrings["dbsq"] == "f4ae6bab-2a12-4ddA-881a-085509553295")
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("ClientType: ").AppendLine(((Query)query).ClientType ?? "<null>");
				stringBuilder.Append("QueryTemplate: ").AppendLine(((Query)query).QueryTemplate ?? "<null>");
				stringBuilder.Append("QueryText: ").AppendLine(((Query)query).QueryText ?? "<null>");
				stringBuilder.Append("StartRow: ").AppendLine(((Query)query).StartRow.ToString());
				stringBuilder.Append("RowLimit: ").AppendLine(((Query)query).RowLimit.ToString());
				stringBuilder.Append("SourceId: ").AppendLine(((Query)query).SourceId.ToString());
				stringBuilder.Append("EnableSorting: ").AppendLine(query.EnableSorting.ToString());
				stringBuilder.Append("SortList: ").AppendLine((query.SortList == null) ? "<null>" : ((object)query.SortList).ToString());
				stringBuilder.Append("SelectProperties: ").AppendLine((query.SelectProperties == null) ? "<null>" : string.Join(" ", query.SelectProperties.Cast<string>()));
				ULS.SendTraceTag(34627678u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, SPHttpUtility.Base64UrlEncode(stringBuilder.ToString()));
			}
		}
		return searchExecutor.ExecuteQuery_Client((Query)(object)query);
	}
}
