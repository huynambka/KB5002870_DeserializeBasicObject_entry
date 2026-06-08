using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://dev.virtualearth.net/webservices/v1/search/contracts", ConfigurationName = "SearchService.ISearchService")]
public interface ISearchService
{
	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/search/contracts/ISearchService/SearchResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/search/contracts/ISearchService/Search", ReplyAction = "http://dev.virtualearth.net/webservices/v1/search/contracts/ISearchService/SearchResponse")]
	SearchResponse Search(SearchRequest request);
}
