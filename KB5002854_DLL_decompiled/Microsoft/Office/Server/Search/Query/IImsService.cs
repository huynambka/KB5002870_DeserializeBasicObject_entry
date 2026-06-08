using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IImsService
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ResultTableCollection Execute(QueryProperties properties, Guid ssaId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	string GetSearchTerms(KeywordQueryProperties properties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IDictionary<string, string> GetServiceProperties();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters);
}
