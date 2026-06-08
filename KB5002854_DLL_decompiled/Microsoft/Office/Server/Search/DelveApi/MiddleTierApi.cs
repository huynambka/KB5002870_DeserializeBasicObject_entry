using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Log;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.ProfileSettings;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Weve;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Yammer;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Log;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class MiddleTierApi
{
	private enum TidbitMode
	{
		FromModifiedTidbit,
		FromModifiedTrendingAndViewedTidbit,
		FromLastModifier,
		FromModifiedEdgeWithUserFallback,
		FromModifiedEdge
	}

	private static readonly EdgeType[] EdgesBetweenNonUserNodes = new EdgeType[1] { EdgeType.TaggedWith };

	private static readonly EdgeType[] TidbitEdgeTypes = new EdgeType[3]
	{
		EdgeType.ModifiedTidbit,
		EdgeType.TrendingInTenant,
		EdgeType.ViewedTidbit
	};

	private readonly IDataAccessFactory dataAccessFactory;

	private readonly IDelveApiContext apiContext;

	private IUserProfileApplication userProfileApp;

	private IAvailabilityCheckDataSource delveAvailabilityDataSource;

	private FeatureAvailabilityProvider featureAvailabilityProvider;

	private SharePointSearchDataSource sharePointSearchDataSource;

	private FilePickerDataSource filepickerDataSource;

	private YammerDataSource yammerDataSource;

	private ILogProcessor logProcessor;

	private IActivityTagSuggestionsDataSource activityTagSuggestionsDataSource;

	private SharePointProfileProvider sharePointProfileProvider;

	private AzureAdGraphProvider azureAdGraphProvider;

	private IProfileSettingsProvider profileSettingsProvider;

	private IWeveDataProvider weveDataProvider;

	private IVersionedDataStorageManager versionedDataStorageManager;

	private OfficeGraphDataProvider officeGraphDataProvider;

	private IVersionedDataStorageManager VersionedDataStorageManager => versionedDataStorageManager ?? (versionedDataStorageManager = dataAccessFactory.CreateVersionedDataStorageManager());

	private SharePointSearchDataSource SharePointSearchDataSource => sharePointSearchDataSource ?? (sharePointSearchDataSource = new SharePointSearchDataSource(apiContext));

	private FilePickerDataSource FilePickerDataSource => filepickerDataSource ?? (filepickerDataSource = new FilePickerDataSource(apiContext));

	private IAvailabilityCheckDataSource DelveAvailabilityDataSource => delveAvailabilityDataSource ?? (delveAvailabilityDataSource = dataAccessFactory.CreateAvailabilityCheckDataSource());

	private FeatureAvailabilityProvider FeatureAvailabilityProvider => featureAvailabilityProvider ?? (featureAvailabilityProvider = new FeatureAvailabilityProvider(apiContext));

	private YammerDataSource YammerDataSource => yammerDataSource ?? (yammerDataSource = new YammerDataSource(apiContext));

	private ILogProcessor LogProcessor => logProcessor ?? (logProcessor = dataAccessFactory.CreateLogProcessor());

	private IActivityTagSuggestionsDataSource ActivityTagSuggestionsDataSource => activityTagSuggestionsDataSource ?? (activityTagSuggestionsDataSource = dataAccessFactory.CreateActivityTagSuggestionsDataSource());

	private IExchangeDataProvider ExchangeDataProvider => dataAccessFactory.CreateExchangeDataProvider();

	private AnalyticsSignals AnalyticsSignals => new AnalyticsSignals(apiContext);

	private OfficeGraphDataProvider OfficeGraphDataProvider => officeGraphDataProvider ?? (officeGraphDataProvider = dataAccessFactory.CreateOfficeGraphDataProvider());

	private IDocumentPreviewDataSource DocumentPreviewDataSource => dataAccessFactory.CreateDocumentPreviewDataSource();

	private IUserProfileApplication UserProfileApp => userProfileApp ?? (userProfileApp = dataAccessFactory.CreateUserProfileApplication());

	private SharePointProfileProvider SharePointProfileProvider => sharePointProfileProvider ?? (sharePointProfileProvider = new SharePointProfileProvider(dataAccessFactory.CreateSharePointHttpClient(), apiContext));

	private AzureAdGraphProvider AzureAdGraphProvider => azureAdGraphProvider ?? (azureAdGraphProvider = dataAccessFactory.CreateAzureAdGraphProvider());

	private IWeveDataProvider WeveDataProvider => weveDataProvider ?? (weveDataProvider = dataAccessFactory.CreateWeveDataProvider());

	private IProfileSettingsProvider ProfileSettingsProvider => profileSettingsProvider ?? (profileSettingsProvider = dataAccessFactory.CreateProfileSettingsProvider());

	public MiddleTierApi(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
		dataAccessFactory = apiContext.DataAccessFactory;
	}

	private IPraiseDataSource CreatePraiseDataSource()
	{
		return dataAccessFactory.CreatePraiseDataSource();
	}

	public async Task<List<Board>> GetFeeds(string actorId, BoardQueryOptions boardOptions)
	{
		ulong parsedActorId = 0uL;
		if (actorId.ToLower() != "me" && !apiContext.OlsModifiedBoardOverride && !ulong.TryParse(actorId, NumberStyles.None, CultureInfo.InvariantCulture, out parsedActorId))
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(actorId, "userId");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidActorIdFormat, message);
		}
		MiddleTierQueryOptions queryOptions = boardOptions.QueryOptions;
		int skip = queryOptions.Skip;
		int top = queryOptions.Top;
		string queryFilter = queryOptions.QueryFilter;
		IList<ContentItemType> excludedItemTypes = queryOptions.ExcludedItemTypes;
		List<Board> feeds = new List<Board>();
		string[] knownFeeds = DelveConstants.KnownFeeds;
		IList<string> feedNames;
		if (string.IsNullOrEmpty(boardOptions.BoardName))
		{
			if (!queryOptions.HasNavigationProperty(NavigationProperty.UserBoardItems))
			{
				return knownFeeds.Select((string x) => new Board
				{
					Name = x
				}).Skip(skip).Take(top)
					.ToList();
			}
			feedNames = knownFeeds;
		}
		else
		{
			feedNames = ValidateAndFilterFeedNames(boardOptions.BoardName, knownFeeds, DelveConstants.InternalFeeds);
		}
		if (queryOptions.TryGetNavigationProperty(NavigationProperty.UserBoardItems, out var boardItemsNavigationOptions))
		{
			skip = boardItemsNavigationOptions.Skip;
			top = boardItemsNavigationOptions.Top;
		}
		ValidateParameterLessThanMax(top, 100, "limit");
		User user = null;
		foreach (string feedName in feedNames)
		{
			IList<ContentItem> contentItems = null;
			string[] selectProperties = queryOptions.SelectProperties;
			string feedNameOverride = null;
			TidbitMode tidbitMode = TidbitMode.FromModifiedTidbit;
			switch (feedName)
			{
			case "infeed":
			{
				bool useFallbackQuery = false;
				try
				{
					contentItems = await GetMyFeed(skip, top, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (MiddleTierMeNotInIndexException)
				{
					ULS.SendTraceTag(7201038u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "User not in index, falling back to trending in tenant query");
					useFallbackQuery = true;
				}
				if (useFallbackQuery)
				{
					contentItems = await GetTrendingInTenant(skip, top, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
					feedNameOverride = "trendingintenant";
				}
				break;
			}
			case "shared":
				contentItems = await GetShared(skip, top, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "modified":
				if (apiContext.OlsModifiedBoardOverride && actorId.ToLower() == "me")
				{
					contentItems = await GetModifiedOls(actorId, skip, top, selectProperties).ConfigureAwait(continueOnCapturedContext: false);
					break;
				}
				user = await SharePointSearchDataSource.GetPersonById(parsedActorId).ConfigureAwait(continueOnCapturedContext: false);
				contentItems = GetModifiedSpo(user, skip, top, selectProperties, excludedItemTypes);
				tidbitMode = ((parsedActorId == 0) ? TidbitMode.FromLastModifier : TidbitMode.FromModifiedEdgeWithUserFallback);
				break;
			case "trending":
				contentItems = await GetTrending(parsedActorId, skip, top, selectProperties, excludedItemTypes, boardOptions.LoggedInUserEmails).ConfigureAwait(continueOnCapturedContext: false);
				tidbitMode = TidbitMode.FromLastModifier;
				break;
			case "activitytags":
				contentItems = await GetDocumentsForActivityTags(boardOptions.ActivityTagIds, queryFilter, skip, top, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "attachments":
				contentItems = await GetAttachmentsFeed(parsedActorId, skip, top, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "federatedfeed":
				contentItems = await GetFederatedFeed(skip, 130, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "favorites":
				contentItems = await GetFavoriteDocuments(skip, top, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
				break;
			case "modifiedblogs":
				user = await SharePointSearchDataSource.GetPersonById(parsedActorId).ConfigureAwait(continueOnCapturedContext: false);
				contentItems = await GetModifiedBlogsSpoAsync(user, skip, top, selectProperties).ConfigureAwait(continueOnCapturedContext: false);
				tidbitMode = ((parsedActorId == 0) ? TidbitMode.FromLastModifier : TidbitMode.FromModifiedEdgeWithUserFallback);
				break;
			}
			if (contentItems != null)
			{
				if (!apiContext.OlsModifiedBoardOverride || feedName != "modified" || feedName != "modifiedblogs")
				{
					await AddExtraPropertiesToContentItems(queryOptions, contentItems, user, tidbitMode).ConfigureAwait(continueOnCapturedContext: false);
				}
				feeds.Add(new Board
				{
					Name = (feedNameOverride ?? feedName),
					Items = contentItems
				});
			}
		}
		return feeds;
	}

	private Task AddExtraPropertiesToContentItems(MiddleTierQueryOptions queryOptions, IList<ContentItem> contentItems, User user, TidbitMode tidbitMode)
	{
		IList<Task> list = new List<Task>();
		if (queryOptions.HasNavigationProperty(NavigationProperty.UserBoardItemTags))
		{
			int top = queryOptions.GetNavigationProperty(NavigationProperty.UserBoardItemTags).Top;
			list.Add(AddTagsToContentItems(contentItems, top));
		}
		if (queryOptions.HasNavigationProperty(NavigationProperty.UserBoardItemTidbit))
		{
			list.Add(AddTidbitsToContentItems(user, contentItems, tidbitMode));
		}
		if (!list.Any())
		{
			return Task.FromResult(0);
		}
		return Task.WhenAll(list.ToArray());
	}

	private static IList<string> ValidateAndFilterFeedNames(string boardName, string[] knownFeeds, string[] internalFeeds)
	{
		IEnumerable<string> inputFeeds = (from x in boardName.Split(',').Distinct()
			select x.ToLower()).ToList();
		IEnumerable<string> knownFeedsLowerCase = knownFeeds.Select((string x) => x.ToLower()).ToList();
		IEnumerable<string> internalFeedsLowerCase = internalFeeds.Select((string x) => x.ToLower()).ToList();
		IEnumerable<string> enumerable = inputFeeds.Where((string x) => !knownFeedsLowerCase.Contains(x) && !internalFeedsLowerCase.Contains(x)).ToList();
		if (enumerable.Any())
		{
			string text = string.Join(", ", enumerable);
			string message = string.Format(CultureInfo.InvariantCulture, "Unknown feed(s) specified: {0}", new object[1] { text });
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidBoardName, message);
		}
		return knownFeeds.Where((string x) => inputFeeds.Contains(x.ToLower())).Concat(internalFeeds.Where((string x) => inputFeeds.Contains(x.ToLower()))).ToList();
	}

	private async Task AddTagsToContentItems(IList<ContentItem> contentItems, int maxTagsPerItem)
	{
		IList<ulong> docids = contentItems.Select((ContentItem x) => x.DocId).ToList();
		IDictionary<ulong, IList<string>> tagsMap = await SharePointSearchDataSource.GetTagsForItems(docids).ConfigureAwait(continueOnCapturedContext: false);
		if (tagsMap == null)
		{
			return;
		}
		foreach (ContentItem contentItem in contentItems)
		{
			contentItem.Tags = (tagsMap.TryGetValue(contentItem.DocId, out var value) ? value.Take(maxTagsPerItem).ToList() : new List<string>());
		}
	}

	private async Task AddTidbitsToContentItems(User user, IList<ContentItem> contentItems, TidbitMode tidbitMode)
	{
		List<ulong> actorIds = new List<ulong>();
		IList<ContentItem> unresolvedContentItems = new List<ContentItem>();
		List<ActivityData> activityDataList = (from x in contentItems.GetNonNullElements()
			select x.InternalActivityData).ToList();
		IList<User> resolvedPeople;
		if (tidbitMode != TidbitMode.FromLastModifier)
		{
			foreach (ActivityData item in activityDataList)
			{
				IList<ActivityDataEdge> edges = item.Edges;
				if (edges == null)
				{
					continue;
				}
				if (tidbitMode == TidbitMode.FromModifiedEdgeWithUserFallback || tidbitMode == TidbitMode.FromModifiedEdge)
				{
					actorIds.AddRange(from x in edges
						where x.ActorId != 0 && x.Action == EdgeType.Modified
						select x.ActorId);
				}
				else
				{
					actorIds.AddRange(from x in edges
						where x.OtherActorId != 0 && !EdgesBetweenNonUserNodes.Contains(x.Action)
						select x.OtherActorId);
				}
			}
			IList<ulong> distinctActorIds = actorIds.Distinct().ToList();
			resolvedPeople = await SharePointSearchDataSource.GetPeopleById(distinctActorIds, distinctActorIds.Count).ConfigureAwait(continueOnCapturedContext: false);
			Dictionary<ulong, User> peopleById = new Dictionary<ulong, User>(resolvedPeople.Count);
			foreach (User item2 in resolvedPeople)
			{
				peopleById[item2.ActorId] = item2;
			}
			foreach (ContentItem contentItem in contentItems)
			{
				if (contentItem.ItemSource != ContentItemSource.Exchange)
				{
					Activity activity = ActivityFromTidbitEdges(contentItem.InternalActivityData, peopleById, tidbitMode);
					if (activity != null)
					{
						contentItem.Tidbit = activity;
						continue;
					}
				}
				unresolvedContentItems.Add(contentItem);
			}
		}
		else
		{
			unresolvedContentItems = contentItems;
			resolvedPeople = new User[0];
		}
		if (!unresolvedContentItems.Any() || tidbitMode == TidbitMode.FromModifiedEdge)
		{
			return;
		}
		List<User> allResolvedPeople = null;
		if (tidbitMode != TidbitMode.FromModifiedEdgeWithUserFallback)
		{
			IList<string> emails = new List<string>();
			foreach (ContentItem item3 in unresolvedContentItems)
			{
				ActivityData internalActivityData = item3.InternalActivityData;
				if (!string.IsNullOrEmpty(internalActivityData.AuthorEmail))
				{
					emails.Add(internalActivityData.AuthorEmail);
				}
				if (!string.IsNullOrEmpty(internalActivityData.EditorEmail))
				{
					emails.Add(internalActivityData.EditorEmail);
				}
			}
			bool hasAttachments = contentItems.Any((ContentItem x) => x.ItemSource == ContentItemSource.Exchange);
			IList<string> distinctEmails = (from x in emails.Distinct()
				where resolvedPeople.All((User y) => y.Email != x)
				select x).ToList();
			IList<User> peopleFromFromEmail = await SharePointSearchDataSource.GetPeopleByEmail(distinctEmails, distinctEmails.Count, hasAttachments).ConfigureAwait(continueOnCapturedContext: false);
			allResolvedPeople = new List<User>(resolvedPeople);
			allResolvedPeople.AddRange(peopleFromFromEmail);
		}
		foreach (ContentItem item4 in unresolvedContentItems)
		{
			bool isAttachment = item4.ItemSource == ContentItemSource.Exchange;
			Activity activity2 = ActivityFromProperties(user, item4.InternalActivityData, allResolvedPeople, isAttachment, tidbitMode);
			if (activity2 != null)
			{
				item4.Tidbit = activity2;
				continue;
			}
			item4.Tidbit = new Activity
			{
				Type = ActivityType.none
			};
		}
	}

	public async Task<IList<User>> GetPeople(string userId, bool getUserProperties, MiddleTierQueryOptions options, bool resolveExtraEmails = false, bool fetchFromAad = false)
	{
		int limit = options.Top;
		ValidateParameterLessThanMax(limit, 100, "limit");
		if (string.IsNullOrEmpty(userId))
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(string.Empty, "userId");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidActorIdFormat, message);
		}
		Guid aadObjectId = Guid.Empty;
		User user = null;
		AadGraphUser aadUser = null;
		ulong parsedActorId = 0uL;
		bool userIdIsEmail = MiddleTierUtils.IsEmail(userId);
		bool userIdIsAadObjectId = !userIdIsEmail && Guid.TryParse(userId, out aadObjectId);
		bool fetchManagerChain = options.HasNavigationProperty(NavigationProperty.UserManagers);
		bool fetchPeers = options.HasNavigationProperty(NavigationProperty.UserPeers);
		bool fetchDirects = options.HasNavigationProperty(NavigationProperty.UserDirects);
		bool fetchWorkingWith = options.HasNavigationProperty(NavigationProperty.UserWorkingWith);
		bool fetchCommonColleagues = options.HasNavigationProperty(NavigationProperty.UserCommonColleagues);
		bool fetchRelatedPeople = options.HasNavigationProperty(NavigationProperty.UserRelatedPeople) && !apiContext.OlsRelatedPeopleOverride;
		if (!userIdIsEmail && !userIdIsAadObjectId && userId.ToLower() != "me" && !ulong.TryParse(userId, NumberStyles.None, CultureInfo.InvariantCulture, out parsedActorId))
		{
			string message2 = MiddleTierUtils.CreateValueNotValidForParameterString(userId, "userId");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidActorIdFormat, message2);
		}
		if (fetchFromAad && (userIdIsEmail || userIdIsAadObjectId))
		{
			if (fetchCommonColleagues || fetchWorkingWith || fetchRelatedPeople)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.UnsupportedExpandValue, "Unsupported property 'CommonColleagues', 'WorkingWith' or 'RelatedPeople' found in expand parameter.");
			}
			return await GetBasicProfileFromAad(aadObjectId, userIdIsEmail ? userId : string.Empty, fetchManagerChain, fetchDirects, fetchPeers).ConfigureAwait(continueOnCapturedContext: false);
		}
		bool fetchFromUpa = userIdIsEmail && (fetchManagerChain || fetchDirects || fetchPeers);
		if (fetchFromUpa)
		{
			if (resolveExtraEmails)
			{
				aadUser = AzureAdGraphProvider.GetUserProfileByAnyEmailAsync(userId).Result;
				if (aadUser != null && !string.IsNullOrEmpty(aadUser.Mail))
				{
					userId = aadUser.Mail;
				}
			}
			user = ((!fetchManagerChain && !fetchPeers) ? new User
			{
				Directs = await UserProfileApp.GetUsersDirects(userId)
			} : (await UserProfileApp.GetUserAndOrganization(userId, fetchManagerChain, fetchDirects, fetchPeers).ConfigureAwait(continueOnCapturedContext: false)));
			ThrowUserNotFoundIfPersonIsNull(user);
			if (aadUser != null)
			{
				user.AadObjectId = aadUser.ObjectId;
				user.PreferredLanguage = aadUser.PreferredLanguage;
				ExtendUserWithExtraEmailsFromAadUser(user, aadUser);
			}
		}
		int directsLimit;
		int peersLimit;
		int workingWithLimit;
		int bothWorkWithLimit;
		int relatedPeopleLimit;
		int managersSkip;
		int directsSkip;
		int peersSkip;
		int workingWithSkip;
		int bothWorkWithSkip;
		int relatedPeopleSkip;
		SharePointPersonProperties properties;
		int managersLimit = ParseUserNavigationProperties(getUserProperties, options, parsedActorId, out directsLimit, out peersLimit, out workingWithLimit, out bothWorkWithLimit, out relatedPeopleLimit, out managersSkip, out directsSkip, out peersSkip, out workingWithSkip, out bothWorkWithSkip, out relatedPeopleSkip, out properties);
		if (user == null || fetchWorkingWith || fetchCommonColleagues || fetchRelatedPeople)
		{
			int orgQueryLimit = managersLimit + managersSkip + directsLimit + directsSkip + peersLimit + peersSkip + workingWithLimit + workingWithSkip + bothWorkWithLimit + relatedPeopleLimit + relatedPeopleSkip;
			User userFromSearch;
			if (userIdIsAadObjectId)
			{
				userFromSearch = await SharePointSearchDataSource.GetPersonByAadObjectId(aadObjectId, properties, orgQueryLimit).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (userIdIsEmail)
			{
				userFromSearch = await GetUserByEmail(userId, limit, resolveExtraEmails).ConfigureAwait(continueOnCapturedContext: false);
				ThrowUserNotFoundIfPersonIsNull(userFromSearch);
				if (fetchWorkingWith || fetchCommonColleagues || fetchRelatedPeople)
				{
					parsedActorId = userFromSearch.ActorId;
					userFromSearch = await SharePointSearchDataSource.GetPersonById(parsedActorId, properties, orgQueryLimit).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else
			{
				userFromSearch = await SharePointSearchDataSource.GetPersonById(parsedActorId, properties, orgQueryLimit).ConfigureAwait(continueOnCapturedContext: false);
			}
			ThrowUserNotFoundIfPersonIsNull(userFromSearch);
			if (user != null && fetchFromUpa)
			{
				userFromSearch.Managers = SkipAndReduceToLimit(user.Managers, managersSkip, managersLimit);
				userFromSearch.Directs = SkipAndReduceToLimit(user.Directs, directsSkip, directsLimit);
				userFromSearch.Peers = SkipAndReduceToLimit(user.Peers, peersSkip, peersLimit);
			}
			else
			{
				userFromSearch.Managers = SkipAndReduceToLimit(userFromSearch.Managers, managersSkip, managersLimit);
				userFromSearch.Directs = SkipAndReduceToLimit(userFromSearch.Directs, directsSkip, directsLimit);
				userFromSearch.Peers = SkipAndReduceToLimit(userFromSearch.Peers, peersSkip, peersLimit);
			}
			userFromSearch.WorkingWith = SkipAndReduceToLimit(userFromSearch.WorkingWith, workingWithSkip, workingWithLimit);
			userFromSearch.CommonColleagues = SkipAndReduceToLimit(userFromSearch.CommonColleagues, bothWorkWithSkip, bothWorkWithLimit);
			userFromSearch.RelatedPeople = SkipAndReduceToLimit(userFromSearch.RelatedPeople, relatedPeopleSkip, relatedPeopleLimit);
			user = userFromSearch;
		}
		else
		{
			user.Managers = SkipAndReduceToLimit(user.Managers, managersSkip, managersLimit);
			user.Directs = SkipAndReduceToLimit(user.Directs, directsSkip, directsLimit);
			user.Peers = SkipAndReduceToLimit(user.Peers, peersSkip, peersLimit);
		}
		if (options.HasNavigationProperty(NavigationProperty.UserRelatedPeople) && apiContext.OlsRelatedPeopleOverride)
		{
			IList<User> relatedPeople = ExchangeDataProvider.GetRelatedPeople();
			user.RelatedPeople = SkipAndReduceToLimit(relatedPeople, relatedPeopleSkip, relatedPeopleLimit);
		}
		return new User[1] { user };
	}

	private async Task<IList<User>> GetBasicProfileFromAad(Guid userAadObjectId, string userEmail, bool fetchManagerChain, bool fetchDirects, bool fetchPeers)
	{
		AadGraphUser aadGraphUser = ((userAadObjectId != Guid.Empty) ? (await AzureAdGraphProvider.GetUserProfileByAadObjectIdAsync(userAadObjectId).ConfigureAwait(continueOnCapturedContext: false)) : (await AzureAdGraphProvider.GetUserProfileByAnyEmailAsync(userEmail).ConfigureAwait(continueOnCapturedContext: false)));
		AadGraphUser aadUser = aadGraphUser;
		User user = new User(aadUser);
		if (fetchManagerChain || fetchPeers)
		{
			User user2 = new User(await AzureAdGraphProvider.GetUsersManagerAsync(user.AadObjectId).ConfigureAwait(continueOnCapturedContext: false));
			User immediateManager = user2;
			if (fetchManagerChain)
			{
				user.Managers = new List<User>();
				User manager = immediateManager;
				while (manager.AadObjectId.HasValue && !user.Managers.ToList().Any(delegate(User x)
				{
					Guid? aadObjectId2 = x.AadObjectId;
					Guid? aadObjectId3 = manager.AadObjectId;
					return aadObjectId2 == aadObjectId3;
				}))
				{
					user.Managers.Add(manager);
					manager = new User(await AzureAdGraphProvider.GetUsersManagerAsync(manager.AadObjectId).ConfigureAwait(continueOnCapturedContext: false));
				}
			}
			if (fetchPeers)
			{
				user.Peers = new List<User>();
				if (immediateManager.AadObjectId.HasValue)
				{
					foreach (AadGraphUser item in await AzureAdGraphProvider.GetUsersDirectReportsAsync(immediateManager.AadObjectId).ConfigureAwait(continueOnCapturedContext: false))
					{
						Guid objectId = item.ObjectId;
						Guid? aadObjectId = user.AadObjectId;
						if (objectId != aadObjectId)
						{
							user.Peers.Add(new User(item));
						}
					}
				}
			}
		}
		if (fetchDirects)
		{
			user.Directs = (await AzureAdGraphProvider.GetUsersDirectReportsAsync(user.AadObjectId).ConfigureAwait(continueOnCapturedContext: false)).Select((AadGraphUser item) => new User(item)).ToList();
		}
		return new User[1] { user };
	}

	private static int ParseUserNavigationProperties(bool getUserProperties, MiddleTierQueryOptions options, ulong parsedActorId, out int directsLimit, out int peersLimit, out int workingWithLimit, out int bothWorkWithLimit, out int relatedPeopleLimit, out int managersSkip, out int directsSkip, out int peersSkip, out int workingWithSkip, out int bothWorkWithSkip, out int relatedPeopleSkip, out SharePointPersonProperties properties)
	{
		int top = 0;
		directsLimit = 0;
		peersLimit = 0;
		workingWithLimit = 0;
		bothWorkWithLimit = 0;
		relatedPeopleLimit = 0;
		managersSkip = 0;
		directsSkip = 0;
		peersSkip = 0;
		workingWithSkip = 0;
		bothWorkWithSkip = 0;
		relatedPeopleSkip = 0;
		properties = (getUserProperties ? SharePointPersonProperties.Self : SharePointPersonProperties.None);
		if (ParseUserNavigationProperty(NavigationProperty.UserManagers, options, ref top, ref managersSkip))
		{
			properties |= SharePointPersonProperties.Manager;
		}
		if (ParseUserNavigationProperty(NavigationProperty.UserDirects, options, ref directsLimit, ref directsSkip))
		{
			properties |= SharePointPersonProperties.Directs;
		}
		if (ParseUserNavigationProperty(NavigationProperty.UserPeers, options, ref peersLimit, ref peersSkip))
		{
			properties |= SharePointPersonProperties.Peers;
		}
		if (ParseUserNavigationProperty(NavigationProperty.UserWorkingWith, options, ref workingWithLimit, ref workingWithSkip))
		{
			properties |= SharePointPersonProperties.WorkingWith;
		}
		if (ParseUserNavigationProperty(NavigationProperty.UserCommonColleagues, options, ref bothWorkWithLimit, ref bothWorkWithSkip))
		{
			if (parsedActorId == 0)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Common colleagues is only available when userId is not 'me'");
				throw new MiddleTierBadRequestException(DelveApiErrorCode.CommenColleaguesNotAvailableForGivenActorId, message);
			}
			properties |= SharePointPersonProperties.BothWorkWith;
		}
		if (ParseUserNavigationProperty(NavigationProperty.UserRelatedPeople, options, ref relatedPeopleLimit, ref relatedPeopleSkip))
		{
			if (parsedActorId != 0)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "People relations is only available for actorId 'me'");
				throw new MiddleTierBadRequestException(DelveApiErrorCode.RelatedPeopleNotAvailableForGivenActorId, message2);
			}
			properties |= SharePointPersonProperties.RelatedPeople;
		}
		return top;
	}

	private async Task<User> GetUserByEmail(string userId, int limit, bool resolveExtraEmails)
	{
		Task<AadGraphUser> aadLookupTask = null;
		if (resolveExtraEmails)
		{
			aadLookupTask = AzureAdGraphProvider.GetUserProfileByAnyEmailAsync(userId);
		}
		User userByEmail = (await SharePointSearchDataSource.GetPeopleByEmail(new List<string> { userId }, limit).ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault();
		if (aadLookupTask != null)
		{
			AadGraphUser aadUser;
			try
			{
				aadLookupTask.Wait();
				aadUser = aadLookupTask.Result;
			}
			catch (AggregateException ex)
			{
				aadUser = null;
				ULS.SendTraceTag(8714328u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to look up e-mail in AAD: {0}", ex.InnerException);
			}
			if (aadUser != null && aadUser.ProxyAddresses.Any())
			{
				if (userByEmail == null && string.Compare(aadUser.UserPrincipalName, userId, StringComparison.OrdinalIgnoreCase) != 0)
				{
					userByEmail = (await SharePointSearchDataSource.GetPeopleByEmail(new List<string> { aadUser.UserPrincipalName }, limit).ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault();
				}
				if (userByEmail != null)
				{
					userByEmail.PreferredLanguage = aadUser.PreferredLanguage;
					ExtendUserWithExtraEmailsFromAadUser(userByEmail, aadUser);
				}
			}
		}
		return userByEmail;
	}

	private static void ExtendUserWithExtraEmailsFromAadUser(User user, AadGraphUser aadUser)
	{
		foreach (string item in aadUser.ProxyAddresses.Where((string x) => x?.ToLowerInvariant().StartsWith("smtp:") ?? false))
		{
			if (string.Compare(item, user.Email, StringComparison.OrdinalIgnoreCase) != 0)
			{
				user.AddExtraEmail(item.Substring(5));
			}
		}
	}

	private static bool ParseUserNavigationProperty(NavigationProperty navigationProperty, MiddleTierQueryOptions options, ref int top, ref int skip)
	{
		if (options.TryGetNavigationProperty(navigationProperty, out var navigationOptions))
		{
			top = navigationOptions.Top;
			skip = navigationOptions.Skip;
			return true;
		}
		return false;
	}

	public async Task ExpandRecentActivity(IList<User> users, MiddleTierQueryOptions.MiddleTierNavigationOptions options, IList<ContentItemType> excludedItemTypes)
	{
		Dictionary<ulong, UserActivity> activityMap = new Dictionary<ulong, UserActivity>();
		foreach (User user in users)
		{
			UserActivity userActivity = new UserActivity();
			userActivity.RecentlyModified = new List<ContentItem>();
			UserActivity userActivity2 = userActivity;
			ulong actorId = user.ActorId;
			UserActivity value = (user.RecentActivity = userActivity2);
			activityMap[actorId] = value;
		}
		int maxItemsPerUser = options.Top;
		int contentItemsToFetch = activityMap.Count * maxItemsPerUser * 4;
		contentItemsToFetch = Math.Min(contentItemsToFetch, 400);
		List<ulong> actorIds = users.Select((User x) => x.ActorId).ToList();
		foreach (ContentItem item in await SharePointSearchDataSource.GetRecentlyModifiedBy(actorIds, 0, contentItemsToFetch, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false))
		{
			if (item.InternalActivityData != null && item.InternalActivityData.Edges != null)
			{
				ActivityDataEdge activityDataEdge = item.InternalActivityData.Edges.FirstOrDefault((ActivityDataEdge x) => x.Action == EdgeType.Modified);
				if (activityDataEdge != null && activityMap.TryGetValue(activityDataEdge.ActorId, out var value2) && value2.RecentlyModified.Count < maxItemsPerUser)
				{
					value2.RecentlyModified.Add(item);
				}
			}
		}
	}

	private static void ThrowUserNotFoundIfPersonIsNull(User user)
	{
		if (user == null)
		{
			throw new MiddleTierNotFoundException(DelveApiErrorCode.UserNotFound, "User not found");
		}
	}

	private static void ThrowMeNotInIndexIfPersonIsNull(User user)
	{
		if (user == null)
		{
			throw new MiddleTierMeNotInIndexException();
		}
	}

	public Task<SearchResult<User>> GetPeopleByPartialName(string queryText, int limit, int offset, int lcid, params string[] excludeIds)
	{
		ValidateParameterGreaterOrEqualToZero(offset, "offset");
		ValidateParameterGreaterOrEqualToZero(limit, "limit");
		return SharePointSearchDataSource.GetPeopleByPartialName(queryText, limit, offset, lcid, excludeIds);
	}

	public Task<IList<ActivityTagSuggestion>> GetActivityTagSuggestions(string queryText, int limit)
	{
		ValidateParameterGreaterOrEqualToZero(limit, "limit");
		return ActivityTagSuggestionsDataSource.GetActivityTagSuggestions(queryText, limit, "Tag,PersonalizedTag");
	}

	public Task<SearchTagSuggestions> SearchTagSuggestions(string queryText, int limit)
	{
		ValidateParameterGreaterOrEqualToZero(limit, "limit");
		return ExchangeDataProvider.SearchEmailTagSuggestions(queryText, limit);
	}

	public async Task<SearchResult<ContentItem>> GetDocumentsByQueryText(string queryText, MiddleTierQueryOptions options, int lcid)
	{
		ValidateParameterGreaterOrEqualToZero(options.Skip, "offset");
		ValidateParameterGreaterOrEqualToZero(options.Top, "limit");
		SearchResult<ContentItem> results = await SharePointSearchDataSource.GetDocumentsByQueryText(queryText, options, lcid).ConfigureAwait(continueOnCapturedContext: false);
		await AddExtraPropertiesToContentItems(options, results.Results, null, TidbitMode.FromModifiedTidbit).ConfigureAwait(continueOnCapturedContext: false);
		return results;
	}

	public Task<SearchResult<ActivityTag>> GetActivityTagsByQueryText(string queryText, int limit)
	{
		ValidateParameterGreaterOrEqualToZero(limit, "limit");
		return SharePointSearchDataSource.GetActivityTagsByQueryText(queryText, limit);
	}

	public Task<IList<ActivityTag>> GetFollowedActivityTags(int limit)
	{
		return SharePointSearchDataSource.GetFollowedActivityTags(limit);
	}

	public Task<IList<ActivityTag>> GetWorkingOnActivityTags(int limit, string userId)
	{
		return SharePointSearchDataSource.GetWorkingOnActivityTags(limit, userId);
	}

	public Task<IList<ContentItem>> GetFavoriteDocuments(int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Request-FavoriteDocumentsFeed", TaggingUtilities.ReserveTag(16848927u), TaggingUtilities.ReserveTag(16848928u), TaggingUtilities.ReserveTag(16848929u), (SPLogType)0);
		try
		{
			ValidateParameterGreaterOrEqualToZero(skip, "offset");
			ValidateParameterGreaterOrEqualToZero(limit, "limit");
			Task<IList<ContentItem>> favoriteDocuments = SharePointSearchDataSource.GetFavoriteDocuments(skip, limit, selectProperties, excludedItemTypes);
			sPReliabilityMonitor.Success();
			return favoriteDocuments;
		}
		catch (Exception e)
		{
			sPReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16848930u), TaggingUtilities.ReserveTag(16848931u));
			throw;
		}
	}

	public Task<IList<User>> GetPeopleForActivityTags(ulong[] activityTagIds, int skip, int limit)
	{
		return SharePointSearchDataSource.GetPeopleForActivityTags(activityTagIds, skip, limit);
	}

	private async Task<IList<ContentItem>> GetMyFeed(int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_GetMyFeed", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (skip == 0)
			{
				try
				{
					OfficeGraphDataProvider officeGraphProvider = OfficeGraphDataProvider;
					Guid tenantId = officeGraphProvider.GetAadTenantId();
					Guid userAadObjectId = apiContext.UserAadObjectId;
					Guid originalCorrelationId = ULS.CorrelationGet();
					Task.Run(delegate
					{
						ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
						return officeGraphProvider.ActivateUserInOlsGraph(tenantId, userAadObjectId);
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20247874u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetMyFeed.ActivateUserInOlsGraph: Failed to create OfficeGraphDataProvider or get tenantid: {0}", ex);
				}
			}
			return await SharePointSearchDataSource.GetMyFeed(skip, limit, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private async Task<IList<ContentItem>> GetTrendingInTenant(int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_GetTrendingInTenant", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			return await SharePointSearchDataSource.GetTrendingInTenant(skip, limit, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private async Task<IList<ContentItem>> GetModifiedOls(string userEmail, int skip, int limit, string[] selectProperties)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-Request-ModifiedFeedOls", TaggingUtilities.ReserveTag(17106968u), TaggingUtilities.ReserveTag(17106969u), TaggingUtilities.ReserveTag(17106970u), (SPLogType)0);
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IList<ContentItem> modifiedResults = await OfficeGraphDataProvider.GetModifiedContent(userEmail, skip, limit, selectProperties).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return modifiedResults;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17106971u), TaggingUtilities.ReserveTag(17106972u));
			throw;
		}
	}

	private async Task<IList<ContentItem>> GetShared(int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		User user = await SharePointSearchDataSource.GetUserMe().ConfigureAwait(continueOnCapturedContext: false);
		ThrowUserNotFoundIfPersonIsNull(user);
		return await SharePointSearchDataSource.GetContentSharedWith(user, skip, limit, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IList<ContentItem>> GetModifiedByUsers(ulong[] actorIds, int skip, int limit, MiddleTierQueryOptions options)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-Request-ModifiedFeedByUsers", TaggingUtilities.ReserveTag(17602389u), TaggingUtilities.ReserveTag(17602390u), TaggingUtilities.ReserveTag(17602391u), (SPLogType)0);
		try
		{
			string[] selectProperties = options.SelectProperties;
			IList<ContentItemType> excludedItemTypes = options.ExcludedItemTypes;
			IList<ContentItem> relatedContent = await SharePointSearchDataSource.GetModifiedContentMultipleUsers(actorIds, skip, limit, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
			await AddTidbitsToContentItems(null, relatedContent, TidbitMode.FromModifiedEdge).ConfigureAwait(continueOnCapturedContext: false);
			relatedContent = OrderedModifiedDocuments(relatedContent, new MiddleTierUtils.ContentItemByTidbitTimestampComparer(), limit);
			monitor.Success();
			return relatedContent;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(17602392u), TaggingUtilities.ReserveTag(17602393u));
			throw;
		}
	}

	private IList<ContentItem> GetModifiedSpo(User user, int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_GetModifiedSpo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ThrowMeNotInIndexIfPersonIsNull(user);
			ulong actorId = (user.IsMe ? 0 : user.ActorId);
			bool runInSeparateThread = !apiContext.NoQueryThreadsOverride;
			Task<IList<ContentItem>> modifiedContent = SharePointSearchDataSource.GetModifiedContent(actorId, skip, limit, selectProperties, excludedItemTypes, runInSeparateThread);
			Task<IList<ContentItem>> contentModifiedBy = SharePointSearchDataSource.GetContentModifiedBy(user, skip, limit, selectProperties, excludedItemTypes, runInSeparateThread);
			Task.WhenAll<IList<ContentItem>>(modifiedContent, contentModifiedBy).WaitAndUnwrapException();
			IList<ContentItem> result = modifiedContent.Result;
			IList<ContentItem> result2 = contentModifiedBy.Result;
			IEnumerable<ContentItem> content = result.Union(result2, new MiddleTierUtils.ContentItemByIdComparer());
			return OrderedModifiedDocuments(content, new MiddleTierUtils.ContentItemByLastModifiedComparer(), limit);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private async Task<IList<ContentItem>> GetModifiedBlogsSpoAsync(User user, int skip, int limit, string[] selectProperties)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_GetModifiedBlogsSpo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ThrowMeNotInIndexIfPersonIsNull(user);
			List<ContentItemType> blogItemList = new List<ContentItemType>
			{
				ContentItemType.Story,
				ContentItemType.Other,
				ContentItemType.Web
			};
			List<ContentItemType> allContentItemList = Enum.GetValues(typeof(ContentItemType)).Cast<ContentItemType>().ToList();
			List<ContentItemType> excludedItemTypes = allContentItemList.Except(blogItemList).ToList();
			return (await SharePointSearchDataSource.GetContentModifiedBy(user, skip, limit, selectProperties, excludedItemTypes, runInSeparateThread: false, processFavorites: false, useDefaultSourceId: false).ConfigureAwait(continueOnCapturedContext: false)).Where((ContentItem x) => x.ItemType == ContentItemType.Story).OrderByDescending((ContentItem x) => x, new MiddleTierUtils.ContentItemByLastModifiedComparer()).Take(limit)
				.ToList();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private IList<ContentItem> OrderedModifiedDocuments(IEnumerable<ContentItem> content, IComparer<ContentItem> comparer, int limit)
	{
		return content.OrderByDescending((ContentItem document) => document, comparer).Take(limit).ToList();
	}

	private async Task<IList<ContentItem>> GetTrending(ulong actorId, int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes, string loggedInUserEmails)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-Request-TrendingAroundPersonFeed", TaggingUtilities.ReserveTag(8714373u), TaggingUtilities.ReserveTag(8714374u), TaggingUtilities.ReserveTag(8714375u), (SPLogType)0);
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IList<ContentItem> trendingAroundPersonTask = await SharePointSearchDataSource.GetTrendingContent(actorId, skip, limit, selectProperties, excludedItemTypes, loggedInUserEmails).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return trendingAroundPersonTask;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8714376u), TaggingUtilities.ReserveTag(8714377u));
			throw;
		}
	}

	private async Task<IList<ContentItem>> GetDocumentsForActivityTags(List<ulong> activityTagIds, string queryFilter, int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		return await SharePointSearchDataSource.GetDocumentsForActivityTags(activityTagIds, queryFilter, skip, limit, selectProperties, excludedItemTypes).ConfigureAwait(continueOnCapturedContext: false);
	}

	private Task<IList<ContentItem>> GetAttachmentsFeed(ulong actorId, int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		return SharePointSearchDataSource.GetAttachmentsFeed(actorId, skip, limit, selectProperties, excludedItemTypes);
	}

	private Task<IList<ContentItem>> GetFederatedFeed(int skip, int limit, string[] selectProperties, IList<ContentItemType> excludedItemTypes)
	{
		SearchResultsFederator searchResultsFederator = new SearchResultsFederator(SharePointSearchDataSource);
		return searchResultsFederator.GetFederatedFeed(skip, limit, selectProperties, excludedItemTypes);
	}

	public async Task<bool> LikeItem(ulong docId)
	{
		ContentItem item = await GetItemById(docId).ConfigureAwait(continueOnCapturedContext: false);
		return await AnalyticsSignals.LikeItem(null, item.Address).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> UnLikeItem(ulong docId)
	{
		ContentItem item = await GetItemById(docId).ConfigureAwait(continueOnCapturedContext: false);
		return await AnalyticsSignals.UnLikeItem(null, item.Address).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> TagItem(ulong docId, string tagTitle)
	{
		ContentItem item = await GetItemById(docId).ConfigureAwait(continueOnCapturedContext: false);
		return await AnalyticsSignals.TagItem(null, item.Address, tagTitle).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> UnTagItem(ulong docId, string tagTitle)
	{
		ContentItem item = await GetItemById(docId).ConfigureAwait(continueOnCapturedContext: false);
		return await AnalyticsSignals.UnTagItem(null, item.Address, tagTitle).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<ContentItemActivityTags>> GetActivityTagsForDocuments(List<ulong> documentIds)
	{
		IList<Edge> tagEdges = await SharePointSearchDataSource.GetTagsAsEdgesForItems(documentIds).ConfigureAwait(continueOnCapturedContext: false);
		List<ContentItemActivityTags> tags = new List<ContentItemActivityTags>();
		if (tagEdges != null)
		{
			tags = (from edge in tagEdges
				group edge by edge.ActorId into @group
				select new ContentItemActivityTags
				{
					DocumentId = @group.Key,
					ActivityTags = (from edge in @group
						select new ActivityTag
						{
							Id = edge.ObjectId,
							Title = ParseTagTitle(edge.Properties.BlobContent),
							Weight = edge.Properties.Weight
						} into tag
						where !string.IsNullOrEmpty(tag.Title)
						select tag).ToList()
				}).ToList();
		}
		return tags;
	}

	public Task<ActivityTag> GetActivityTagByTitle(string title, bool onlyFollowed)
	{
		return SharePointSearchDataSource.GetActivityTagByTitle(title, onlyFollowed);
	}

	private string ParseTagTitle(string blobContent)
	{
		if (!string.IsNullOrEmpty(blobContent))
		{
			Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(blobContent);
			if (dictionary != null && dictionary.ContainsKey("TagName"))
			{
				return dictionary["TagName"];
			}
			ULS.SendTraceTag(8209221u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "There is no tag name in blob content.");
		}
		return null;
	}

	public Task<bool> SendSignals(RequestSignal[] requestSignals)
	{
		SignalValidator.Validate(requestSignals);
		return AnalyticsSignals.SendSignals(requestSignals);
	}

	public async Task<UserServiceAvailability> GetDelveAvailabilityStatus(CancellationToken cancellationToken = default(CancellationToken))
	{
		return new UserServiceAvailability(await DelveAvailabilityDataSource.GetDelveAvailability(cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public Task<FeatureAvailability> GetFeatureAvailabilityStatuses(CancellationToken cancellationToken = default(CancellationToken))
	{
		return FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses(cancellationToken);
	}

	public async Task<ModernGroup> GetModernGroupInfo(Guid groupId)
	{
		return ConvertAadGroupToModernGroup(await AzureAdGraphProvider.GetGroupInfoByIdAsync(groupId).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<IList<ModernGroup>> GetAllUserGroups(Guid userId, int top)
	{
		List<ModernGroup> modernGroups = new List<ModernGroup>();
		string skipToken = string.Empty;
		do
		{
			Tuple<AadGraphGroup[], string> aadGroups = await AzureAdGraphProvider.GetAllUserGroupsAsync(userId, skipToken).ConfigureAwait(continueOnCapturedContext: false);
			modernGroups.AddRange((from aadGraphGroup in aadGroups.Item1
				where aadGraphGroup.GroupType == "Unified"
				select new ModernGroup(aadGraphGroup)).Take(top).ToList());
			skipToken = aadGroups.Item2;
		}
		while (modernGroups.Count < top && !string.IsNullOrEmpty(skipToken));
		return modernGroups;
	}

	public async Task<IList<ModernGroup>> GetGroupsByName(string startsWith, int top)
	{
		return (await AzureAdGraphProvider.GetGroupsByNameAsync(startsWith, top).ConfigureAwait(continueOnCapturedContext: false)).Select((AadGraphGroup aadGraphGroup) => new ModernGroup(aadGraphGroup)).ToList();
	}

	public Task<bool> IsUserGroupMember(Guid groupId, Guid userId)
	{
		return AzureAdGraphProvider.IsUserGroupMemberAsync(groupId, userId);
	}

	public Task<bool> IsUserGroupOwner(Guid groupId, Guid userId)
	{
		return AzureAdGraphProvider.IsUserGroupOwnerAsync(groupId, userId);
	}

	public Task<bool> AddUserToGroup(Guid groupId, Guid userId)
	{
		return AzureAdGraphProvider.AddUserToGroupAsync(groupId, userId);
	}

	public Task<bool> RemoveUserFromGroup(Guid groupId, Guid userId)
	{
		return AzureAdGraphProvider.RemoveUserFromGroupAsync(groupId, userId);
	}

	public async Task<IList<ContentItem>> GetGroupDocuments(string documentsUrl, bool includePrivateDocuments, MiddleTierQueryOptions options)
	{
		IList<ContentItem> results = await SharePointSearchDataSource.GetGroupDocuments(documentsUrl, includePrivateDocuments, options).ConfigureAwait(continueOnCapturedContext: false);
		await AddExtraPropertiesToContentItems(options, results, null, TidbitMode.FromModifiedTidbit).ConfigureAwait(continueOnCapturedContext: false);
		return results;
	}

	public Task<bool> SetUserProfileSettings(int flag, bool flagValue)
	{
		return UserProfileApp.SetDelveSettingsFlag(flag, flagValue);
	}

	public Task<bool> GetUserProfileSettings(int flag)
	{
		return UserProfileApp.GetDelveSettingsFlag(flag);
	}

	public Task<bool> GetOfficeGraphEnabled()
	{
		return UserProfileApp.GetOfficeGraphEnabled();
	}

	public Task<int> SetOfficeGraphEnabled(bool enabled)
	{
		return UserProfileApp.SetOfficeGraphEnabled(enabled);
	}

	public Task<List<ProfileProperty>> UpdateProfileProperties(ProfileProperty[] properties)
	{
		return UserProfileApp.UpdateProfileProperties(properties);
	}

	public Task<List<ProfilePropertyValue>> DeletePropertyMultiValue(string propertyName, ProfilePropertyValue[] values)
	{
		return UserProfileApp.DeletePropertyMultiValue(propertyName, values);
	}

	public Task<List<ProfilePropertyValue>> AddPropertyMultiValue(string propertyName, ProfilePropertyValue[] values)
	{
		return UserProfileApp.AddPropertyMultiValue(propertyName, values);
	}

	public Task<ProfileViewEditPolicies> GetProfilePropertyPolicies()
	{
		return UserProfileApp.GetProfilePropertyPolicies();
	}

	public Task<TaxonomicProperties> GetTaxonomicProperties()
	{
		return UserProfileApp.GetTaxonomicProperties();
	}

	public Task<bool> AddToPersonMru(string name, string email)
	{
		if (apiContext.Fabric == HostFabric.Ols && apiContext.FlightConfiguration.IsQueryOverrideFlightEnabled("DelveOnOLS"))
		{
			VersionedDataStorageManager.AddToPersonMru(new PersonMru
			{
				Name = name,
				Email = email
			});
			return Task.FromResult(result: true);
		}
		return UserProfileApp.AddToPersonMru(name, email);
	}

	public Task<Microsoft.Office.Server.Search.DelveApi.DataModel.Email> AddTagToEmail(string itemId, string changeKey, string tag)
	{
		return ExchangeDataProvider.AddTagToEmail(itemId, changeKey, tag);
	}

	public Task<bool> RemoveFromPersonMru(string name, string email)
	{
		if (apiContext.Fabric == HostFabric.Ols && apiContext.FlightConfiguration.IsQueryOverrideFlightEnabled("DelveOnOLS"))
		{
			VersionedDataStorageManager.RemoveFromPersonMru(new PersonMru
			{
				Name = name,
				Email = email
			});
			return Task.FromResult(result: true);
		}
		return UserProfileApp.RemoveFromPersonMru(name, email);
	}

	public string GetPersonMru()
	{
		return VersionedDataStorageManager.GetPersonMruString();
	}

	public Task<bool> SetDelveSettingsFlags(int flags)
	{
		if (apiContext.Fabric == HostFabric.Ols && apiContext.FlightConfiguration.IsQueryOverrideFlightEnabled("DelveOnOLS"))
		{
			VersionedDataStorageManager.SetDelveFlags(flags);
			return Task.FromResult(result: true);
		}
		return UserProfileApp.SetDelveSettingsFlags(flags);
	}

	public int GetDelveSettingsFlags()
	{
		return VersionedDataStorageManager.GetDelveFlags();
	}

	public Task<YammerCommentCountResponse> GetYammerCommentCounts(IList<string> urls)
	{
		return YammerDataSource.GetYammerCommentCounts(urls);
	}

	public Task<bool> GetYammerEnabled()
	{
		return UserProfileApp.GetYammerEnabled();
	}

	public bool? GetExchangeCachedYammerEnabled()
	{
		return VersionedDataStorageManager.GetYammerEnabled();
	}

	public void SetExchangeCachedYammerEnabled(bool isYammerEnabled)
	{
		VersionedDataStorageManager.SetYammerEnabled(isYammerEnabled);
	}

	public void ProcessLogs(LogEntry[] logEntries)
	{
		LogProcessor.ProcessLogs(logEntries);
	}

	public DelveAttachment GetExchangeAttachmentById(string attachmentId)
	{
		return ExchangeDataProvider.GetAttachmentById(attachmentId);
	}

	public Task<PraiseItem[]> GetPraiseAsync(string userName, PraiseDirection direction, DateTime? startDate, DateTime? endDate)
	{
		using IPraiseDataSource praiseDataSource = CreatePraiseDataSource();
		return praiseDataSource.GetPraise(userName, direction, startDate, endDate);
	}

	public Task<PraiseItem> PostPraise(string userName, int? badgeId, string message, bool? skipEmailNotification)
	{
		using IPraiseDataSource praiseDataSource = CreatePraiseDataSource();
		return praiseDataSource.PostPraise(userName, badgeId, message, skipEmailNotification);
	}

	public Task<PraiseItem> SetPraiseLikeUnlike(Guid praiseId, PraiseLikeChange like)
	{
		using IPraiseDataSource praiseDataSource = CreatePraiseDataSource();
		return praiseDataSource.SetPraiseLikeUnlike(praiseId, like);
	}

	public Task<IList<ContentItem>> GetDocuments(List<ulong> documentIds, string[] selectProperties)
	{
		return SharePointSearchDataSource.GetDocuments(documentIds, null, null, selectProperties);
	}

	public Task<IList<ContentItem>> GetDocumentsByPath(List<string> documentPaths, string[] selectProperties)
	{
		return SharePointSearchDataSource.GetDocuments(null, documentPaths, null, selectProperties);
	}

	public Task<IList<ContentItem>> GetDocumentsByUniqueId(List<string> documentUniqueIds, string[] selectProperties)
	{
		return SharePointSearchDataSource.GetDocuments(null, null, documentUniqueIds, selectProperties);
	}

	public async Task<IList<ContentItem>> GetDocumentRecommendations(string path, string documentIdToExclude, MiddleTierQueryOptions options)
	{
		ulong parsedDocIdToExclude = 0uL;
		if (documentIdToExclude != null && !ulong.TryParse(documentIdToExclude, NumberStyles.None, CultureInfo.InvariantCulture, out parsedDocIdToExclude))
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(null, "documentIdToExclude");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidDocIdFormat, message);
		}
		int top = options.Top;
		ValidateParameterLessThanMax(top, 100, "top");
		IList<ContentItem> recommendedContent = await SharePointSearchDataSource.GetDocumentRecommendations(path, parsedDocIdToExclude, options).ConfigureAwait(continueOnCapturedContext: false);
		await AddExtraPropertiesToContentItems(options, recommendedContent, null, TidbitMode.FromModifiedTidbit).ConfigureAwait(continueOnCapturedContext: false);
		return recommendedContent;
	}

	public Task<IList<DocumentMru>> GetSharePointMruData(string oneDrivepath)
	{
		return FilePickerDataSource.GetSharePointMruData(oneDrivepath);
	}

	public Task<string> GetListDefaultViewId(string oneDrivepath, string listUrl)
	{
		return FilePickerDataSource.GetListDefaultViewId(oneDrivepath, listUrl);
	}

	public Task<IList<ListDataItem>> GetListDataStream(string oneDrivepath, string listUrl, string viewId, string folderUrl = null)
	{
		return FilePickerDataSource.GetListDataStream(oneDrivepath, listUrl, viewId, folderUrl);
	}

	public Task<IList<ListDataItem>> GetListDataStreamWithNextHref(string oneDrivepath, string listUrl, string nextHref)
	{
		return FilePickerDataSource.GetListDataStreamWithNextHref(oneDrivepath, listUrl, nextHref);
	}

	public Task<HttpResponseMessage> GetPreviewAsync(string siteId, string webId, string uniqueId, string docId, string token, string listItemId, string index, string resolution, string path)
	{
		if (listItemId != null)
		{
			return ExchangeDataProvider.GetPreviewAsync(listItemId);
		}
		bool flag = !string.IsNullOrEmpty(path);
		Guid? guid = ((!flag) ? new Guid?(MiddleTierUtils.ParseGuidParameterOrThrowBadRequest(siteId, "siteId")) : ((Guid?)null));
		Guid? guid2 = ((!flag) ? new Guid?(MiddleTierUtils.ParseGuidParameterOrThrowBadRequest(webId, "webId")) : ((Guid?)null));
		Guid? guid3 = ((!flag) ? new Guid?(MiddleTierUtils.ParseGuidParameterOrThrowBadRequest(uniqueId, "uniqueId")) : ((Guid?)null));
		if (token == null)
		{
			token = string.Empty;
		}
		ulong result = 0uL;
		if (docId != null && !ulong.TryParse(docId, NumberStyles.None, CultureInfo.InvariantCulture, out result))
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(null, "docId");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidDocIdFormat, message);
		}
		uint result2;
		if (string.IsNullOrEmpty(index))
		{
			result2 = 0u;
		}
		else if (!uint.TryParse(index, NumberStyles.None, CultureInfo.InvariantCulture, out result2))
		{
			string message2 = MiddleTierUtils.CreateValueNotValidForParameterString(null, "index");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidDocIdFormat, message2);
		}
		ULS.SendTraceTag(8714378u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Requested document preview for Doc ID={0}", docId);
		return DocumentPreviewDataSource.GetPreviewAsync(guid.HasValue ? guid.ToString() : null, guid2.HasValue ? guid2.ToString() : null, guid3.HasValue ? guid3.ToString() : null, result, token, result2, resolution, path);
	}

	public bool RegisterDevice(DeviceRegistrationData deviceData)
	{
		if (deviceData.Platform == null)
		{
			deviceData.Platform = string.Empty;
		}
		if (deviceData.ActivityId == null)
		{
			deviceData.ActivityId = string.Empty;
		}
		if (deviceData.DeviceToken != null && deviceData.AppId != null && deviceData.DeviceId != null)
		{
			ULS.SendTraceTag(8714379u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Requested registration for device. platform: {0}, activityId: {1}", deviceData.Platform, deviceData.ActivityId);
			return ExchangeDataProvider.RegisterDevice(deviceData);
		}
		throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "Parameters cannot be null. deviceId: {0}, appId: {1}, azureTag: {2}", deviceData.DeviceToken, deviceData.AppId, deviceData.DeviceId);
	}

	public async Task<bool> SendShareMessageAsync(ShareMailData mailData)
	{
		if (mailData.RecipientEmailsList == null)
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString("null", "recipientList");
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, message);
		}
		if (mailData.MessageText == null)
		{
			mailData.MessageText = string.Empty;
		}
		ulong documentId = ulong.Parse(mailData.ContentId);
		List<ulong> docIds = new List<ulong> { documentId };
		ULS.SendTraceTag(17584128u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Requested document for Doc ID={0}", documentId);
		IList<ContentItem> items = await SharePointSearchDataSource.GetDocuments(docIds, null, null, null).ConfigureAwait(continueOnCapturedContext: false);
		User sender = await SharePointSearchDataSource.GetUserMe().ConfigureAwait(continueOnCapturedContext: false);
		if (sender == null)
		{
			return false;
		}
		ContentItem item = items.FirstOrDefault();
		if (item != null)
		{
			ShareMailComposer mailComposer = new ShareMailComposer(apiContext, this);
			mailData.ImageBytes = await mailComposer.DownloadDocumentPreviewAsync(item).ConfigureAwait(continueOnCapturedContext: false);
			mailData.SendersMugshot = await mailComposer.GetProfileImageForSender(sender.Email).ConfigureAwait(continueOnCapturedContext: false);
			mailData.DocumentTitle = item.Title;
			mailData.DocumentAddress = item.RedirectAddress;
			mailData.AppstoreImageBytes = mailComposer.GetLocalImageWithPath("EmailFooterImage.png");
			mailData.SenderFullName = sender.FullName;
			mailData.MessageText = ((mailData.MessageText == string.Empty) ? string.Format(CultureInfo.InvariantCulture, "Here is the document that {0} shared with you", new object[1] { sender.FullName }) : mailData.MessageText);
			mailData.MessageBody = mailComposer.ConstructMailBody(mailData);
			return ExchangeDataProvider.SendShareMessage(mailData);
		}
		ULS.SendTraceTag(17584129u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Requested document could not be found with ID={0}", documentId);
		string message2 = "Document with the given id can not be found";
		throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, message2);
	}

	public string GetNotificationData(string itemId)
	{
		if (string.IsNullOrEmpty(itemId))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "Parameter cannot be empty: itemId");
		}
		itemId = itemId.Trim('{', '}');
		ULS.SendTraceTag(9303968u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Requested notification item with id: {0}", itemId);
		return ExchangeDataProvider.GetNotificationData(itemId);
	}

	public Task<bool> GetHasLegacyBlog(string oneDriveUrl)
	{
		return SharePointProfileProvider.GetHasLegacyBlog(oneDriveUrl);
	}

	private async Task<string> GetUserAadObjectId(string userName)
	{
		if (MiddleTierUtils.IsAadObjectId(userName))
		{
			return userName;
		}
		ULS.SendTraceTag(17361117u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Looking up aadObjectId");
		IList<User> users = await GetPeople(userName, getUserProperties: false, new MiddleTierQueryOptions(1)).ConfigureAwait(continueOnCapturedContext: false);
		if (users.Count == 0)
		{
			ULS.SendTraceTag(17361118u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Unable to fetch user based on userName");
			return null;
		}
		Guid? aadObjectId = users[0].AadObjectId;
		if (!aadObjectId.HasValue)
		{
			ULS.SendTraceTag(17361119u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Unable to fetch user's AadObjectId");
			return null;
		}
		return aadObjectId.ToString();
	}

	public async Task<ProfileSettings> GetPersonProfileSettings(string userName)
	{
		userName = await GetUserAadObjectId(userName).ConfigureAwait(continueOnCapturedContext: false);
		if (userName == null)
		{
			ULS.SendTraceTag(17361120u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Monitorable, "Unable to get AadObjectId whn fetching PersonProfileSettings");
			return null;
		}
		return ProfileSettingsProvider.GetPersonProfileSettings(userName);
	}

	public bool SetPersonProfileSettings(ProfileSettings settings)
	{
		return ProfileSettingsProvider.SetPersonProfileSettings(settings);
	}

	public byte[] GetPersonProfileBackgroundPhoto(string userName)
	{
		return ProfileSettingsProvider.GetPersonProfileBackgroundPhoto(userName);
	}

	public bool SetPersonProfileBackgroundPhoto(byte[] photo)
	{
		return ProfileSettingsProvider.SetPersonProfileBackgroundPhoto(photo);
	}

	public Task<HttpResponseMessage> GetWeveRawThroughProxy(string queryParameters, bool useDev)
	{
		return WeveDataProvider.GetWeveRawThroughProxy(queryParameters, useDev);
	}

	public Task<HttpResponseMessage> PostWeveRawThroughProxy(string queryParameters, bool useDev)
	{
		return WeveDataProvider.PostWeveRawThroughProxy(queryParameters, useDev);
	}

	private async Task<ContentItem> GetItemById(ulong docId)
	{
		ContentItem item = await SharePointSearchDataSource.GetDocumentById(docId).ConfigureAwait(continueOnCapturedContext: false);
		if (item == null)
		{
			throw new MiddleTierNotFoundException(DelveApiErrorCode.ItemNotFound, "Item not found.");
		}
		return item;
	}

	public Task<bool> GetIsBlogEnabled(string sharePointSiteUrl)
	{
		return SharePointProfileProvider.GetIsBlogEnabled(sharePointSiteUrl);
	}

	private static Activity ActivityFromTidbitEdges(ActivityData activityData, Dictionary<ulong, User> peopleById, TidbitMode tidbitMode)
	{
		int num = -1;
		ActivityDataEdge activityDataEdge = null;
		IList<ActivityDataEdge> edges = activityData.Edges;
		if (edges != null)
		{
			if (tidbitMode == TidbitMode.FromModifiedTrendingAndViewedTidbit)
			{
				EdgeType[] tidbitEdgeTypes = TidbitEdgeTypes;
				foreach (EdgeType edgeType in tidbitEdgeTypes)
				{
					EdgeType type = edgeType;
					ActivityDataEdge activityDataEdge2 = edges.FirstOrDefault((ActivityDataEdge x) => x.Action == type);
					if (activityDataEdge2 != null && activityDataEdge2.Weight > num && (activityDataEdge2.Action == EdgeType.ViewedTidbit || peopleById.ContainsKey(activityDataEdge2.OtherActorId)))
					{
						num = activityDataEdge2.Weight;
						activityDataEdge = activityDataEdge2;
					}
				}
			}
			else
			{
				activityDataEdge = ((tidbitMode == TidbitMode.FromModifiedEdgeWithUserFallback || tidbitMode == TidbitMode.FromModifiedEdge) ? edges.FirstOrDefault((ActivityDataEdge x) => x.Action == EdgeType.Modified) : edges.FirstOrDefault((ActivityDataEdge x) => x.Action == EdgeType.ModifiedTidbit));
			}
		}
		if (activityDataEdge == null)
		{
			return null;
		}
		Activity activity = new Activity();
		activity.Timestamp = activityDataEdge.Time.ToUniversalTime();
		Activity activity2 = activity;
		switch (activityDataEdge.Action)
		{
		case EdgeType.ModifiedTidbit:
			if (peopleById.ContainsKey(activityDataEdge.OtherActorId))
			{
				activity2.Type = ActivityType.modified;
				activity2.User = peopleById[activityDataEdge.OtherActorId];
			}
			else
			{
				ULS.SendTraceTag(7608514u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not create tidbit, actor ID {0} from modified tidbit edge was not found in index", activityDataEdge.OtherActorId);
				activity2 = null;
			}
			break;
		case EdgeType.TrendingInTenant:
			activity2.Type = ActivityType.trendingInTenant;
			break;
		case EdgeType.ViewedTidbit:
			activity2.Type = ActivityType.viewed;
			activity2.Count = activityDataEdge.ViewCount;
			break;
		case EdgeType.Modified:
			if (peopleById.ContainsKey(activityDataEdge.ActorId))
			{
				activity2.Type = ActivityType.modified;
				activity2.User = peopleById[activityDataEdge.ActorId];
			}
			else
			{
				ULS.SendTraceTag(7608515u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not create tidbit, actor ID {0} from modified edge was not found in index", activityDataEdge.ActorId);
				activity2 = null;
			}
			break;
		default:
			activity2 = null;
			break;
		}
		return activity2;
	}

	public Task<object> GetDelveProfileData(string userId, ProfileDataQueryOptions options)
	{
		return UserProfileApp.GetDelveProfileData(userId, options);
	}

	public Task<List<ProfileCustomProperty>> GetDelveProfileCustomProperties(string userId)
	{
		return UserProfileApp.GetCustomPropertyData(userId);
	}

	public Task<List<User>> GetDelveProfileManagers(string userId)
	{
		return UserProfileApp.GetDelveProfileManagers(userId);
	}

	public Task<List<User>> GetDelveProfileDirects(string userId)
	{
		return UserProfileApp.GetDelveProfileDirects(userId);
	}

	public Task<UserFullProperties> GetDelveProfilePrimary(string userId)
	{
		return UserProfileApp.GetDelveProfilePrimary(userId);
	}

	public Task<User> GetDelveProfilePrimaryCore(string userId)
	{
		return UserProfileApp.GetDelveProfilePrimaryCore(userId);
	}

	public Task<DelveCultureData> GetUsersSharePointCultureData()
	{
		return UserProfileApp.GetDelveCultureData();
	}

	public DelveCultureData GetExchangeCachedCultureData()
	{
		return VersionedDataStorageManager.GetCulture();
	}

	public void SetExchangeCachedCultureData(DelveCultureData cultureData)
	{
		VersionedDataStorageManager.SetCulture(cultureData);
	}

	public async Task<bool> HasExchangeOnlineEmailBox(string email)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			ULS.SendTraceTag(output: "DMT: HasExchangeOnlineEmailBox - start examination for the user:" + (apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebConditionalRedirectToNewURL) ? email : string.Empty), tagID: 16832600u, categoryID: ULSCat.msoulscat_SEARCH_DelveMiddleTier, level: ULSTraceLevel.Medium);
			AadGraphUser graphUser = await AzureAdGraphProvider.GetUserProfileByAnyEmailAsync(email).ConfigureAwait(continueOnCapturedContext: false);
			if (graphUser == null)
			{
				ULS.SendTraceTag(16832601u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "HasExchangeOnlineEmailBox - Unexpected result:  GraphUser is null.");
				return false;
			}
			if (graphUser.AssignedPlans == null)
			{
				ULS.SendTraceTag(16832602u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "HasExchangeOnlineEmailBox - Unexpected result:  AssignedPlans is null.");
				return false;
			}
			ULS.SendTraceTag(16832603u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "HasExchangeOnlineEmailBox - returned plans: {0}.", JsonConvert.SerializeObject((object)graphUser.AssignedPlans));
			bool isOnExchangeOnline = graphUser.AssignedPlans.Any((AadGraphAssignedPlan x) => "exchange".Equals(x.Service, StringComparison.InvariantCultureIgnoreCase));
			ULS.SendTraceTag(16832604u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "HasExchangeOnlineEmailBox - result: {0}.", isOnExchangeOnline);
			return isOnExchangeOnline;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9246873u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Exception while checking if the user has exchange box - {0}", ex.Message);
			throw ex;
		}
	}

	private static Activity ActivityFromProperties(User user, ActivityData activityData, IList<User> people, bool isAttachment, TidbitMode tidbitMode)
	{
		User user2 = null;
		DateTimeOffset timestamp;
		if (tidbitMode == TidbitMode.FromModifiedEdgeWithUserFallback)
		{
			if (user == null)
			{
				return null;
			}
			timestamp = activityData.Created;
			user2 = user;
		}
		else if (isAttachment)
		{
			string authorEmail = activityData.AuthorEmail;
			string authorName = activityData.AuthorName;
			timestamp = activityData.LastModified;
			if (!string.IsNullOrEmpty(authorEmail))
			{
				user2 = people.FirstOrDefault((User x) => x.Email.ToUpper() == authorEmail) ?? people.FirstOrDefault((User x) => x.WorkEmail != null && x.WorkEmail.ToUpper() == authorEmail);
				if (user2 == null && !string.IsNullOrEmpty(authorName))
				{
					User user3 = new User();
					user3.FullName = authorName;
					user3.Email = authorEmail.ToLower();
					user2 = user3;
				}
			}
			if (user2 == null)
			{
				return null;
			}
		}
		else
		{
			string authorEmail2 = activityData.AuthorEmail;
			string editorEmail = activityData.EditorEmail;
			if ((string.IsNullOrEmpty(editorEmail) || (user2 = people.FirstOrDefault((User x) => x.Email.ToUpper() == editorEmail)) == null) && (string.IsNullOrEmpty(authorEmail2) || (user2 = people.FirstOrDefault((User x) => x.Email.ToUpper() == authorEmail2)) == null))
			{
				return null;
			}
			timestamp = activityData.LastModified;
		}
		Activity activity = new Activity();
		activity.Timestamp = timestamp;
		activity.Type = ((!isAttachment) ? ActivityType.modified : ActivityType.sent);
		activity.User = user2;
		return activity;
	}

	private static void ValidateParameterGreaterOrEqualToZero(int value, string parameterName)
	{
		if (value < 0)
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(value, parameterName);
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, message);
		}
	}

	private static void ValidateParameterLessThanMax(int value, int maxValue, string parameterName)
	{
		if (value > maxValue)
		{
			string message = MiddleTierUtils.CreateValueNotValidForParameterString(value, parameterName);
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, message);
		}
	}

	private static IList<T> SkipAndReduceToLimit<T>(IList<T> list, int skip, int top)
	{
		if (list == null)
		{
			return null;
		}
		if (skip > 0)
		{
			if (top > 0)
			{
				return list.Skip(skip).Take(top).ToList();
			}
			return list.Skip(skip).ToList();
		}
		if (list.Count <= top)
		{
			return list;
		}
		return list.Take(top).ToList();
	}

	private ModernGroup ConvertAadGroupToModernGroup(AadGraphGroup aadGroup)
	{
		ProfileUrlBuilder profileUrlBuilder = new ProfileUrlBuilder(apiContext);
		ModernGroup modernGroup = new ModernGroup(aadGroup);
		foreach (User member in modernGroup.Members)
		{
			member.ProfileImageAddress = profileUrlBuilder.BuildProfileImageUrl(member.Email);
		}
		return modernGroup;
	}
}
