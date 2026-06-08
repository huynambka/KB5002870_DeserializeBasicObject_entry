using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveEmbed.DataModel;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess.SharePoint;

internal class SharePointSearchDataSource
{
	private SharePointOmSearch sharePointSearchOm;

	private DelveEmbedContext delveEmbedContext;

	public SharePointSearchDataSource(DelveEmbedContext delveEmbedContext)
	{
		this.delveEmbedContext = delveEmbedContext;
		sharePointSearchOm = new SharePointOmSearch(delveEmbedContext);
	}

	public async Task<EmbedItem> GetDocumentByQueryTextAsync(string queryText)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				ULS.SendTraceTag(8409762u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "GetDocumentByQueryText({0}) start.", queryText);
				SharePointSearchQuery query = SharePointSearchQuery.CreateContentQuery(queryText);
				SharePointSearchResult embedItemSearchResult = await sharePointSearchOm.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false);
				if (embedItemSearchResult != null)
				{
					IList<EmbedItem> list = embedItemSearchResult.ParseEmbedItems();
					if (list.Count == 0)
					{
						throw new DelveEmbedException(DelveEmbedErrorCode.ItemNotFound, "The requested content cannot be found.", HttpStatusCode.NotFound);
					}
					if (list.Count > 1)
					{
						ULS.SendTraceTag(8409763u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Found {0} documents with queryText {1}. Expected 1.", list.Count, queryText);
					}
					return list.First();
				}
				throw new DelveEmbedInternalServerErrorException(DelveEmbedErrorCode.SearchFailedWithNoResults, "No search result was returned for this request.");
			}
			catch (Exception ex)
			{
				if (ex is DelveEmbedException)
				{
					throw;
				}
				ULS.SendTraceTag(8409792u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Search related exception thrown: {0}", ex);
				throw new DelveEmbedException(DelveEmbedErrorCode.SearchFailed, "A search related failure has occurred.", HttpStatusCode.NotFound);
			}
		}
		finally
		{
			ULS.SendTraceTag(8409793u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "GetDocumentByQueryText end.");
		}
	}
}
