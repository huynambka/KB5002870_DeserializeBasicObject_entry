using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true, ConcurrencyMode = ConcurrencyMode.Multiple)]
internal class ImsQueryInternalHandler : IImsService
{
	private IImsService Implementation;

	private readonly string InitiatorType;

	public ImsQueryInternalHandler(IImsService implementation, string type)
	{
		Implementation = implementation;
		InitiatorType = type;
	}

	public ResultTableCollection Execute(QueryProperties properties, Guid ssaId)
	{
		properties[ImsQueryInternalRequestConstants.RequestTypeKey] = InitiatorType;
		return Implementation.Execute(properties, ssaId);
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		return Implementation.GetQueryCompletions(properties, numberOfCompletions, sources, cursorPosition);
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		return Implementation.GetQueryParameterSpecification(filter);
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		return Implementation.GetQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms);
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		return Implementation.GetZeroTermsQuerySuggestionsWithResults(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters);
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		return Implementation.GetSearchTerms(properties);
	}

	public IDictionary<string, string> GetServiceProperties()
	{
		return Implementation.GetServiceProperties();
	}
}
