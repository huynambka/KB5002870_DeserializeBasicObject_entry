using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[ServiceContract]
public interface IQueryPipelineService : ISchemaService
{
	IFlowHandleRegistry FlowHandleRegistry { get; }

	SearchServiceApplication SearchApplication { get; }

	string NodeName { get; }

	QueryExecutionContext PrepareQueryExecutionContext(Guid correlationId, QueryProperties properties);

	void RemoveQueryExecutionContext(Guid correlationId);

	QueryExecutionContext GetQueryExecutionContext(Guid correlationId);

	QueryConfiguration GetQueryConfiguration(Guid correlationId);

	IDataReader GetQueryStatisticsReader(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string[] queries, CultureInfo culture);

	QuerySuggestionResults GetQuerySuggestionsWithResults(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string queryText, CultureInfo culture, bool enableStemming, int iNumberOfQuerySuggestions, int iNumberOfResultsSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, int titleTruncationMark1, int titleTruncationMark2, bool fZeroTermsSuggestions);

	ResultTableCollection ExecuteFlow(string flowName, KeywordQueryProperties keywordProperties, int timeout);

	HashSet<string> GetAAMEnabledProperties(Guid SearchServiceApplicationId);
}
