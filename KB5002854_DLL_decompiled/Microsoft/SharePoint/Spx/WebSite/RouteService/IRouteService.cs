using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://dev.virtualearth.net/webservices/v1/route/contracts", ConfigurationName = "RouteService.IRouteService")]
public interface IRouteService
{
	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/route/contracts/IRouteService/CalculateRouteResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/route/contracts/IRouteService/CalculateRoute", ReplyAction = "http://dev.virtualearth.net/webservices/v1/route/contracts/IRouteService/CalculateRouteResponse")]
	RouteResponse CalculateRoute(RouteRequest request);

	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/route/contracts/IRouteService/CalculateRoutesFromMajorRoadsResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/route/contracts/IRouteService/CalculateRoutesFromMajorRoads", ReplyAction = "http://dev.virtualearth.net/webservices/v1/route/contracts/IRouteService/CalculateRoutesFromMajorRoadsResponse")]
	MajorRoutesResponse CalculateRoutesFromMajorRoads(MajorRoutesRequest request);
}
