using System;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class GetZeroTermsQuerySuggestionsWithResultsMethod : AbstractQueryEndpointMethod
{
	public GetZeroTermsQuerySuggestionsWithResultsMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		ZeroTermsQuerySuggestionParameters val = (ZeroTermsQuerySuggestionParameters)((parameters is ZeroTermsQuerySuggestionParameters) ? parameters : null);
		ClaimsUtils.VerifyPartitionId(((AbstractQueryEndpointMethod)this).Context, val.Properties.PartitionId, searchScope);
		val.Properties.PartitionId = searchScope.PartitionId;
		timer.Sample();
		QuerySuggestionResults zeroTermsQuerySuggestionsWithResults = ((AbstractQueryEndpointMethod)this).Service.GetZeroTermsQuerySuggestionsWithResults(val.Properties, val.NumberOfQuerySuggestions, val.NumberOfResultSuggestions, val.CapitalizeFirstLetters);
		timer.Sample();
		return zeroTermsQuerySuggestionsWithResults;
	}
}
