using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
public class RouteServiceClient : ClientBase<IRouteService>, IRouteService
{
	public RouteServiceClient()
	{
	}

	public RouteServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public RouteServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public RouteServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public RouteServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public RouteResponse CalculateRoute(RouteRequest request)
	{
		return base.Channel.CalculateRoute(request);
	}

	public MajorRoutesResponse CalculateRoutesFromMajorRoads(MajorRoutesRequest request)
	{
		return base.Channel.CalculateRoutesFromMajorRoads(request);
	}
}
