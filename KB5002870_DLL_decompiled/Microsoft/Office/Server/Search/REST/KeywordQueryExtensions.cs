using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.REST;

internal static class KeywordQueryExtensions
{
	private const char CommaSeparator = ',';

	private const char ColonSeparator = ':';

	internal static void Initialize(this KeywordQuery query, string querytext, string querytemplate, bool enableInterleaving, Guid sourceId, string rankingModelId, int startRow, int rowLimit, int rowsPerPage, string selectProperties, int culture, string refinementFilters, string refiners, string hiddenConstraints, string sortList, bool enableStemming, bool trimDuplicates, int timeout, bool enableNicknames, bool enablePhonetic, bool enableFQL, string hitHighlightedProperties, bool bypassResultTypes, bool processBestBets, string clientType, Guid queryPersonalizationData, string resultsUrl, string queryTag, long trimDuplicatesIncludeId, int totalRowsExactMinimum, string impressionId, string properties, bool enableQueryRules, int summaryLength, int maxSnippetLength, int desiredSnippetLength, int uiLanguage, int blockDedupeMode, bool generateBlockRankLog, bool enableSorting, string collapseSpecification, bool processPersonalFavorites, bool enableOrderingHitHighlightedProperty, int hitHighlightedMultivaluePropertyLimit, string queryTemplatePropertiesUrl, int timeZoneId, int useOLSQuery, string OLSQuerySession)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (clientType != null)
		{
			query.ClientType = clientType;
		}
		try
		{
			query.QueryText = querytext;
		}
		catch (ArgumentOutOfRangeException innerException)
		{
			throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTQueryTextTooLong), new object[1] { query.QueryProperties.QueryTextMaxLength }), innerException);
		}
		try
		{
			query.QueryTemplate = querytemplate;
		}
		catch (ArgumentOutOfRangeException innerException2)
		{
			throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTQueryTemplateTooLong), new object[1] { query.QueryProperties.QueryTextMaxLength }), innerException2);
		}
		query.EnableInterleaving = enableInterleaving;
		query.EnableQueryRules = enableQueryRules;
		query.SourceId = sourceId;
		if (!string.IsNullOrWhiteSpace(rankingModelId))
		{
			query.RankingModelId = rankingModelId;
		}
		query.StartRow = ThrowIfNegative("startrow", startRow);
		query.RowLimit = ThrowIfNegative("rowlimit", rowLimit);
		query.RowsPerPage = ThrowIfNegative("rowsPerPage", rowsPerPage);
		if (selectProperties != null)
		{
			query.SelectProperties.Clear();
			string[] array = selectProperties.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				query.SelectProperties.Add(text.Trim());
			}
		}
		query.Culture_Client = ((culture == -1) ? Thread.CurrentThread.CurrentCulture.LCID : culture);
		if (!string.IsNullOrWhiteSpace(refinementFilters))
		{
			query.RefinementFilters = new StringCollection { refinementFilters };
		}
		if (refiners != null)
		{
			query.Refiners = refiners;
		}
		if (!string.IsNullOrWhiteSpace(hiddenConstraints))
		{
			query.HiddenConstraints = hiddenConstraints;
		}
		if (!string.IsNullOrWhiteSpace(sortList))
		{
			string[] array2 = sortList.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array2)
			{
				string[] array3 = new string[2];
				if (text2.Trim().StartsWith("["))
				{
					int num = text2.LastIndexOf(':');
					if (num != -1 && text2.Length > num)
					{
						array3[0] = text2.Substring(0, num);
						array3[1] = text2.Substring(num + 1);
					}
				}
				else
				{
					array3 = text2.Split(':');
				}
				if (array3.Length != 2)
				{
					ThrowInvalidInputException("sortList");
				}
				if (!Enum.TryParse<SortDirection>(array3[1], ignoreCase: true, out var result))
				{
					ThrowInvalidInputException("sortList");
				}
				if (!Enum.IsDefined(typeof(SortDirection), result))
				{
					ThrowInvalidInputException("sortList");
				}
				if (query.KeywordQueryProperties.SortList.Exists(array3[0]))
				{
					ThrowInvalidInputException("sortList");
				}
				query.KeywordQueryProperties.SortList.Add(array3[0], result);
			}
		}
		query.EnableStemming = enableStemming;
		query.TrimDuplicates = trimDuplicates;
		query.Timeout = ThrowIfNegative("timeout", timeout);
		query.EnableNicknames = enableNicknames;
		query.EnablePhonetic = enablePhonetic;
		query.EnableFQL = enableFQL;
		if (hitHighlightedProperties != null)
		{
			query.HitHighlightedProperties.Clear();
			string[] array4 = hitHighlightedProperties.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string value in array4)
			{
				query.HitHighlightedProperties.Add(value);
			}
		}
		query.BypassResultTypes = bypassResultTypes;
		query.ProcessBestBets = processBestBets;
		query.ProcessPersonalFavorites = processPersonalFavorites;
		if (queryPersonalizationData != Guid.Empty)
		{
			query.PersonalizationData = new QueryPersonalizationData(queryPersonalizationData);
		}
		if (resultsUrl != null)
		{
			try
			{
				query.ResultsUrl = resultsUrl;
			}
			catch (UriFormatException innerException3)
			{
				ThrowInvalidInputException("resultsUrl", innerException3);
			}
		}
		if (queryTag != null)
		{
			query.QueryTag = queryTag;
		}
		query.TrimDuplicatesIncludeId = trimDuplicatesIncludeId;
		query.TotalRowsExactMinimum = totalRowsExactMinimum;
		if (impressionId != null)
		{
			query.ImpressionID = impressionId;
		}
		if (!string.IsNullOrWhiteSpace(properties))
		{
			foreach (KeyValuePair<string, string> item in CreatePropertyBag(properties))
			{
				QueryPropertyValue queryPropertyValue = new QueryPropertyValue();
				queryPropertyValue.StrVal = item.Value;
				queryPropertyValue.QueryPropertyValueTypeIndex = 1;
				QueryPropertyValue val = queryPropertyValue;
				query.KeywordQueryProperties_Client.SetQueryPropertyValue(item.Key, val);
			}
		}
		query.SummaryLength = ThrowIfNegative("summaryLength", summaryLength);
		query.MaxSnippetLength = ThrowIfNegative("maxSnippetLength", maxSnippetLength);
		query.DesiredSnippetLength = ThrowIfNegative("desiredSnippetLength", desiredSnippetLength);
		if (uiLanguage != -1)
		{
			query.UILanguage = uiLanguage;
		}
		query.BlockDedupeMode = blockDedupeMode;
		query.GenerateBlockRankLog = generateBlockRankLog;
		query.EnableSorting = enableSorting;
		if (collapseSpecification != null)
		{
			query.CollapseSpecification = collapseSpecification;
		}
		query.EnableOrderingHitHighlightedProperty = enableOrderingHitHighlightedProperty;
		query.HitHighlightedMultivaluePropertyLimit = hitHighlightedMultivaluePropertyLimit;
		query.SafeQueryPropertiesTemplateUrl = queryTemplatePropertiesUrl;
		query.IgnoreSafeQueryPropertiesTemplateUrl = false;
		query.TimeZoneId = timeZoneId;
		query.UseOLSQuery = useOLSQuery;
		query.OLSQuerySession = OLSQuerySession;
	}

	internal static void Initialize(this KeywordQuery query, string querytext, int culture, bool enableStemming, bool showPeopleNameSuggestions, string sourceId = null)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		try
		{
			query.QueryText = querytext;
		}
		catch (ArgumentOutOfRangeException innerException)
		{
			throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTQueryTextTooLong), new object[1] { query.QueryProperties.QueryTextMaxLength }), innerException);
		}
		query.Culture_Client = ((culture == -1) ? Thread.CurrentThread.CurrentCulture.LCID : culture);
		query.EnableStemming = enableStemming;
		query.ShowPeopleNameSuggestions = showPeopleNameSuggestions;
		if (!string.IsNullOrEmpty(sourceId) && Guid.TryParse(sourceId, out var result))
		{
			query.SourceId = result;
		}
	}

	internal static void Initialize(this KeywordQuery query, string querytext, int culture, bool enableStemming, bool showPeopleNameSuggestions, string sourceId, string clientType, int useOLSQuery, string OLSQuerySession)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		try
		{
			query.QueryText = querytext;
		}
		catch (ArgumentOutOfRangeException innerException)
		{
			throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTQueryTextTooLong), new object[1] { query.QueryProperties.QueryTextMaxLength }), innerException);
		}
		query.Culture_Client = ((culture == -1) ? Thread.CurrentThread.CurrentCulture.LCID : culture);
		query.EnableStemming = enableStemming;
		query.ShowPeopleNameSuggestions = showPeopleNameSuggestions;
		if (!string.IsNullOrEmpty(sourceId) && Guid.TryParse(sourceId, out var result))
		{
			query.SourceId = result;
		}
		if (clientType != null)
		{
			query.ClientType = clientType;
		}
		query.UseOLSQuery = useOLSQuery;
		query.OLSQuerySession = OLSQuerySession;
	}

	internal static void Initialize(this KeywordQuery query, SearchRequest request)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (request == null)
		{
			throw new KeywordQueryInitializerException(StringResourceManager.GetString(LocStringId.IBRESTSearchRequestCannotBeNull));
		}
		if (request.Properties != null)
		{
			QueryProperty[] properties = request.Properties;
			foreach (QueryProperty queryProperty in properties)
			{
				query.KeywordQueryProperties_Client.SetQueryPropertyValue(queryProperty.Name, queryProperty.Value);
			}
		}
		if (request.ClientType != null)
		{
			query.ClientType = request.ClientType;
		}
		try
		{
			query.QueryText = request.Querytext;
		}
		catch (ArgumentOutOfRangeException innerException)
		{
			throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTQueryTextTooLong), new object[1] { query.QueryProperties.QueryTextMaxLength }), innerException);
		}
		try
		{
			query.QueryTemplate = request.QueryTemplate;
		}
		catch (ArgumentOutOfRangeException innerException2)
		{
			throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTQueryTemplateTooLong), new object[1] { query.QueryProperties.QueryTextMaxLength }), innerException2);
		}
		query.EnableInterleaving = request.EnableInterleaving;
		query.EnableQueryRules = request.EnableQueryRules;
		query.SourceId = request.SourceId;
		query.RankingModelId = request.RankingModelId;
		query.StartRow = ThrowIfNegative("startrow", request.StartRow);
		query.RowLimit = ThrowIfNegative("rowlimit", request.RowLimit);
		query.RowsPerPage = ThrowIfNegative("rowsperpage", request.RowsPerPage);
		if (request.SelectProperties != null)
		{
			query.SelectProperties.Clear();
			string[] selectProperties = request.SelectProperties;
			foreach (string value in selectProperties)
			{
				query.SelectProperties.Add(value);
			}
		}
		query.Culture_Client = ((request.Culture == -1) ? Thread.CurrentThread.CurrentCulture.LCID : request.Culture);
		if (request.RefinementFilters != null)
		{
			query.RefinementFilters = new StringCollection();
			query.RefinementFilters.AddRange(request.RefinementFilters);
		}
		if (request.Refiners != null)
		{
			query.Refiners = request.Refiners;
		}
		if (request.HiddenConstraints != null)
		{
			query.HiddenConstraints = request.HiddenConstraints;
		}
		if (request.SortList != null)
		{
			Sort[] sortList = request.SortList;
			foreach (Sort sort in sortList)
			{
				query.SortList.Add(sort.Property, sort.Direction);
			}
		}
		query.EnableStemming = request.EnableStemming;
		query.TrimDuplicates = request.TrimDuplicates;
		query.Timeout = ThrowIfNegative("timeout", request.Timeout);
		query.EnableNicknames = request.EnableNicknames;
		query.EnablePhonetic = request.EnablePhonetic;
		query.EnableFQL = request.EnableFQL;
		if (request.HitHighlightedProperties != null)
		{
			query.HitHighlightedProperties.Clear();
			string[] hitHighlightedProperties = request.HitHighlightedProperties;
			foreach (string value2 in hitHighlightedProperties)
			{
				query.HitHighlightedProperties.Add(value2);
			}
		}
		query.BypassResultTypes = request.BypassResultTypes;
		query.ProcessBestBets = request.ProcessBestBets;
		query.ProcessPersonalFavorites = request.ProcessPersonalFavorites;
		if (request.PersonalizationData != Guid.Empty)
		{
			query.PersonalizationData = new QueryPersonalizationData(request.PersonalizationData);
		}
		if (request.ResultsUrl != null)
		{
			try
			{
				query.ResultsUrl = request.ResultsUrl;
			}
			catch (UriFormatException innerException3)
			{
				ThrowInvalidInputException("ResultsUrl", innerException3);
			}
		}
		if (request.QueryTag != null)
		{
			query.QueryTag = request.QueryTag;
		}
		if (request.ReorderingRules != null)
		{
			query.ReorderingRules = new ReorderingRuleCollection();
			ReorderingRule[] reorderingRules = request.ReorderingRules;
			foreach (ReorderingRule rule in reorderingRules)
			{
				query.ReorderingRules.Add(rule);
			}
		}
		query.TrimDuplicatesIncludeId = request.TrimDuplicatesIncludeId;
		query.TotalRowsExactMinimum = request.TotalRowsExactMinimum;
		if (request.ImpressionId != null)
		{
			query.ImpressionID = request.ImpressionId;
		}
		query.SummaryLength = ThrowIfNegative("SummaryLength", request.SummaryLength);
		query.MaxSnippetLength = ThrowIfNegative("MaxSnippetLength", request.MaxSnippetLength);
		query.DesiredSnippetLength = ThrowIfNegative("DesiredSnippetLength", request.DesiredSnippetLength);
		if (request.UILanguage != -1)
		{
			query.UILanguage = request.UILanguage;
		}
		query.BlockDedupeMode = request.BlockDedupeMode;
		query.GenerateBlockRankLog = request.GenerateBlockRankLog;
		query.EnableSorting = request.EnableSorting;
		if (request.CollapseSpecification != null)
		{
			query.CollapseSpecification = request.CollapseSpecification;
		}
		query.EnableOrderingHitHighlightedProperty = request.EnableOrderingHitHighlightedProperty;
		query.HitHighlightedMultivaluePropertyLimit = request.HitHighlightedMultivaluePropertyLimit;
		query.SafeQueryPropertiesTemplateUrl = request.QueryTemplatePropertiesUrl;
		query.IgnoreSafeQueryPropertiesTemplateUrl = false;
		query.TimeZoneId = request.TimeZoneId;
		query.UseOLSQuery = request.UseOLSQuery;
		query.OLSQuerySession = request.OLSQuerySession;
	}

	private static int ThrowIfNegative(string field, int value)
	{
		if (value < 0)
		{
			ThrowInvalidInputException(field);
		}
		return value;
	}

	private static void ThrowInvalidInputException(string parameter, Exception innerException = null)
	{
		throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTInvalidParameterInput), new object[1] { parameter }), innerException);
	}

	private static Dictionary<string, string> CreatePropertyBag(string properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringCollection stringCollection = SplitWithEscape(properties, ',');
		StringEnumerator enumerator = stringCollection.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				StringCollection stringCollection2 = SplitWithEscape(current, ':');
				if (stringCollection2 == null || stringCollection2.Count != 2 || dictionary.ContainsKey(stringCollection2[0]))
				{
					ThrowInvalidInputException("properties");
				}
				else
				{
					dictionary.Add(stringCollection2[0].Trim(), stringCollection2[1].Trim());
				}
			}
			return dictionary;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static StringCollection SplitWithEscape(string value, char delimiter)
	{
		value = value.Replace("\\" + delimiter, "__Delimiter__TOKEN__");
		string[] source = value.Split(delimiter);
		StringCollection stringCollection = new StringCollection();
		stringCollection.AddRange(source.Select((string t) => t.Replace("__Delimiter__TOKEN__", new string(new char[1] { delimiter }))).ToArray());
		return stringCollection;
	}
}
