using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ServiceContract]
[ServiceKnownType(typeof(AzureApiConfiguration))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchQueryServiceApplication
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	string GetSearchTerms(KeywordQueryProperties properties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ResultTableCollection Execute(QueryProperties properties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	PropertyInformation[] GetProperties(QueryProperties properties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ScopeInformation[] GetScopes(QueryProperties properties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete]
	[OperationContract]
	StringCollection GetQuerySuggestions(QueryProperties properties, int iNumberOfSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	HighlightedString HighlightStringValue(QueryProperties properties, string strValue, bool fLastTermByPrefix);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	HighlightedString HighlightStringValueQuerySuggestions(QueryProperties properties, string strValue, bool fLastTermByPrefix);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	int[] GetClickFrequenciesForUrl(string url, DateTime referenceDate);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	string[] GetTopQueryStringsForUrl(string url, int topCount);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete("This method is obsolete. Please use the RecordPageClick interface instead.", false)]
	[OperationContract]
	void RecordClick(QueryInfo Info);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void RecordPageClick(QueryLogPageClick click, QueryLogImmediacyInfo immediacy);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	SearchServiceApplicationInfo GetSearchServiceApplicationInfo();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete("This method is obsolete. Please use the ISearchHealthMonitoringServiceApplication interface instead.", false)]
	[OperationContract]
	bool RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete("This method is obsolete. Please use the ISearchHealthMonitoringServiceApplication interface instead.", false)]
	[OperationContract]
	bool RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete("This method is obsolete. Please use the ISearchHealthMonitoringServiceApplication interface instead.", false)]
	[OperationContract]
	bool RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete("This method is obsolete. Please use the ISearchHealthMonitoringServiceApplication interface instead.", false)]
	[OperationContract]
	bool RecordQueryErrorEvent(QueryErrorDataBuffer buffer);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<Uri> GetImsEndpointAddresses();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[Obsolete("This method is obsolete and is in temporary use in SharePoint Online. Will be removed", false)]
	[OperationContract]
	int IsUrlMappingCached(Guid subscriptionId, SPUrlZone zone);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	int IsUrlMappingCachedWithHash(Guid subscriptionId, SPUrlZone zone, string hash);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	IAzureApiConfiguration GetAzureApiConfiguration();

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters);
}
