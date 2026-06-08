using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal sealed class OfficeGraphDataProvider
{
	private const string GetUserPhotoUrlTemplate = "{0}api/v2.0/users/{1}/photo/$value";

	private const string SetUserPhotoUrlTemplate = "{0}api/v2.0/me/photo/$value";

	private const string PrivacySettingsUrlTemplate = "{0}api/beta/me/graphprivacysettings";

	private const string GetModifiedContentUrlTemplate = "{0}api/beta/{1}/Files?$expand=Extensions($filter=id eq '~DocumentExtension' or id eq '~SharePointFileExtension')";

	private const string GetActivationOfUserUrlTemplate = "{0}api/beta/Users('{1}@{2}')/GetFileItems(relationshipTypeName='TrendingAroundNext')?$top=1";

	private readonly IDelveApiContext apiContext;

	private readonly IExchangeServiceProvider serviceProvider;

	private readonly IPreviewUrlBuilder previewUrlBuilder;

	public OfficeGraphDataProvider(IDelveApiContext apiContext, IExchangeServiceProvider serviceProvider, IPreviewUrlBuilder previewUrlBuilder)
	{
		this.apiContext = apiContext;
		this.serviceProvider = serviceProvider;
		this.previewUrlBuilder = previewUrlBuilder;
	}

	public async Task<IList<ContentItem>> GetModifiedContent(string userId, int skip, int limit = 10, string[] selectProperties = null)
	{
		if (userId.ToLower() != "me")
		{
			userId = $"Users('{userId}')";
		}
		IList<OfficeGraphItem> results = await GetModifiedContentSingleQuery(userId).ConfigureAwait(continueOnCapturedContext: false);
		DocumentPreviewProvider previewProvider = new DocumentPreviewProvider(previewUrlBuilder);
		OfficeGraphResultMapper resultMapper = new OfficeGraphResultMapper(previewProvider);
		return resultMapper.MapResults(results, selectProperties);
	}

	public async Task<IList<OfficeGraphItem>> GetModifiedContentSingleQuery(string userId)
	{
		HttpRequestExecutor<JObject> requestExecutor = GetRequestExecutor<JObject>("GetModifiedContent");
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/beta/{1}/Files?$expand=Extensions($filter=id eq '~DocumentExtension' or id eq '~SharePointFileExtension')", new object[2] { serviceProvider.ExchangeServerUrl, userId });
		JsonValueArrayWrapper<OfficeGraphItem> result = JsonConvert.DeserializeObject<JsonValueArrayWrapper<OfficeGraphItem>>(((object)(await requestExecutor.PerformGetRequestAsync(new Uri(requestUrl, UriKind.Absolute)).ConfigureAwait(continueOnCapturedContext: false))).ToString(), (JsonConverter[])(object)new JsonConverter[1] { (JsonConverter)new OfficeGraphItemConverter<OfficeGraphFileItemExtension>() });
		return result.Array;
	}

	public async Task<OfficeGraphPrivacySettings> GetPrivacySettings()
	{
		HttpRequestExecutor<string> requestExecutor = GetRequestExecutor<string>("GetPrivacySettings");
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/beta/me/graphprivacysettings", new object[1] { apiContext.ExchangeServerUrl });
		ULS.SendTraceTag(17368270u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetPrivacySettings Begin {0}", requestUrl);
		string jsonResponse = string.Empty;
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				jsonResponse = await requestExecutor.PerformGetRequestAsync(new Uri(requestUrl, UriKind.Absolute)).ConfigureAwait(continueOnCapturedContext: false);
				return JsonConvert.DeserializeObject<OfficeGraphPrivacySettings>(jsonResponse);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17367508u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetPrivacySettings Failed '{0}' - {1}", jsonResponse, ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to get user's privacy settings.");
			}
		}
		finally
		{
			ULS.SendTraceTag(17367509u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetPrivacySettings End");
		}
	}

	public async Task<OfficeGraphPrivacySettings> SetPrivacySettings(bool activitySharingDisabledForUser)
	{
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/beta/me/graphprivacysettings", new object[1] { apiContext.ExchangeServerUrl });
		ULS.SendTraceTag(17368271u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SetPrivacySettings Begin {0}", requestUrl);
		HttpRequestExecutor<string> requestExecutor = GetRequestExecutor<string>("SetPrivacySettings");
		OfficeGraphPrivacySettings graphSettings = await GetPrivacySettings().ConfigureAwait(continueOnCapturedContext: false);
		string jsonResponse = string.Empty;
		try
		{
			int num = default(int);
			_ = num;
			_ = 1;
			try
			{
				graphSettings.ActivitySharingDisabledForUser = activitySharingDisabledForUser;
				byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject((object)graphSettings));
				using MemoryStream ms = new MemoryStream();
				ms.Write(bytes, 0, bytes.Length);
				ms.Position = 0L;
				HttpContent content = new StreamContent(ms);
				content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
				jsonResponse = await requestExecutor.PerformPatchRequestAsync(new Uri(requestUrl, UriKind.Absolute), content).ConfigureAwait(continueOnCapturedContext: false);
				return JsonConvert.DeserializeObject<OfficeGraphPrivacySettings>(jsonResponse);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17367510u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SetPrivacySettings Failed '{0}' - {1}", jsonResponse, ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to set user's privacy settings.");
			}
		}
		finally
		{
			ULS.SendTraceTag(17367511u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SetPrivacySettings End");
		}
	}

	private async Task<IList<OfficeGraphItem>> GetModifiedContentMultipleQueries()
	{
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/beta/me/{1}", new object[2] { serviceProvider.ExchangeServerUrl, "Files" });
		HttpRequestExecutor<JObject> requestExecutor = GetRequestExecutor<JObject>("GetModifiedContent");
		JsonValueArrayWrapper<OfficeGraphFileItemExtension> filesResult = JsonConvert.DeserializeObject<JsonValueArrayWrapper<OfficeGraphFileItemExtension>>(((object)(await requestExecutor.PerformGetRequestAsync(new Uri(requestUrl, UriKind.Absolute)).ConfigureAwait(continueOnCapturedContext: false))).ToString());
		requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/beta/me/{1}", new object[2] { serviceProvider.ExchangeServerUrl, "SharePointFiles" });
		requestExecutor = GetRequestExecutor<JObject>("GetModifiedContent");
		JsonValueArrayWrapper<OfficeGraphSharePointFileExtension> sharePointFilesResult = JsonConvert.DeserializeObject<JsonValueArrayWrapper<OfficeGraphSharePointFileExtension>>(((object)(await requestExecutor.PerformGetRequestAsync(new Uri(requestUrl, UriKind.Absolute)).ConfigureAwait(continueOnCapturedContext: false))).ToString());
		OfficeGraphFileItemExtension[] array = filesResult.Array;
		foreach (OfficeGraphFileItemExtension file in array)
		{
			OfficeGraphFileItemExtension officeGraphFileItemExtension = file;
			OfficeGraphSharePointFileExtension[] array2 = sharePointFilesResult.Array;
			Func<OfficeGraphSharePointFileExtension, bool> predicate = (OfficeGraphSharePointFileExtension x) => x.DocId.ToString(CultureInfo.InvariantCulture) == file.Id;
			officeGraphFileItemExtension.Extensions = array2.Where(predicate).Cast<OfficeGraphItem>().ToArray();
		}
		return filesResult.Array;
	}

	private HttpRequestExecutor<T> GetRequestExecutor<T>(string methodName)
	{
		DelveApiErrorContext errorContext = new DelveApiErrorContext(methodName, DelveApiErrorCode.OfficeGraphAuthorizationError, DelveApiErrorCode.OfficeGraphForbiddenError, DelveApiErrorCode.OfficeGraphError);
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["Accept"] = "application/json;odata.metadata=minimal";
		nameValueCollection["Prefer"] = "outlook.diagnostics,Exchange.Behavior=\"OfficeGraph,OfficeGraphInsights,FilesRead,SocialFabricInternal,EhamJitProvisioning\"";
		IHttpClient httpClient = serviceProvider.CreateExchangeHttpClient(apiContext);
		return new HttpRequestExecutor<T>(httpClient, errorContext, null, nameValueCollection);
	}

	public async Task<HttpResponseMessage> GetPersonProfileImage(string userEmailAddress)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/v2.0/users/{1}/photo/$value", new object[2] { serviceProvider.ExchangeServerUrl, userEmailAddress });
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
				requestMessage.Headers.Add("Accept", "image/*");
				IHttpClient client = serviceProvider.CreateExchangeHttpClient(apiContext);
				return await client.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9304011u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to fetch user's profile image: {0}", ex);
				if (ex is MiddleTierException || ex is HttpResponseException)
				{
					throw;
				}
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to fetch user's profile image.");
			}
		}
		finally
		{
			ULS.SendTraceTag(9304012u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "GetPersonProfileImage finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task<HttpResponseMessage> SetPersonProfileImage(byte[] image)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/v2.0/me/photo/$value", new object[1] { serviceProvider.ExchangeServerUrl });
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				HttpMethod httpMethod = new HttpMethod("PATCH");
				using HttpRequestMessage requestMessage = new HttpRequestMessage(httpMethod, requestUrl);
				IHttpClient client = serviceProvider.CreateExchangeHttpClient(apiContext);
				requestMessage.Content = new ByteArrayContent(image);
				requestMessage.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
				return await client.SendAsync(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16848965u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to update user profile image: {0}", ex);
				if (ex is MiddleTierException || ex is HttpResponseException)
				{
					throw;
				}
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to update user profile image.");
			}
		}
		finally
		{
			ULS.SendTraceTag(16848966u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "SetPersonProfileImage finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task ActivateUserInOlsGraph(Guid tenantId, Guid userAadObjectId)
	{
		HttpRequestExecutor<string> requestExecutor = GetRequestExecutor<string>("ActivateUserInOlsGraph");
		ULS.SendTraceTag(20247875u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ActivateUserInOlsGraph: Start");
		if (tenantId == Guid.Empty)
		{
			ULS.SendTraceTag(20247876u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ActivateUserInOlsGraph: tenant Id was not retrieved from SPTenantStore for SiteSubscriptionId={0}.", apiContext.SiteSubscriptionId);
			return;
		}
		string requestUrl = string.Format(CultureInfo.InvariantCulture, "{0}api/beta/Users('{1}@{2}')/GetFileItems(relationshipTypeName='TrendingAroundNext')?$top=1", new object[3] { apiContext.ExchangeServerUrl, userAadObjectId, tenantId });
		ULS.SendTraceTag(20247877u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ActivateUserInOlsGraph: Sending request {0}", requestUrl);
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				await requestExecutor.PerformGetRequestAsync(new Uri(requestUrl, UriKind.Absolute)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20247878u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ActivateUserInOlsGraph: Activation of user failed '{0}'", ex);
			}
		}
		finally
		{
			ULS.SendTraceTag(20247879u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ActivateUserInOlsGraph: End");
		}
	}

	public Guid GetAadTenantId()
	{
		Guid result = Guid.Empty;
		SPTenantStore val = SPTenantStore.LoadFromSiteSubscriptionId(apiContext.SiteSubscriptionId, true);
		try
		{
			if (val != null && val.CompanyId != Guid.Empty)
			{
				result = val.CompanyId;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}
}
