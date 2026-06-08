using System;
using System.Collections.Specialized;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal abstract class SharePointRestApiBase
{
	private readonly IHttpClient httpClient;

	protected readonly IDelveApiContext apiContext;

	private Uri sharePointDelveApiServerUrl;

	private Uri sharePointServerUrl;

	private readonly DelveApiErrorCode authError;

	private readonly DelveApiErrorCode forbiddenError;

	private readonly DelveApiErrorCode internalServerError;

	protected virtual Func<HttpResponseMessage, Task<MiddleTierException>> SharePointInternalServerErrorHandler => null;

	protected Uri SharePointDelveApiServerUrl
	{
		get
		{
			if (sharePointDelveApiServerUrl == null)
			{
				sharePointDelveApiServerUrl = SharePointServerUrl.Append("_vti_bin/DelveApi.ashx");
			}
			return sharePointDelveApiServerUrl;
		}
	}

	protected Uri SharePointServerUrl => sharePointServerUrl ?? (sharePointServerUrl = apiContext.SharePointServerUrl);

	public SharePointRestApiBase(IDelveApiContext apiContext, IHttpClient httpClient, DelveApiErrorCode authError = DelveApiErrorCode.SharePointUnauthorizedError, DelveApiErrorCode forbiddenError = DelveApiErrorCode.SharePointForbiddenError, DelveApiErrorCode internalServerError = DelveApiErrorCode.InternalApiError)
	{
		this.httpClient = httpClient;
		this.apiContext = apiContext;
		this.authError = authError;
		this.forbiddenError = forbiddenError;
		this.internalServerError = internalServerError;
	}

	protected HttpRequestExecutor<T> GetSharePointRequestExecutor<T>(NameValueCollection extraHeaders = null, [CallerMemberName] string memberName = "")
	{
		DelveApiErrorContext errorContext = new DelveApiErrorContext(memberName, authError, forbiddenError, internalServerError);
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("X-Delve-ClientPlatform", apiContext.RequestContext.Request.Headers.Get("X-Delve-ClientPlatform"));
		NameValueCollection nameValueCollection2 = new NameValueCollection(nameValueCollection);
		if (extraHeaders != null)
		{
			foreach (string extraHeader in extraHeaders)
			{
				nameValueCollection2[extraHeader] = extraHeaders[extraHeader];
			}
		}
		return new HttpRequestExecutor<T>(httpClient, errorContext, SharePointInternalServerErrorHandler, nameValueCollection2);
	}

	protected async Task<TResult> PerformSharePointGetRequestAsync<TResult>(Uri requestUri, [CallerMemberName] string memberName = "")
	{
		HttpRequestExecutor<TResult> executor = GetSharePointRequestExecutor<TResult>(null, memberName);
		return await executor.PerformGetRequestAsync(requestUri);
	}

	protected async Task<TResult> PerformSharePointPostRequestAsync<TResult>(Uri requestUri, HttpContent content = null, [CallerMemberName] string memberName = "")
	{
		HttpRequestExecutor<TResult> executor = GetSharePointRequestExecutor<TResult>(null, memberName);
		return await executor.PerformPostRequestAsync(requestUri, content ?? new StringContent(string.Empty));
	}
}
