using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Description;
using Microsoft.SharePoint.Diagnostics.Service;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class WCFMultipleBaseAddressServiceHostFactory : ServiceHostFactory
{
	protected override ServiceHost CreateServiceHost(Type serviceType, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = ((baseAddresses.Length <= 1) ? new ServiceHost(serviceType, baseAddresses) : new WCFMultipleBaseAddressServiceHost(serviceType, baseAddresses));
		SPUtility.ConfigServiceHostIfClaimsAuth(serviceHost);
		foreach (ServiceEndpoint endpoint in serviceHost.Description.Endpoints)
		{
			if (!endpoint.Behaviors.Contains(typeof(SPServiceDiagnosticsContextBehavior)))
			{
				endpoint.Behaviors.Add((IEndpointBehavior)SPServiceDiagnosticsContextBehavior.Instance);
			}
		}
		return serviceHost;
	}
}
