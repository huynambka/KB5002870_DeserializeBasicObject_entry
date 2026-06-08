using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveEmbed;
using Microsoft.Office.Server.Search.DelveEmbed.DataModel;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.WebServices;

public sealed class DelveEmbedHandler : HttpTaskAsyncHandler
{
	private const string dmtLitePathKey = "_vti_bin/DelveEmbed.ashx/dmtlite";

	private const int dmtVersion = 2;

	private const string ApplicationJson = "application/json";

	private DelveEmbedExecutor executor;

	private static Regex getRelatedPeopleRegex = new Regex("^/(?<version>.*?)/?people/(?<user>.*)/relatedpeople", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getFollowedActivityTags = new Regex("^/(?<version>.*?)/?tags/followed", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex modifyPersonMru = new Regex("^/(?<version>.*?)/?people/me/mru", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getDelveProfilePrimary = new Regex("^/(?<version>.*?)/?people/(?<userId>.*?)/full", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex setPersonProfileSettings = new Regex("^/(?<version>.*?)/?people/me/profile/settings", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getPersonProfileSettings = new Regex("^/(?<version>.*?)/?people/(?<aadObjectId>.*?)/profile/settings", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getDelveProfileManagers = new Regex("^/(?<version>.*?)/?people/(?<username>.*?)/core/managers", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getDelveProfileDirects = new Regex("^/(?<version>.*?)/?people/(?<username>.*?)/core/directs", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getWorkingWith = new Regex("^/(?<version>.*?)/?people/(?<actorId>.*?)/workingwith", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getDelveProfileCustomProperties = new Regex("^/(?<version>.*?)/?people/(?<userId>.*?)/profiledata/customproperties", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getUserById = new Regex("^/(?<version>.*?)/?people/(?<userId>.*?)/?\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex weveRaw = new Regex("^/(?<version>.*?)/?weve/raw", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex sendSignalBatchAsync = new Regex("^/(?<version>.*?)/?signals/batch", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getActivityTagSuggestionsAsync = new Regex("^/(?<version>.*?)/?tags/suggestions", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex setDelveSettingsFlags = new Regex("^/(?<version>.*?)/?people/me/settings/delveflags", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex officeGraphEnabled = new Regex("^/(?<version>.*?)/?people/me/settings/isgraphenabled", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex graphPrivacy = new Regex("^/(?<version>.*?)/?people/me/settings/graphprivacy", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getBoardRegex = new Regex("^/(?<version>.*?)/?boards/(?<user>.*?)\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getBoardWithBoardNameRegex = new Regex("^/(?<version>.*?)/?boards/(?<user>.*?)/(?<boardName>.*?)\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getTagsLookupRegex = new Regex("^/(?<version>.*?)/?tags/lookup\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getTagsRegex = new Regex("^/(?<version>.*?)/?tags\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getHasLegacyBlogRegex = new Regex("^/(?<version>.*?)/?userprofile/haslegacyblog\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex searchPeopleRegex = new Regex("^/(?<version>.*?)/?search/people\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex searchTagsRegex = new Regex("^/(?<version>.*?)/?search/tags\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex searchDocumentsRegex = new Regex("^/(?<version>.*?)/?search/documents\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex favoritesRegex = new Regex("^/(?<version>.*?)/?boards/me/favorites", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex getPersonProfileImage = new Regex("^/(?<version>.*?)/?people/profileimage", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public override bool IsReusable => true;

	public override async Task ProcessRequestAsync(HttpContext context)
	{
		ThrowIfNotSPO();
		ThrowIfNotFlighted();
		ThrowIfNotAuthorized();
		using SPReliabilityMonitor reliabilityMonitor = new SPReliabilityMonitor("DelveEmbedHandler", TaggingUtilities.ReserveTag(18617478u), TaggingUtilities.ReserveTag(18617479u), TaggingUtilities.ReserveTag(18617480u), (SPLogType)0);
		try
		{
			if (!(await HandleDMTRequest(context)))
			{
				string clienttype = GetParameterValue<string>(context, "clienttype");
				if (!string.IsNullOrEmpty(clienttype))
				{
					ULS.SendTraceTag(8946327u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, $"DelveEmbed clienttype:{clienttype}");
				}
				string version = GetParameterValue<string>(context, "version");
				if (string.IsNullOrEmpty(version))
				{
					await GetDelveEmbedAsync(context, 1).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					ULS.SendTraceTag(8409797u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DelveEmbed is requested with version {0}.", version);
					if (!int.TryParse(version, out var versionNumber))
					{
						throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.IncorrectApiVersionFormat, "Incorrect API version format");
					}
					if (versionNumber < 1 || versionNumber > 1)
					{
						throw new DelveEmbedClientErrorException(DelveEmbedErrorCode.UnsupportedVersionRequested, "Unsupported version requested");
					}
					await GetDelveEmbedAsync(context, versionNumber).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		catch (DelveEmbedException ex)
		{
			Extensions.CreateExceptionResponseAndLogIt(context, ex.HttpStatusCode, ex.Message, ex.ErrorCode);
			reliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617481u), ex);
			return;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8409798u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Unexpected, "DelveEmbed unexpected exception {0}.", Logs.ExceptionInfo(ex2));
			Extensions.CreateExceptionResponseAndLogIt(context, HttpStatusCode.InternalServerError, "Unexpected exception occured during embed call", DelveEmbedErrorCode.UnexpectedFailure);
			reliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617482u), Logs.ExceptionInfo(ex2));
			return;
		}
		reliabilityMonitor.Success();
	}

	private async Task<bool> HandleDMTRequest(HttpContext context)
	{
		HttpRequest request = context.Request;
		if (request == null || request.Url == null || request.Url.PathAndQuery == null)
		{
			return false;
		}
		string dmtPathAndQuery = request.Url.PathAndQuery;
		if (!dmtPathAndQuery.Contains("_vti_bin/DelveEmbed.ashx/dmtlite"))
		{
			return false;
		}
		HttpControllerContext val = new HttpControllerContext();
		val.RequestContext = new HttpRequestContext();
		HttpControllerContext controllerContext = val;
		DelveApiExecutor apiExecutor = new DelveApiExecutor(controllerContext, new DataAccessFactory(HttpContext.Current).CreateDelveApiContext());
		string jsonResponse = string.Empty;
		int dmtStartPos = dmtPathAndQuery.IndexOf("_vti_bin/DelveEmbed.ashx/dmtlite") + "_vti_bin/DelveEmbed.ashx/dmtlite".Length;
		dmtPathAndQuery = dmtPathAndQuery.Substring(dmtStartPos);
		HttpUrlBuilder urlBuilder = new HttpUrlBuilder(request.Url);
		object returnObject = null;
		if (getRelatedPeopleRegex.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches = getRelatedPeopleRegex.Matches(dmtPathAndQuery);
			GroupCollection groups = matches[0].Groups;
			string user = groups["user"].Value;
			returnObject = await apiExecutor.GetRelatedPeople(2, user, urlBuilder.Query["top"], urlBuilder.Query["skip"], urlBuilder.Query["expand"], urlBuilder.Query["excludeTypes"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (officeGraphEnabled.IsMatch(dmtPathAndQuery))
		{
			if (IsGet(request))
			{
				string text = JsonConvert.SerializeObject((object)(await apiExecutor.GetOfficeGraphEnabled(2).ConfigureAwait(continueOnCapturedContext: false)));
				jsonResponse = text;
			}
			else if (IsPost(request))
			{
				string text2 = JsonConvert.SerializeObject((object)(await apiExecutor.SetOfficeGraphEnabled(2, GetObjectFromJson<bool>(request))));
				jsonResponse = text2;
			}
		}
		else if (getFollowedActivityTags.IsMatch(dmtPathAndQuery))
		{
			returnObject = await apiExecutor.GetFollowedActivityTags(2, urlBuilder.Query["top"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (modifyPersonMru.IsMatch(dmtPathAndQuery))
		{
			object obj = await apiExecutor.HandlePersonMruActions(2, GetObjectFromJson<PersonMru>(request)).ConfigureAwait(continueOnCapturedContext: false);
			returnObject = obj;
		}
		else if (getDelveProfilePrimary.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches2 = getDelveProfilePrimary.Matches(dmtPathAndQuery);
			GroupCollection groups2 = matches2[0].Groups;
			string userId = groups2["userId"].Value;
			returnObject = await apiExecutor.GetDelveProfilePrimary(2, userId).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (setPersonProfileSettings.IsMatch(dmtPathAndQuery) && IsPost(request))
		{
			jsonResponse = JsonConvert.SerializeObject((object)apiExecutor.SetPersonProfileSettings(2, GetObjectFromJson<ProfileSettings>(request)));
		}
		else if (getPersonProfileSettings.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matchCollection = getPersonProfileSettings.Matches(dmtPathAndQuery);
			GroupCollection groups3 = matchCollection[0].Groups;
			string value = groups3["aadObjectId"].Value;
			jsonResponse = JsonConvert.SerializeObject((object)apiExecutor.GetPersonProfileSettings(2, value));
		}
		else if (getDelveProfileManagers.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches3 = getDelveProfileManagers.Matches(dmtPathAndQuery);
			GroupCollection groups4 = matches3[0].Groups;
			string aadObjectId = groups4["username"].Value;
			returnObject = await apiExecutor.GetDelveProfileManagers(2, aadObjectId).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getDelveProfileDirects.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches4 = getDelveProfileDirects.Matches(dmtPathAndQuery);
			GroupCollection groups5 = matches4[0].Groups;
			string aadObjectId2 = groups5["username"].Value;
			returnObject = await apiExecutor.GetDelveProfileDirects(2, aadObjectId2).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getWorkingWith.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches5 = getWorkingWith.Matches(dmtPathAndQuery);
			GroupCollection groups6 = matches5[0].Groups;
			string userId2 = groups6["actorId"].Value;
			returnObject = await apiExecutor.GetWorkingWith(2, userId2, urlBuilder.Query["top"], urlBuilder.Query["skip"], urlBuilder.Query["expand"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (setDelveSettingsFlags.IsMatch(dmtPathAndQuery))
		{
			object obj2 = await apiExecutor.SetDelveSettingsFlags(2, GetObjectFromJson<int>(request)).ConfigureAwait(continueOnCapturedContext: false);
			returnObject = obj2;
		}
		else if (getDelveProfileCustomProperties.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches6 = getDelveProfileCustomProperties.Matches(dmtPathAndQuery);
			GroupCollection groups7 = matches6[0].Groups;
			string userId3 = groups7["userId"].Value;
			returnObject = await apiExecutor.GetDelveProfileCustomProperties(2, userId3).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (weveRaw.IsMatch(dmtPathAndQuery))
		{
			bool useDev = false;
			bool.TryParse(urlBuilder.Query["useDev"], out useDev);
			if (IsGet(request))
			{
				returnObject = await apiExecutor.GetWeveRawThroughProxy(2, urlBuilder.Query["queryParameters"], useDev).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (IsPost(request))
			{
				returnObject = await apiExecutor.PostWeveRawThroughProxy(2, urlBuilder.Query["queryParameters"], useDev).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		else if (sendSignalBatchAsync.IsMatch(dmtPathAndQuery))
		{
			object obj3 = await apiExecutor.SendSignalBatchAsync(2, GetObjectFromJson<RequestSignal[]>(request)).ConfigureAwait(continueOnCapturedContext: false);
			returnObject = obj3;
		}
		else if (getActivityTagSuggestionsAsync.IsMatch(dmtPathAndQuery))
		{
			int limit = 0;
			int.TryParse(urlBuilder.Query["limit"], out limit);
			returnObject = await apiExecutor.GetActivityTagSuggestionsAsync(2, urlBuilder.Query["queryText"], limit).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (graphPrivacy.IsMatch(dmtPathAndQuery))
		{
			if (IsGet(request))
			{
				string text = JsonConvert.SerializeObject(await apiExecutor.GetOfficeGraphPrivacySettings(2).ConfigureAwait(continueOnCapturedContext: false));
				jsonResponse = text;
			}
			else if (IsPost(request))
			{
				returnObject = await apiExecutor.SetOfficeGraphPrivacySettings(2, GetObjectFromJson<bool>(request)).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		else if (favoritesRegex.IsMatch(dmtPathAndQuery) && IsPost(request))
		{
			object obj3 = await apiExecutor.ModifyFavorites(addFavorite: !IsDelete(request), version: 2, documentUrl: GetObjectFromJson<string>(request)).ConfigureAwait(continueOnCapturedContext: false);
			returnObject = obj3;
		}
		else if (getBoardRegex.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches7 = getBoardRegex.Matches(dmtPathAndQuery);
			GroupCollection groups8 = matches7[0].Groups;
			string user2 = groups8["user"].Value;
			returnObject = await apiExecutor.GetBoardsAsync(2, user2, urlBuilder.Query["boardName"], urlBuilder.Query["expand"], urlBuilder.Query["top"], urlBuilder.Query["skip"], urlBuilder.Query["extraProperties"], urlBuilder.Query["activityTagIds"], urlBuilder.Query["queryFilter"], urlBuilder.Query["excludeTypes"], urlBuilder.Query["includeTypes"], urlBuilder.Query["email"], urlBuilder.Query["loggedInUserEmails"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getBoardWithBoardNameRegex.IsMatch(dmtPathAndQuery))
		{
			MatchCollection matches8 = getBoardWithBoardNameRegex.Matches(dmtPathAndQuery);
			GroupCollection groups9 = matches8[0].Groups;
			string user3 = groups9["user"].Value;
			string boardName = groups9["boardName"].Value;
			returnObject = await apiExecutor.GetBoardsAsync(2, user3, boardName, urlBuilder.Query["expand"], urlBuilder.Query["top"], urlBuilder.Query["skip"], urlBuilder.Query["extraProperties"], urlBuilder.Query["activityTagIds"], urlBuilder.Query["queryFilter"], urlBuilder.Query["excludeTypes"], urlBuilder.Query["includeTypes"], urlBuilder.Query["email"], urlBuilder.Query["loggedInUserEmails"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getTagsLookupRegex.IsMatch(dmtPathAndQuery))
		{
			bool onlyFollowed = false;
			bool.TryParse(urlBuilder.Query["onlyFollowed"], out onlyFollowed);
			returnObject = await apiExecutor.GetActivityTagByTitle(2, urlBuilder.Query["title"], onlyFollowed).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getHasLegacyBlogRegex.IsMatch(dmtPathAndQuery))
		{
			object obj3 = await apiExecutor.GetHasLegacyBlog(2, urlBuilder.Query["oneDriveUrl"]).ConfigureAwait(continueOnCapturedContext: false);
			returnObject = obj3;
		}
		else if (searchPeopleRegex.IsMatch(dmtPathAndQuery))
		{
			returnObject = await apiExecutor.PeopleSearchAsync(2, urlBuilder.Query["queryText"], urlBuilder.Query["excludeIds"], urlBuilder.Query["top"], urlBuilder.Query["skip"], urlBuilder.Query["lcid"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (searchTagsRegex.IsMatch(dmtPathAndQuery))
		{
			returnObject = await apiExecutor.ActivityTagSearchAsync(2, urlBuilder.Query["queryText"], urlBuilder.Query["top"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getTagsRegex.IsMatch(dmtPathAndQuery))
		{
			returnObject = await apiExecutor.GetActivityTagsForDocuments(2, urlBuilder.Query["documentIds"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (searchDocumentsRegex.IsMatch(dmtPathAndQuery))
		{
			returnObject = await apiExecutor.DocumentsSearchAsync(2, urlBuilder.Query["queryText"], urlBuilder.Query["top"], urlBuilder.Query["skip"], urlBuilder.Query["lcid"], urlBuilder.Query["extraProperties"], urlBuilder.Query["excludeTypes"], urlBuilder.Query["expand"]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (getPersonProfileImage.IsMatch(dmtPathAndQuery))
		{
			bool disablePlaceholders = false;
			bool.TryParse(urlBuilder.Query["disablePlaceholders"], out disablePlaceholders);
			HttpResponseMessage response = await apiExecutor.GetPersonProfileImage(2, urlBuilder.Query["token"], urlBuilder.Query["userId"], urlBuilder.Query["size"], disablePlaceholders).ConfigureAwait(continueOnCapturedContext: false);
			if (response != null)
			{
				CreateDMTResponse(context, response);
				return true;
			}
		}
		else if (getUserById.IsMatch(dmtPathAndQuery))
		{
			bool parseExtraEmails = false;
			bool fetchFromAad = false;
			bool.TryParse(urlBuilder.Query["resolveExtraEmails"], out parseExtraEmails);
			bool.TryParse(urlBuilder.Query["fetchFromAad"], out fetchFromAad);
			MatchCollection matches9 = getUserById.Matches(dmtPathAndQuery);
			GroupCollection groups10 = matches9[0].Groups;
			string userId4 = groups10["userId"].Value;
			returnObject = await apiExecutor.GetUserById(2, userId4, urlBuilder.Query["expand"], parseExtraEmails, fetchFromAad).ConfigureAwait(continueOnCapturedContext: false);
		}
		HttpStatusCode statusCode = HttpStatusCode.NotImplemented;
		if (returnObject != null)
		{
			jsonResponse = JsonConvert.SerializeObject(returnObject);
		}
		if (!string.IsNullOrEmpty(jsonResponse))
		{
			statusCode = HttpStatusCode.OK;
		}
		CreateDMTResponse(context, jsonResponse, statusCode);
		return true;
	}

	private static T GetObjectFromJson<T>(HttpRequest request)
	{
		string text = new StreamReader(request.InputStream).ReadToEnd();
		return JsonConvert.DeserializeObject<T>(text);
	}

	internal static void CreateDMTResponse(HttpContext context, HttpResponseMessage responseMessage)
	{
		HttpResponse response = context.Response;
		response.Clear();
		response.StatusCode = (int)responseMessage.StatusCode;
		foreach (KeyValuePair<string, IEnumerable<string>> header in responseMessage.Headers)
		{
			string key = header.Key;
			foreach (string item in header.Value)
			{
				response.AppendHeader(key, item);
			}
		}
		response.BufferOutput = true;
		response.Write(responseMessage.Content);
		response.End();
	}

	internal static void CreateDMTResponse(HttpContext context, string jsonResponse, HttpStatusCode statusCode)
	{
		HttpResponse response = context.Response;
		context.ClearError();
		response.Clear();
		response.StatusCode = (int)statusCode;
		response.Headers["X-DelveEmbed-LatestApiVersion"] = 1.ToString(CultureInfo.InvariantCulture);
		response.ContentType = "application/json";
		response.Write(jsonResponse);
		response.End();
	}

	public override void ProcessRequest(HttpContext context)
	{
		throw new Exception("ProcessRequest method is not implemented.");
	}

	private static bool IsPost(HttpRequest request)
	{
		if (!string.IsNullOrEmpty(request.HttpMethod))
		{
			return request.HttpMethod.Equals("POST", StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	private static bool IsGet(HttpRequest request)
	{
		if (!string.IsNullOrEmpty(request.HttpMethod))
		{
			return request.HttpMethod.Equals("GET", StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	private static bool IsDelete(HttpRequest request)
	{
		if (!string.IsNullOrEmpty(request.Headers["X-HTTP-Method-Override"]))
		{
			return request.Headers["X-HTTP-Method-Override"].Equals("DELETE", StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	private async Task GetDelveEmbedAsync(HttpContext context, int version)
	{
		string url = GetParameterValue<string>(context, "url");
		string locale = GetParameterValue<string>(context, "locale");
		if (string.IsNullOrEmpty(url))
		{
			throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.URLNotFoundInDelveEmbedRequest, "The embed request is missing a URL query string.");
		}
		executor = new DelveEmbedExecutor(HttpContext.Current);
		EmbedItem embedItem = await executor.GetEmbedDataAsync(version, new Uri(url), locale).ConfigureAwait(continueOnCapturedContext: false);
		if (embedItem != null)
		{
			Extensions.CreateResponse(context, embedItem, HttpStatusCode.OK);
			return;
		}
		throw new DelveEmbedInternalServerErrorException(DelveEmbedErrorCode.EmbedNotGeneratedForUnexpectedReason, "Embed is not generated");
	}

	private T GetParameterValue<T>(HttpContext context, string name)
	{
		try
		{
			return SPRequestParameterUtility.GetValue<T>(context.Request, name);
		}
		catch (Exception)
		{
			throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.InvalidRequest, "An exception occurred while parsing the query string.");
		}
	}

	private void ThrowIfNotSPO()
	{
		if (!SearchAdminUtils.IsSpo())
		{
			ULS.SendTraceTag(8409799u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DelveEmbed is called in non SPO environment");
			throw new NotImplementedException();
		}
	}

	private void ThrowIfNotFlighted()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new NullReferenceException("spContext");
		}
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveEmbed))
		{
			ULS.SendTraceTag(8409800u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DelveEmbed feature is not enabled. Returining not implemented exception");
			throw new NotImplementedException();
		}
	}

	private void ThrowIfNotAuthorized()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new NullReferenceException("spContext");
		}
		if (current.Web.CurrentUser == null)
		{
			ULS.SendTraceTag(8409801u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Access denied calling DelveEmbed");
			throw new UnauthorizedAccessException();
		}
	}
}
