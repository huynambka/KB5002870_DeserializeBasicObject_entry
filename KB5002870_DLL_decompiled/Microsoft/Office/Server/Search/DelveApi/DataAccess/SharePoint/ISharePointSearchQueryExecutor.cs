using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal interface ISharePointSearchQueryExecutor
{
	Task<SharePointSearchResult> ExecuteQueryAsync(SharePointSearchQuery query);
}
