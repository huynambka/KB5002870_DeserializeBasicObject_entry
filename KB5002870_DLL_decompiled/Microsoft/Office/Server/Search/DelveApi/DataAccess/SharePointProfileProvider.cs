using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal sealed class SharePointProfileProvider
{
	private const string LegacyBlogKey = "urn_x003a_schemas_x002d_microsoft_x002d_com_x003a_sharepoint_x003a_portal_x003a_profile_x003a_blogwebid";

	private const string IsBlogEnabledKey = "IsBlogEnabled";

	private const string WebPropertiesPath = "_api/web/allproperties";

	private const string IsBlogEnabledPath = "_api/SP.Publishing.PointPublishingTenantManager/isblogenabled";

	private const string SharePointProfileImageTemplate = "_layouts/15/userphoto.aspx?username={0}&size={1}";

	private readonly IHttpClient sharePointHttpClient;

	private readonly IDelveApiContext apiContext;

	public SharePointProfileProvider(IHttpClient sharePointHttpClient, IDelveApiContext apiContext)
	{
		this.sharePointHttpClient = sharePointHttpClient;
		this.apiContext = apiContext;
	}

	public async Task<HttpResponseMessage> GetPersonProfileImage(string username, ProfileImageSize size, bool disablePlaceholders)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string imageSize = MapSharePointPictureSize(size);
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				string imagePath = string.Format(CultureInfo.InvariantCulture, "_layouts/15/userphoto.aspx?username={0}&size={1}", new object[2] { username, imageSize });
				using HttpRequestMessage requestMessage = new HttpRequestMessage(requestUri: apiContext.SharePointServerUrl.Append(imagePath).AbsoluteUri, method: HttpMethod.Get);
				requestMessage.Headers.Add("Accept", "image/*");
				HttpResponseMessage response = await sharePointHttpClient.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
				response.Headers.Date = response.Headers.Date ?? DateTimeOffset.UtcNow;
				CacheControlHeaderValue cacheControl = response.Headers.CacheControl ?? new CacheControlHeaderValue();
				response.Headers.CacheControl = new CacheControlHeaderValue
				{
					Private = true,
					MaxAge = (cacheControl.MaxAge.HasValue ? cacheControl.MaxAge : new TimeSpan?(DelveConstants.CacheControlMaxAgeForImages)),
					SharedMaxAge = (cacheControl.SharedMaxAge.HasValue ? cacheControl.SharedMaxAge : new TimeSpan?(DelveConstants.CacheControlMaxAgeForImages))
				};
				HttpContentHeaders contentHeaders = response.Content.Headers;
				if (disablePlaceholders && contentHeaders.ContentDisposition != null && contentHeaders.ContentDisposition.FileName != null && contentHeaders.ContentDisposition.FileName.StartsWith("PersonPlaceholder"))
				{
					response.Dispose();
					throw new HttpResponseException(HttpStatusCode.NotFound);
				}
				return response;
			}
			catch (Exception ex)
			{
				if (ex is MiddleTierException || ex is HttpResponseException)
				{
					throw;
				}
				ULS.SendTraceTag(8754572u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to fetch user's profile image: {0}", ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to fetch user's profile image.");
			}
		}
		finally
		{
			ULS.SendTraceTag(8754573u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "GetPersonProfileImage finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task<bool> GetHasLegacyBlog(string oneDriveUrl)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string rootUri = oneDriveUrl.TrimEnd('/');
			string requestUri = string.Format("{0}/{1}", rootUri, "_api/web/allproperties");
			HttpRequestExecutor<JsonResponseWrapper<Dictionary<string, object>>> requestHelper = new HttpRequestExecutor<JsonResponseWrapper<Dictionary<string, object>>>(sharePointHttpClient, new DelveApiErrorContext("GetHasLegacyBlog"));
			return (await requestHelper.PerformGetRequestAsync(new Uri(requestUri)).ConfigureAwait(continueOnCapturedContext: false)).D.ContainsKey("urn_x003a_schemas_x002d_microsoft_x002d_com_x003a_sharepoint_x003a_portal_x003a_profile_x003a_blogwebid");
		}
		catch (MiddleTierException ex)
		{
			if (ex.InnerRequestStatusCode == HttpStatusCode.NotFound)
			{
				ULS.SendTraceTag(18392655u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SharePointProfileProvider.GetHasLegacyBlog.NotFound");
				return false;
			}
			throw;
		}
		catch (Exception ex2)
		{
			if (ex2 is HttpResponseException)
			{
				throw;
			}
			ULS.SendTraceTag(8754574u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to fetch properties for a web: {0}", ex2);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to fetch properties for a web.");
		}
	}

	public async Task<bool> GetIsBlogEnabled(string sharePointSiteUrl)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string rootUri = sharePointSiteUrl.TrimEnd('/');
			string requestUri = string.Format("{0}/{1}", rootUri, "_api/SP.Publishing.PointPublishingTenantManager/isblogenabled");
			HttpRequestExecutor<JsonResponseWrapper<Dictionary<string, bool>>> requestHelper = new HttpRequestExecutor<JsonResponseWrapper<Dictionary<string, bool>>>(sharePointHttpClient, new DelveApiErrorContext("GetIsBlogEnabled"));
			return (await requestHelper.PerformGetRequestAsync(new Uri(requestUri)).ConfigureAwait(continueOnCapturedContext: false)).D["IsBlogEnabled"];
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException || ex is HttpResponseException)
			{
				throw;
			}
			ULS.SendTraceTag(18133784u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to fetch properties for a web: {0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to fetch properties for a web.");
		}
	}

	private static string MapSharePointPictureSize(ProfileImageSize size)
	{
		return size switch
		{
			ProfileImageSize.Small => "S", 
			ProfileImageSize.Medium => "M", 
			ProfileImageSize.Large => "L", 
			ProfileImageSize.Default => string.Empty, 
			_ => string.Empty, 
		};
	}
}
