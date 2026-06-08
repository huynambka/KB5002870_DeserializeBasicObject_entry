using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Services;

internal sealed class ServiceRequestBehavior : IEndpointBehavior, ICallContextInitializer
{
	private sealed class ServiceRequestCorrelationContext
	{
		public ServiceRequestCorrelationContext(ContextInfoWithClaimsHeader contextInfoHeader)
		{
			ULS.CorrelationStart((contextInfoHeader == null || !(contextInfoHeader.UlsCorrelationUid != Guid.Empty)) ? PSUtility.NewSequentialUid() : contextInfoHeader.UlsCorrelationUid);
		}

		public void CorrelationEnd()
		{
			ULS.CorrelationEnd();
		}
	}

	private static readonly ServiceRequestBehavior Singleton = new ServiceRequestBehavior();

	private ServiceRequestBehavior()
	{
	}

	public static ServiceRequestBehavior GetInstance()
	{
		return Singleton;
	}

	internal static void Attach(ServiceHostBase serviceHost)
	{
		foreach (ServiceEndpoint endpoint in serviceHost.Description.Endpoints)
		{
			endpoint.Behaviors.Add(Singleton);
		}
	}

	object ICallContextInitializer.BeforeInvoke(InstanceContext instanceContext, IClientChannel channel, Message message)
	{
		ContextInfoWithClaimsHeader contextInfoHeader = null;
		int num = message.Headers.FindHeader("ContextInfoWithClaimsHeader", "http://Microsoft.Office.Project.Server");
		if (num >= 0)
		{
			string header = message.Headers.GetHeader<string>(num);
			if (!string.IsNullOrEmpty(header))
			{
				contextInfoHeader = ContextInfoWithClaimsHeader.DeserializeFromString(header);
			}
		}
		return new ServiceRequestCorrelationContext(contextInfoHeader);
	}

	void ICallContextInitializer.AfterInvoke(object context)
	{
		if (context is ServiceRequestCorrelationContext serviceRequestCorrelationContext)
		{
			serviceRequestCorrelationContext.CorrelationEnd();
		}
	}

	void IEndpointBehavior.ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
	}

	void IEndpointBehavior.ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
		foreach (DispatchOperation operation in endpointDispatcher.DispatchRuntime.Operations)
		{
			operation.CallContextInitializers.Add(this);
		}
	}

	void IEndpointBehavior.AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	void IEndpointBehavior.Validate(ServiceEndpoint endpoint)
	{
	}
}
