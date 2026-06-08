using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class SearchRequest
{
	public bool IncludeRefinementResults;

	public StringCollection AlternateAccessMapProperties { get; set; }

	public string TrimDuplicatesOnProperty { get; set; }

	public int TrimDuplicatesKeepCount { get; set; }

	public long TrimDuplicatesIncludeId { get; set; }

	public string ContextGroupID { get; set; }

	public bool TrimDuplicates { get; set; }

	public bool EnableFQL { get; set; }

	public string Filter { get; set; }

	public string FullTextIndex { get; set; }

	public int Hits { get; set; }

	public bool IncludeRelevantResults { get; set; }

	public bool IncludeSpecialTermResults { get; set; }

	public KeywordQuerySearchMode KeywordQueryMode { get; set; }

	public string Language { get; set; }

	public bool EnableStemming { get; set; }

	public int MaxShallowRefinementHits { get; set; }

	public int MaxSummaryLength { get; set; }

	public string Refiners { get; set; }

	public IDictionary<string, IList<RefinementInterval>> CustomRefinementIntervals { get; set; }

	public StringCollection RefinementFilters { get; set; }

	public int Offset { get; set; }

	public ResubmitFlag ResubmitFlags { get; set; }

	public StringCollection SelectProperties { get; set; }

	public string Sid { get; set; }

	public string SimilarTo { get; set; }

	public SimilarType SimilarType { get; set; }

	public SortCollection SortList { get; set; }

	public bool SortSimilar { get; set; }

	public SpellcheckMode Spellcheck { get; set; }

	public SPUrlZone UrlZone { get; set; }

	public string UserContext { get; set; }

	public string UserQuery { get; set; }

	public int TimeZoneID { get; set; }

	public string Locale { get; set; }
}
