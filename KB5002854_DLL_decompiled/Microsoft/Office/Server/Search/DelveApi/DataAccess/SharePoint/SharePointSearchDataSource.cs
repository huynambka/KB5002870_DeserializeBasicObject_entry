using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal class SharePointSearchDataSource
{
	private const string RecommendedSearchSourceId = "b63ad0fd-3ab4-490d-b556-379dc4a52422";

	private const string PeoplePageDocumentsGraphQuery = "AND(actor({0},OR(action:{1},action:{2})),OR(actor({0},OR(action:{1},action:{2})),actor({3},OR(action:{4},action:{5},action:{6},action:{7}))))";

	private const string PeoplePageDocumentsGraphRankingModel = "{{\"features\":[{{\"action\":{0},\"weight\":20000,\"function\":\"timedecay(118)\"}},{{\"action\":{0},\"weight\":12000,\"function\":\"timedecay(24)\"}},{{\"action\":{1},\"weight\":1,\"function\":\"edgeweight\"}},{{\"action\":{2},\"weight\":10000,\"function\":\"timedecay(118)\"}}],\"featureCombination\":\"sum\",\"actorCombination\":\"sum\"}}";

	private const string LastModifiedTimePropertyName = "LastModifiedTime";

	private const string EventRatePropertyName = "EventRate";

	private const string ViewsRecentPropertyName = "ViewsRecent";

	private const string ViewsLifetimeUniqueUsersPropertyName = "ViewsLifetimeUniqueUsers";

	private const string TagsGraphRankingModelTemplate = "action:{0},weight:{1},edgeFunc:time,mergeFunc:max";

	private readonly ISharePointSearchQueryExecutor queryExecutor;

	private readonly IDataAccessFactory dataAccessFactory;

	private static readonly EdgeType[] DocumentEdgeTypes = new EdgeType[9]
	{
		EdgeType.Modified,
		EdgeType.RecentlyViewed,
		EdgeType.TrendingAround,
		EdgeType.Liked,
		EdgeType.LikedTidbit,
		EdgeType.ModifiedTidbit,
		EdgeType.ViewedTidbit,
		EdgeType.TaggedWith,
		EdgeType.ActivityTagFollow
	};

	private readonly IDelveApiContext delveApiContext;

	private bool IncludeExternalContent
	{
		get
		{
			if (delveApiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebExternalContent))
			{
				return delveApiContext.ClientPlatform.IsWebClient();
			}
			return false;
		}
	}

	public SharePointSearchDataSource(IDelveApiContext delveApiContext)
	{
		this.delveApiContext = delveApiContext;
		dataAccessFactory = delveApiContext.DataAccessFactory;
		IHttpClient httpClient = dataAccessFactory.CreateSharePointHttpClient();
		queryExecutor = dataAccessFactory.CreateQueryExecutor(httpClient);
	}

	public async Task<IList<ContentItem>> GetMyFeed(int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_SpSearchDataSourceGetMyFeed", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			List<EdgeType> edges = new List<EdgeType>(DocumentEdgeTypes);
			if (delveApiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebBoardsTidbits))
			{
				edges.Add(EdgeType.HomeFeedAddedToBoardTidbit);
			}
			if (IncludeExternalContent)
			{
				edges.Add(EdgeType.PostedByTidbit);
				edges.Add(EdgeType.PostedTidbit);
			}
			SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
			query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
			query.SetMeGraphQueryFromEdges(EdgeType.InFeed, edges.ToArray());
			query.SetGraphQueryRankingModelFromEdge(EdgeType.InFeed, "weight");
			query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
			return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public async Task<IList<ContentItem>> GetContentSharedWith(User user, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		string alias = MiddleTierUtils.GetAlias(user.Email);
		string queryText = string.Format(CultureInfo.InvariantCulture, "and(SharedWithUsersOwsUser:|{0}@, ContentType:Document)", new object[1] { alias });
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(queryText, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SortList.Add("LastModifiedTime", SortDirection.Descending);
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetLikedContent(int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SetMeGraphQueryFromEdges(EdgeType.Liked, DocumentEdgeTypes);
		query.SetGraphQueryRankingModelFromEdge(EdgeType.Liked, "time");
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetModifiedContent(ulong actorId, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null, bool runInSeparateThread = false)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_SpSearchDataSourceGetModifiedContent", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
			query.RunInSeparateThread = runInSeparateThread;
			query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
			query.SetGraphQueryFromEdgeWithTidbits(actorId, EdgeType.Modified, IncludeExternalContent);
			query.SetGraphQueryRankingModelFromEdge(EdgeType.Modified, "time");
			query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
			query.SortList.Add("LastModifiedTime", SortDirection.Descending);
			return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public async Task<IList<ContentItem>> GetModifiedContentMultipleUsers(ulong[] actorIds, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SetGraphQueryFromEdgeWithTidbits(actorIds, EdgeType.Modified, IncludeExternalContent);
		query.SetGraphQueryRankingModelFromEdge(EdgeType.Modified, "time");
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetContentModifiedBy(User user, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null, bool runInSeparateThread = false, bool processFavorites = true, bool useDefaultSourceId = true)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_SpSearchDataSourceGetContentModifiedBy", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			string queryText = SharePointSearchQuery.GetDocumentsByAuthorAndEditorEmailsQueryText(user.Email);
			if (string.IsNullOrEmpty(queryText))
			{
				throw new ArgumentException("Null or empty e-mail query");
			}
			SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(queryText, limit, 0, addFilters: true, 0, isFillinQuery: false, excludedItemTypes, useDefaultSourceId);
			query.RunInSeparateThread = runInSeparateThread;
			query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
			query.SortList.Add("LastModifiedTime", SortDirection.Descending);
			if (processFavorites)
			{
				query.SetFavoriteEdgeGraphQuery();
			}
			return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public async Task<IList<ContentItem>> GetAttachmentsFeed(ulong actorId, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SetGraphQueryFromEdgeWithTidbits(actorId, EdgeType.Attachments, includeExternalContent: false);
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetFederatedFeedItems(int skip = 0, int limit = 130, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SetMeGraphQueryFromEdges(EdgeType.TrendingAround, new EdgeType[2]
		{
			EdgeType.Attachments,
			EdgeType.PopularAndDistant
		}, "or");
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetTrendingContent(ulong actorId, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null, string loggedInUserEmails = null)
	{
		IList<string> editorFiltersList = new List<string>();
		if (!string.IsNullOrEmpty(delveApiContext.UserName))
		{
			editorFiltersList.Add(string.Format(CultureInfo.InvariantCulture, "not(EditorOwsUser:\"{0}\")", new object[1] { delveApiContext.UserName }));
		}
		if (loggedInUserEmails != null)
		{
			foreach (string item in from email in loggedInUserEmails.Split(',')
				where !email.Equals(delveApiContext.UserName)
				select email)
			{
				editorFiltersList.Add($"not(EditorOwsUser:\"{item}\")");
			}
		}
		string queryText = string.Join(", ", editorFiltersList);
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(queryText, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SetGraphQueryFromEdgeWithTidbits(actorId, EdgeType.TrendingAround, IncludeExternalContent);
		query.SetGraphQueryRankingModelFromEdge(EdgeType.TrendingAround, "weight");
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetRelatedContent(ulong actorId, int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		string actorIdString = ((actorId != 0) ? actorId.ToString(CultureInfo.InvariantCulture) : "me");
		query.SetGraphQuery(string.Format(CultureInfo.InvariantCulture, "AND(actor({0},OR(action:{1},action:{2})),OR(actor({0},OR(action:{1},action:{2})),actor({3},OR(action:{4},action:{5},action:{6},action:{7}))))", actorIdString, 1020, 1003, "me", 1001, 1039, 1036, 1037));
		query.SetGraphRankingModel(string.Format(CultureInfo.InvariantCulture, "{{\"features\":[{{\"action\":{0},\"weight\":20000,\"function\":\"timedecay(118)\"}},{{\"action\":{0},\"weight\":12000,\"function\":\"timedecay(24)\"}},{{\"action\":{1},\"weight\":1,\"function\":\"edgeweight\"}},{{\"action\":{2},\"weight\":10000,\"function\":\"timedecay(118)\"}}],\"featureCombination\":\"sum\",\"actorCombination\":\"sum\"}}", new object[3] { 1003, 1020, 1001 }));
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetRecentlyModifiedBy(IList<ulong> actorIds, int skip, int limit = 10, IList<ContentItemType> excludedItemTypes = null)
	{
		if (!actorIds.Any())
		{
			return new ContentItem[0];
		}
		string graphQuery;
		if (actorIds.Count == 1)
		{
			graphQuery = string.Format(CultureInfo.InvariantCulture, "actor({0},action:{1})", new object[2]
			{
				actorIds.First(),
				1003
			});
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder("or(");
			foreach (ulong actorId in actorIds)
			{
				if (stringBuilder.Length > 3)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "actor({0},action:{1})", new object[2] { actorId, 1003 });
			}
			stringBuilder.Append(")");
			graphQuery = stringBuilder.ToString();
		}
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		string[] defaultSelectPropertiesOverride = new string[7] { "Title", "Path", "ContentClass", "ContentTypeId", "FileExtension", "SecondaryFileExtension", "FileType" };
		query.SetSelectProperties(includeDefaultSelectProperties: true, null, defaultSelectPropertiesOverride);
		query.SetGraphQuery(graphQuery);
		query.SetGraphQueryRankingModelFromEdge(EdgeType.Modified, "time");
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		query.SortList.Add("LastModifiedTime", SortDirection.Descending);
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetTrendingInTenant(int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SortList.Add("EventRate", SortDirection.Descending);
		query.SortList.Add("ViewsLifetimeUniqueUsers", SortDirection.Descending);
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetGroupDocuments(string documentsPath, bool includePrivateDocuments, MiddleTierQueryOptions options)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(SharePointSearchQuery.GetDocumentsByPathQueryText(documentsPath, 0uL), options.Top, options.Skip, addFilters: true, 0, isFillinQuery: false, options.ExcludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, options.SelectProperties);
		if (includePrivateDocuments)
		{
			query.SetEnableDynamicGroups();
		}
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetDocumentsForActivityTags(List<ulong> activityTagIds, string queryFilter, int skip, int limit = 50, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(queryFilter, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		if (activityTagIds.Count == 1)
		{
			query.SetGraphQuery(string.Format(CultureInfo.InvariantCulture, "or(actor({0},action:{1}),and(actor({0},action:{1}),actor(me,action:{2})))", new object[3]
			{
				activityTagIds[0],
				1045,
				1050
			}));
		}
		else
		{
			string text = string.Format(CultureInfo.InvariantCulture, "or(");
			StringBuilder stringBuilder = new StringBuilder("or(");
			foreach (ulong activityTagId in activityTagIds)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "actor({0},action:{1}),", new object[2] { activityTagId, 1045 });
			}
			if (1 <= stringBuilder.Length)
			{
				stringBuilder.Length--;
			}
			object obj = text;
			text = string.Concat(obj, stringBuilder, string.Format(CultureInfo.InvariantCulture, "),and("), stringBuilder, string.Format(CultureInfo.InvariantCulture, "),actor(me,action:{0})))", new object[1] { 1050 }));
			query.SetGraphQuery(text);
		}
		query.SetGraphRankingModel(string.Format(CultureInfo.InvariantCulture, "action:{0},weight:{1},edgeFunc:time,mergeFunc:max", new object[2] { 1045, 1 }));
		query.ForceSetIncludeExternalContent();
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<User>> GetPeopleForActivityTags(ulong[] activityTagIds, int skip, int limit = 50)
	{
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(null, limit, skip);
		query.SetSelectProperties(includeDefaultSelectProperties: true, null);
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		string graphQuery = SharePointSearchQuery.CreatePeopleForActivityTagsGraphQueryText(activityTagIds);
		query.SetGraphQuery(graphQuery);
		query.SetGraphRankingModel(string.Format(CultureInfo.InvariantCulture, "action:{0},weight:{1},edgeFunc:time,mergeFunc:max", new object[2] { 1059, 1 }));
		query.ForceSetIncludeExternalContent();
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParsePeople();
	}

	public async Task<SearchResult<ContentItem>> GetDocumentsByQueryText(string queryText, MiddleTierQueryOptions options, int lcid = 0)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(queryText, options.Top, options.Skip, addFilters: false, lcid, isFillinQuery: true, options.ExcludedItemTypes);
		query.SetFavoriteEdgeGraphQuery();
		query.SetSelectProperties(includeDefaultSelectProperties: true, options.SelectProperties);
		SharePointSearchResult searchResult = await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false);
		IList<ContentItem> contentItems = searchResult.ParseContentItems();
		return new SearchResult<ContentItem>
		{
			TotalCount = searchResult.TotalResultCount,
			Count = searchResult.ResultCount,
			Offset = options.Skip,
			Results = (contentItems ?? ((IList<ContentItem>)new ContentItem[0])),
			QueryText = queryText
		};
	}

	public async Task<SearchResult<ActivityTag>> GetActivityTagsByQueryText(string queryText, int limit)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(SharePointSearchQuery.CreateActivityTagSearchingQueryText(queryText), limit, 0, addFilters: false);
		query.SetSelectProperties(includeDefaultSelectProperties: true, ActivityTag.SelectProperties);
		query.ForceSetIncludeExternalContent();
		SharePointSearchResult searchResult = await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false);
		return new SearchResult<ActivityTag>
		{
			TotalCount = searchResult.TotalResultCount,
			Count = searchResult.ResultCount,
			Offset = 0,
			Results = (searchResult.ParseActivityTags() ?? ((IList<ActivityTag>)new ActivityTag[0])),
			QueryText = queryText
		};
	}

	public async Task<IList<ActivityTag>> GetFollowedActivityTags(int limit)
	{
		return await GetPersonActivityTags(limit, EdgeType.ActivityTagFollow, "me").ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IList<ActivityTag>> GetWorkingOnActivityTags(int limit, string userId)
	{
		return await GetPersonActivityTags(limit, EdgeType.TaggedWith, userId).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IList<ContentItem>> GetFavoriteDocuments(int skip, int limit = 10, string[] selectProperties = null, IList<ContentItemType> excludedItemTypes = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, skip, addFilters: true, 0, isFillinQuery: false, excludedItemTypes);
		query.QueryTemplate = SharePointSearchQuery.CreateActivityTagSearchingQueryText(null, publicTags: false);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.SetGraphQueryRankingModelFromEdge(EdgeType.ActivityTagFollow, "time");
		query.SetMeGraphQueryFromEdges(EdgeType.ActivityTagFollow, new EdgeType[0]);
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		query.ForceSetIncludeExternalContent();
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<User> GetPersonByAadObjectId(Guid aadObjectId, SharePointPersonProperties properties = SharePointPersonProperties.Self, int orgQueryLimit = 50)
	{
		ValidatePropertiesOfPersonQuery(properties);
		string queryText = SharePointSearchQuery.GetPersonByAadObjectIdQueryText(new List<Guid> { aadObjectId });
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(queryText);
		User user = await GetUserFromQuery(query, "aadObjectId", aadObjectId).ConfigureAwait(continueOnCapturedContext: false);
		if (user != null && properties != SharePointPersonProperties.Self)
		{
			await GetPersonsOrganization(user, orgQueryLimit, properties).ConfigureAwait(continueOnCapturedContext: false);
		}
		return user;
	}

	public async Task<User> GetPersonById(ulong actorId, SharePointPersonProperties properties = SharePointPersonProperties.Self, int orgQueryLimit = 50)
	{
		ValidatePropertiesOfPersonQuery(properties);
		User user;
		if (properties.HasFlag(SharePointPersonProperties.Self))
		{
			string accountNameToValidate = null;
			SharePointSearchQuery query;
			if (actorId == 0)
			{
				query = dataAccessFactory.CreatePersonQuery();
				if (delveApiContext.ClientPlatform.IsWebClient() && delveApiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebHybrid))
				{
					query.QueryTemplate = "AccountName:{user.preferredname}";
				}
				else
				{
					IIdentity identity = Thread.CurrentPrincipal.Identity;
					CreatePersonMeQuery(identity, query, out accountNameToValidate);
				}
			}
			else
			{
				query = dataAccessFactory.CreatePersonQuery("IndexDocId:" + actorId);
			}
			user = await GetUserFromQuery(query, "actorId", actorId, accountNameToValidate).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			user = new User
			{
				ActorId = actorId
			};
		}
		if (user != null)
		{
			if (actorId == 0)
			{
				user.IsMe = true;
			}
			if (properties != SharePointPersonProperties.Self)
			{
				await GetPersonsOrganization(user, orgQueryLimit, properties).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return user;
	}

	public async Task<ContentItem> GetDocumentById(ulong docId, string[] selectProperties = null)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery("IndexDocId:" + docId, 100, 0, addFilters: false);
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		IList<ContentItem> docs = (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
		if (docs.Count == 0)
		{
			ULS.SendTraceTag(7386402u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No documents found for docId {0}.", docId);
			return null;
		}
		if (docs.Count > 1)
		{
			ULS.SendTraceTag(7386403u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Found {0} documents with docId {1}. Expected 1.", docs.Count, docId);
		}
		return docs[0];
	}

	public async Task<IList<ContentItem>> GetDocuments(List<ulong> docIds, List<string> docPaths, List<string> docUniqueIds, string[] selectProperties)
	{
		SharePointSearchQuery query;
		if (docIds != null)
		{
			IDataAccessFactory obj = dataAccessFactory;
			string queryText = SharePointSearchQuery.CreateIndexPropertiesContentQuery(docIds, "IndexDocId");
			bool addFilters = false;
			query = obj.CreateContentQuery(queryText, docIds.Count, 0, addFilters);
		}
		else if (docPaths != null)
		{
			IDataAccessFactory obj2 = dataAccessFactory;
			string queryText2 = SharePointSearchQuery.CreateIndexPropertiesContentQuery(docPaths, "Path");
			bool addFilters2 = false;
			query = obj2.CreateContentQuery(queryText2, docPaths.Count, 0, addFilters2);
		}
		else
		{
			if (docUniqueIds == null)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.GetDocumentsFailed, "Invalid input parameters");
			}
			IDataAccessFactory obj3 = dataAccessFactory;
			string queryText3 = SharePointSearchQuery.CreateIndexPropertiesContentQuery(docUniqueIds, "UniqueId");
			bool addFilters3 = false;
			query = obj3.CreateContentQuery(queryText3, docUniqueIds.Count, 0, addFilters3);
		}
		query.SetSelectProperties(includeDefaultSelectProperties: true, selectProperties);
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public async Task<IList<ContentItem>> GetDocumentRecommendations(string path, ulong documentIdToExclude, MiddleTierQueryOptions options)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(SharePointSearchQuery.GetDocumentsByPathQueryText(path, documentIdToExclude), options.Top, options.Skip, addFilters: true, 0, isFillinQuery: false, options.ExcludedItemTypes);
		query.SetSelectProperties(includeDefaultSelectProperties: true, options.SelectProperties);
		query.SortList.Add("ViewsRecent", SortDirection.Descending);
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseContentItems();
	}

	public Task<User> GetUserMe()
	{
		return GetPersonById(0uL);
	}

	public async Task<IList<User>> GetPeopleById(IList<ulong> actorIds, int limit = 10)
	{
		string queryText = SharePointSearchQuery.CreateIndexDocIdsPeopleQuery(actorIds);
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(queryText, limit);
		IList<User> users = (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParsePeople();
		return users ?? ((IList<User>)new User[0]);
	}

	public async Task<IList<User>> GetPeopleByEmail(IList<string> emails, int limit = 10, bool searchAllEmailProperties = false)
	{
		string queryText = SharePointSearchQuery.GetPersonByEmailQueryText(emails, searchAllEmailProperties);
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(queryText, limit);
		IList<User> users = (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParsePeople();
		return users ?? ((IList<User>)new User[0]);
	}

	public async Task<SearchResult<User>> GetPeopleByPartialName(string name, int limit = 10, int offset = 0, int lcid = 0, params string[] excludeIds)
	{
		string partialNameQueryText = SharePointSearchQuery.GetPersonByPartialNameKQLQueryText(name, excludeIds);
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(partialNameQueryText, limit, offset, null, lcid);
		query.EnableNicknames = true;
		SharePointSearchResult searchResult = await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false);
		IList<User> users = searchResult.ParsePeople();
		return new SearchResult<User>
		{
			TotalCount = searchResult.TotalResultCount,
			Count = searchResult.ResultCount,
			Offset = offset,
			Results = (users ?? ((IList<User>)new User[0])),
			QueryText = name
		};
	}

	public async Task<IList<User>> GetPeopleRelevantToMe(int limit = 10)
	{
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(null, limit);
		query.SetMeGraphQueryFromEdges(EdgeType.PeopleRelation, null);
		query.SetGraphQueryRankingModelFromEdge(EdgeType.PeopleRelation, "weight");
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		IList<User> users = (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParsePeople();
		return users ?? ((IList<User>)new User[0]);
	}

	public async Task<IDictionary<ulong, IList<string>>> GetTagsForItems(IList<ulong> docIds)
	{
		return (await FetchTagsForItems(docIds))?.ParseTags();
	}

	public async Task<IList<Edge>> GetTagsAsEdgesForItems(IList<ulong> docIds)
	{
		return (await FetchTagsForItems(docIds))?.ParseTagEdges();
	}

	public async Task<ActivityTag> GetActivityTagByTitle(string title, bool onlyFollowed)
	{
		string normalizedTitle = HttpUtility.UrlEncode(title.ToUpper());
		string queryText = $"Path:\"TAG://PUBLIC/?NAME={normalizedTitle}\"";
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(queryText, 1, 0, addFilters: false, 0, isFillinQuery: false, null, useDefaultSourceId: false);
		query.ForceSetIncludeExternalContent();
		if (onlyFollowed)
		{
			query.SetMeGraphQueryFromEdges(EdgeType.ActivityTagFollow, new EdgeType[0]);
		}
		else
		{
			query.SetGraphRankingModel("0c77ded8-c3ef-466d-929d-905670ea1d72");
		}
		ulong? tagId = (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseActivityTagId();
		if (tagId.HasValue)
		{
			ActivityTag activityTag = new ActivityTag();
			activityTag.Id = tagId.Value;
			activityTag.Title = title;
			return activityTag;
		}
		return null;
	}

	private async Task<IList<ActivityTag>> GetPersonActivityTags(int limit, EdgeType edgeType, string userId)
	{
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, limit, 0, addFilters: false);
		query.QueryTemplate = SharePointSearchQuery.CreateActivityTagSearchingQueryText();
		query.SetSelectProperties(includeDefaultSelectProperties: true, ActivityTag.SelectProperties);
		query.SetGraphQueryRankingModelFromEdge(edgeType, "time");
		query.SetGraphQueryFromEdges(userId, edgeType);
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
		query.ForceSetIncludeExternalContent();
		return (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseActivityTags();
	}

	private async Task<SharePointSearchResult> FetchTagsForItems(IList<ulong> docIds)
	{
		if (docIds == null || docIds.Count == 0)
		{
			return null;
		}
		SharePointSearchQuery query = dataAccessFactory.CreateContentQuery(null, 100, 0, addFilters: false);
		query.SetSelectProperties(includeDefaultSelectProperties: false, new string[1] { "Edges" });
		query.ForceSetIncludeExternalContent();
		if (docIds.Count == 1)
		{
			query.SetGraphQuery(string.Format(CultureInfo.InvariantCulture, "actor({0},action:{1})", new object[2]
			{
				docIds[0],
				1046
			}));
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder("or(");
			foreach (ulong docId in docIds)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "actor({0},action:{1}),", new object[2] { docId, 1046 });
			}
			if (1 <= stringBuilder.Length)
			{
				stringBuilder.Length--;
			}
			stringBuilder.Append(")");
			query.SetGraphQuery(stringBuilder.ToString());
		}
		string graphRankingModel = string.Format(CultureInfo.InvariantCulture, "action:{0},weight:{1},edgeFunc:time,mergeFunc:max", new object[2] { 1046, 1 });
		query.SetGraphRankingModel(graphRankingModel);
		return await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task GetPersonsOrganization(User user, int limit, SharePointPersonProperties personProperties)
	{
		SharePointSearchQuery query = dataAccessFactory.CreatePersonQuery(null, limit);
		SharePointSearchQuery.CreatePersonsOrganizationQuery(query, user, personProperties);
		(await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParseOrgData(user, personProperties);
	}

	private async Task<User> GetUserFromQuery(SharePointSearchQuery query, string propName, object propValue, string accountNameToValidate = null)
	{
		IList<User> users = (await queryExecutor.ExecuteQueryAsync(query).ConfigureAwait(continueOnCapturedContext: false)).ParsePeople();
		if (users == null || !users.Any())
		{
			ULS.SendTraceTag(7386398u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No user found by querying property {0}.", propName);
			return null;
		}
		if (users.Count > 1)
		{
			ULS.SendTraceTag(7386399u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Found {0} people by querying property {1}. Expected 1.", users.Count, propName);
		}
		if (!string.IsNullOrEmpty(accountNameToValidate))
		{
			return LocateCorrectUserFromAccountName(users, accountNameToValidate);
		}
		return users[0];
	}

	private static void ValidatePropertiesOfPersonQuery(SharePointPersonProperties properties)
	{
		if (properties == SharePointPersonProperties.None)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InvalidPersonQuery, "Invalid person query.");
		}
	}

	private static void CreatePersonMeQuery(IIdentity identity, SharePointSearchQuery query, out string accountName)
	{
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null && ((IIdentity)val).IsAuthenticated)
		{
			string name = identity.Name;
			if (!string.IsNullOrEmpty(name))
			{
				accountName = GetPlainAccountName(name);
				string userName = GetUserName(accountName);
				if (!string.IsNullOrEmpty(userName))
				{
					ULS.SendTraceTag(7907235u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Looking up user by UserName property using query");
					query.QueryText = string.Format(CultureInfo.InvariantCulture, "UserName:\"{0}\"", new object[1] { userName });
					return;
				}
				ULS.SendTraceTag(7907264u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No username could be extracted from principal identity");
			}
		}
		accountName = null;
		ULS.SendTraceTag(7907265u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Looking up user by AccountName property using template");
		query.QueryTemplate = "AccountName:{user.accountname}";
	}

	private static string GetPlainAccountName(string identity)
	{
		return GetRightMostChunk(identity, '|').ToLowerInvariant();
	}

	private static string GetUserName(string accountName)
	{
		return GetRightMostChunk(accountName, '\\').ToLowerInvariant();
	}

	private static string GetRightMostChunk(string input, char separator)
	{
		string[] array = input.Split(separator);
		return array[array.Length - 1];
	}

	private static User LocateCorrectUserFromAccountName(IEnumerable<User> users, string accountNameToValidate)
	{
		User user = null;
		foreach (User user2 in users)
		{
			if (string.IsNullOrEmpty(user2.AccountName))
			{
				ULS.SendTraceTag(7907266u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "User with ID={0} is missing account name", user2.Id);
				continue;
			}
			string plainAccountName = GetPlainAccountName(user2.AccountName);
			if (plainAccountName.Equals(accountNameToValidate, StringComparison.InvariantCultureIgnoreCase) && (user == null || user2.ActorId > user.ActorId))
			{
				user = user2;
			}
		}
		if (user == null)
		{
			ULS.SendTraceTag(7907267u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No user found with matching account name");
		}
		return user;
	}
}
