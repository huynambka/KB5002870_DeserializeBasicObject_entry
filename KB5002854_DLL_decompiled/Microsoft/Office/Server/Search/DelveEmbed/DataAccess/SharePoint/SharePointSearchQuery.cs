using System.Linq;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess.SharePoint;

internal class SharePointSearchQuery
{
	protected static readonly string[] DelveEmbdContentSelectProperties = new string[18]
	{
		"Title", "SiteTitle", "FileType", "SecondaryFileExtension", "OriginalPath", "HitHighlightedSummary", "ContentClass", "ContentType", "ViewCountLifeTime", "LikeCountLifetime",
		"DocumentPreviewMetadata", "ServerRedirectedURL", "DefaultEncodingURL", "FileExtension", "SiteId", "WebId", "UniqueId", "ContentTypeId"
	};

	private static string queryText;

	private int startRow;

	private int rowLimit = 1;

	internal SPWeb SpWeb { get; set; }

	public static SharePointSearchQuery CreateContentQuery(string issuedQueryText = null)
	{
		SharePointSearchQuery result = new SharePointSearchQuery();
		queryText = issuedQueryText ?? "*";
		return result;
	}

	internal object InternalGetQuery()
	{
		KeywordQuery keywordQuery = new KeywordQuery(SpWeb);
		keywordQuery.QueryText = queryText ?? "*";
		keywordQuery.RowLimit = rowLimit;
		keywordQuery.StartRow = startRow;
		keywordQuery.ClientType = "DelveEmbed";
		keywordQuery.BypassResultTypes = true;
		KeywordQuery keywordQuery2 = keywordQuery;
		keywordQuery2.SelectProperties.AddRange(DelveEmbdContentSelectProperties.ToArray());
		return keywordQuery2;
	}
}
