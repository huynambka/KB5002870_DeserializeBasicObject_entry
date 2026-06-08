using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://dev.virtualearth.net/webservices/v1/geocode/contracts", ConfigurationName = "GeocodeService.IGeocodeService")]
public interface IGeocodeService
{
	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/geocode/contracts/IGeocodeService/GeocodeResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/geocode/contracts/IGeocodeService/Geocode", ReplyAction = "http://dev.virtualearth.net/webservices/v1/geocode/contracts/IGeocodeService/GeocodeResponse")]
	GeocodeResponse Geocode(GeocodeRequest request);

	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/geocode/contracts/IGeocodeService/ReverseGeocodeResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/geocode/contracts/IGeocodeService/ReverseGeocode", ReplyAction = "http://dev.virtualearth.net/webservices/v1/geocode/contracts/IGeocodeService/ReverseGeocodeResponse")]
	GeocodeResponse ReverseGeocode(ReverseGeocodeRequest request);
}
