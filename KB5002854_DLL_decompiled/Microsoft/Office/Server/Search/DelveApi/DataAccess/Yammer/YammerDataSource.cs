using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Yammer;

internal class YammerDataSource
{
	private readonly IYammerExecutor yammerExecutor;

	public YammerDataSource(IDelveApiContext apiContext)
	{
		IDataAccessFactory dataAccessFactory = apiContext.DataAccessFactory;
		IHttpClient httpClient = dataAccessFactory.CreateYammerHttpClient();
		yammerExecutor = dataAccessFactory.CreateYammerExecutor(httpClient);
	}

	public Task<YammerCommentCountResponse> GetYammerCommentCounts(IList<string> urls)
	{
		return yammerExecutor.GetYammerCommentCountsAsync(urls);
	}
}
