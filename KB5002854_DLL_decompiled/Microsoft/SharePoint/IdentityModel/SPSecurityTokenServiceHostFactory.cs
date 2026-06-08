using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security.Tokens;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSecurityTokenServiceHostFactory : WSTrustServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ULS.SendTraceTag(1431133u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Host Factory: Attempting to create ServiceHost.");
		ServiceHostBase serviceHostBase = ((WSTrustServiceHostFactory)this).CreateServiceHost(constructorString, baseAddresses);
		foreach (ServiceEndpoint endpoint in serviceHostBase.Description.Endpoints)
		{
			if (endpoint.Name == "ActAs")
			{
				BindingElementCollection bindingElementCollection = endpoint.Binding.CreateBindingElements();
				Binding binding = new CustomBinding(bindingElementCollection);
				SecurityBindingElement securityBindingElement = bindingElementCollection.Find<SecurityBindingElement>();
				securityBindingElement.EndpointSupportingTokenParameters.Endorsing.Clear();
				RsaSecurityTokenParameters rsaSecurityTokenParameters = new RsaSecurityTokenParameters();
				rsaSecurityTokenParameters.InclusionMode = SecurityTokenInclusionMode.Never;
				rsaSecurityTokenParameters.RequireDerivedKeys = false;
				securityBindingElement.OptionalEndpointSupportingTokenParameters.Endorsing.Add(rsaSecurityTokenParameters);
				endpoint.Binding = binding;
				ULS.SendTraceTag(1431134u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Host Factory: Fixed ActAs endpoint binding.");
			}
		}
		if (SPSecurityTokenServiceBehavior.AttacheBhaviour())
		{
			SPSecurityTokenServiceBehavior.Attach(serviceHostBase);
			ULS.SendTraceTag(1050077u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Host Factory: The SecurityTokenServiceBehavior is attached to the ServiceHost.");
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenIncludeNewSecurityTokenServiceHeader))
		{
			SPSecurityTokenServiceBehaviorV2.Attach(serviceHostBase);
			ULS.SendTraceTag(25031325u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Host Factory: The SPSecurityTokenServiceBehaviorV2 is attached to the ServiceHost.");
		}
		ULS.SendTraceTag(1431135u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Host Factory: Succesfully created ServiceHost.");
		return serviceHostBase;
	}
}
