using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
public class ImageryServiceClient : ClientBase<IImageryService>, IImageryService
{
	public ImageryServiceClient()
	{
	}

	public ImageryServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ImageryServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ImageryServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ImageryServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ImageryMetadataResponse GetImageryMetadata(ImageryMetadataRequest request)
	{
		return base.Channel.GetImageryMetadata(request);
	}

	public MapUriResponse GetMapUri(MapUriRequest request)
	{
		return base.Channel.GetMapUri(request);
	}
}
