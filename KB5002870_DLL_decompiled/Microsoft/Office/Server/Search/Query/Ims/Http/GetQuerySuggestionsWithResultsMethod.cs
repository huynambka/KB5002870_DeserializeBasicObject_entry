using System;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class GetQuerySuggestionsWithResultsMethod : AbstractQueryEndpointMethod
{
	public GetQuerySuggestionsWithResultsMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		QuerySuggestionParameters val = (QuerySuggestionParameters)((parameters is QuerySuggestionParameters) ? parameters : null);
		ClaimsUtils.VerifyPartitionId(((AbstractQueryEndpointMethod)this).Context, val.Properties.PartitionId, searchScope);
		val.Properties.PartitionId = searchScope.PartitionId;
		timer.Sample("gqswr-setup");
		QuerySuggestionResults querySuggestionsWithResults = ((AbstractQueryEndpointMethod)this).Service.GetQuerySuggestionsWithResults(val.Properties, val.NumberOfQuerySuggestions, val.NumberOfResultSuggestions, val.PreQuerySuggestions, val.HitHighlighting, val.CapitalizeFirstLetters, val.PrefixMatchAllTerms);
		timer.Sample("gqswr");
		return querySuggestionsWithResults;
	}
}
