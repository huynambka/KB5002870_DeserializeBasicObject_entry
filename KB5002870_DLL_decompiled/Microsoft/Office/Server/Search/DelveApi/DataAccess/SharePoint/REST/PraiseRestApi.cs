using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal sealed class PraiseRestApi : SharePointRestApiBase, IPraiseDataSource, IDisposable
{
	private const string baseEndpoint = "/praise/{0}/";

	private const string receivedEndpoint = "/praise/{0}/received";

	private const string givenEndpoint = "/praise/{0}/given";

	private const string allEndpoint = "/praise/{0}/all";

	private const string postEndpoint = "/praise/{0}/";

	private const string likeEndpoint = "/praise/{0}/like";

	private const string unlikeEndpoint = "/praise/{0}/unlike";

	protected override Func<HttpResponseMessage, Task<MiddleTierException>> SharePointInternalServerErrorHandler => async delegate(HttpResponseMessage response)
	{
		DelveApiError error = await HttpContentExtensions.ReadAsAsync<DelveApiError>(response.Content).ConfigureAwait(continueOnCapturedContext: false);
		return error.ErrorCode switch
		{
			DelveApiErrorCode.PraiseUserNotFound => new MiddleTierNotFoundException(DelveApiErrorCode.PraiseUserNotFound, error.ErrorMessage), 
			DelveApiErrorCode.PraiseFailed => new MiddleTierInternalServerErrorException(DelveApiErrorCode.PraiseFailed, error.ErrorMessage), 
			_ => null, 
		};
	};

	public PraiseRestApi(IDelveApiContext apiContext, IHttpClient httpClient)
		: base(apiContext, httpClient, DelveApiErrorCode.SPOPraiseAuthorizationError, DelveApiErrorCode.SPOPraiseForbiddenError, DelveApiErrorCode.SPOPraiseFailed)
	{
	}

	public Task<PraiseItem[]> GetPraise(string userName, PraiseDirection direction, DateTime? startDate, DateTime? endDate)
	{
		Uri requestUri = CreateSharePointPraiseUri(direction switch
		{
			PraiseDirection.Given => "/praise/{0}/given", 
			PraiseDirection.Received => "/praise/{0}/received", 
			_ => "/praise/{0}/all", 
		}, userName);
		return PerformSharePointGetRequestAsync<PraiseItem[]>(requestUri, "GetPraise");
	}

	public Task<PraiseItem> PostPraise(string userName, int? badgeId, string message, bool? skipEmailNotification)
	{
		Uri uri = CreateSharePointPraiseUri("/praise/{0}/", userName);
		if (skipEmailNotification.HasValue)
		{
			uri.Append("?skipEmailNotification=" + skipEmailNotification.Value);
		}
		PraiseItem praiseItem = new PraiseItem();
		praiseItem.BadgeId = badgeId;
		praiseItem.Message = message;
		PraiseItem praiseItem2 = praiseItem;
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)praiseItem2));
		return PerformSharePointPostRequestAsync<PraiseItem>(uri, content, "PostPraise");
	}

	public Task<PraiseItem> SetPraiseLikeUnlike(Guid praiseId, PraiseLikeChange like)
	{
		Uri requestUri = CreateSharePointPraiseUri(like switch
		{
			PraiseLikeChange.Like => "/praise/{0}/like", 
			PraiseLikeChange.Unlike => "/praise/{0}/unlike", 
			_ => throw new ArgumentException("Unrecognized value " + like, "like"), 
		}, praiseId.ToString());
		return PerformSharePointPostRequestAsync<PraiseItem>(requestUri, null, "SetPraiseLikeUnlike");
	}

	private Uri CreateSharePointPraiseUri(string basePath, string parameter)
	{
		string text = string.Format(basePath, parameter);
		return base.SharePointDelveApiServerUrl.Append(text);
	}

	void IDisposable.Dispose()
	{
	}
}
