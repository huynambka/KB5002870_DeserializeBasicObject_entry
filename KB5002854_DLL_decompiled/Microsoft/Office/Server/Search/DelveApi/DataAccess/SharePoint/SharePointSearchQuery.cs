using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal class SharePointSearchQuery
{
	public const string MeActorId = "me";

	public const string WorkEmailProperty = "WorkEmail";

	public const string KqlOrOperator = "OR";

	public const string FqlOrOperator = "or";

	public const string EdgeWeightRankModel = "0c77ded8-c3ef-466d-929d-905670ea1d72";

	protected const string GraphQueryPropertyName = "GraphQuery";

	protected const string GraphQueryEnableLegacyPropertyName = "EnableLegacySPOGraph";

	protected const string GraphRankingModelPropertyName = "GraphRankingModel";

	protected const string PersonSearchSourceId = "b09a7990-05ea-4af9-81ef-edfab16c4e31";

	protected const string LocalSharepointSearchSourceId = "8413cd39-2156-4e00-b54d-11efd9abdb89";

	protected const string PeopleSuggestionsRankingModel = "d9bfb1a1-9036-4627-83b2-bbd9983ac8a1";

	protected const string AuthorOwsUserProperty = "AuthorOwsUser";

	protected const string EditorOwsUserProperty = "EditorOwsUser";

	protected const string UserNameProperty = "UserName";

	protected const string AadObjectIdProperty = "AadObjectId";

	protected const string TitleBasedSummariesPropertyName = "TitleBasedSummaries";

	protected const string GraphRestrictionModePropertyName = "GraphRestrictionMode";

	protected const string IncludeExternalContentPropertyName = "IncludeExternalContent";

	protected const string EnableDynamicGroupsPropertyName = "EnableDynamicGroups";

	protected const int DefaultRowLimit = 100;

	private const string PreferredNameProperty = "PreferredName";

	private const string UserNamePrefix = "i:0#.f|membership|";

	private const bool UseFqlConst = false;

	private readonly Regex invalidCharactersRegex = new Regex("[\\^#%&$€\\'\\*:<>\\?/\\{\\|\\}]");

	private static readonly HashSet<string> ValidGraphJoinOperations = new HashSet<string> { "and", "or" };

	private readonly IDictionary<string, string> properties = new Dictionary<string, string>();

	private readonly IDictionary<string, SortDirection> sortList = new Dictionary<string, SortDirection>();

	protected internal static readonly List<string> FillinQueryHitHighlightedProperties = new List<string> { "Title", "editorowsuser", "authorowsuser" };

	protected internal static readonly string[] DocumentSelectProperties = Enum.GetNames(typeof(DocumentSelectProperties));

	protected internal static readonly string[] PersonSelectProperties = Enum.GetNames(typeof(PersonSelectProperties));

	private readonly string[] propertiesToEscape = new string[2] { "GraphQuery", "GraphRankingModel" };

	private static readonly Dictionary<SharePointPersonProperties, EdgeType> PersonPropertyToEdgeMap = new Dictionary<SharePointPersonProperties, EdgeType>
	{
		{
			SharePointPersonProperties.Peers,
			EdgeType.OrgColleague
		},
		{
			SharePointPersonProperties.Directs,
			EdgeType.OrgDirect
		},
		{
			SharePointPersonProperties.Manager,
			EdgeType.OrgManager
		},
		{
			SharePointPersonProperties.RelatedPeople,
			EdgeType.PeopleRelation
		},
		{
			SharePointPersonProperties.WorkingWith,
			EdgeType.WorkingWith
		}
	};

	private static readonly SharePointPersonProperties[] PersonProperties = new SharePointPersonProperties[6]
	{
		SharePointPersonProperties.Manager,
		SharePointPersonProperties.Directs,
		SharePointPersonProperties.Peers,
		SharePointPersonProperties.WorkingWith,
		SharePointPersonProperties.BothWorkWith,
		SharePointPersonProperties.RelatedPeople
	};

	public string QueryText { get; set; }

	public string QueryTemplate { get; set; }

	public string RankingModelId { get; set; }

	protected internal List<string> DefaultSelectProperties { get; private set; }

	public List<string> AdditionalSelectProperties { get; private set; }

	public List<string> HitHighlightedProperties { get; private set; }

	public IDictionary<string, string> Properties => properties;

	public IDictionary<string, SortDirection> SortList => sortList;

	public int RowLimit { get; set; }

	public int StartRow { get; set; }

	public string SourceId { get; set; }

	public bool TrimDuplicates { get; set; }

	public bool UseFql { get; set; }

	public bool EnableNicknames { get; set; }

	public bool RunInSeparateThread { get; set; }

	public string ClientType { get; set; }

	public int LCID { get; set; }

	public SharePointSearchQuery()
	{
		DefaultSelectProperties = new List<string>();
	}

	public static string GetPersonByEmailQueryText(IEnumerable<string> emailAddresses, bool searchAllEmailProperties)
	{
		if (emailAddresses == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		foreach (string item in emailAddresses.Where((string email) => !string.IsNullOrWhiteSpace(email)))
		{
			list.Add(string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { item.ToLowerInvariant() }));
		}
		List<Tuple<string, string>> list2 = new List<Tuple<string, string>>();
		list2.Add(new Tuple<string, string>("UserName", "OR"));
		List<Tuple<string, string>> list3 = list2;
		if (searchAllEmailProperties)
		{
			list3.Add(new Tuple<string, string>("WorkEmail", "OR"));
		}
		return CreateQueryTextForManagedProperties(list3, list, "OR", useFql: false);
	}

	public static string GetPersonByAadObjectIdQueryText(IEnumerable<Guid> aadObjectIds)
	{
		if (aadObjectIds == null)
		{
			return string.Empty;
		}
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		list.Add(new Tuple<string, string>("AadObjectId", "OR"));
		List<Tuple<string, string>> managedPropertiesAndQueryOperators = list;
		return CreateQueryTextForManagedProperties(managedPropertiesAndQueryOperators, aadObjectIds.Select((Guid g) => g.ToString()).ToList(), "OR", useFql: false);
	}

	public static string CreateQueryTextForManagedProperties(List<Tuple<string, string>> managedPropertiesAndQueryOperators, List<string> queryStrings, string finalOperator, bool useFql)
	{
		if (managedPropertiesAndQueryOperators == null || !managedPropertiesAndQueryOperators.Any() || queryStrings == null || !queryStrings.Any() || string.IsNullOrWhiteSpace(finalOperator))
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		foreach (Tuple<string, string> managedPropertiesAndQueryOperator in managedPropertiesAndQueryOperators)
		{
			if (managedPropertiesAndQueryOperator != null)
			{
				string item = managedPropertiesAndQueryOperator.Item1;
				string item2 = managedPropertiesAndQueryOperator.Item2;
				if (!string.IsNullOrWhiteSpace(item) && !string.IsNullOrWhiteSpace(item2))
				{
					list.Add(CreateQueryTextForManagedProperty(item, queryStrings, item2, useFql));
				}
			}
		}
		if (useFql)
		{
			string text = string.Join(", ", list);
			if (list.Count() <= 1)
			{
				return text;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2] { finalOperator, text });
		}
		return string.Join(" " + finalOperator + " ", list);
	}

	public static string CreateQueryTextForManagedProperty(string managedProperty, List<string> queryStrings, string queryOperator, bool useFql)
	{
		if (string.IsNullOrWhiteSpace(managedProperty) || queryStrings == null || string.IsNullOrWhiteSpace(queryOperator))
		{
			return string.Empty;
		}
		List<string> list = (from queryString in queryStrings.Distinct()
			where !string.IsNullOrWhiteSpace(queryString)
			select queryString).ToList();
		if (!list.Any())
		{
			return string.Empty;
		}
		if (useFql)
		{
			if (!string.IsNullOrEmpty(managedProperty) && string.Compare(managedProperty.ToLower(), "contentclass", StringComparison.Ordinal) == 0)
			{
				list = list.Select((string x) => string.Format(CultureInfo.InvariantCulture, "{0}*", new object[1] { x })).ToList();
			}
			string text = string.Join(", ", list);
			if (list.Count() <= 1)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { managedProperty, text });
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}({2})", new object[3] { managedProperty, queryOperator, text });
		}
		string separator = $" {queryOperator} {managedProperty}:";
		return $"({managedProperty}:{string.Join(separator, list)})";
	}

	public static string GetPersonByPartialNameKQLQueryText(string partialName, params string[] excludedIds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("-\"sps-usertype\":1 AND -\"sps-hidefromaddresslists\":1");
		long[] array = new long[7] { 4L, 16L, 32L, 8589934592L, 17179869184L, 34359738368L, 2199023255552L };
		long[] array2 = array;
		foreach (long num in array2)
		{
			stringBuilder.AppendFormat(" AND -\"sps-recipienttypedetails\":{0}", num);
		}
		stringBuilder.Append(" AND ");
		if (string.IsNullOrEmpty(partialName))
		{
			stringBuilder.Append("PreferredName:*");
			return stringBuilder.ToString();
		}
		string[] array3 = partialName.Split(' ');
		stringBuilder.AppendFormat("(({0} OR (", partialName);
		for (int j = 0; j < array3.Length; j++)
		{
			if (j > 0)
			{
				stringBuilder.Append(" OR ");
			}
			stringBuilder.AppendFormat("{0}*", array3[j].Trim());
		}
		stringBuilder.Append(")) AND (");
		for (int k = 0; k < array3.Length; k++)
		{
			if (k > 0)
			{
				stringBuilder.Append(" AND ");
			}
			stringBuilder.AppendFormat("{0}:{1}*", "PreferredName", array3[k].Trim());
		}
		stringBuilder.Append(")");
		if (excludedIds != null)
		{
			foreach (string arg in excludedIds)
			{
				stringBuilder.AppendFormat(" AND -IndexDocId:{0}", arg);
			}
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string GetDocumentsByAuthorAndEditorEmailsQueryText(params string[] emails)
	{
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		list.Add(new Tuple<string, string>("AuthorOwsUser", "or"));
		list.Add(new Tuple<string, string>("EditorOwsUser", "or"));
		List<Tuple<string, string>> managedPropertiesAndOperators = list;
		return GetDocumentsByEmailsQueryText(managedPropertiesAndOperators, emails);
	}

	public static string GetDocumentsByEditorEmailsQueryText(params string[] emails)
	{
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		list.Add(new Tuple<string, string>("EditorOwsUser", "or"));
		List<Tuple<string, string>> managedPropertiesAndOperators = list;
		return GetDocumentsByEmailsQueryText(managedPropertiesAndOperators, emails);
	}

	private static string GetDocumentsByEmailsQueryText(List<Tuple<string, string>> managedPropertiesAndOperators, params string[] emails)
	{
		if (emails == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		foreach (string item in emails.Where((string email) => !string.IsNullOrWhiteSpace(email)))
		{
			list.Add(item.Contains('@') ? string.Format("\"{0}{1}\"", "i:0#.f|membership|", item) : item);
		}
		return CreateQueryTextForManagedProperties(managedPropertiesAndOperators, list, "or", useFql: true);
	}

	public static string GetDocumentsByPathQueryText(string documentsPath, ulong documentIdToExclude = 0uL)
	{
		if (string.IsNullOrEmpty(documentsPath))
		{
			return string.Empty;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "Path:\"{0}\"", new object[1] { documentsPath });
		if (documentIdToExclude != 0)
		{
			text = string.Format(CultureInfo.InvariantCulture, "and(not(IndexDocId:{0}), {1})", new object[2] { documentIdToExclude, text });
		}
		return text;
	}

	public static SharePointSearchQuery CreatePersonQuery<T>(IDelveApiContext apiContext, string queryText = null, int rowLimit = 100, int startRow = 0, string[] selectProperties = null, int lcid = 0) where T : SharePointSearchQuery, new()
	{
		SharePointSearchQuery sharePointSearchQuery = new T();
		sharePointSearchQuery.InitializePersonQuery(queryText, rowLimit, startRow, selectProperties);
		sharePointSearchQuery.SourceId = "b09a7990-05ea-4af9-81ef-edfab16c4e31";
		sharePointSearchQuery.RankingModelId = "d9bfb1a1-9036-4627-83b2-bbd9983ac8a1";
		sharePointSearchQuery.LCID = lcid;
		sharePointSearchQuery.ClientType = apiContext.ClientType;
		sharePointSearchQuery.TrimDuplicates = false;
		return sharePointSearchQuery;
	}

	internal static string CreatePeopleForActivityTagsGraphQueryText(ulong[] activityTagIds)
	{
		string text = string.Join(",", activityTagIds.Select((ulong activityTagId) => string.Format(CultureInfo.InvariantCulture, "actor({0},action:{1})", new object[2] { activityTagId, 1059 })).ToArray());
		if (activityTagIds.Length == 1)
		{
			return text;
		}
		return "or(" + text + ")";
	}

	public static SharePointSearchQuery CreateContentQuery<T>(IDelveApiContext apiContext, string queryText = null, int rowLimit = 100, int startRow = 0, bool addFilters = true, int cultureId = 0, bool isFillinQuery = false, IList<ContentItemType> excludedItemTypes = null, bool useDefaultSourceId = true) where T : SharePointSearchQuery, new()
	{
		HttpContext requestContext = apiContext.RequestContext;
		string filter = new SharePointSearchQueryFilter(apiContext.FlightConfiguration, requestContext.GetDelveClientPlatform()).GetFilter(excludedItemTypes);
		string queryTemplate = null;
		List<string> hitHighlightedProperties = null;
		if (isFillinQuery)
		{
			queryText = CreatePrefixQueryText(queryText);
			queryTemplate = $"and({{searchTerms}}, {filter})";
			hitHighlightedProperties = new List<string>(FillinQueryHitHighlightedProperties);
		}
		else if (addFilters)
		{
			filter = new SharePointSearchQueryFilter(apiContext.FlightConfiguration, requestContext.GetDelveClientPlatform()).GetFilter(excludedItemTypes);
			queryText = (string.IsNullOrWhiteSpace(queryText) ? filter : string.Format(CultureInfo.InvariantCulture, "and({0}, {1})", new object[2] { queryText, filter }));
		}
		SharePointSearchQuery sharePointSearchQuery = new T();
		sharePointSearchQuery.InitializeContentQuery(queryText, rowLimit, startRow, apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebExternalContent), cultureId, useDefaultSourceId);
		sharePointSearchQuery.QueryTemplate = queryTemplate;
		sharePointSearchQuery.HitHighlightedProperties = hitHighlightedProperties;
		sharePointSearchQuery.ClientType = apiContext.ClientType;
		sharePointSearchQuery.TrimDuplicates = true;
		return sharePointSearchQuery;
	}

	public static string CreateActivityTagSearchingQueryText(string queryText = null, bool publicTags = true)
	{
		string text = (publicTags ? "Path:\"TAG://PUBLIC/?NAME=*\"" : "NOT(Path:\"TAG://PUBLIC/?NAME=*\")");
		if (string.IsNullOrEmpty(queryText))
		{
			return text;
		}
		string[] terms = WordSeparator.Tokenize(queryText);
		string text2 = CreateInnerActivityTagFQLQueryText(terms);
		return string.Format(CultureInfo.InvariantCulture, "and({0}, {1})", new object[2] { text, text2 });
	}

	public static string CreateIndexDocIdsPeopleQuery(IList<ulong> docIds)
	{
		return CreatePropertyConstraintRange("IndexDocId", docIds, " OR ");
	}

	public static string CreateIndexPropertiesContentQuery<T>(IList<T> tokens, string propertyName)
	{
		if (tokens.Count == 0)
		{
			throw new ArgumentException("CreateIndexPropertiesContentQuery tokens cannot be empty");
		}
		string text;
		switch (propertyName)
		{
		case "IndexDocId":
		case "UniqueId":
			text = CreatePropertyConstraintRange(propertyName, tokens, ",");
			break;
		case "Path":
		{
			IEnumerable<string> values = tokens.Select((T path) => string.Format(CultureInfo.InvariantCulture, "Path:\"{0}\"", new object[1] { path }));
			text = string.Join(",", values);
			break;
		}
		default:
			throw new ArgumentException("CreateIndexPropertiesContentQuery invalid propertyName");
		}
		if (tokens.Count != 1)
		{
			return string.Format(CultureInfo.InvariantCulture, "or({0})", new object[1] { text });
		}
		return text;
	}

	internal virtual object InternalGetQuery()
	{
		return ToUrlString();
	}

	protected virtual void InitializeContentQuery(string queryText, int rowLimit, int startRow, bool includeExternalContent, int cultureId = 0, bool useDefaultSourceId = true)
	{
		QueryText = queryText ?? "*";
		RowLimit = rowLimit;
		StartRow = startRow;
		LCID = cultureId;
		UseFql = true;
		Properties.Add("TitleBasedSummaries", "true");
		if (includeExternalContent)
		{
			Properties.Add("IncludeExternalContent", "true");
		}
		if (!useDefaultSourceId)
		{
			SourceId = "8413cd39-2156-4e00-b54d-11efd9abdb89";
		}
	}

	protected virtual void InitializePersonQuery(string queryText, int rowLimit, int startRow, string[] additionalSelectProperties)
	{
		QueryText = queryText ?? "*";
		RowLimit = rowLimit;
		StartRow = startRow;
		UseFql = false;
		SourceId = "b09a7990-05ea-4af9-81ef-edfab16c4e31";
		RankingModelId = "d9bfb1a1-9036-4627-83b2-bbd9983ac8a1";
		DefaultSelectProperties.AddRange(PersonSelectProperties);
		if (additionalSelectProperties != null)
		{
			DefaultSelectProperties.AddRange(additionalSelectProperties.Except(PersonSelectProperties).ToArray());
			AdditionalSelectProperties = additionalSelectProperties.ToList();
		}
	}

	public void SetMeGraphQueryFromEdges(EdgeType edge, EdgeType[] extraEdges, string joinOperation = "and")
	{
		SetGraphQuery(CreateGraphQueryFromEdges("me", edge, extraEdges, joinOperation));
	}

	public void SetFavoriteEdgeGraphQuery()
	{
		SetGraphQuery(string.Format(CultureInfo.InvariantCulture, "actor(me,action:{0})", new object[1] { 1050 }));
		Properties.Add("GraphRestrictionMode", "false");
	}

	public void SetGraphQueryFromEdgesWithAlternativeActorEdge(string primaryKey, EdgeType primaryEdge, EdgeType meEdge, params EdgeType[] extraEdges)
	{
		string text = CreateGraphQueryFromEdges(primaryKey, primaryEdge, extraEdges);
		text = string.Format(CultureInfo.InvariantCulture, "or({0},and(actor({1},action:{2}),actor({3},action:{4})))", text, primaryKey, (int)primaryEdge, "me", (int)meEdge);
		SetGraphQuery(text);
	}

	public void SetGraphQuery(string graphQuery)
	{
		Properties.Add("GraphQuery", graphQuery);
		Properties.Add("EnableLegacySPOGraph", "true");
	}

	public void SetGraphQueryRankingModelFromEdge(EdgeType edge, string edgeFunc)
	{
		string graphRankingModel = string.Format(CultureInfo.InvariantCulture, "action:{0},weight:1,edgeFunc:{1},mergeFunc:max", new object[2]
		{
			(int)edge,
			edgeFunc
		});
		SetGraphRankingModel(graphRankingModel);
	}

	public void SetGraphQueryFromEdges(string actorId, EdgeType edge, params EdgeType[] edges)
	{
		SetGraphQueryFromEdgesWithAlternativeActorEdge(actorId, edge, EdgeType.Liked, edges.Where((EdgeType x) => x != EdgeType.Liked).ToArray());
	}

	public void SetGraphQueryFromEdgeWithTidbits(ulong actorId, EdgeType edgeType, bool includeExternalContent)
	{
		SetGraphQueryFromEdgeWithTidbits(new ulong[1] { actorId }, edgeType, includeExternalContent);
	}

	public void SetGraphQueryFromEdgeWithTidbits(ulong[] actorIds, EdgeType edgeType, bool includeExternalContent)
	{
		string text = string.Empty;
		foreach (ulong actorId in actorIds)
		{
			text = text + CreateGraphQueryFromEdgeWithTidbits(actorId, edgeType, includeExternalContent) + ",";
		}
		text = text.TrimEnd(',');
		if (actorIds.Length > 1)
		{
			text = $"or({text})";
		}
		SetGraphQuery(text);
	}

	private string CreateGraphQueryFromEdgeWithTidbits(ulong actorId, EdgeType edgeType, bool includeExternalContent)
	{
		if (includeExternalContent)
		{
			if (actorId == 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "or(and(actor(me,action:{0}),actor(me,or(action:{0},action:{1},action:{2},action:{3},action:{4},action:{5},action:{6}))),actor(me,action:{5}))", (int)edgeType, 1039, 1037, 1036, 1050, 1047, 1048);
			}
			return string.Format(CultureInfo.InvariantCulture, "or(actor({0},action:{1}),or(and(actor({0},action:{1}),actor(me,or(action:{2},action:{3},action:{4},action:{5},action:{6},action:{7}))),actor({0},action:{6})))", actorId, (int)edgeType, 1039, 1037, 1036, 1050, 1047, 1048);
		}
		if (actorId == 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "and(actor(me,action:{0}),actor(me,or(action:{0},action:{1},action:{2},action:{3},action:{4})))", (int)edgeType, 1039, 1037, 1036, 1050);
		}
		return string.Format(CultureInfo.InvariantCulture, "or(actor({0},action:{1}),and(actor({0},action:{1}),actor(me,or(action:{2},action:{3},action:{4},action:{5}))))", actorId, (int)edgeType, 1039, 1037, 1036, 1050);
	}

	public void SetGraphRankingModel(string rankingModel)
	{
		Properties.Add("GraphRankingModel", rankingModel);
	}

	public void SetEnableDynamicGroups()
	{
		Properties.Add("EnableDynamicGroups", "true");
	}

	public void ForceSetIncludeExternalContent()
	{
		Properties["IncludeExternalContent"] = "true";
	}

	public void SetSelectProperties(bool includeDefaultSelectProperties, string[] additionalSelectProperties, string[] defaultSelectPropertiesOverride = null)
	{
		string[] array = ((!includeDefaultSelectProperties) ? new string[0] : (defaultSelectPropertiesOverride ?? DocumentSelectProperties));
		if (includeDefaultSelectProperties)
		{
			DefaultSelectProperties.AddRange(array);
		}
		if (additionalSelectProperties != null)
		{
			DefaultSelectProperties.AddRange(additionalSelectProperties.Except(array).ToArray());
			AdditionalSelectProperties = additionalSelectProperties.ToList();
		}
	}

	public string ToJsonString()
	{
		CleanupSelectProperties();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{'request':{'__metadata':{'type':'Microsoft.Office.Server.Search.REST.SearchRequest'},");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'StartRow':'{0}',", new object[1] { StartRow });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'RowLimit':'{0}',", new object[1] { RowLimit });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'Querytext':'{0}',", new object[1] { QueryText.Replace("'", "'").Replace("\"", "\\\"") });
		if (!string.IsNullOrEmpty(QueryTemplate))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'QueryTemplate':'{0}',", new object[1] { QueryTemplate.Replace("'", "'").Replace("\"", "\\\"") });
		}
		if (!string.IsNullOrEmpty(SourceId))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'SourceId':'{0}',", new object[1] { SourceId });
		}
		if (!string.IsNullOrEmpty(RankingModelId))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'RankingModelId':'{0}',", new object[1] { RankingModelId });
		}
		stringBuilder.Append("'BypassResultTypes':true,");
		stringBuilder.Append("'EnableQueryRules':false,");
		stringBuilder.Append("'ProcessBestBets':false,");
		stringBuilder.Append("'ProcessPersonalFavorites':false,");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'TrimDuplicates':{0},", new object[1] { TrimDuplicates.ToString().ToLower() });
		if (UseFql)
		{
			stringBuilder.Append("'EnableFQL':true,");
		}
		if (EnableNicknames)
		{
			stringBuilder.Append("'EnableNicknames':true,");
		}
		if (!string.IsNullOrEmpty(ClientType))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'ClientType':'{0}',", new object[1] { ClientType });
		}
		if (LCID != 0)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'Culture':'{0}',", new object[1] { LCID });
		}
		stringBuilder.Append("'Properties':{'results':[");
		int num = 0;
		foreach (KeyValuePair<string, string> property in Properties)
		{
			string value = ToStringQueryProperty(property.Key, property.Value);
			stringBuilder.Append(value);
			if (num < Properties.Count - 1)
			{
				stringBuilder.Append(",");
			}
			num++;
		}
		stringBuilder.Append("]},");
		stringBuilder.Append("'SelectProperties':{'results':[");
		num = 0;
		foreach (string defaultSelectProperty in DefaultSelectProperties)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'{0}'", new object[1] { defaultSelectProperty });
			if (num < DefaultSelectProperties.Count - 1)
			{
				stringBuilder.Append(",");
			}
			num++;
		}
		if (HitHighlightedProperties != null)
		{
			stringBuilder.Append("]},");
			stringBuilder.Append("'HitHighlightedProperties':{'results':[");
			num = 0;
			foreach (string hitHighlightedProperty in HitHighlightedProperties)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'{0}'", new object[1] { hitHighlightedProperty });
				if (num < HitHighlightedProperties.Count - 1)
				{
					stringBuilder.Append(",");
				}
				num++;
			}
		}
		stringBuilder.Append("]}}}");
		return stringBuilder.ToString();
	}

	public string ToUrlString()
	{
		CleanupSelectProperties();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("?");
		WriteQueryTextAndQueryTemplate(stringBuilder);
		WriteProperties(stringBuilder);
		WriteSelectProperties(stringBuilder);
		WriteHitHighlightedProperties(stringBuilder);
		WriteSortList(stringBuilder);
		WriteSourceId(stringBuilder);
		WriteRankingModelId(stringBuilder);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&RowLimit={0}", new object[1] { RowLimit });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&StartRow={0}", new object[1] { StartRow });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&BypassResultTypes=true");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&EnableQueryRules=false");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&ProcessBestBets=false");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&ProcessPersonalFavorites=false");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&TrimDuplicates={0}", new object[1] { TrimDuplicates.ToString().ToLower() });
		if (UseFql)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&EnableFQL=true");
		}
		if (EnableNicknames)
		{
			stringBuilder.Append("&EnableNicknames=true");
		}
		if (!string.IsNullOrEmpty(ClientType))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&ClientType=%27{0}%27", new object[1] { ClientType });
		}
		if (LCID != 0)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&Culture={0}", new object[1] { LCID });
		}
		return stringBuilder.ToString();
	}

	public static void CreatePersonsOrganizationQuery(SharePointSearchQuery query, User user, SharePointPersonProperties personProperties)
	{
		string text = null;
		string text2 = (user.IsMe ? "me" : user.ActorId.ToString(CultureInfo.InvariantCulture));
		List<EdgeType> list = new List<EdgeType>();
		SharePointPersonProperties[] personProperties2 = PersonProperties;
		foreach (SharePointPersonProperties sharePointPersonProperties in personProperties2)
		{
			if (personProperties.HasFlag(sharePointPersonProperties) && PersonPropertyToEdgeMap.TryGetValue(sharePointPersonProperties, out var value))
			{
				list.Add(value);
			}
		}
		if (personProperties.HasFlag(SharePointPersonProperties.BothWorkWith) && !list.Contains(EdgeType.WorkingWith))
		{
			list.Add(EdgeType.WorkingWith);
		}
		string text3 = string.Format(CultureInfo.InvariantCulture, "actor({0},{1})", new object[2]
		{
			text2,
			CreateOrgEdgesClause(list)
		});
		if (list.Count == 1)
		{
			text = ((!user.IsMe) ? string.Format(CultureInfo.InvariantCulture, "or({0},and({0},actor(me,action:{1})))", new object[2] { text3, 1019 }) : ((list.First() != EdgeType.PeopleRelation) ? string.Format(CultureInfo.InvariantCulture, "or({0},actor(me,and(action:{1},action:{2})))", new object[3]
			{
				text3,
				(int)list.First(),
				1019
			}) : text3));
		}
		if (text == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "or({0},and({0},actor(me,action:{1})))", new object[2] { text3, 1019 });
		}
		if (personProperties.HasFlag(SharePointPersonProperties.BothWorkWith))
		{
			text = $"and({text},actor(me,action:{1033}))";
		}
		query.SetGraphQuery(text);
		StringBuilder stringBuilder = new StringBuilder("{\"features\":[");
		foreach (EdgeType item in list)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{{\"action\":\"{0}\",\"function\":\"edgeweight\"}},", new object[1] { (int)item });
		}
		query.SetGraphRankingModel(stringBuilder.ToString(0, stringBuilder.Length - 1) + "]}");
		query.RankingModelId = "0c77ded8-c3ef-466d-929d-905670ea1d72";
	}

	protected void CleanupSelectProperties()
	{
		if (AdditionalSelectProperties != null)
		{
			AdditionalSelectProperties.RemoveAll((string x) => invalidCharactersRegex.IsMatch(x));
		}
	}

	private static string ToStringQueryProperty(string key, string value)
	{
		return $"{{'Name':'{key}','Value':{{'QueryPropertyValueTypeIndex':{1},'StrVal':'{value}'}}}}";
	}

	private void WriteQueryTextAndQueryTemplate(StringBuilder sb)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(QueryTemplate))
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "QueryTemplate='{0}'", new object[1] { QueryTemplate.Replace("'", "''") });
			flag = true;
		}
		if (!string.IsNullOrEmpty(QueryText))
		{
			if (flag)
			{
				sb.AppendFormat(CultureInfo.InvariantCulture, "&");
			}
			string text = HttpUtility.UrlEncode(QueryText.Replace("'", "''"));
			sb.AppendFormat(CultureInfo.InvariantCulture, "QueryText='{0}'", new object[1] { text });
		}
	}

	private void WriteProperties(StringBuilder sb)
	{
		if (Properties.Count <= 0)
		{
			return;
		}
		sb.AppendFormat(CultureInfo.InvariantCulture, "&Properties='");
		int num = 0;
		foreach (KeyValuePair<string, string> property in Properties)
		{
			string value = (propertiesToEscape.Contains(property.Key) ? property.Value.Replace(",", "\\,").Replace(":", "\\:") : property.Value);
			sb.AppendFormat(CultureInfo.InvariantCulture, "{0}%3A{1}", new object[2]
			{
				property.Key,
				WebUtility.UrlEncode(value)
			});
			if (num < Properties.Count - 1)
			{
				sb.Append(",");
			}
			num++;
		}
		sb.Append("'");
	}

	private void WriteSortList(StringBuilder sb)
	{
		if (SortList.Count <= 0)
		{
			return;
		}
		sb.AppendFormat(CultureInfo.InvariantCulture, "&SortList='");
		int num = 0;
		foreach (KeyValuePair<string, SortDirection> sort in SortList)
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				sort.Key,
				WebUtility.UrlEncode(sort.Value.ToString())
			});
			if (num < SortList.Count - 1)
			{
				sb.Append(",");
			}
			num++;
		}
		sb.Append("'");
	}

	private void WriteSourceId(StringBuilder sb)
	{
		if (!string.IsNullOrEmpty(SourceId))
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "&SourceId='{0}'", new object[1] { SourceId });
		}
	}

	private void WriteRankingModelId(StringBuilder sb)
	{
		if (!string.IsNullOrEmpty(RankingModelId))
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "&RankingModelId='{0}'", new object[1] { RankingModelId });
		}
	}

	private void WriteSelectProperties(StringBuilder sb)
	{
		if (DefaultSelectProperties.Count <= 0)
		{
			return;
		}
		sb.AppendFormat(CultureInfo.InvariantCulture, "&SelectProperties='");
		for (int i = 0; i < DefaultSelectProperties.Count; i++)
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, DefaultSelectProperties[i]);
			if (i < DefaultSelectProperties.Count - 1)
			{
				sb.Append(",");
			}
		}
		sb.Append("'");
	}

	private void WriteHitHighlightedProperties(StringBuilder sb)
	{
		if (HitHighlightedProperties != null && HitHighlightedProperties.Count > 0)
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "&HitHighlightedProperties='");
			sb.Append(string.Join(",", HitHighlightedProperties));
			sb.Append("'");
		}
	}

	private static string CreateGraphQueryFromEdges(string key, EdgeType edge, IEnumerable<EdgeType> extraEdges, string joinOperation = "and")
	{
		int num = (int)edge;
		if (!ValidGraphJoinOperations.Contains(joinOperation.ToLower()))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidJoinOperation, "Only the following graph join operations are currently supported: " + string.Join(",", ValidGraphJoinOperations.ToList()) + ".");
		}
		List<EdgeType> list = extraEdges.Where((EdgeType x) => x != edge).ToList();
		if (list.Any())
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",or(action:{0}", new object[1] { num });
			foreach (EdgeType item in list)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",action:{0}", new object[1] { (int)item });
			}
			stringBuilder.Append(")");
			return string.Format(CultureInfo.InvariantCulture, "{3}(actor({0},action:{1}),actor({0}{2}))", key, num, stringBuilder, joinOperation);
		}
		return string.Format(CultureInfo.InvariantCulture, "actor({0},action:{1})", new object[2] { key, num });
	}

	private static string CreatePrefixQueryText(string term)
	{
		string result = "*";
		if (string.IsNullOrEmpty(term))
		{
			return result;
		}
		if (WordSeparator.ContainsMultipleWords(term))
		{
			term = string.Join(" ", WordSeparator.Tokenize(term));
		}
		term = term.Replace("'", "''");
		return (term.LastIndexOf("*", StringComparison.InvariantCulture) == term.Length - 1 || term.LastIndexOf(" ", StringComparison.InvariantCulture) == term.Length - 1) ? term.Trim() : ("or(string(\"" + term + "\", mode=\"and\"), string(\"" + term + "*\", mode=\"and\"))");
	}

	private static string CreateInnerActivityTagFQLQueryText(string[] terms)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		for (int i = 0; i < terms.Length; i++)
		{
			if (i == 0)
			{
				if (terms.Length > 1)
				{
					stringBuilder.Append("and");
					stringBuilder2.Append("or");
					stringBuilder3.Append("and");
				}
				stringBuilder.Append("(");
				stringBuilder2.Append("(");
				stringBuilder3.Append("(");
			}
			stringBuilder.Append(terms[i]);
			stringBuilder2.Append(terms[i]);
			stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, "Title:{0}", new object[1] { terms[i] });
			if (i == terms.Length - 1)
			{
				stringBuilder.Append(")");
				stringBuilder2.Append("*)");
				stringBuilder3.Append("*)");
			}
			else
			{
				stringBuilder.Append(", ");
				stringBuilder2.Append("*, ");
				stringBuilder3.Append("*, ");
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "and(or({0}, {1}), {2})", new object[3] { stringBuilder, stringBuilder2, stringBuilder3 });
	}

	private static string CreateOrgEdgesClause(List<EdgeType> edges)
	{
		bool flag = edges.Count > 1;
		StringBuilder stringBuilder = new StringBuilder(flag ? "or(" : string.Empty);
		foreach (EdgeType edge in edges)
		{
			if (stringBuilder.Length > 3)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "action:{0}", new object[1] { (int)edge });
		}
		if (flag)
		{
			stringBuilder.Append(")");
		}
		return stringBuilder.ToString();
	}

	private static string CreatePropertyConstraintRange<T>(string propertyName, IList<T> values, string separator)
	{
		IEnumerable<string> values2 = values.Select((T value) => string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { propertyName, value }));
		return string.Join(separator, values2);
	}
}
