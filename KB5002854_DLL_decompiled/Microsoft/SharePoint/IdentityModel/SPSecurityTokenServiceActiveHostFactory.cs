using System;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security.Tokens;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSecurityTokenServiceActiveHostFactory : WSTrustServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHostBase serviceHostBase = ((WSTrustServiceHostFactory)this).CreateServiceHost(constructorString, baseAddresses);
		serviceHostBase.Description.Behaviors.Add(new SPWsdlAlternateAccessBehavior());
		bool flag = false;
		bool flag2 = false;
		foreach (Uri uri in baseAddresses)
		{
			if (uri.Scheme == Uri.UriSchemeHttp)
			{
				flag = true;
			}
			else if (uri.Scheme == Uri.UriSchemeHttps)
			{
				flag2 = true;
			}
		}
		ServiceMetadataBehavior serviceMetadataBehavior = serviceHostBase.Description.Behaviors.Find<ServiceMetadataBehavior>();
		if (serviceMetadataBehavior != null)
		{
			if (!flag)
			{
				serviceMetadataBehavior.HttpGetEnabled = false;
			}
			if (!flag2)
			{
				serviceMetadataBehavior.HttpsGetEnabled = false;
			}
			if (serviceMetadataBehavior.HttpGetEnabled)
			{
				serviceHostBase.AddServiceEndpoint("IMetadataExchange", MetadataExchangeBindings.CreateMexHttpBinding(), "mex");
			}
			if (serviceMetadataBehavior.HttpsGetEnabled)
			{
				serviceHostBase.AddServiceEndpoint("IMetadataExchange", MetadataExchangeBindings.CreateMexHttpsBinding(), "mex");
			}
		}
		if (flag)
		{
			ServiceEndpoint serviceEndpoint = serviceHostBase.AddServiceEndpoint("Microsoft.IdentityModel.Protocols.WSTrust.IWSTrust13SyncContract", new CustomBinding("AsymmetricWindowsHttpBinding"), "windows");
			serviceEndpoint.Name = "AsymmetricWindowsHttp";
		}
		if (flag2)
		{
			ServiceEndpoint serviceEndpoint2 = serviceHostBase.AddServiceEndpoint("Microsoft.IdentityModel.Protocols.WSTrust.IWSTrust13SyncContract", new CustomBinding("AsymmetricWindowsHttpsBinding"), "windows");
			serviceEndpoint2.Name = "AsymmetricWindowsHttps";
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			EndpointIdentity identity = null;
			if (current != null)
			{
				identity = ((!current.User.IsWellKnown(WellKnownSidType.NetworkServiceSid) && !current.User.IsWellKnown(WellKnownSidType.LocalServiceSid) && !current.User.IsWellKnown(WellKnownSidType.LocalSystemSid)) ? EndpointIdentity.CreateUpnIdentity(current.Name) : EndpointIdentity.CreateSpnIdentity("host/" + serviceEndpoint2.ListenUri.Host));
			}
			serviceEndpoint2.Address = new EndpointAddress(serviceEndpoint2.Address.Uri, identity, serviceEndpoint2.Address.Headers);
			ServiceEndpoint serviceEndpoint3 = serviceHostBase.AddServiceEndpoint("Microsoft.IdentityModel.Protocols.WSTrust.IWSTrust13SyncContract", new CustomBinding("AsymmetricCookieHttpsBinding"), "cookie");
			serviceEndpoint3.Address = new EndpointAddress(serviceEndpoint3.Address.Uri, identity, serviceEndpoint3.Address.Headers);
			serviceEndpoint3.Name = "AsymmetricCookieHttps";
		}
		foreach (ServiceEndpoint endpoint in serviceHostBase.Description.Endpoints)
		{
			if (endpoint.Name.StartsWith("Asymmetric", StringComparison.OrdinalIgnoreCase))
			{
				BindingElementCollection bindingElementCollection = endpoint.Binding.CreateBindingElements();
				Binding binding = new CustomBinding(bindingElementCollection);
				SecurityBindingElement securityBindingElement = bindingElementCollection.Find<SecurityBindingElement>();
				RsaSecurityTokenParameters rsaSecurityTokenParameters = new RsaSecurityTokenParameters();
				rsaSecurityTokenParameters.InclusionMode = SecurityTokenInclusionMode.Never;
				rsaSecurityTokenParameters.RequireDerivedKeys = false;
				securityBindingElement.OptionalEndpointSupportingTokenParameters.Endorsing.Add(rsaSecurityTokenParameters);
				if (0 <= endpoint.Name.IndexOf("Cookie", StringComparison.OrdinalIgnoreCase))
				{
					securityBindingElement.EndpointSupportingTokenParameters.Endorsing.Clear();
				}
				endpoint.Binding = binding;
			}
		}
		SPSecurityTokenServiceBehavior.Attach(serviceHostBase);
		ULS.SendTraceTag(1050078u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Active Host Factory: The SecurityTokenServiceBehavior is attached to the ActiveServiceHost.");
		return serviceHostBase;
	}
}
