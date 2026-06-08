using System;
using System.Web.OData.Query;

namespace Microsoft.Vroom.Helpers;

internal sealed class QueryTemplates : RequestQueryTemplate
{
	public const string UserFilesTemplate = "api/beta/Users('{0}')/files?";

	private const string WebFilteredUsedQueryTemplate = "api/beta/users('{0}')/officegraphinsights/used?$filter=ResourceVisualization/Type ne 'spsite' and ResourceVisualization/Type ne 'web' and not contains(ResourceVisualization/ContainerWebUrl,'/SiteAssets/SitePages/')&";

	private const string ExpandResourcesWithSelectedPropertiesTemplate = "$expand=Resource($select=Microsoft.OutlookServices.FileItem/Visualization,Microsoft.OutlookServices.FileItem/FileExtension,Microsoft.OutlookServices.FileItem/SharePointItem,Microsoft.OutlookServices.FileItem/FileSize)";

	public static readonly RequestQueryTemplate UserGroupMembershipTokenTemplate = new QueryTemplates("UserGroupMembershipTokenTemplate", "api/beta/Users('{0}')/groupmembershiptoken");

	public static readonly RequestQueryTemplate UsedFilesBatchService = new QueryTemplates("UsedFilesBatchService", "api/beta/users('{0}')/$batch");

	private QueryTemplates(string queryName, string queryTemplate)
		: base(queryName, queryTemplate)
	{
	}

	public static RequestQueryTemplate CreateQueryTemplateFromParameters(string queryName, string queryParameters)
	{
		string queryTemplate = "api/beta/Users('{0}')/files?" + queryParameters;
		return new QueryTemplates(queryName, queryTemplate);
	}

	public static RequestQueryTemplate WebFilteredUsedQuery(int top)
	{
		string queryTemplate = "api/beta/users('{0}')/officegraphinsights/used?$filter=ResourceVisualization/Type ne 'spsite' and ResourceVisualization/Type ne 'web' and not contains(ResourceVisualization/ContainerWebUrl,'/SiteAssets/SitePages/')&$expand=Resource($select=Microsoft.OutlookServices.FileItem/Visualization,Microsoft.OutlookServices.FileItem/FileExtension,Microsoft.OutlookServices.FileItem/SharePointItem,Microsoft.OutlookServices.FileItem/FileSize)&$top =" + top;
		return new QueryTemplates("WebFilteredUsedQuery", queryTemplate);
	}

	public static RequestQueryTemplate WebFilteredUserFiles(DateTime sinceDateTime, ODataQueryOptions queryOptions)
	{
		string arg = sinceDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		string text = $"$select=FileName,Id,FileSize,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats,LastSevenDaysAnalyticsStats&$orderBy=LastSevenDaysAnalyticsStats/ViewerCount desc&$filter=LastSevenDaysAnalyticsStats/LastActivityDateTime gt {arg} and (SharePointItem/ContentClass eq 'STS_ListItem_DocumentLibrary' or SharePointItem/ContentClass eq 'STS_ListItem_MySiteDocumentLibrary')";
		text = text + "&$skip=" + 0;
		text = text + "&$top=" + 10;
		string queryTemplate = "api/beta/Users('{0}')/files?" + text;
		return new QueryTemplates("WebFilteredUserFiles", queryTemplate);
	}
}
