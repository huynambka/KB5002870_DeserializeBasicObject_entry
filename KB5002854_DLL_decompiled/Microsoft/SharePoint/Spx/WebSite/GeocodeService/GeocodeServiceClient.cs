using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
public class GeocodeServiceClient : ClientBase<IGeocodeService>, IGeocodeService
{
	public GeocodeServiceClient()
	{
	}

	public GeocodeServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public GeocodeServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public GeocodeServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public GeocodeServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public GeocodeResponse Geocode(GeocodeRequest request)
	{
		return base.Channel.Geocode(request);
	}

	public GeocodeResponse ReverseGeocode(ReverseGeocodeRequest request)
	{
		return base.Channel.ReverseGeocode(request);
	}
}
