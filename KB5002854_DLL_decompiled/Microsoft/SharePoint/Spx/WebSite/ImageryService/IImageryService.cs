using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://dev.virtualearth.net/webservices/v1/imagery/contracts", ConfigurationName = "ImageryService.IImageryService")]
public interface IImageryService
{
	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/imagery/contracts/IImageryService/GetImageryMetadataResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/imagery/contracts/IImageryService/GetImageryMetadata", ReplyAction = "http://dev.virtualearth.net/webservices/v1/imagery/contracts/IImageryService/GetImageryMetadataResponse")]
	ImageryMetadataResponse GetImageryMetadata(ImageryMetadataRequest request);

	[FaultContract(typeof(ResponseSummary), Action = "http://dev.virtualearth.net/webservices/v1/imagery/contracts/IImageryService/GetMapUriResponseSummaryFault", Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
	[OperationContract(Action = "http://dev.virtualearth.net/webservices/v1/imagery/contracts/IImageryService/GetMapUri", ReplyAction = "http://dev.virtualearth.net/webservices/v1/imagery/contracts/IImageryService/GetMapUriResponse")]
	MapUriResponse GetMapUri(MapUriRequest request);
}
