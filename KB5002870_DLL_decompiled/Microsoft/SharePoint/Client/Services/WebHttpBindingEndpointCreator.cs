using System;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace Microsoft.SharePoint.Client.Services;

internal class WebHttpBindingEndpointCreator : EndpointCreator
{
	public WebHttpBindingEndpointCreator(ServiceHost serviceHost, Type implementedContract, Uri[] baseAddresses)
		: base(serviceHost, implementedContract, baseAddresses)
	{
	}

	protected override ServiceEndpoint AddEndpointForOneAuthenticationScheme(Uri baseAddress, Type implementedContract, AuthenticationSchemes oneAuthScheme, bool defaultEndpoint)
	{
		WebHttpBinding webHttpBinding = new WebHttpBinding();
		ClientServiceHost.CreateServiceHost().OnCreatingBindingInternal(baseAddress, webHttpBinding);
		if (object.ReferenceEquals(baseAddress.Scheme, Uri.UriSchemeHttps))
		{
			webHttpBinding.Security.Mode = WebHttpSecurityMode.Transport;
		}
		else if (oneAuthScheme != AuthenticationSchemes.None && oneAuthScheme != AuthenticationSchemes.Anonymous)
		{
			webHttpBinding.Security.Mode = WebHttpSecurityMode.TransportCredentialOnly;
		}
		else
		{
			webHttpBinding.Security.Mode = WebHttpSecurityMode.None;
		}
		webHttpBinding.Security.Transport.ClientCredentialType = ServiceUtility.ClientCredentialTypeFromAuthenticationScheme(oneAuthScheme);
		return base.ServiceHost.AddServiceEndpoint(implementedContract, webHttpBinding, baseAddress);
	}
}
