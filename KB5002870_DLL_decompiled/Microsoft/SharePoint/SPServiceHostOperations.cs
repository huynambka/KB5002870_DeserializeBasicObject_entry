using System;
using System.IdentityModel.Selectors;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.SharePoint;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public static class SPServiceHostOperations
{
	public static void Configure(this ServiceHostBase serviceHost, SPServiceAuthenticationMode authenticationMode)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (serviceHost == null)
		{
			throw new ArgumentNullException("serviceHost");
		}
		SPServiceApplication current = SPServiceApplication.Current;
		SPIisWebServiceApplication sPIisWebServiceApplication = current as SPIisWebServiceApplication;
		if (authenticationMode == SPServiceAuthenticationMode.Claims)
		{
			ServiceConfiguration val = new ServiceConfiguration();
			val.SaveBootstrapTokens = true;
			val.IssuerNameRegistry = SPIssuerNameRegistry.ServiceIssuerNameRegistry;
			SPSaml11BaseTokenHandler sPSaml11BaseTokenHandler = new SPSaml11BaseTokenHandler();
			val.SecurityTokenHandlers.AddOrReplace((SecurityTokenHandler)(object)sPSaml11BaseTokenHandler);
			AudienceRestriction audienceRestriction = val.SecurityTokenHandlers.Configuration.AudienceRestriction;
			audienceRestriction.AudienceMode = AudienceUriMode.Always;
			audienceRestriction.AllowedAudienceUris.Clear();
			audienceRestriction.AllowedAudienceUris.Add(new Uri("urn:schemas-microsoft-com:sharepoint:service"));
			if (null != sPIisWebServiceApplication)
			{
				serviceHost.Credentials.ServiceCertificate.Certificate = sPIisWebServiceApplication.ServiceCertificate;
				serviceHost.Authorization.ServiceAuthorizationManager = (ServiceAuthorizationManager)(object)new SPIisWebServiceAuthorizationManager(authenticationMode);
			}
			val.CertificateValidator = SPServiceHostCertificateValidator.Default;
			val.CertificateValidationMode = X509CertificateValidationMode.Custom;
			FederatedServiceCredentials.ConfigureServiceHost(serviceHost, val);
			if (null != sPIisWebServiceApplication)
			{
				SPServiceContextBehavior.Attach(serviceHost);
			}
			return;
		}
		throw new ArgumentOutOfRangeException("authenticationMode");
	}
}
