using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Web.Services.Description;

namespace Microsoft.SharePoint.Client.Services;

internal sealed class NoWsdlEndpointBehavior : IEndpointBehavior, IWsdlExportExtension
{
	public void ExportContract(WsdlExporter exporter, WsdlContractConversionContext context)
	{
	}

	public void ExportEndpoint(WsdlExporter exporter, WsdlEndpointConversionContext context)
	{
		foreach (System.Web.Services.Description.ServiceDescription generatedWsdlDocument in exporter.GeneratedWsdlDocuments)
		{
			foreach (Service service in generatedWsdlDocument.Services)
			{
				service.Ports.Remove(context.WsdlPort);
			}
		}
	}

	public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
	}

	public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
	}

	public void Validate(ServiceEndpoint endpoint)
	{
	}
}
