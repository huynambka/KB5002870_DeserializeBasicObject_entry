using System;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SearchRequest", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{EFA6DBB5-FB02-41F8-B70F-E6C992FB86A9}")]
internal sealed class SearchRequest
{
	[ClientCallable]
	public string Querytext { get; set; }

	[ClientCallable]
	public string QueryTemplate { get; set; }

	[ClientCallable]
	public bool EnableInterleaving { get; set; }

	[ClientCallable]
	public bool EnableQueryRules { get; set; }

	[ClientCallable]
	public Guid SourceId { get; set; }

	[ClientCallable]
	public string RankingModelId { get; set; }

	[ClientCallable]
	public int StartRow { get; set; }

	[ClientCallable]
	public int RowLimit { get; set; }

	[ClientCallable]
	public int RowsPerPage { get; set; }

	[ClientCallable]
	public string[] SelectProperties { get; set; }

	[ClientCallable]
	public int Culture { get; set; }

	[ClientCallable]
	public string[] RefinementFilters { get; set; }

	[ClientCallable]
	public string Refiners { get; set; }

	[ClientCallable]
	public string HiddenConstraints { get; set; }

	[ClientCallable]
	public Sort[] SortList { get; set; }

	[ClientCallable]
	public bool EnableStemming { get; set; }

	[ClientCallable]
	public bool TrimDuplicates { get; set; }

	[ClientCallable]
	public int Timeout { get; set; }

	[ClientCallable]
	public bool EnableNicknames { get; set; }

	[ClientCallable]
	public bool EnablePhonetic { get; set; }

	[ClientCallable]
	public bool EnableFQL { get; set; }

	[ClientCallable]
	public string[] HitHighlightedProperties { get; set; }

	[ClientCallable]
	public bool EnableOrderingHitHighlightedProperty { get; set; }

	[ClientCallable]
	public int HitHighlightedMultivaluePropertyLimit { get; set; }

	[ClientCallable]
	public bool BypassResultTypes { get; set; }

	[ClientCallable]
	public bool ProcessBestBets { get; set; }

	[ClientCallable]
	public bool ProcessPersonalFavorites { get; set; }

	[ClientCallable]
	public string ClientType { get; set; }

	[ClientCallable]
	public Guid PersonalizationData { get; set; }

	[ClientCallable]
	public string ResultsUrl { get; set; }

	[ClientCallable]
	public string QueryTag { get; set; }

	[ClientCallable]
	public ReorderingRule[] ReorderingRules { get; set; }

	[ClientCallable]
	public long TrimDuplicatesIncludeId { get; set; }

	[ClientCallable]
	public int TotalRowsExactMinimum { get; set; }

	[ClientCallable]
	public string ImpressionId { get; set; }

	[ClientCallable]
	public QueryProperty[] Properties { get; set; }

	[ClientCallable]
	public int SummaryLength { get; set; }

	[ClientCallable]
	public int MaxSnippetLength { get; set; }

	[ClientCallable]
	public int DesiredSnippetLength { get; set; }

	[ClientCallable]
	public int UILanguage { get; set; }

	[ClientCallable]
	public int BlockDedupeMode { get; set; }

	[ClientCallable]
	public bool GenerateBlockRankLog { get; set; }

	[ClientCallable]
	public bool EnableSorting { get; set; }

	[ClientCallable]
	public string CollapseSpecification { get; set; }

	[ClientCallable]
	public string QueryTemplatePropertiesUrl { get; set; }

	[ClientCallable]
	public int TimeZoneId { get; set; }

	[ClientCallable]
	public int UseOLSQuery { get; set; }

	[ClientCallable]
	public string OLSQuerySession { get; set; }

	[ClientCallable]
	public SearchRequest()
	{
		EnableInterleaving = true;
		EnableQueryRules = true;
		StartRow = 0;
		RowLimit = 10;
		RowsPerPage = 0;
		Culture = -1;
		EnableStemming = true;
		TrimDuplicates = true;
		Timeout = 15000;
		EnableNicknames = false;
		EnablePhonetic = false;
		EnableFQL = false;
		HitHighlightedProperties = null;
		BypassResultTypes = true;
		ProcessBestBets = true;
		ProcessPersonalFavorites = true;
		ClientType = null;
		PersonalizationData = Guid.Empty;
		ResultsUrl = null;
		QueryTag = null;
		ReorderingRules = null;
		TrimDuplicatesIncludeId = 0L;
		TotalRowsExactMinimum = 0;
		ImpressionId = null;
		Properties = null;
		SummaryLength = 180;
		MaxSnippetLength = 180;
		DesiredSnippetLength = 90;
		UILanguage = -1;
		BlockDedupeMode = 3;
		GenerateBlockRankLog = false;
		EnableSorting = true;
		CollapseSpecification = null;
		EnableOrderingHitHighlightedProperty = false;
		HitHighlightedMultivaluePropertyLimit = -1;
		QueryTemplatePropertiesUrl = null;
		TimeZoneId = -1;
		UseOLSQuery = 0;
		OLSQuerySession = null;
	}
}
