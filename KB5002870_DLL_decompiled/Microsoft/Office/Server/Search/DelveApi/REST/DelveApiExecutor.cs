using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Loki;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.MyAnalytics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Log;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

internal class DelveApiExecutor
{
	private static readonly string DelveApiBuildNumber;

	private readonly MiddleTierApi api;

	private readonly HttpRequestMessage requestMessage;

	private readonly IDelveApiContext apiContext;

	private readonly IDataAccessFactory dataAccessFactory;

	private IMyAnalyticsDataProvider myAnalyticsDataProvider;

	private IExchangeDataProvider ExchangeDataProvider => dataAccessFactory.CreateExchangeDataProvider();

	private TaxonomySuggestionsSource TaxonomySuggestionsSource => dataAccessFactory.CreateTaxonomySuggestionsSource();

	private IMyAnalyticsDataProvider MyAnalyticsDataProvider => myAnalyticsDataProvider ?? (myAnalyticsDataProvider = dataAccessFactory.CreateMyAnalyticsDataProvider());

	static DelveApiExecutor()
	{
		DelveApiBuildNumber = GetDelveApiBuildNumber();
	}

	public DelveApiExecutor(HttpControllerContext controllerContext, IDelveApiContext apiContext)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_ExecutorConstructor", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			requestMessage = controllerContext.Request;
			this.apiContext = apiContext;
			api = new MiddleTierApi(apiContext);
			dataAccessFactory = apiContext.DataAccessFactory;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void PreExecute()
	{
		HttpContext current = HttpContext.Current;
		current.Items.Add("DAPIHandled", true);
		string requestHeaderValue = current.GetRequestHeaderValue("correlationid");
		if (!string.IsNullOrEmpty(requestHeaderValue))
		{
			if (!Guid.TryParse(requestHeaderValue, out var result))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Invalid correlation ID '{0}' specified.", new object[1] { requestHeaderValue });
				throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidCorrelationId, message);
			}
			Guid guid = ULS.CorrelationGet();
			ULS.CorrelationCloseExistingAndStartNew(result);
			ULS.SendTraceTag(7386449u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Switching correlation ID. New={0} Old={1}", result.ToString("D", CultureInfo.InvariantCulture), guid.ToString("D", CultureInfo.InvariantCulture));
		}
	}

	public HttpResponseMessage PostExecute(HttpResponseMessage responseMessage)
	{
		responseMessage.Headers.Add("X-Delve-LatestApiVersion", 1.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(apiContext.LatestKnownClientVersion))
		{
			responseMessage.Headers.Add("X-Delve-LatestClientVersion", apiContext.LatestKnownClientVersion);
		}
		responseMessage.Headers.Add("X-Delve-ApiBuildNumber", DelveApiBuildNumber);
		return responseMessage;
	}

	public async Task<object> GetUserById(int version, string userId, string expand, bool resolveExtraEmails, bool fetchFromAad)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698255u), TaggingUtilities.ReserveTag(7698256u), TaggingUtilities.ReserveTag(7698257u), "GetUserById");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "User";
			object result = await GetUserAsync(version, userId, expand, resolveExtraEmails, fetchFromAad).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698258u), TaggingUtilities.ReserveTag(7698259u));
			throw;
		}
	}

	public async Task<object> GetPeers(int version, string actorId, string top, string skip, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698260u), TaggingUtilities.ReserveTag(7698261u), TaggingUtilities.ReserveTag(7698262u), "GetPeers");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "Peers";
			object result = await GetUserPropertyAsync(version, actorId, "peers", top, skip, expand).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698263u), TaggingUtilities.ReserveTag(7698264u));
			throw;
		}
	}

	public async Task<object> GetDirects(int version, string actorId, string top, string skip, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698265u), TaggingUtilities.ReserveTag(7698266u), TaggingUtilities.ReserveTag(7698267u), "GetDirects");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "Directs";
			object result = await GetUserPropertyAsync(version, actorId, "directs", top, skip, expand).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698268u), TaggingUtilities.ReserveTag(7698269u));
			throw;
		}
	}

	public async Task<object> GetManagers(int version, string actorId, string top, string skip, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698270u), TaggingUtilities.ReserveTag(7698271u), TaggingUtilities.ReserveTag(7698272u), "GetManagers");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "Managers";
			object result = await GetUserPropertyAsync(version, actorId, "managers", top, skip, expand).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698273u), TaggingUtilities.ReserveTag(7698274u));
			throw;
		}
	}

	public async Task<object> GetWorkingWith(int version, string actorId, string top, string skip, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698275u), TaggingUtilities.ReserveTag(7698304u), TaggingUtilities.ReserveTag(7698305u), "GetWorkingWith");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "WorkingWith";
			object result = await GetUserPropertyAsync(version, actorId, "workingWith", top, skip, expand).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698306u), TaggingUtilities.ReserveTag(7698307u));
			throw;
		}
	}

	public async Task<object> GetCommonColleagues(int version, string actorId, string top, string skip, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698308u), TaggingUtilities.ReserveTag(7698309u), TaggingUtilities.ReserveTag(7698310u), "GetCommonColleagues");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "CommonColleagues";
			object result = await GetUserPropertyAsync(version, actorId, "commonColleagues", top, skip, expand).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698311u), TaggingUtilities.ReserveTag(7698312u));
			throw;
		}
	}

	public async Task<object> GetRelatedPeople(int version, string actorId, string top, string skip, string expand, string excludedItemTypes)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698313u), TaggingUtilities.ReserveTag(7698314u), TaggingUtilities.ReserveTag(7698315u), "GetRelatedPeople");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "RelatedPeople";
			object result = await GetUserPropertyAsync(version, actorId, "relatedPeople", top, skip, expand, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698316u), TaggingUtilities.ReserveTag(7698317u));
			throw;
		}
	}

	private async Task<object> GetUserAsync(int version, string userId, string expand, bool resolveExtraEmails, bool fetchFromAad)
	{
		if (string.IsNullOrEmpty(userId))
		{
			throw MiddleTierUtils.InvalidArgumentException(userId, "id");
		}
		MiddleTierQueryOptions options = new MiddleTierQueryOptions(1);
		ParseExpandProperty(expand, delegate(NavigationProperty navigationProperty, string[] navigationPropertyString)
		{
			if (navigationProperty == NavigationProperty.UserPeopleRecentActivity)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidExpandValue, "Invalid property 'RecentActivity' found in expand parameter.");
			}
			ParseTopAndSkipFromExpandProperty(navigationPropertyString, out var top, out var skip, 5);
			options.AddNavigationProperty(navigationProperty, top, skip);
		});
		IList<User> users = await api.GetPeople(userId, getUserProperties: true, options, resolveExtraEmails, fetchFromAad).ConfigureAwait(continueOnCapturedContext: false);
		if (users == null)
		{
			throw HttpObjectNullException();
		}
		User user = users.FirstOrDefault();
		if (user != null)
		{
			EnsureRequestedUserNavigationPropertiesArePresent(options, user);
		}
		User result = SafeReturnResult(user);
		return ConvertToVersion(result, version);
	}

	private async Task<IList<User>> GetUserPropertyAsync(int version, string userId, string userProperty, string topString, string skipString, string expand, string excludedItemTypes = null)
	{
		if (string.IsNullOrEmpty(userId))
		{
			throw MiddleTierUtils.InvalidArgumentException(userId, "id");
		}
		int top = ParseValueString(topString, 5, "top");
		int skip = ParseValueString(skipString, 0, "skip");
		MiddleTierQueryOptions options = new MiddleTierQueryOptions(1);
		NavigationProperty navigationProperty = GetNavigationPropertyFromString(userProperty);
		if (navigationProperty == NavigationProperty.None)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' as expand paramater.", new object[1] { userProperty });
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidExpandValue, message);
		}
		options.AddNavigationProperty(navigationProperty, top, skip);
		ParseExpandProperty(expand, delegate(NavigationProperty navigationProp, string[] navigationPropertyString)
		{
			if (navigationProp == NavigationProperty.UserPeopleRecentActivity)
			{
				ParseTopAndSkipFromExpandProperty(navigationPropertyString, out var top2, out var skip2, 1);
				options.AddNavigationProperty(NavigationProperty.UserPeopleRecentActivity, top2, skip2);
			}
		});
		IList<User> users = await api.GetPeople(userId, getUserProperties: false, options).ConfigureAwait(continueOnCapturedContext: false);
		if (users == null || !users.Any())
		{
			throw HttpObjectNullException();
		}
		User user = users.First();
		IList<User> resultUsers;
		switch (navigationProperty)
		{
		case NavigationProperty.UserPeers:
			resultUsers = ConvertToVersion(user.Peers, version);
			break;
		case NavigationProperty.UserDirects:
			resultUsers = ConvertToVersion(user.Directs, version);
			break;
		case NavigationProperty.UserManagers:
			resultUsers = ConvertToVersion(user.Managers, version);
			break;
		case NavigationProperty.UserWorkingWith:
			resultUsers = ConvertToVersion(user.WorkingWith, version);
			break;
		case NavigationProperty.UserCommonColleagues:
			resultUsers = ConvertToVersion(user.CommonColleagues, version);
			break;
		case NavigationProperty.UserRelatedPeople:
			resultUsers = ConvertToVersion(user.RelatedPeople, version);
			break;
		default:
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Unsupported value '{0}' as expand paramater.", new object[1] { userProperty });
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidExpandValue, message2);
		}
		}
		if (resultUsers == null)
		{
			resultUsers = new User[0];
		}
		else
		{
			IList<User> userResultUsers = resultUsers;
			if (options.TryGetNavigationProperty(NavigationProperty.UserPeopleRecentActivity, out var recentActivityOptions) && userResultUsers != null)
			{
				IList<ContentItemType> excludedItemTypesList = ParseExcludedItemTypesString(excludedItemTypes);
				await api.ExpandRecentActivity(userResultUsers, recentActivityOptions, excludedItemTypesList).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return resultUsers;
	}

	private static void EnsureRequestedUserNavigationPropertiesArePresent(MiddleTierQueryOptions options, User user)
	{
		if (options.HasNavigationProperty(NavigationProperty.UserPeers) && user.Peers == null)
		{
			user.Peers = new User[0];
		}
		if (options.HasNavigationProperty(NavigationProperty.UserDirects) && user.Directs == null)
		{
			user.Directs = new User[0];
		}
		if (options.HasNavigationProperty(NavigationProperty.UserManagers) && user.Managers == null)
		{
			user.Managers = new User[0];
		}
		if (options.HasNavigationProperty(NavigationProperty.UserWorkingWith) && user.WorkingWith == null)
		{
			user.WorkingWith = new User[0];
		}
		if (options.HasNavigationProperty(NavigationProperty.UserCommonColleagues) && user.CommonColleagues == null)
		{
			user.CommonColleagues = new User[0];
		}
		if (options.HasNavigationProperty(NavigationProperty.UserRelatedPeople) && user.RelatedPeople == null)
		{
			user.RelatedPeople = new User[0];
		}
	}

	public async Task<object> GetBoardsAsync(int version, string actorId, string boardName, string expand, string topString, string skipString, string extraProperties, string activityTagIds, string queryFilter, string excludedItemTypes, string includedItemTypes, string email, string loggedInUserEmails)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_GetBoards", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698323u), TaggingUtilities.ReserveTag(7698324u), TaggingUtilities.ReserveTag(7698325u), "GetBoardsAsync");
			if (string.IsNullOrEmpty(actorId))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7698326u), "ActorId cannot be null or empty.");
				throw new ArgumentNullException("actorId", "ActorId cannot be null or empty.");
			}
			IList<Board> boards = null;
			BoardQueryOptions boardOptions = new BoardQueryOptions
			{
				BoardName = boardName
			};
			try
			{
				int num = default(int);
				_ = num;
				_ = 0;
				try
				{
					if (!string.IsNullOrEmpty(activityTagIds))
					{
						if (!string.IsNullOrEmpty(boardName))
						{
							throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "boardName cannot be set when using activityTagIds.");
						}
						boardOptions.BoardName = "activitytags";
						boardOptions.SetActivityTags(activityTagIds);
					}
					if (string.IsNullOrEmpty(boardOptions.BoardName))
					{
						monitor.Success();
						return DelveConstants.KnownFeeds;
					}
					SetBoardClientTypeScenario(boardOptions.BoardName);
					int top = ParseValueString(topString, 5, "top");
					int skip = ParseValueString(skipString, 0, "skip");
					MiddleTierQueryOptions options = new MiddleTierQueryOptions(int.MaxValue);
					options.AddNavigationProperty(NavigationProperty.UserBoardItems, top, skip);
					options.SetSelectProperties(extraProperties);
					options.QueryFilter = queryFilter;
					options.ExcludedItemTypes = ParseExcludedItemTypesString(excludedItemTypes);
					options.IncludedItemTypes = ParseItemTypesFilterString(includedItemTypes);
					boardOptions.QueryOptions = options;
					boardOptions.Email = email;
					boardOptions.LoggedInUserEmails = loggedInUserEmails;
					ParseContentItemsExpandProperty(expand, options);
					boards = await api.GetFeeds(actorId, boardOptions).ConfigureAwait(continueOnCapturedContext: false);
					IList<Board> convertedBoards = ConvertToVersion(boards, version);
					monitor.Success();
					return convertedBoards;
				}
				catch (Exception e)
				{
					monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698327u), TaggingUtilities.ReserveTag(7698328u));
					throw;
				}
			}
			finally
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("expand", expand);
				dictionary.Add("actorid", actorId);
				dictionary.Add("top", topString);
				dictionary.Add("skip", skipString);
				dictionary.Add("boardnames", boardOptions.BoardName);
				dictionary.Add("activityTagIds", activityTagIds);
				dictionary.Add("excludeTypes", excludedItemTypes);
				Dictionary<string, string> dictionary2 = dictionary;
				if (boards != null)
				{
					foreach (IGrouping<string, Board> item in from b in boards
						group b by b.Name)
					{
						Board board = item.FirstOrDefault();
						if (board == null || board.Items == null)
						{
							continue;
						}
						string key = string.Format(CultureInfo.InvariantCulture, "itemsperboard:{0}", new object[1] { board.Name });
						dictionary2.Add(key, board.Items.Count.ToString(CultureInfo.InvariantCulture));
						foreach (IGrouping<ContentItemType, ContentItem> item2 in from x in board.Items
							group x by x.ItemType)
						{
							string key2 = string.Format(CultureInfo.InvariantCulture, "filetypesperboard:{0}:{1}", new object[2] { board.Name, item2.Key });
							dictionary2.Add(key2, item2.Count().ToString(CultureInfo.InvariantCulture));
						}
					}
				}
				monitor.SetParameters(dictionary2.ToArray());
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public async Task<IList<ContentItem>> GetModifiedByUsers(int version, string actorIdsString, string topString, string skipString, string extraProperties, string excludedItemTypes, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17602394u), TaggingUtilities.ReserveTag(17602395u), TaggingUtilities.ReserveTag(17602396u), "GetModifiedByUsers");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				int top = ParseValueString(topString, 5, "top");
				int skip = ParseValueString(skipString, 0, "skip");
				MiddleTierQueryOptions options = new MiddleTierQueryOptions(int.MaxValue);
				options.SetSelectProperties(extraProperties);
				options.ExcludedItemTypes = ParseExcludedItemTypesString(excludedItemTypes);
				ParseContentItemsExpandProperty(expand, options);
				ulong[] actorIds = (from h in actorIdsString.Split(',')
					select ulong.Parse(h)).ToArray();
				IList<ContentItem> modifiedDocuments = await api.GetModifiedByUsers(actorIds, skip, top, options).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return modifiedDocuments;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17602397u), TaggingUtilities.ReserveTag(17602398u));
				throw;
			}
		}
		finally
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("expand", expand);
			dictionary.Add("actorids", actorIdsString);
			dictionary.Add("top", topString);
			dictionary.Add("skip", skipString);
			dictionary.Add("extraProperties", extraProperties);
			dictionary.Add("excludeTypes", excludedItemTypes);
			Dictionary<string, string> source = dictionary;
			monitor.SetParameters(source.ToArray());
		}
	}

	public async Task<object> GetPeopleForActivityTagsAsync(int version, string activityTagIds, string limitString, string skipString)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9226069u), TaggingUtilities.ReserveTag(9226070u), TaggingUtilities.ReserveTag(9226071u), "GetPeopleForActivityTagsAsync");
		apiContext.ClientTypeScenario = "PeopleForTag";
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				ulong[] typedActivityIds = MiddleTierUtils.ConvertQueryStringParameterToArray(activityTagIds, ulong.Parse);
				int skip = ParseValueString(skipString, 0, "skip");
				int limit = ParseValueString(limitString, 8, "top");
				IList<User> people = ConvertToVersion(await api.GetPeopleForActivityTags(typedActivityIds, skip, limit).ConfigureAwait(continueOnCapturedContext: false), version);
				monitor.Success();
				return people;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9226072u), TaggingUtilities.ReserveTag(9226073u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("activityTagIds", activityTagIds), new KeyValuePair<string, string>("limitString", limitString), new KeyValuePair<string, string>("skipString", skipString));
		}
	}

	private void SetBoardClientTypeScenario(string boardName)
	{
		switch (boardName)
		{
		case "infeed":
			apiContext.ClientTypeScenario = "HomeFeed";
			break;
		case "modified":
			apiContext.ClientTypeScenario = "Modified";
			break;
		case "trending":
			apiContext.ClientTypeScenario = "Trending";
			break;
		case "activitytags":
			apiContext.ClientTypeScenario = "DocumentsForTag";
			break;
		case "shared":
			apiContext.ClientTypeScenario = "Shared";
			break;
		default:
			apiContext.ClientTypeScenario = "Other";
			break;
		}
	}

	public async Task<object> ActivityTagSearchAsync(int version, string queryText, string topString)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402574u), TaggingUtilities.ReserveTag(8402575u), TaggingUtilities.ReserveTag(8402576u), "ActivityTagSearchAsync");
		if (string.IsNullOrEmpty(queryText))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8402577u), "The queryText parameter cannot be empty");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.EmptySearchQuery, "The queryText parameter cannot be empty");
		}
		apiContext.ClientTypeScenario = "ActivityTagSearch";
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				int top = ParseValueString(topString, 5, "top");
				SearchResult<ActivityTag> convertedResults = ConvertToVersion(await api.GetActivityTagsByQueryText(queryText, top), version);
				monitor.Success();
				return convertedResults;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402578u), TaggingUtilities.ReserveTag(8402579u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("top", topString));
		}
	}

	public async Task<object> PeopleSearchAsync(int version, string queryText, string excludeIds, string topString, string skipString, string lcidString)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698329u), TaggingUtilities.ReserveTag(7698330u), TaggingUtilities.ReserveTag(7698331u), "PeopleSearchAsync");
		if (string.IsNullOrEmpty(queryText))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7698332u), "The queryText parameter cannot be empty.");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.EmptySearchQuery, "The queryText parameter cannot be empty.");
		}
		apiContext.ClientTypeScenario = "PeopleSearch";
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				int top = ParseValueString(topString, 5, "top");
				int skip = ParseValueString(skipString, 0, "skip");
				int lcid = ParseValueString(lcidString, 0, "lcid");
				string[] excludeIdsList = null;
				if (!string.IsNullOrEmpty(excludeIds))
				{
					excludeIdsList = (from x in excludeIds.Split(',')
						where !string.IsNullOrWhiteSpace(x)
						select x).ToArray();
				}
				SearchResult<User> convertedResults = ConvertToVersion(await api.GetPeopleByPartialName(queryText, top, skip, lcid, excludeIdsList).ConfigureAwait(continueOnCapturedContext: false), version);
				monitor.Success();
				return convertedResults;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698333u), TaggingUtilities.ReserveTag(7698334u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("top", topString), new KeyValuePair<string, string>("skip", skipString));
		}
	}

	public async Task<object> DocumentsSearchAsync(int version, string queryText, string topString, string skipString, string lcidString, string extraProperties, string excludedItemTypes, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8209242u), TaggingUtilities.ReserveTag(8209243u), TaggingUtilities.ReserveTag(8209244u), "DocumentsSearchAsync");
		if (string.IsNullOrEmpty(queryText))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8209245u), "The queryText parameter cannot be empty.");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.EmptySearchQuery, "The queryText parameter cannot be empty.");
		}
		apiContext.ClientTypeScenario = "DocumentsSearch";
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				int top = ParseValueString(topString, 10, "top");
				int skip = ParseValueString(skipString, 0, "skip");
				int lcid = ParseValueString(lcidString, 0, "lcid");
				MiddleTierQueryOptions options = new MiddleTierQueryOptions(top)
				{
					Skip = skip
				};
				options.SetSelectProperties(extraProperties);
				options.ExcludedItemTypes = ParseExcludedItemTypesString(excludedItemTypes);
				ParseContentItemsExpandProperty(expand, options);
				SearchResult<ContentItem> convertedResults = ConvertToVersion(await api.GetDocumentsByQueryText(queryText, options, lcid).ConfigureAwait(continueOnCapturedContext: false), version);
				monitor.Success();
				return convertedResults;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8209246u), TaggingUtilities.ReserveTag(8209247u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("top", topString), new KeyValuePair<string, string>("skip", skipString), new KeyValuePair<string, string>("lcid", lcidString), new KeyValuePair<string, string>("excludeTypes", excludedItemTypes));
		}
	}

	public async Task<object> GetDelveEnabledAsync(int version)
	{
		UserServiceAvailability availability = null;
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698335u), TaggingUtilities.ReserveTag(7698336u), TaggingUtilities.ReserveTag(7698337u), "GetDelveEnabledAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				availability = await api.GetDelveAvailabilityStatus().ConfigureAwait(continueOnCapturedContext: false);
				UserServiceAvailability convertedAvailability = ConvertToVersion(availability, version);
				monitor.Success();
				return convertedAvailability;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698338u), TaggingUtilities.ReserveTag(7698339u));
				throw;
			}
		}
		finally
		{
			if (monitor.HadSuccess)
			{
				monitor.SetParameters(new KeyValuePair<string, string>("status", availability.Status.ToString(CultureInfo.InvariantCulture)), new KeyValuePair<string, string>("description", availability.Description));
			}
		}
	}

	public UserPrivacySettings GetDelvePrivacySettings(int version)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(18379036u), TaggingUtilities.ReserveTag(18379037u), TaggingUtilities.ReserveTag(18379038u), "GetDelvePrivacySettings");
		UserPrivacySettings userPrivacySettings = null;
		try
		{
			IOfficeGraphTenantUserStatusInfo officeGraphTenantUserStatusInfo = apiContext.DataAccessFactory.CreateOfficeGraphTenantUserStatusInfo();
			UserPrivacySettings userPrivacySettings2 = new UserPrivacySettings();
			userPrivacySettings2.ActivitySharingDisabledForTenant = officeGraphTenantUserStatusInfo.IsOfficeGraphOptedOutByTenantAdmin();
			userPrivacySettings2.ActivitySharingDisabledForUser = officeGraphTenantUserStatusInfo.IsOfficeGraphDisabledInUserSettings();
			userPrivacySettings = userPrivacySettings2;
			UserPrivacySettings result = ConvertToVersion(userPrivacySettings, version);
			delveApiExecutorReliabilityMonitor.Success();
			return result;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(18379039u), TaggingUtilities.ReserveTag(18379040u));
			throw;
		}
		finally
		{
			if (delveApiExecutorReliabilityMonitor.HadSuccess)
			{
				delveApiExecutorReliabilityMonitor.SetParameters(new KeyValuePair<string, string>("activitysharingdisabledfortenant", userPrivacySettings.ActivitySharingDisabledForTenant.ToString()), new KeyValuePair<string, string>("activitysharingdisabledforuser", userPrivacySettings.ActivitySharingDisabledForUser.ToString()));
			}
		}
	}

	public async Task<object> GetGroupById(int version, string groupId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8754585u), TaggingUtilities.ReserveTag(8754586u), TaggingUtilities.ReserveTag(8754587u), "GetGroupById");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				Guid groupIdGuid = groupId.ValidateAndParseGuid("groupId", DelveApiErrorCode.InvalidGroupId);
				ModernGroup group = await api.GetModernGroupInfo(groupIdGuid).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return group;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8938126u), TaggingUtilities.ReserveTag(8938127u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("groupId", groupId));
		}
	}

	public async Task<object> GetAllUserGroups(int version, string userId, string topString)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8938128u), TaggingUtilities.ReserveTag(8938129u), TaggingUtilities.ReserveTag(8938130u), "GetAllUserGroups");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				Guid userIdGuid = userId.ValidateAndParseGuid("userId", DelveApiErrorCode.InvalidUserId);
				int top = ParseValueString(topString, 10, "top");
				List<ModernGroup> list = (await api.GetAllUserGroups(userIdGuid, top).ConfigureAwait(continueOnCapturedContext: false)) as List<ModernGroup>;
				List<ModernGroup> groups = list;
				monitor.Success();
				return groups;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8938131u), TaggingUtilities.ReserveTag(8938132u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("userId", userId), new KeyValuePair<string, string>("top", topString));
		}
	}

	public async Task<object> GetGroupsByName(int version, string startsWith, string topString)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304031u), TaggingUtilities.ReserveTag(9304032u), TaggingUtilities.ReserveTag(9304033u), "GetGroupsByName");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				if (string.IsNullOrEmpty(startsWith))
				{
					monitor.ExpectedFailure(TaggingUtilities.ReserveTag(9304034u), "The startsWith parameter cannot be empty.");
					throw new MiddleTierBadRequestException(DelveApiErrorCode.EmptySearchQuery, "The startsWith parameter cannot be empty.");
				}
				int top = ParseValueString(topString, 10, "top");
				List<ModernGroup> list = (await api.GetGroupsByName(startsWith, top).ConfigureAwait(continueOnCapturedContext: false)) as List<ModernGroup>;
				List<ModernGroup> groups = list;
				monitor.Success();
				return groups;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304035u), TaggingUtilities.ReserveTag(9304064u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("top", topString));
		}
	}

	public async Task<bool> IsUserGroupMember(int version, string groupId, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8938133u), TaggingUtilities.ReserveTag(8938134u), TaggingUtilities.ReserveTag(8938135u), "IsUserGroupMember");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				Guid groupIdGuid = groupId.ValidateAndParseGuid("groupId", DelveApiErrorCode.InvalidGroupId);
				Guid userIdGuid = userId.ValidateAndParseGuid("userId", DelveApiErrorCode.InvalidUserId);
				bool isGroupMember = await api.IsUserGroupMember(groupIdGuid, userIdGuid).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return isGroupMember;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8938136u), TaggingUtilities.ReserveTag(8938137u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("groupId", groupId), new KeyValuePair<string, string>("userId", userId));
		}
	}

	public async Task<bool> IsUserGroupOwner(int version, string groupId, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8938138u), TaggingUtilities.ReserveTag(8938139u), TaggingUtilities.ReserveTag(8938140u), "IsUserGroupOwner");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				Guid groupIdGuid = groupId.ValidateAndParseGuid("groupId", DelveApiErrorCode.InvalidGroupId);
				Guid userIdGuid = userId.ValidateAndParseGuid("userId", DelveApiErrorCode.InvalidUserId);
				bool isGroupOwner = await api.IsUserGroupOwner(groupIdGuid, userIdGuid).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return isGroupOwner;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8938141u), TaggingUtilities.ReserveTag(8938142u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("groupId", groupId), new KeyValuePair<string, string>("userId", userId));
		}
	}

	public async Task<bool> AddUserToGroup(int version, string groupId, string userId)
	{
		bool isUserAdded = false;
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8938143u), TaggingUtilities.ReserveTag(8938144u), TaggingUtilities.ReserveTag(8938145u), "AddUserToGroup");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				Guid groupIdGuid = groupId.ValidateAndParseGuid("groupId", DelveApiErrorCode.InvalidGroupId);
				Guid userIdGuid = userId.ValidateAndParseGuid("userId", DelveApiErrorCode.InvalidUserId);
				isUserAdded = await api.AddUserToGroup(groupIdGuid, userIdGuid).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return isUserAdded;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8938146u), TaggingUtilities.ReserveTag(8938147u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("groupId", groupId), new KeyValuePair<string, string>("userId", userId), new KeyValuePair<string, string>("userAdded", isUserAdded.ToString()));
		}
	}

	public async Task<bool> RemoveUserFromGroup(int version, string groupId, string userId)
	{
		bool isUserRemoved = false;
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8938176u), TaggingUtilities.ReserveTag(8938177u), TaggingUtilities.ReserveTag(8938178u), "RemoveUserFromGroup");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				Guid groupIdGuid = groupId.ValidateAndParseGuid("groupId", DelveApiErrorCode.InvalidGroupId);
				Guid userIdGuid = userId.ValidateAndParseGuid("userId", DelveApiErrorCode.InvalidUserId);
				isUserRemoved = await api.RemoveUserFromGroup(groupIdGuid, userIdGuid).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return isUserRemoved;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8754588u), TaggingUtilities.ReserveTag(8754589u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("groupId", groupId), new KeyValuePair<string, string>("userId", userId), new KeyValuePair<string, string>("userRemoved", isUserRemoved.ToString()));
		}
	}

	public async Task<object> GetGroupDocuments(int version, string documentsUrl, string topString, string skipString, string extraProperties, string excludedItemTypes, string expand, bool includePrivateDocuments)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304065u), TaggingUtilities.ReserveTag(9304066u), TaggingUtilities.ReserveTag(9304067u), "GetGroupDocuments");
		if (string.IsNullOrEmpty(documentsUrl))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(9304068u), "The documentsUrl parameter cannot be empty.");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidDocumentsURL, "The documentsUrl parameter cannot be empty.");
		}
		apiContext.ClientTypeScenario = "GroupDocuments";
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				int top = ParseValueString(topString, 10, "top");
				int skip = ParseValueString(skipString, 0, "skip");
				MiddleTierQueryOptions options = new MiddleTierQueryOptions(top)
				{
					Skip = skip
				};
				options.SetSelectProperties(extraProperties);
				options.ExcludedItemTypes = ParseExcludedItemTypesString(excludedItemTypes);
				ParseContentItemsExpandProperty(expand, options);
				IList<ContentItem> convertedResults = ConvertToVersion(await api.GetGroupDocuments(documentsUrl, includePrivateDocuments, options).ConfigureAwait(continueOnCapturedContext: false), version);
				monitor.Success();
				return convertedResults;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304069u), TaggingUtilities.ReserveTag(9304070u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("top", topString), new KeyValuePair<string, string>("skip", skipString), new KeyValuePair<string, string>("extraProperties", extraProperties), new KeyValuePair<string, string>("excludeTypes", excludedItemTypes), new KeyValuePair<string, string>("expand", expand), new KeyValuePair<string, string>("includePrivate", includePrivateDocuments.ToString(CultureInfo.InvariantCulture)));
		}
	}

	public async Task<object> GetActivityTagsForDocuments(int version, string documentIds)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8209248u), TaggingUtilities.ReserveTag(8209249u), TaggingUtilities.ReserveTag(8209250u), "GetActivityTagsForDocuments");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				apiContext.ClientTypeScenario = "TagsForDocuments";
				List<ulong> docIds = ParseAndValidateQueryValues(documentIds, "documentIds").Select(ulong.Parse).ToList();
				List<ContentItemActivityTags> convertedResult = (await api.GetActivityTagsForDocuments(docIds).ConfigureAwait(continueOnCapturedContext: false)).Select((ContentItemActivityTags t) => ConvertToVersion(t, version)).ToList();
				monitor.Success();
				return convertedResult;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8209251u), TaggingUtilities.ReserveTag(8209280u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("documentIds", documentIds));
		}
	}

	public async Task<object> GetActivityTagByTitle(int version, string title, bool onlyFollowed)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402580u), TaggingUtilities.ReserveTag(8402581u), TaggingUtilities.ReserveTag(8402582u), "GetActivityTagByTitle");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			apiContext.ClientTypeScenario = "TagLookup";
			if (string.IsNullOrEmpty(title))
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "The title parameter cannot be empty.");
			}
			ActivityTag tagResult = await api.GetActivityTagByTitle(title, onlyFollowed).ConfigureAwait(continueOnCapturedContext: false);
			ActivityTag convertedTagResult = null;
			if (tagResult != null)
			{
				convertedTagResult = ConvertToVersion(tagResult, version);
			}
			monitor.Success();
			return convertedTagResult;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402583u), TaggingUtilities.ReserveTag(8402584u));
			throw;
		}
	}

	public Task<object> GetFollowedActivityTags(int version, string topString)
	{
		return GetPersonActivityTags(version, null, topString, "ActivityTagsFollowed");
	}

	public Task<object> GetWorkingOnActivityTags(int version, string userId, string topString)
	{
		return GetPersonActivityTags(version, userId, topString, "ActivityTagsWorkingOn");
	}

	public async Task<bool> SendShownSignalAsync(int version, RequestSignal requestSignal)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698368u), TaggingUtilities.ReserveTag(7698369u), TaggingUtilities.ReserveTag(7698370u), "SendShownSignalAsync");
		if (requestSignal == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7698371u), "Signal payload was empty.");
			throw new ArgumentNullException("requestSignal", "Signal payload was empty.");
		}
		try
		{
			bool success = await SendSignal(RequestSignalType.Shown, requestSignal).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return success;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698372u), TaggingUtilities.ReserveTag(7698373u));
			throw;
		}
	}

	public async Task<bool> SendClickedSignalAsync(int version, RequestSignal requestSignal)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698374u), TaggingUtilities.ReserveTag(7698375u), TaggingUtilities.ReserveTag(7698376u), "SendClickedSignalAsync");
		if (requestSignal == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7698377u), "Signal payload was empty.");
			throw new ArgumentNullException("requestSignal", "Signal payload was empty.");
		}
		try
		{
			bool success = await SendSignal(RequestSignalType.Clicked, requestSignal).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return success;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698378u), TaggingUtilities.ReserveTag(7698379u));
			throw;
		}
	}

	public async Task<bool> SendElevatedSignalAsync(int version, RequestSignal requestSignal)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698380u), TaggingUtilities.ReserveTag(7698381u), TaggingUtilities.ReserveTag(7698382u), "SendElevatedSignalAsync");
		if (requestSignal == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7698383u), "Signal payload was empty.");
			throw new ArgumentNullException("requestSignal", "Signal payload was empty.");
		}
		try
		{
			bool success = await SendSignal(RequestSignalType.Elevated, requestSignal).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return success;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698384u), TaggingUtilities.ReserveTag(7698385u));
			throw;
		}
	}

	public async Task<bool> SendFeedConsumedSignal(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698386u), TaggingUtilities.ReserveTag(7698387u), TaggingUtilities.ReserveTag(7698388u), "SendFeedConsumedSignal");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool success = await SendSignal(RequestSignalType.FeedConsumed).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return success;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698389u), TaggingUtilities.ReserveTag(7698390u));
			throw;
		}
	}

	public async Task<bool> SendSignalBatchAsync(int version, RequestSignal[] requestSignals)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7907278u), TaggingUtilities.ReserveTag(7907279u), TaggingUtilities.ReserveTag(7907280u), "SendSignalBatchAsync");
		if (requestSignals == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7907281u), "Signal payload was empty.");
			throw new ArgumentNullException("requestSignals", "Signal payload was empty.");
		}
		if (requestSignals.Length == 0)
		{
			monitor.Success();
			return true;
		}
		try
		{
			bool success = await api.SendSignals(requestSignals).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return success;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7907282u), TaggingUtilities.ReserveTag(7907283u));
			throw;
		}
	}

	public async Task<bool> GetUserProfileSettings(int version, int flag)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698391u), TaggingUtilities.ReserveTag(7698392u), TaggingUtilities.ReserveTag(7698393u), "GetUserProfileSettings");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool result = await api.GetUserProfileSettings(flag).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698394u), TaggingUtilities.ReserveTag(7698395u));
			throw;
		}
	}

	public async Task<bool> SetUserProfileSettings(int version, int flag, bool flagValue)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698396u), TaggingUtilities.ReserveTag(7698397u), TaggingUtilities.ReserveTag(7698398u), "SetUserProfileSettings");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool result = await api.SetUserProfileSettings(flag, flagValue).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698399u), TaggingUtilities.ReserveTag(7698400u));
			throw;
		}
	}

	public async Task<object> GetYammerCommentCounts(int version, IEnumerable<string> urls)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698401u), TaggingUtilities.ReserveTag(7698402u), TaggingUtilities.ReserveTag(7698403u), "GetYammerCommentCounts");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			YammerCommentCountResponse result = ConvertToVersion(await api.GetYammerCommentCounts(urls.ToList()).ConfigureAwait(continueOnCapturedContext: false), version);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7698432u), TaggingUtilities.ReserveTag(7698433u));
			throw;
		}
	}

	public async Task<bool> GetYammerEnabled(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17331653u), TaggingUtilities.ReserveTag(17331654u), TaggingUtilities.ReserveTag(17331655u), "GetYammerEnabled");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool result = await api.GetYammerEnabled().ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17331656u), TaggingUtilities.ReserveTag(17331657u));
			throw;
		}
	}

	public void ProcessLogs(LogEntry[] logEntries)
	{
		if (logEntries == null)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "Nothing to log.");
		}
		api.ProcessLogs(logEntries);
	}

	public async Task<PraiseItem[]> GetPraiseAsync(int version, string userName, PraiseDirection direction, DateTime? startDate, DateTime? endDate)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7907284u), TaggingUtilities.ReserveTag(7907285u), TaggingUtilities.ReserveTag(7907286u), "GetPraiseAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			PraiseItem[] praiseItems = await api.GetPraiseAsync(userName, direction, startDate, endDate).ConfigureAwait(continueOnCapturedContext: false);
			for (int i = 0; i < praiseItems.Length; i++)
			{
				praiseItems[i] = ConvertToVersion(praiseItems[i], version);
			}
			monitor.Success();
			return praiseItems;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7907287u), TaggingUtilities.ReserveTag(7907288u));
			throw;
		}
	}

	public async Task<PraiseItem> PostPraiseAsync(int version, string userName, int? badgeId, string message, bool? skipEmailNotification)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7907289u), TaggingUtilities.ReserveTag(7907290u), TaggingUtilities.ReserveTag(7907291u), "PostPraiseAsync");
		if (string.IsNullOrEmpty(message))
		{
			MiddleTierBadRequestException ex = new MiddleTierBadRequestException(DelveApiErrorCode.PraiseFailed, "Message must not be null or empty");
			monitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(17107008u), TaggingUtilities.ReserveTag(17107009u));
			throw ex;
		}
		if (message.Length > 200)
		{
			MiddleTierBadRequestException ex2 = new MiddleTierBadRequestException(DelveApiErrorCode.PraiseFailed, "Message must not exceed {0} characters", 200);
			monitor.DelveApiFailure(ex2, TaggingUtilities.ReserveTag(17107010u), TaggingUtilities.ReserveTag(17107011u));
			throw ex2;
		}
		try
		{
			PraiseItem praiseItem = ConvertToVersion(await api.PostPraise(userName, badgeId, message, skipEmailNotification).ConfigureAwait(continueOnCapturedContext: false), version);
			monitor.Success();
			return praiseItem;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7907292u), TaggingUtilities.ReserveTag(7907293u));
			throw;
		}
	}

	public async Task<PraiseItem> SetPraiseLikeUnlikeAsync(int version, Guid praiseId, PraiseLikeChange like)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7907294u), TaggingUtilities.ReserveTag(7907295u), TaggingUtilities.ReserveTag(7907296u), "SetPraiseLikeUnlikeAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			PraiseItem praiseItem = ConvertToVersion(await api.SetPraiseLikeUnlike(praiseId, like).ConfigureAwait(continueOnCapturedContext: false), version);
			monitor.Success();
			return praiseItem;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(7907297u), TaggingUtilities.ReserveTag(7907298u));
			throw;
		}
	}

	public object GetExchangeAttachmentById(int version, string attachmentId)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(7698444u), TaggingUtilities.ReserveTag(7698445u), TaggingUtilities.ReserveTag(7698446u), "GetExchangeAttachmentById");
		if (string.IsNullOrEmpty(attachmentId))
		{
			delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7698448u), "AttachmentId must be provided.");
			throw new ArgumentNullException("attachmentId", "AttachmentId must be provided.");
		}
		string text = null;
		string value = null;
		try
		{
			DelveAttachment exchangeAttachmentById = api.GetExchangeAttachmentById(attachmentId);
			text = exchangeAttachmentById.ContentType;
			value = exchangeAttachmentById.FileSize.ToString(CultureInfo.InvariantCulture);
			Stream content = new MemoryStream(exchangeAttachmentById.Content);
			HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
			httpResponseMessage.Content = new StreamContent(content);
			httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue(text);
			delveApiExecutorReliabilityMonitor.Success();
			return httpResponseMessage;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8209281u), TaggingUtilities.ReserveTag(7698449u));
			throw;
		}
		finally
		{
			string value2 = ((attachmentId.Length > 4) ? attachmentId.Substring(0, 3) : "n/a");
			delveApiExecutorReliabilityMonitor.SetParameters(new KeyValuePair<string, string>("attachmentsize", value), new KeyValuePair<string, string>("attachmentcontenttype", text), new KeyValuePair<string, string>("attachmentidtype", value2));
		}
	}

	public async Task<object> GetDocuments(int version, string documentIds, string documentPaths, string documentUniqueIds, string extraProperties)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402590u), TaggingUtilities.ReserveTag(8402591u), TaggingUtilities.ReserveTag(8402592u), "GetDocuments");
		try
		{
			apiContext.ClientTypeScenario = "DocumentsByIds";
			string[] selectProperties = MiddleTierUtils.ConvertQueryStringParameterToArray(extraProperties);
			IList<ContentItem> docs;
			if (documentIds != null)
			{
				List<ulong> docIds = ParseAndValidateQueryValues(documentIds, "documentIds").Select(ulong.Parse).ToList();
				docs = await api.GetDocuments(docIds, selectProperties).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (documentPaths != null)
			{
				List<string> docPaths = ParseAndValidateQueryValues(documentPaths, "documentPaths");
				docs = await api.GetDocumentsByPath(docPaths, selectProperties).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				if (documentUniqueIds == null)
				{
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.GetDocumentsFailed, "Invalid input parameters");
				}
				List<string> docUniqueIds = ParseAndValidateQueryValues(documentUniqueIds, "documentUniqueIds");
				docs = await api.GetDocumentsByUniqueId(docUniqueIds, selectProperties).ConfigureAwait(continueOnCapturedContext: false);
			}
			IList<ContentItem> convertedDocs = docs.Select((ContentItem d) => ConvertToVersion(d, version)).ToList();
			monitor.Success();
			return convertedDocs;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402593u), TaggingUtilities.ReserveTag(8402594u));
			throw;
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("documentIds", documentIds), new KeyValuePair<string, string>("extraProperties", extraProperties));
		}
	}

	public async Task<IList<ContentItem>> GetDocumentRecommendations(int version, string path, string documentIdToExclude, string topString, string skipString, string extraProperties, string excludeTypes, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17653977u), TaggingUtilities.ReserveTag(17653978u), TaggingUtilities.ReserveTag(17653979u), "GetDocumentRecommendations");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				int top = ParseValueString(topString, 10, "top");
				int skip = ParseValueString(skipString, 0, "skip");
				apiContext.ClientTypeScenario = "RecommendedDocuments";
				MiddleTierQueryOptions options = new MiddleTierQueryOptions(top);
				options.Skip = skip;
				options.SetSelectProperties(extraProperties);
				options.ExcludedItemTypes = ParseExcludedItemTypesString(excludeTypes);
				ParseContentItemsExpandProperty(expand, options);
				IList<ContentItem> convertedDocs = ConvertToVersion(await api.GetDocumentRecommendations(path, documentIdToExclude, options).ConfigureAwait(continueOnCapturedContext: false), version);
				monitor.Success();
				return convertedDocs;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17653980u), TaggingUtilities.ReserveTag(17653981u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("path", path), new KeyValuePair<string, string>("documentIdToExclude", documentIdToExclude), new KeyValuePair<string, string>("top", topString), new KeyValuePair<string, string>("skip", skipString), new KeyValuePair<string, string>("extraProperties", extraProperties), new KeyValuePair<string, string>("excludedTypes", excludeTypes), new KeyValuePair<string, string>("expand", expand));
		}
	}

	public async Task<object> GetActivityTagSuggestionsAsync(int version, string queryText, int limit)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402595u), TaggingUtilities.ReserveTag(8402624u), TaggingUtilities.ReserveTag(8402625u), "GetActivityTagSuggestionsAsync");
		if (queryText == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8402626u), "queryText must be provided.");
			throw new ArgumentNullException("queryText", "queryText must be provided.");
		}
		apiContext.ClientTypeScenario = "ActivityTagSuggestions";
		try
		{
			IList<ActivityTagSuggestion> result = await api.GetActivityTagSuggestions(queryText, limit);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402627u), TaggingUtilities.ReserveTag(8402628u));
			throw;
		}
	}

	public async Task<SearchTagSuggestions> GetTagSearchSuggestionsAsync(int version, string queryText, int limit)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304071u), TaggingUtilities.ReserveTag(9304072u), TaggingUtilities.ReserveTag(9304073u), "GetTagSearchSuggestionsAsync");
		if (queryText == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(9304074u), "queryText must be provided.");
			throw MiddleTierUtils.InvalidArgumentException(null, "queryText", "queryText must be provided.");
		}
		apiContext.ClientTypeScenario = "TagSearchSuggestions";
		try
		{
			SearchTagSuggestions result = await api.SearchTagSuggestions(queryText, limit).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304075u), TaggingUtilities.ReserveTag(9304076u));
			throw;
		}
	}

	public Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetTaggedEmailsAsync(int version, string tag, int skip, int count)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17107012u), TaggingUtilities.ReserveTag(17107013u), TaggingUtilities.ReserveTag(17107014u), "GetTaggedEmailsAsync");
		if (tag == null)
		{
			delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17107015u), "Tag must be provided.");
			throw MiddleTierUtils.InvalidArgumentException(null, "tag", "Tag must be provided.");
		}
		apiContext.ClientTypeScenario = "TaggedEmails";
		try
		{
			Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> emailsByTag = ExchangeDataProvider.GetEmailsByTag(tag, skip, count);
			delveApiExecutorReliabilityMonitor.Success();
			return emailsByTag;
		}
		catch (Exception ex)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(17107016u), TaggingUtilities.ReserveTag(17107017u));
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, ex.Message, ex);
		}
	}

	public Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> GetAllTagsForEmails(int version, List<string> itemIds)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17176078u), TaggingUtilities.ReserveTag(17176079u), TaggingUtilities.ReserveTag(17176080u), "GetAllTagsForEmails");
		if (itemIds == null)
		{
			delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17176081u), "Parameter cannot be null: itemId.");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "Parameter cannot be null: itemId.");
		}
		apiContext.ClientTypeScenario = "TaggedEmails";
		try
		{
			Task<List<Microsoft.Office.Server.Search.DelveApi.DataModel.Email>> allTagsForEmail = ExchangeDataProvider.GetAllTagsForEmail(itemIds);
			delveApiExecutorReliabilityMonitor.Success();
			return allTagsForEmail;
		}
		catch (Exception ex)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(17176082u), TaggingUtilities.ReserveTag(17176083u));
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, ex.Message, ex);
		}
	}

	internal async Task<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> AddTagToEmail(int version, string itemId, string changeKey, string tag)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17319773u), TaggingUtilities.ReserveTag(17319774u), TaggingUtilities.ReserveTag(17319775u), "AddTagToEmail");
		apiContext.ClientTypeScenario = "AddTagToEmail";
		try
		{
			MiddleTierUtils.ThrowIfParameterNullOrEmpty("tag", tag);
			MiddleTierUtils.ThrowIfParameterNullOrEmpty("itemId", itemId);
			MiddleTierUtils.ThrowIfParameterNullOrEmpty("changeKey", changeKey);
			Microsoft.Office.Server.Search.DelveApi.DataModel.Email result = await api.AddTagToEmail(itemId, changeKey, tag).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			monitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(17319776u), TaggingUtilities.ReserveTag(17319777u));
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, ex.Message, ex);
		}
	}

	public async Task<HttpResponseMessage> GetDocumentPreviewAsync(int version, string siteId, string webId, string uniqueId, string docId, string token, string listItemId, string index = null, string resolution = null, string path = null)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8714434u), TaggingUtilities.ReserveTag(8714435u), TaggingUtilities.ReserveTag(8714436u), "GetDocumentPreviewAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			HttpResponseMessage response = await api.GetPreviewAsync(siteId, webId, uniqueId, docId, token, listItemId, index, resolution, path).ConfigureAwait(continueOnCapturedContext: false);
			HttpStatusCode statusCode = response.StatusCode;
			if (response.IsSuccessStatusCode || statusCode == HttpStatusCode.NotFound || statusCode == HttpStatusCode.NotModified)
			{
				monitor.Success();
			}
			else if (statusCode >= HttpStatusCode.BadRequest && statusCode <= (HttpStatusCode)499)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8714437u), response.ReasonPhrase);
			}
			else
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8714438u), response.ReasonPhrase);
			}
			return response;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8714439u), TaggingUtilities.ReserveTag(8714440u));
			throw;
		}
	}

	public bool RegisterDevice(int version, DeviceRegistrationData deviceData)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8714441u), TaggingUtilities.ReserveTag(8714442u), TaggingUtilities.ReserveTag(8714443u), "RegisterDevice");
		try
		{
			bool result = api.RegisterDevice(deviceData);
			delveApiExecutorReliabilityMonitor.Success();
			return result;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8714444u), TaggingUtilities.ReserveTag(8714445u));
			throw;
		}
	}

	public async Task<bool> SendShareMessageAsync(int version, ShareMailData mailData)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17584138u), TaggingUtilities.ReserveTag(17584139u), TaggingUtilities.ReserveTag(17584140u), "SendShareMessageAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			return await api.SendShareMessageAsync(mailData).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17584141u), TaggingUtilities.ReserveTag(17584142u));
			throw;
		}
	}

	public string GetNotificationData(int version, string itemId)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304077u), TaggingUtilities.ReserveTag(9304078u), TaggingUtilities.ReserveTag(9304079u), "GetNotificationData");
		try
		{
			string notificationData = api.GetNotificationData(itemId);
			delveApiExecutorReliabilityMonitor.Success();
			return notificationData;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304080u), TaggingUtilities.ReserveTag(9304081u));
			throw;
		}
	}

	public async Task<bool> GetOfficeGraphEnabled(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402629u), TaggingUtilities.ReserveTag(8402630u), TaggingUtilities.ReserveTag(8402631u), "GetOfficeGraphEnabled");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool isGraphEnabled = await api.GetOfficeGraphEnabled();
			monitor.Success();
			return isGraphEnabled;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402632u), TaggingUtilities.ReserveTag(8402633u));
			throw;
		}
	}

	public async Task<int> SetOfficeGraphEnabled(int version, bool enabled)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402634u), TaggingUtilities.ReserveTag(8402635u), TaggingUtilities.ReserveTag(8402636u), "SetOfficeGraphEnabled");
		try
		{
			IList<Task> tasks = new List<Task> { (Task)SetOfficeGraphPrivacySettings(version, !enabled) };
			Task<int> spoTask = api.SetOfficeGraphEnabled(enabled);
			tasks.Add(spoTask);
			int returnValue = -1;
			Exception spoException = null;
			while (tasks.Any())
			{
				Task completed = await Task.WhenAny(tasks).ConfigureAwait(continueOnCapturedContext: false);
				tasks.Remove(completed);
				if (completed == spoTask)
				{
					try
					{
						returnValue = await spoTask.ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (Exception ex)
					{
						spoException = ex;
					}
					continue;
				}
				try
				{
					await completed.ConfigureAwait(continueOnCapturedContext: false);
					ULS.SendTraceTag(18679503u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveApiExecutor.SetOfficeGraphEnabled Successfully written optout value to OLS");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(18679504u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveApiExecutor.SetOfficeGraphEnabled Failed writing optout value to OLS, ex: {0}", ex2.Message);
				}
			}
			if (spoException != null)
			{
				throw spoException;
			}
			monitor.Success();
			return returnValue;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402637u), TaggingUtilities.ReserveTag(8402638u));
			throw;
		}
	}

	public async Task<object> GetOfficeGraphPrivacySettings(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17367512u), TaggingUtilities.ReserveTag(17367513u), TaggingUtilities.ReserveTag(17367514u), "GetOfficeGraphPrivacySettings");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			OfficeGraphDataProvider officeGraphProvider = apiContext.DataAccessFactory.CreateOfficeGraphDataProvider();
			OfficeGraphPrivacySettings graphEnabled = await officeGraphProvider.GetPrivacySettings().ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return graphEnabled;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17367515u), TaggingUtilities.ReserveTag(17367516u));
			throw;
		}
	}

	public async Task<object> SetOfficeGraphPrivacySettings(int version, bool activitySharingDisabledForUser)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(17367517u), TaggingUtilities.ReserveTag(17367518u), TaggingUtilities.ReserveTag(17367519u), "SetOfficeGraphPrivacySettings");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			OfficeGraphDataProvider officeGraphProvider = apiContext.DataAccessFactory.CreateOfficeGraphDataProvider();
			OfficeGraphPrivacySettings newValue = await officeGraphProvider.SetPrivacySettings(activitySharingDisabledForUser).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return newValue;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17367520u), TaggingUtilities.ReserveTag(17367521u));
			throw;
		}
	}

	public async Task<List<ProfileProperty>> UpdateProfileProperties(int version, ProfileProperty[] properties)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(18657429u), TaggingUtilities.ReserveTag(18657430u), TaggingUtilities.ReserveTag(18657431u), "UpdateProfileProperties");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IList<ProfileProperty> result = ConvertToVersion((IList<ProfileProperty>)(await api.UpdateProfileProperties(properties).ConfigureAwait(continueOnCapturedContext: false)), version);
			monitor.Success();
			return result.ToList();
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(18657432u), TaggingUtilities.ReserveTag(18657433u));
			throw;
		}
	}

	public async Task<List<ProfilePropertyValue>> AddPropertyMultiValue(int version, string propertyName, ProfilePropertyValue[] values)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19953551u), TaggingUtilities.ReserveTag(19953552u), TaggingUtilities.ReserveTag(19953553u), "AddPropertyMultiValue");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IList<ProfilePropertyValue> result = ConvertToVersion((IList<ProfilePropertyValue>)(await api.AddPropertyMultiValue(propertyName, values).ConfigureAwait(continueOnCapturedContext: false)), version);
			monitor.Success();
			return result.ToList();
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19953554u), TaggingUtilities.ReserveTag(19953555u));
			throw;
		}
	}

	public async Task<List<ProfilePropertyValue>> DeletePropertyMultiValue(int version, string propertyName, ProfilePropertyValue[] values)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19953556u), TaggingUtilities.ReserveTag(19953557u), TaggingUtilities.ReserveTag(19953558u), "DeletePropertyMultiValue");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IList<ProfilePropertyValue> result = ConvertToVersion((IList<ProfilePropertyValue>)(await api.DeletePropertyMultiValue(propertyName, values).ConfigureAwait(continueOnCapturedContext: false)), version);
			monitor.Success();
			return result.ToList();
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19953559u), TaggingUtilities.ReserveTag(19953560u));
			throw;
		}
	}

	public async Task<ProfileViewEditPolicies> GetProfilePropertyPolicies(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19772950u), TaggingUtilities.ReserveTag(19772951u), TaggingUtilities.ReserveTag(19772952u), "GetProfilePropertyPolicies");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			ProfileViewEditPolicies result = (await api.GetProfilePropertyPolicies().ConfigureAwait(continueOnCapturedContext: false)).ToVersion(version);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19772953u), TaggingUtilities.ReserveTag(19772954u));
			throw;
		}
	}

	public async Task<TaxonomicProperties> GetTaxonomicProperties(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19953561u), TaggingUtilities.ReserveTag(19953562u), TaggingUtilities.ReserveTag(19953563u), "GetTaxonomicProperties");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			TaxonomicProperties result = (await api.GetTaxonomicProperties().ConfigureAwait(continueOnCapturedContext: false)).ToVersion(version);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19953564u), TaggingUtilities.ReserveTag(19953565u));
			throw;
		}
	}

	public async Task<IList<ProfilePropertySuggestions>> GetTaxonomySuggestions(int version, string propertyName, string startPhrase)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19772955u), TaggingUtilities.ReserveTag(19772956u), TaggingUtilities.ReserveTag(19772957u), "GetTaxonomySuggestions");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IList<ProfilePropertySuggestions> result = ConvertToVersion((IList<ProfilePropertySuggestions>)(await TaxonomySuggestionsSource.GetTaxonomySuggestions(propertyName, startPhrase).ConfigureAwait(continueOnCapturedContext: false)), version);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19772958u), TaggingUtilities.ReserveTag(19772959u));
			throw;
		}
	}

	public async Task<IList<CalendarAvailability>> GetUserCalendarAvailabilityAsync(int version, string emailAddress, DateTimeOffset startTimeInUtc, DateTimeOffset endTimeInUtc)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19772960u), TaggingUtilities.ReserveTag(19772961u), TaggingUtilities.ReserveTag(19772962u), "GetUserCalendarAvailabilityAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			if (string.IsNullOrEmpty(emailAddress))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(19772963u), "UserEmailAddressEmpty");
				throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "User email address must be provided.");
			}
			IList<CalendarAvailability> userCalendarAvailabilityEvents = ConvertToVersion(await ExchangeDataProvider.GetUserCalendarAvailability(emailAddress, startTimeInUtc, endTimeInUtc).ConfigureAwait(continueOnCapturedContext: false), version);
			monitor.Success();
			return userCalendarAvailabilityEvents;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19772992u), TaggingUtilities.ReserveTag(19772993u));
			throw;
		}
	}

	public async Task<OutOfOfficeStatus> GetUserOutOfOfficeStatusAsync(int version, string emailAddress)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(19772994u), TaggingUtilities.ReserveTag(19772995u), TaggingUtilities.ReserveTag(19772996u), "GetUserOutOfOfficeStatusAsync");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			if (string.IsNullOrEmpty(emailAddress))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(19772997u), "UserEmailAddressEmpty");
				throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "User email address must be provided.");
			}
			OutOfOfficeStatus response = (await ExchangeDataProvider.GetUserOutOfOfficeStatus(emailAddress).ConfigureAwait(continueOnCapturedContext: false)).ToVersion(version);
			monitor.Success();
			return response;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(19772998u), TaggingUtilities.ReserveTag(19772999u));
			throw;
		}
	}

	public async Task<bool> AddToPersonMru(int version, PersonMru personMru)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402639u), TaggingUtilities.ReserveTag(8402640u), TaggingUtilities.ReserveTag(8402641u), "AddToPersonMru");
		if (personMru == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8402642u), "Valid person MRU object must be provided.");
			throw new ArgumentNullException("personMru", "Valid person MRU object must be provided.");
		}
		try
		{
			bool result = await api.AddToPersonMru(personMru.Name, personMru.Email);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402643u), TaggingUtilities.ReserveTag(8402644u));
			throw;
		}
	}

	public async Task<object> GetSharePointMruData(int version, string oneDrivepath)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304082u), TaggingUtilities.ReserveTag(9304083u), TaggingUtilities.ReserveTag(9304084u), "GetSharePointMruData");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			object result = await api.GetSharePointMruData(oneDrivepath);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304085u), TaggingUtilities.ReserveTag(9304086u));
			throw;
		}
	}

	public async Task<string> GetListDefaultViewId(int version, string oneDrivepath, string listUrl)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304087u), TaggingUtilities.ReserveTag(9304088u), TaggingUtilities.ReserveTag(9304089u), "GetListDefaultViewId");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string result = await api.GetListDefaultViewId(oneDrivepath, listUrl);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304090u), TaggingUtilities.ReserveTag(9304091u));
			throw;
		}
	}

	public async Task<object> GetListDataStream(int version, string oneDrivepath, string listUrl, string viewId, string folderUrl = null)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304092u), TaggingUtilities.ReserveTag(9304093u), TaggingUtilities.ReserveTag(9304094u), "GetListDataStream");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			object result = await api.GetListDataStream(oneDrivepath, listUrl, viewId, folderUrl);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304095u), TaggingUtilities.ReserveTag(9304096u));
			throw;
		}
	}

	public async Task<object> GetListDataStreamWithNextHref(int version, string oneDrivepath, string listUrl, string nextHref)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304097u), TaggingUtilities.ReserveTag(9304098u), TaggingUtilities.ReserveTag(9304099u), "GetListDataStreamWithNextHref");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			object result = await api.GetListDataStreamWithNextHref(oneDrivepath, listUrl, nextHref);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304128u), TaggingUtilities.ReserveTag(9304129u));
			throw;
		}
	}

	public async Task<bool> ModifyFavorites(int version, string documentUrl, bool addFavorite)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16848971u), TaggingUtilities.ReserveTag(16848972u), TaggingUtilities.ReserveTag(16848973u), "ModifyFavorites");
		if (string.IsNullOrEmpty(documentUrl))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(16848974u), "No URL has been provided.");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "No URL has been provided.");
		}
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				RequestSignal requestSignal = new RequestSignal
				{
					DocumentUrl = documentUrl,
					Type = (addFavorite ? RequestSignalType.Follow : RequestSignalType.UnFollow)
				};
				bool result = await api.SendSignals(new RequestSignal[1] { requestSignal }).ConfigureAwait(continueOnCapturedContext: false);
				monitor.Success();
				return result;
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16848975u), TaggingUtilities.ReserveTag(16848976u));
				throw;
			}
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("operation", addFavorite.ToString()));
		}
	}

	public async Task<bool> GetIsBlogEnabled(int version, string oneDriveUrl)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(18133785u), TaggingUtilities.ReserveTag(18133786u), TaggingUtilities.ReserveTag(18133787u), "GetIsBlogEnabled");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool isBlogEnabled = await api.GetIsBlogEnabled(oneDriveUrl).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return isBlogEnabled;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(18133788u), TaggingUtilities.ReserveTag(18133789u));
			throw;
		}
	}

	public async Task<bool> HandlePersonMruActions(int version, PersonMru personMru)
	{
		string method = string.Empty;
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304130u), TaggingUtilities.ReserveTag(9304131u), TaggingUtilities.ReserveTag(9304132u), "HandlePersonMruActions");
		if (personMru == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(9218132u), "Valid person MRU object must be provided.");
			throw new ArgumentNullException("personMru", "Valid person MRU object must be provided.");
		}
		try
		{
			bool result;
			if (requestMessage.Headers.TryGetValues("X-HTTP-Method-Override", out var httpMethodOverrideValues))
			{
				method = httpMethodOverrideValues.FirstOrDefault();
				if (string.Equals("DELETE", method, StringComparison.InvariantCultureIgnoreCase))
				{
					result = await api.RemoveFromPersonMru(personMru.Name, personMru.Email);
				}
				else
				{
					if (!string.Equals("ADD", method, StringComparison.InvariantCultureIgnoreCase))
					{
						throw new MiddleTierBadRequestException(DelveApiErrorCode.MruRequestUnsupportedHeader, "Unsupported header in the request made on the person MRU.");
					}
					result = await api.AddToPersonMru(personMru.Name, personMru.Email);
				}
			}
			else
			{
				result = await api.AddToPersonMru(personMru.Name, personMru.Email);
				method = "ADD";
			}
			monitor.Success();
			return result;
		}
		catch (MiddleTierBadRequestException ex)
		{
			DelveApiErrorCode errorCode = ex.ErrorCode;
			if (errorCode == DelveApiErrorCode.MruRequestUnsupportedHeader)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9218133u), "Unsupported header in the request made on the person MRU.");
				throw;
			}
			throw;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304133u), TaggingUtilities.ReserveTag(9304134u));
			throw;
		}
		finally
		{
			monitor.SetParameters(new KeyValuePair<string, string>("operation", method));
		}
	}

	public async Task<bool> SetDelveSettingsFlags(int version, int flags)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8402645u), TaggingUtilities.ReserveTag(8402646u), TaggingUtilities.ReserveTag(8402647u), "SetDelveSettingsFlags");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool result = await api.SetDelveSettingsFlags(flags);
			monitor.Success();
			return result;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8402648u), TaggingUtilities.ReserveTag(8402649u));
			throw;
		}
	}

	public async Task<HttpResponseMessage> GetPersonProfileImage(int version, string token, string userId, string size, bool disablePlaceholders)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8714446u), TaggingUtilities.ReserveTag(8714447u), TaggingUtilities.ReserveTag(8714448u), "GetPersonProfileImage");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			ProfileImageProvider profileImageProvider = new ProfileImageProvider(apiContext);
			HttpResponseMessage response = await profileImageProvider.GetPersonProfileImage(token, userId, size, disablePlaceholders).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8714449u), TaggingUtilities.ReserveTag(8714450u));
			throw;
		}
	}

	public async Task<HttpResponseMessage> SetPersonProfileImage(int version, byte[] image)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16848977u), TaggingUtilities.ReserveTag(16848978u), TaggingUtilities.ReserveTag(16848979u), "SetPersonProfileImage");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			ProfileImageProvider profileImageProvider = new ProfileImageProvider(apiContext);
			HttpResponseMessage response = await profileImageProvider.SetPersonProfileImage(image).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16848980u), TaggingUtilities.ReserveTag(16848981u));
			throw;
		}
	}

	public bool SetPersonProfileSettings(int version, ProfileSettings settings)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16787232u), TaggingUtilities.ReserveTag(16787233u), TaggingUtilities.ReserveTag(16787234u), "SetPersonProfileSettings");
		try
		{
			if (!api.SetPersonProfileSettings(settings))
			{
				delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16787235u), "Failed to set profile settings for person");
				throw new MiddleTierBadRequestException(DelveApiErrorCode.InternalApiError, "Failed to set profile settings for person");
			}
			delveApiExecutorReliabilityMonitor.Success();
			return true;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787264u), TaggingUtilities.ReserveTag(16787265u));
			throw;
		}
	}

	public async Task<ProfileSettings> GetPersonProfileSettings(int version, string userName)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16787266u), TaggingUtilities.ReserveTag(16787267u), TaggingUtilities.ReserveTag(16787268u), "GetPersonProfileSettings");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			ProfileSettings response = await api.GetPersonProfileSettings(userName).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787269u), TaggingUtilities.ReserveTag(16787270u));
			throw;
		}
	}

	public HttpResponseMessage GetPersonProfileBackgroundPhoto(int version, string userName)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16787271u), TaggingUtilities.ReserveTag(16787272u), TaggingUtilities.ReserveTag(16787273u), "GetPersonProfileBackgroundPhoto");
		try
		{
			byte[] personProfileBackgroundPhoto = api.GetPersonProfileBackgroundPhoto(userName);
			HttpResponseMessage httpResponseMessage;
			if (personProfileBackgroundPhoto == null)
			{
				delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16787274u), "No background image set");
				httpResponseMessage = new HttpResponseMessage(HttpStatusCode.NotFound);
			}
			else
			{
				httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
				httpResponseMessage.Content = new StreamContent(new MemoryStream(personProfileBackgroundPhoto));
				httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
				delveApiExecutorReliabilityMonitor.Success();
			}
			return httpResponseMessage;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787275u), TaggingUtilities.ReserveTag(16787276u));
			throw;
		}
	}

	public bool SetPersonProfileBackgroundPhoto(int version, byte[] photo)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16787277u), TaggingUtilities.ReserveTag(16787278u), TaggingUtilities.ReserveTag(16787279u), "SetPersonProfileBackgroundPhoto");
		try
		{
			if (!api.SetPersonProfileBackgroundPhoto(photo))
			{
				delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16787280u), "Failed to set image for person");
				throw new MiddleTierBadRequestException(DelveApiErrorCode.InternalApiError, "Failed to set image for person");
			}
			delveApiExecutorReliabilityMonitor.Success();
			return true;
		}
		catch (Exception e)
		{
			delveApiExecutorReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787281u), TaggingUtilities.ReserveTag(16787282u));
			throw;
		}
	}

	public async Task<bool> GetHasLegacyBlog(int version, string oneDriveUrl)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8754590u), TaggingUtilities.ReserveTag(8754591u), TaggingUtilities.ReserveTag(8754592u), "GetHasLegacyBlog");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			bool hasLegacyBlog = await api.GetHasLegacyBlog(oneDriveUrl).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return hasLegacyBlog;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8754593u), TaggingUtilities.ReserveTag(8754594u));
			throw;
		}
	}

	public async Task<object> GetDelveProfileData(int version, string userId, string expand)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(8754595u), TaggingUtilities.ReserveTag(8754624u), TaggingUtilities.ReserveTag(8754625u), "GetDelveProfileData");
		if (string.IsNullOrEmpty(expand))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8754626u), "Invalid Expand profile data parameter value. The value cannot be empty.");
			throw MiddleTierUtils.InvalidArgumentException(expand, "expand");
		}
		try
		{
			ProfileDataQueryOptions options = new ProfileDataQueryOptions(expand);
			object profileData = await api.GetDelveProfileData(userId, options).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return profileData;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8754627u), TaggingUtilities.ReserveTag(8754628u));
			throw;
		}
	}

	public async Task<List<ProfileCustomProperty>> GetDelveProfileCustomProperties(int version, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16848982u), TaggingUtilities.ReserveTag(16848983u), TaggingUtilities.ReserveTag(16848984u), "GetDelveProfileCustomProperties");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			List<ProfileCustomProperty> customProperties = (await api.GetDelveProfileCustomProperties(userId).ConfigureAwait(continueOnCapturedContext: false)).Select((ProfileCustomProperty t) => ConvertToVersion(t, version)).ToList();
			monitor.Success();
			return customProperties;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16848985u), TaggingUtilities.ReserveTag(16848986u));
			throw;
		}
	}

	public async Task<List<User>> GetDelveProfileManagers(int version, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9196038u), TaggingUtilities.ReserveTag(9196039u), TaggingUtilities.ReserveTag(9196040u), "GetDelveProfileManagers");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			List<User> profileData = await api.GetDelveProfileManagers(userId).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return profileData;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9196041u), TaggingUtilities.ReserveTag(9196042u));
			throw;
		}
	}

	public async Task<List<User>> GetDelveProfileDirects(int version, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9196043u), TaggingUtilities.ReserveTag(9196044u), TaggingUtilities.ReserveTag(9196045u), "GetDelveProfileDirects");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			List<User> profileData = await api.GetDelveProfileDirects(userId).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return profileData;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9196046u), TaggingUtilities.ReserveTag(9196047u));
			throw;
		}
	}

	public async Task<UserFullProperties> GetDelveProfilePrimary(int version, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9196048u), TaggingUtilities.ReserveTag(9196049u), TaggingUtilities.ReserveTag(9196050u), "GetDelveProfilePrimary");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			UserFullProperties profileData = await api.GetDelveProfilePrimary(userId).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return profileData;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9196051u), TaggingUtilities.ReserveTag(9196052u));
			throw;
		}
	}

	public async Task<User> GetDelveProfilePrimaryCore(int version, string userId)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9196053u), TaggingUtilities.ReserveTag(9196054u), TaggingUtilities.ReserveTag(9196055u), "GetDelveProfilePrimaryCore");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			User profileData = await api.GetDelveProfilePrimaryCore(userId).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return profileData;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9196056u), TaggingUtilities.ReserveTag(9196057u));
			throw;
		}
	}

	public async Task<HttpResponseMessage> GetWeveRawThroughProxy(int version, string queryParameters, bool useDev)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16795674u), TaggingUtilities.ReserveTag(16795675u), TaggingUtilities.ReserveTag(16795676u), "GetWeveRawThroughProxy");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			HttpResponseMessage response = await api.GetWeveRawThroughProxy(queryParameters, useDev).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException { ExpectedError: not false })
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(16795677u), ex.Message);
			}
			else
			{
				monitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(16795678u), TaggingUtilities.ReserveTag(16795679u));
			}
			throw;
		}
	}

	public async Task<HttpResponseMessage> PostWeveRawThroughProxy(int version, string queryParameters, bool useDev)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(16795680u), TaggingUtilities.ReserveTag(16795681u), TaggingUtilities.ReserveTag(16795682u), "PostWeveRawThroughProxy");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			HttpResponseMessage response = await api.PostWeveRawThroughProxy(queryParameters, useDev).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException { ExpectedError: not false })
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(16795683u), ex.Message);
			}
			else
			{
				monitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(16795712u), TaggingUtilities.ReserveTag(16795713u));
			}
			throw;
		}
	}

	public async Task<HttpResponseMessage> GetMyAnalyticsThroughProxy(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(20730458u), TaggingUtilities.ReserveTag(20730459u), TaggingUtilities.ReserveTag(20730460u), "GetMyAnalyticsThroughProxy");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			HttpResponseMessage response = await MyAnalyticsDataProvider.GetProxy().ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException { ExpectedError: not false })
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(20730461u), ex.Message);
			}
			else
			{
				monitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(20730462u), TaggingUtilities.ReserveTag(20730463u));
			}
			throw;
		}
	}

	public async Task<HttpResponseMessage> PostMyAnalyticsThroughProxy(int version)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(20730464u), TaggingUtilities.ReserveTag(20730465u), TaggingUtilities.ReserveTag(20730466u), "PostMyAnalyticsThroughProxy");
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			HttpResponseMessage response = await MyAnalyticsDataProvider.PostProxy().ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException { ExpectedError: not false })
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(20730467u), ex.Message);
			}
			else
			{
				monitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(20730496u), TaggingUtilities.ReserveTag(20730497u));
			}
			throw;
		}
	}

	public string GetLokiToken(int version)
	{
		using DelveApiExecutorReliabilityMonitor delveApiExecutorReliabilityMonitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(18478174u), TaggingUtilities.ReserveTag(18478175u), TaggingUtilities.ReserveTag(18478176u), "GetLokiToken");
		try
		{
			string token = new LokiTokenBuilder(apiContext).GetToken();
			delveApiExecutorReliabilityMonitor.Success();
			return token;
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException { ExpectedError: not false })
			{
				delveApiExecutorReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18478177u), ex.Message);
			}
			else
			{
				delveApiExecutorReliabilityMonitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(18478178u), TaggingUtilities.ReserveTag(18478179u));
			}
			throw;
		}
	}

	private async Task<object> GetPersonActivityTags(int version, string userId, string topString, string clientTypeScenario)
	{
		using DelveApiExecutorReliabilityMonitor monitor = new DelveApiExecutorReliabilityMonitor(apiContext, version, TaggingUtilities.ReserveTag(9304140u), TaggingUtilities.ReserveTag(9304141u), TaggingUtilities.ReserveTag(9304142u), "GetPersonActivityTags");
		try
		{
			int top = ParseValueString(topString, 5, "top");
			apiContext.ClientTypeScenario = clientTypeScenario;
			new List<ActivityTag>();
			ActivityTag[] convertedResults = (clientTypeScenario switch
			{
				"ActivityTagsFollowed" => await api.GetFollowedActivityTags(top).ConfigureAwait(continueOnCapturedContext: false), 
				"ActivityTagsWorkingOn" => await api.GetWorkingOnActivityTags(top, userId).ConfigureAwait(continueOnCapturedContext: false), 
				_ => throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.GetPersonActivityTagsFailed, "clientType Scenario isn't supported"), 
			}).Select((ActivityTag t) => ConvertToVersion(t, version)).ToArray();
			monitor.Success();
			return convertedResults;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(9304143u), TaggingUtilities.ReserveTag(9304144u));
			throw;
		}
	}

	private static void ParseTopAndSkipFromExpandProperty(string[] navigationPropertyString, out int top, out int skip, int defaultTopValue)
	{
		try
		{
			top = ((navigationPropertyString.Length > 1) ? int.Parse(navigationPropertyString[1]) : defaultTopValue);
		}
		catch (FormatException ex)
		{
			throw MiddleTierUtils.InvalidArgumentException(navigationPropertyString[1], "expand", ex.Message);
		}
		try
		{
			skip = ((navigationPropertyString.Length > 2) ? int.Parse(navigationPropertyString[2]) : 0);
		}
		catch (FormatException ex2)
		{
			throw MiddleTierUtils.InvalidArgumentException(navigationPropertyString[1], "expand", ex2.Message);
		}
	}

	private static void ParseContentItemsExpandProperty(string expand, MiddleTierQueryOptions options)
	{
		ParseExpandProperty(expand, delegate(NavigationProperty navigationProperty, string[] navigationPropertyString)
		{
			switch (navigationProperty)
			{
			case NavigationProperty.UserBoardItemTidbit:
				options.AddNavigationProperty(NavigationProperty.UserBoardItemTidbit);
				options.AddNavigationProperty(NavigationProperty.UserBoardItemTidbitUser);
				break;
			case NavigationProperty.UserBoardItemTags:
			{
				ParseTopAndSkipFromExpandProperty(navigationPropertyString, out var top, out var skip, 10);
				options.AddNavigationProperty(navigationProperty, top, skip);
				break;
			}
			}
		});
	}

	private static void ParseExpandProperty(string expand, Action<NavigationProperty, string[]> propertyHandler)
	{
		if (expand == null)
		{
			return;
		}
		List<string> list = (from x in expand.Split(',')
			select x.Trim() into x
			select x.ToLowerInvariant()).ToList();
		foreach (string item in list)
		{
			string[] array = item.Split(':');
			if (array.Any())
			{
				string text = array[0];
				NavigationProperty navigationPropertyFromString = GetNavigationPropertyFromString(text);
				if (navigationPropertyFromString == NavigationProperty.None)
				{
					string message = string.Format(CultureInfo.InvariantCulture, "Invalid property '{0}' found in expand parameter.", new object[1] { text });
					throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidExpandValue, message);
				}
				propertyHandler(navigationPropertyFromString, array);
			}
		}
	}

	private static NavigationProperty GetNavigationPropertyFromString(string expandProperty)
	{
		expandProperty = expandProperty.ToLowerInvariant();
		return expandProperty switch
		{
			"peers" => NavigationProperty.UserPeers, 
			"directs" => NavigationProperty.UserDirects, 
			"managers" => NavigationProperty.UserManagers, 
			"workingwith" => NavigationProperty.UserWorkingWith, 
			"commoncolleagues" => NavigationProperty.UserCommonColleagues, 
			"relatedpeople" => NavigationProperty.UserRelatedPeople, 
			"tidbit" => NavigationProperty.UserBoardItemTidbit, 
			"tags" => NavigationProperty.UserBoardItemTags, 
			"recentactivity" => NavigationProperty.UserPeopleRecentActivity, 
			_ => NavigationProperty.None, 
		};
	}

	private User SafeReturnResult(User user)
	{
		if (user == null)
		{
			throw HttpObjectNullException();
		}
		return user;
	}

	private Exception HttpObjectNullException()
	{
		return HttpException(HttpStatusCode.NotFound, "Object is null");
	}

	private Exception HttpException(HttpStatusCode statusCode, string message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		HttpError val = new HttpError(message);
		HttpResponseMessage httpResponseMessage = HttpRequestMessageExtensions.CreateErrorResponse(requestMessage, statusCode, val);
		throw new HttpResponseException(httpResponseMessage);
	}

	private static int ParseValueString(string valueString, int defaultValue, string parameterName)
	{
		if (string.IsNullOrEmpty(valueString))
		{
			return defaultValue;
		}
		try
		{
			return int.Parse(valueString);
		}
		catch (FormatException ex)
		{
			throw MiddleTierUtils.InvalidArgumentException(valueString, parameterName, ex.Message);
		}
	}

	private static bool ParseBooleanString(string valueString, bool defaultValue, string parameterName)
	{
		if (string.IsNullOrEmpty(valueString))
		{
			return defaultValue;
		}
		try
		{
			return bool.Parse(valueString);
		}
		catch (FormatException ex)
		{
			throw MiddleTierUtils.InvalidArgumentException(valueString, parameterName, ex.Message);
		}
	}

	private static T ConvertToVersion<T>(T value, int version) where T : IVersionable<T>
	{
		if (version < 1)
		{
			return value.ToVersion(version);
		}
		return value;
	}

	private static IList<T> ConvertToVersion<T>(IList<T> value, int version) where T : IVersionable<T>
	{
		if (version < 1)
		{
			return value.Select((T x) => x.ToVersion(version)).ToList();
		}
		return value;
	}

	private Task<bool> SendSignal(RequestSignalType requestSignalType, RequestSignal requestSignal = null)
	{
		if (requestSignalType == RequestSignalType.FeedConsumed)
		{
			requestSignal = new RequestSignal();
		}
		requestSignal.Type = requestSignalType;
		return api.SendSignals(new RequestSignal[1] { requestSignal });
	}

	private static List<string> ParseAndValidateQueryValues(string values, string parameterName)
	{
		List<string> list = new List<string>();
		try
		{
			if (!string.IsNullOrEmpty(values))
			{
				string[] array = MiddleTierUtils.ConvertQueryStringParameterToArray(values);
				if (array != null)
				{
					list = array.ToList();
				}
			}
		}
		catch (FormatException)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, $"Formatting problem with parameter {parameterName}.");
		}
		if (list.Count == 0)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, $"Request contains invalid {parameterName} values.");
		}
		return list;
	}

	private static IList<ContentItemType> ParseExcludedItemTypesString(string excludedItemTypesString)
	{
		IList<ContentItemType> list = new List<ContentItemType>();
		if (string.IsNullOrWhiteSpace(excludedItemTypesString))
		{
			return list;
		}
		string[] array = excludedItemTypesString.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				ContentItemType item = (ContentItemType)Enum.Parse(typeof(ContentItemType), text, ignoreCase: true);
				list.Add(item);
			}
			catch (Exception)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "Formatting problem with excludeTypes parameter: {0}", text);
			}
		}
		return list;
	}

	private static IList<ContentItemType> ParseItemTypesFilterString(string itemTypes)
	{
		if (string.IsNullOrWhiteSpace(itemTypes))
		{
			return new List<ContentItemType>(0);
		}
		string[] array = itemTypes.Split(',');
		IList<ContentItemType> list = new List<ContentItemType>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				ContentItemType item = (ContentItemType)Enum.Parse(typeof(ContentItemType), text, ignoreCase: true);
				list.Add(item);
			}
			catch (Exception)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "Formatting problem with item type filter parameter: {0}", text);
			}
		}
		return list;
	}

	private static string GetDelveApiBuildNumber()
	{
		string result = "0.0.0.0";
		try
		{
			result = Assembly.GetExecutingAssembly().GetName().Version.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9304145u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Can't get build number: {0}.", ex);
		}
		return result;
	}

	private void CheckEmailParamsAndThrow(int top, int skip, string emailAddress)
	{
		if (top < 1 || top > 200)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterNullOrEmpty, "top parameter is invalid.");
		}
		if (skip < 0 || skip > 1000)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterNullOrEmpty, "skip parameter is invalid.");
		}
		if (string.IsNullOrEmpty(emailAddress))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterNullOrEmpty, "emailAddress is null or empty.");
		}
	}
}
