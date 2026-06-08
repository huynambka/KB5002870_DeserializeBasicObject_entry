using System;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;

namespace Microsoft.SharePoint.Client.Services;

internal class BasicHttpBindingEndpointCreator : EndpointCreator
{
	public BasicHttpBindingEndpointCreator(ServiceHost serviceHost, Type implementedContract, Uri[] baseAddresses)
		: base(serviceHost, implementedContract, baseAddresses)
	{
	}

	protected override ServiceEndpoint AddEndpointForOneAuthenticationScheme(Uri baseAddress, Type implementedContract, AuthenticationSchemes oneAuthScheme, bool defaultEndpoint)
	{
		BasicHttpBinding basicHttpBinding = new BasicHttpBinding();
		ClientServiceHost.CreateServiceHost().OnCreatingBindingInternal(baseAddress, basicHttpBinding);
		if (object.ReferenceEquals(baseAddress.Scheme, Uri.UriSchemeHttps))
		{
			basicHttpBinding.Security.Mode = BasicHttpSecurityMode.Transport;
		}
		else if (oneAuthScheme != AuthenticationSchemes.None && oneAuthScheme != AuthenticationSchemes.Anonymous)
		{
			basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
		}
		else
		{
			basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
		}
		basicHttpBinding.Security.Transport.ClientCredentialType = ServiceUtility.ClientCredentialTypeFromAuthenticationScheme(oneAuthScheme);
		ServiceEndpoint serviceEndpoint = base.ServiceHost.AddServiceEndpoint(implementedContract, basicHttpBinding, baseAddress);
		if (base.ServiceHost.Description.ServiceType != null && Attribute.IsDefined(base.ServiceHost.Description.ServiceType, typeof(BasicHttpBindingServiceMetadataExchangeEndpointAttribute), inherit: true))
		{
			if (defaultEndpoint)
			{
				ServiceMetadataBehavior serviceMetadataBehavior = base.ServiceHost.Description.Behaviors.Find<ServiceMetadataBehavior>();
				if (serviceMetadataBehavior == null)
				{
					serviceMetadataBehavior = new ServiceMetadataBehavior();
					base.ServiceHost.Description.Behaviors.Add(serviceMetadataBehavior);
				}
				Uri uri = new Uri(baseAddress, "/" + baseAddress.GetComponents(UriComponents.Path, UriFormat.Unescaped) + "/mex");
				HttpTransportBindingElement httpTransportBindingElement = null;
				if (object.ReferenceEquals(baseAddress.Scheme, Uri.UriSchemeHttp) && serviceMetadataBehavior.HttpGetUrl == null)
				{
					httpTransportBindingElement = new HttpTransportBindingElement();
					serviceMetadataBehavior.HttpGetEnabled = true;
					serviceMetadataBehavior.HttpGetUrl = uri;
				}
				else if (object.ReferenceEquals(baseAddress.Scheme, Uri.UriSchemeHttps) && serviceMetadataBehavior.HttpsGetUrl == null)
				{
					httpTransportBindingElement = new HttpsTransportBindingElement();
					serviceMetadataBehavior.HttpsGetEnabled = true;
					serviceMetadataBehavior.HttpsGetUrl = uri;
				}
				if (httpTransportBindingElement != null)
				{
					httpTransportBindingElement.AuthenticationScheme = oneAuthScheme;
					Binding binding = new CustomBinding(httpTransportBindingElement);
					base.ServiceHost.AddServiceEndpoint(typeof(IMetadataExchange), binding, uri);
				}
			}
			else
			{
				serviceEndpoint.Behaviors.Add(new NoWsdlEndpointBehavior());
			}
		}
		ServiceMetadataBehavior serviceMetadataBehavior2 = base.ServiceHost.Description.Behaviors.Find<ServiceMetadataBehavior>();
		if (serviceMetadataBehavior2 != null && !base.ServiceHost.Description.Behaviors.Contains(typeof(UseRequestHeadersForMetadataAddressBehavior)))
		{
			UseRequestHeadersForMetadataAddressBehavior item = new UseRequestHeadersForMetadataAddressBehavior();
			base.ServiceHost.Description.Behaviors.Add(item);
		}
		return serviceEndpoint;
	}
}
