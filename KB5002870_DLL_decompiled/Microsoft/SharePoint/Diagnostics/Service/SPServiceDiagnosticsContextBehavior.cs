using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics.Service;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceDiagnosticsContextBehavior : IEndpointBehavior, ICallContextInitializer
{
	private static SPServiceDiagnosticsContextBehavior s_Instance = new SPServiceDiagnosticsContextBehavior();

	public static SPServiceDiagnosticsContextBehavior Instance => s_Instance;

	public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
	}

	public void Validate(ServiceEndpoint endpoint)
	{
	}

	public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
		foreach (DispatchOperation operation in endpointDispatcher.DispatchRuntime.Operations)
		{
			operation.CallContextInitializers.Add(this);
		}
	}

	public object BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
	{
		return new SPAsyncThreadDiagnosticsContext();
	}

	public void AfterInvoke(object correlationState)
	{
		if (correlationState is SPAsyncThreadDiagnosticsContext sPAsyncThreadDiagnosticsContext)
		{
			sPAsyncThreadDiagnosticsContext.Dispose();
		}
		ULS.SendTraceTag(1075201u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "SPServiceDiagnosticsContextBehavior ws called end Invoke. ");
	}
}
