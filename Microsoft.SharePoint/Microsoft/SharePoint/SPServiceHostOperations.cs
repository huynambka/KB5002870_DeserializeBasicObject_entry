using System;
using System.IdentityModel.Selectors;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B7A RID: 2938
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public static class SPServiceHostOperations
	{
		// Token: 0x06007CF9 RID: 31993 RVA: 0x0039433C File Offset: 0x0039253C
		public static void Configure(this ServiceHostBase serviceHost, SPServiceAuthenticationMode authenticationMode)
		{
			if (serviceHost == null)
			{
				throw new ArgumentNullException("serviceHost");
			}
			SPServiceApplication spserviceApplication = SPServiceApplication.Current;
			SPIisWebServiceApplication spiisWebServiceApplication = spserviceApplication as SPIisWebServiceApplication;
			if (authenticationMode == SPServiceAuthenticationMode.Claims)
			{
				Microsoft.IdentityModel.Configuration.ServiceConfiguration serviceConfiguration = new Microsoft.IdentityModel.Configuration.ServiceConfiguration();
				serviceConfiguration.SaveBootstrapTokens = true;
				serviceConfiguration.IssuerNameRegistry = SPIssuerNameRegistry.ServiceIssuerNameRegistry;
				SPSaml11BaseTokenHandler spsaml11BaseTokenHandler = new SPSaml11BaseTokenHandler();
				serviceConfiguration.SecurityTokenHandlers.AddOrReplace(spsaml11BaseTokenHandler);
				AudienceRestriction audienceRestriction = serviceConfiguration.SecurityTokenHandlers.Configuration.AudienceRestriction;
				audienceRestriction.AudienceMode = AudienceUriMode.Always;
				audienceRestriction.AllowedAudienceUris.Clear();
				audienceRestriction.AllowedAudienceUris.Add(new Uri("urn:schemas-microsoft-com:sharepoint:service"));
				if (null != spiisWebServiceApplication)
				{
					serviceHost.Credentials.ServiceCertificate.Certificate = spiisWebServiceApplication.ServiceCertificate;
					serviceHost.Authorization.ServiceAuthorizationManager = new SPIisWebServiceAuthorizationManager(authenticationMode);
				}
				serviceConfiguration.CertificateValidator = SPServiceHostCertificateValidator.Default;
				serviceConfiguration.CertificateValidationMode = X509CertificateValidationMode.Custom;
				FederatedServiceCredentials.ConfigureServiceHost(serviceHost, serviceConfiguration);
				if (null != spiisWebServiceApplication)
				{
					SPServiceContextBehavior.Attach(serviceHost);
				}
				return;
			}
			throw new ArgumentOutOfRangeException("authenticationMode");
		}
	}
}
