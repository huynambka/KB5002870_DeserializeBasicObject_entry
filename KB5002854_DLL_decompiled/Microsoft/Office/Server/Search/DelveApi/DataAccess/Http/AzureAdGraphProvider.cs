using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal sealed class AzureAdGraphProvider
{
	private const string GetUserProfileByAnyEmailQueryTemplate = "users?$filter=proxyAddresses/any(e:%20e%20eq%20'smtp:{0}')&{1}";

	private const string GetUserProfileByAadObjectIdQueryTemplate = "users/{0}?{1}";

	private const string GetUsersDirectReportsTemplate = "users/{0}/directReports?{1}";

	private const string GetUsersManagerTemplate = "users/{0}/manager?{1}";

	private const string GetAllUserGroupsTemplate = "users/{0}/memberOf?{1}";

	private const string GetAllUserGroupsNextTemplate = "{0}&{1}";

	private const string GetGroupInfoByIdTemplate = "groups/{0}?$expand=members&{1}";

	private const string GetGroupsByNameTemplate = "groups?$filter=startswith(displayName,'{0}')+and+groupType+eq+'Unified'&$top={1}&{2}";

	private const string AddUserToGroupQueryTemplate = "groups/{0}/$links/members?{1}";

	private const string AddUserToGroupContentTemplate = "{{\"url\":\"{0}\"}}";

	private const string RemoveUserFromGroupQueryTemplate = "groups/{0}/$links/members/{1}?{2}";

	private const string GetUserIsMemberOfGroupQueryTemplate = "isMemberOf?{0}";

	private const string GetUserIsMemberOfGroupContentTemplate = "{{\"groupId\":\"{0}\",\"memberId\":\"{1}\"}}";

	private const string GetUserIsOwnerOfGroupQueryTemplate = "groups/{0}/owners?$filter=objectId eq '{1}'&{2}";

	private const string ApiProdVersion = "api-version=1.5";

	private const string ApiInternalVersion = "api-version=1.4-previewInternal";

	private readonly IDelveApiContext apiContext;

	private readonly string authenticationRealm;

	public AzureAdGraphProvider(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
		SharePointOmUtilities sharePointOmUtilities = new SharePointOmUtilities();
		authenticationRealm = sharePointOmUtilities.AuthenticationRealm;
	}

	public async Task<AadGraphUser> GetUserProfileByAnyEmailAsync(string email)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "users?$filter=proxyAddresses/any(e:%20e%20eq%20'smtp:{0}')&{1}", new object[2]
		{
			WebUtility.UrlEncode(email),
			"api-version=1.5"
		});
		return (await ExecuteQueryForAadUser<JsonValueArrayWrapper<AadGraphUser>>(graphQuery, "users?$filter=proxyAddresses/any(e:%20e%20eq%20'smtp:{0}')&{1}").ConfigureAwait(continueOnCapturedContext: false)).Array.FirstOrDefault();
	}

	public Task<AadGraphUser> GetUserProfileByAadObjectIdAsync(Guid aadObjectId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "users/{0}?{1}", new object[2] { aadObjectId, "api-version=1.5" });
		return ExecuteQueryForAadUser<AadGraphUser>(graphQuery, "users/{0}?{1}");
	}

	public async Task<IList<AadGraphUser>> GetUsersDirectReportsAsync(Guid? aadObjectId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "users/{0}/directReports?{1}", new object[2] { aadObjectId, "api-version=1.5" });
		return (await ExecuteQueryForAadUser<JsonValueArrayWrapper<AadGraphUser>>(graphQuery, "users/{0}/directReports?{1}").ConfigureAwait(continueOnCapturedContext: false)).Array.ToList();
	}

	public Task<AadGraphUser> GetUsersManagerAsync(Guid? aadObjectId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "users/{0}/manager?{1}", new object[2] { aadObjectId, "api-version=1.5" });
		return ExecuteQueryForAadUser<AadGraphUser>(graphQuery, "users/{0}/manager?{1}");
	}

	public async Task<AadGraphGroup> GetGroupInfoByIdAsync(Guid groupId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "groups/{0}?$expand=members&{1}", new object[2] { groupId, "api-version=1.4-previewInternal" });
		return (await ExecuteQueryWithMonitorAsync(graphQuery, "groups/{0}?$expand=members&{1}", HttpMethod.Get, "DelveApi-AAD-GetGroupInfoById", TaggingUtilities.ReserveTag(8754575u), TaggingUtilities.ReserveTag(8754576u), TaggingUtilities.ReserveTag(8754577u), TaggingUtilities.ReserveTag(8754579u), TaggingUtilities.ReserveTag(8754580u), null, delegate(AadGraphResponse<AadGraphGroup> x)
		{
			HandleNotFoundError(x, DelveApiErrorCode.GroupNotFound, "Group not found by groupId: {0}", groupId);
		}).ConfigureAwait(continueOnCapturedContext: false)).Content;
	}

	public async Task<Tuple<AadGraphGroup[], string>> GetAllUserGroupsAsync(Guid userId, string skipToken)
	{
		string template = (string.IsNullOrEmpty(skipToken) ? "users/{0}/memberOf?{1}" : "{0}&{1}");
		string graphQuery = (string.IsNullOrEmpty(skipToken) ? string.Format(CultureInfo.InvariantCulture, template, new object[2] { userId, "api-version=1.4-previewInternal" }) : string.Format(CultureInfo.InvariantCulture, template, new object[2] { skipToken, "api-version=1.4-previewInternal" }));
		AadGraphResponse<JsonValueArrayWrapper<AadGraphGroup>> queryResult = await ExecuteQueryWithMonitorAsync(graphQuery, template, HttpMethod.Get, "DelveApi-AAD-GetAllUserGroups", TaggingUtilities.ReserveTag(8938058u), TaggingUtilities.ReserveTag(8938059u), TaggingUtilities.ReserveTag(8938060u), TaggingUtilities.ReserveTag(8938061u), TaggingUtilities.ReserveTag(8938062u), null, delegate(AadGraphResponse<JsonValueArrayWrapper<AadGraphGroup>> x)
		{
			HandleNotFoundError(x, DelveApiErrorCode.UserNotFound, "User not found by userId: {0}", userId);
		}).ConfigureAwait(continueOnCapturedContext: false);
		return new Tuple<AadGraphGroup[], string>(queryResult.Content.Array, queryResult.Content.NextLink);
	}

	public async Task<AadGraphGroup[]> GetGroupsByNameAsync(string startsWith, int top)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "groups?$filter=startswith(displayName,'{0}')+and+groupType+eq+'Unified'&$top={1}&{2}", new object[3] { startsWith, top, "api-version=1.4-previewInternal" });
		return (await ExecuteQueryWithMonitorAsync<JsonValueArrayWrapper<AadGraphGroup>>(graphQuery, "groups?$filter=startswith(displayName,'{0}')+and+groupType+eq+'Unified'&$top={1}&{2}", HttpMethod.Get, "DelveApi-AAD-GetGroupsByName", TaggingUtilities.ReserveTag(9303969u), TaggingUtilities.ReserveTag(9303970u), TaggingUtilities.ReserveTag(9303971u), TaggingUtilities.ReserveTag(9304000u), TaggingUtilities.ReserveTag(9304001u)).ConfigureAwait(continueOnCapturedContext: false)).Content.Array;
	}

	public async Task<bool> IsUserGroupMemberAsync(Guid groupId, Guid userId)
	{
		return (await ExecuteQueryWithMonitorAsync<object>(string.Format(CultureInfo.InvariantCulture, "isMemberOf?{0}", new object[1] { "api-version=1.5" }), postContent: string.Format(CultureInfo.InvariantCulture, "{{\"groupId\":\"{0}\",\"memberId\":\"{1}\"}}", new object[2] { groupId, userId }), graphQueryTemplate: "isMemberOf?{0}", httpMetod: HttpMethod.Post, scenarioName: "DelveApi-AAD-IsUserGroupMember", startTag: TaggingUtilities.ReserveTag(8938064u), successTag: TaggingUtilities.ReserveTag(8938065u), unexpectedFailureTag: TaggingUtilities.ReserveTag(8938066u), exceptionExpectedFailureTag: TaggingUtilities.ReserveTag(8938067u), exceptionUnexpectedFailureTag: TaggingUtilities.ReserveTag(8938068u), validateResponseFunc: delegate(AadGraphResponse<object> x)
		{
			HandleNotFoundError(x, DelveApiErrorCode.UserNotFound, "User not found by userId: {0}", userId);
		}).ConfigureAwait(continueOnCapturedContext: false)).Content.ToString().ToLowerInvariant().Contains("true");
	}

	public async Task<bool> IsUserGroupOwnerAsync(Guid groupId, Guid userId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "groups/{0}/owners?$filter=objectId eq '{1}'&{2}", new object[3] { groupId, userId, "api-version=1.5" });
		return (await ExecuteQueryWithMonitorAsync<object>(graphQuery, "groups/{0}/owners?$filter=objectId eq '{1}'&{2}", HttpMethod.Get, "DelveApi-AAD-IsUserGroupOwner", TaggingUtilities.ReserveTag(8938070u), TaggingUtilities.ReserveTag(8938071u), TaggingUtilities.ReserveTag(8938072u), TaggingUtilities.ReserveTag(8938073u), TaggingUtilities.ReserveTag(8938074u)).ConfigureAwait(continueOnCapturedContext: false)).StatusCode == HttpStatusCode.OK;
	}

	public async Task<bool> AddUserToGroupAsync(Guid groupId, Guid userId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "groups/{0}/$links/members?{1}", new object[2] { groupId, "api-version=1.5" });
		Uri graphQueryGetUserUrl = new Uri(relativeUri: string.Format(CultureInfo.InvariantCulture, "users/{0}?{1}", new object[2] { userId, "api-version=1.5" }), baseUri: apiContext.AzureActiveDirectoryServerUrl);
		return (await ExecuteQueryWithMonitorAsync<object>(postContent: string.Format(CultureInfo.InvariantCulture, "{{\"url\":\"{0}\"}}", new object[1] { graphQueryGetUserUrl }), graphQuery: graphQuery, graphQueryTemplate: "groups/{0}/$links/members?{1}", httpMetod: HttpMethod.Post, scenarioName: "DelveApi-AAD-AddUserToGroup", startTag: TaggingUtilities.ReserveTag(8938076u), successTag: TaggingUtilities.ReserveTag(8938077u), unexpectedFailureTag: TaggingUtilities.ReserveTag(8938078u), exceptionExpectedFailureTag: TaggingUtilities.ReserveTag(8938079u), exceptionUnexpectedFailureTag: TaggingUtilities.ReserveTag(8938080u), validateResponseFunc: delegate(AadGraphResponse<object> x)
		{
			HandleNotFoundError(x, DelveApiErrorCode.ItemNotFound, "User or Group not found. userId: {0}, groupId: {1}", userId, groupId);
		}).ConfigureAwait(continueOnCapturedContext: false)).StatusCode == HttpStatusCode.NoContent;
	}

	public async Task<bool> RemoveUserFromGroupAsync(Guid groupId, Guid userId)
	{
		string graphQuery = string.Format(CultureInfo.InvariantCulture, "groups/{0}/$links/members/{1}?{2}", new object[3] { groupId, userId, "api-version=1.5" });
		return (await ExecuteQueryWithMonitorAsync(graphQuery, "groups/{0}/$links/members/{1}?{2}", HttpMethod.Delete, "DelveApi-AAD-RemoveUserFromGroup", TaggingUtilities.ReserveTag(8938082u), TaggingUtilities.ReserveTag(8938083u), TaggingUtilities.ReserveTag(8938112u), TaggingUtilities.ReserveTag(8938113u), TaggingUtilities.ReserveTag(8938114u), null, delegate(AadGraphResponse<object> x)
		{
			HandleNotFoundError(x, DelveApiErrorCode.ItemNotFound, "User or Group not found. userId: {0}, groupId: {1}", userId, groupId);
		}).ConfigureAwait(continueOnCapturedContext: false)).StatusCode == HttpStatusCode.NoContent;
	}

	private async Task<T> ExecuteQueryForAadUser<T>(string graphQuery, string graphQueryTemplate)
	{
		return (await ExecuteQueryWithMonitorAsync<T>(graphQuery, graphQueryTemplate, HttpMethod.Get, "DelveApi-AAD-ExecuteQueryForAadUser", TaggingUtilities.ReserveTag(8714386u), TaggingUtilities.ReserveTag(8714387u), TaggingUtilities.ReserveTag(8714388u), TaggingUtilities.ReserveTag(8714390u), TaggingUtilities.ReserveTag(8714391u)).ConfigureAwait(continueOnCapturedContext: false)).Content;
	}

	private async Task<AadGraphResponse<T>> ExecuteQueryWithMonitorAsync<T>(string graphQuery, string graphQueryTemplate, HttpMethod httpMetod, string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, uint exceptionExpectedFailureTag, uint exceptionUnexpectedFailureTag, string postContent = null, Action<AadGraphResponse<T>> validateResponseFunc = null)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			AadGraphResponse<T> queryResult = await ExecuteQueryAsync<T>(httpMetod, graphQuery, graphQueryTemplate, postContent).ConfigureAwait(continueOnCapturedContext: false);
			validateResponseFunc?.Invoke(queryResult);
			monitor.Success();
			return queryResult;
		}
		catch (Exception ex)
		{
			monitor.DelveApiFailure(ex, exceptionExpectedFailureTag, exceptionUnexpectedFailureTag);
			if (ex is MiddleTierException)
			{
				throw;
			}
			ULS.SendTraceTag(8714392u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to execute AAD query. Template: {0}. Exception: {1}", graphQueryTemplate, ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.AadQueryFailed, "Failed to execute AAD query: {0}", ex.Message);
		}
	}

	private async Task<AadGraphResponse<T>> ExecuteQueryAsync<T>(HttpMethod httpMethod, string graphQuery, string graphQueryTemplate, string graphQueryContent = null)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Uri graphQueryUrl = new Uri(apiContext.AzureActiveDirectoryServerUrl, graphQuery);
		Guid originalCorrelationId = ULS.CorrelationGet();
		try
		{
			return await ExecuteQueryAsyncCore<T>(httpMethod, graphQueryUrl, graphQueryContent).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			string output = string.Format(CultureInfo.InvariantCulture, "AAD graph query '{0}' executed in {1}ms", new object[2] { graphQueryTemplate, stopwatch.ElapsedMilliseconds });
			ULS.SendTraceTag(8714393u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, output);
		}
	}

	private async Task<AadGraphResponse<T>> ExecuteQueryAsyncCore<T>(HttpMethod httpMethod, Uri graphQueryUrl, string graphQueryContent = null)
	{
		AadGraphHttpClient httpClient = (AadGraphHttpClient)GetAadGraphHttpClient();
		HttpWebRequest request = AadGraphHttpClient.GetHttpWebRequest(httpMethod.ToString(), graphQueryUrl.AbsoluteUri, authenticationRealm, graphQueryContent);
		T queryResult;
		HttpStatusCode responseCode;
		try
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)(await httpClient.SendAsyncReturnResponse(request, 1).ConfigureAwait(continueOnCapturedContext: false));
			using HttpWebResponse response = httpWebResponse;
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
			queryResult = (T)dataContractJsonSerializer.ReadObject(response.GetResponseStream());
			responseCode = response.StatusCode;
		}
		catch (Exception ex)
		{
			WebException ex2 = ex as WebException;
			if (ex2 == null && (ex2 = ex.InnerException as WebException) == null)
			{
				throw;
			}
			HttpWebResponse httpWebResponse2 = ex2.Response as HttpWebResponse;
			if (httpWebResponse2.StatusCode != HttpStatusCode.BadRequest && httpWebResponse2.StatusCode != HttpStatusCode.NotFound)
			{
				if (httpWebResponse2.StatusCode == HttpStatusCode.Unauthorized || httpWebResponse2.StatusCode == HttpStatusCode.Forbidden)
				{
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.AadAuthorizationError, "Failed to authorize with AAD.");
				}
				throw;
			}
			queryResult = default(T);
			responseCode = httpWebResponse2.StatusCode;
		}
		return new AadGraphResponse<T>(queryResult, responseCode);
	}

	private IHttpClient GetAadGraphHttpClient()
	{
		return apiContext.DataAccessFactory.CreateAzureAdHttpClient();
	}

	private static MiddleTierException CreateAadQueryException(HttpRequestMessage request, HttpResponseMessage response = null, string exceptionMessage = null)
	{
		string text = "Failed to execute AAD query.";
		if (!string.IsNullOrEmpty(exceptionMessage))
		{
			text = text + " Exception: " + exceptionMessage;
		}
		MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.AadQueryFailed, text);
		ex.InnerRequestMethod = request.Method;
		ex.InnerRequestUri = request.RequestUri;
		ex.InnerRequestStatusCode = response?.StatusCode;
		return ex;
	}

	private static void HandleNotFoundError<T>(AadGraphResponse<T> response, DelveApiErrorCode errorCode, string messageTemplate, params object[] args)
	{
		if (response.StatusCode == HttpStatusCode.NotFound)
		{
			string text = string.Format(CultureInfo.InvariantCulture, messageTemplate, args);
			ULS.SendTraceTag(8754578u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, text);
			throw new MiddleTierNotFoundException(errorCode, text);
		}
	}
}
