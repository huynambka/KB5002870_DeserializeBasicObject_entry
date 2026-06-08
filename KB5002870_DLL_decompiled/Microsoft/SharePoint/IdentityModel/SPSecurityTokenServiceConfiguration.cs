using System;
using System.Collections.Generic;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel.Activation;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.IdentityModel.SecurityTokenService;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
internal class SPSecurityTokenServiceConfiguration : SecurityTokenServiceConfiguration
{
	public SPSecurityTokenServiceConfiguration()
		: base("SharePoint")
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		ULS.SendTraceTag(1431122u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Starting configuration.");
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(1431123u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Configuration: Could not load SPSecurityTokenServiceManager.");
			throw new InvalidOperationException();
		}
		((SecurityTokenServiceConfiguration)this).SecurityTokenService = typeof(SPSecurityTokenService);
		((ServiceConfiguration)this).IssuerNameRegistry = SPIssuerNameRegistry.LocalIssuerNameRegistry;
		((ServiceConfiguration)this).DisableWsdl = true;
		((ServiceConfiguration)this).CertificateValidator = (X509CertificateValidator)(object)SPCertificateValidator.Default;
		((ServiceConfiguration)this).CertificateValidationMode = X509CertificateValidationMode.Custom;
		((ServiceConfiguration)this).AudienceRestriction.AudienceMode = AudienceUriMode.Always;
		((ServiceConfiguration)this).AudienceRestriction.AllowedAudienceUris.Add(new Uri("urn:schemas-microsoft-com:sharepoint:service"));
		SecurityTokenHandlerCollectionManager securityTokenHandlerCollectionManager = ((ServiceConfiguration)this).SecurityTokenHandlerCollectionManager;
		ConfigureSigningAndEnctyption(this, local);
		ConfigureDefaultTokenHandlerCollection(securityTokenHandlerCollectionManager);
		((SecurityTokenServiceConfiguration)this).WSTrust13RequestSerializer = (WSTrust13RequestSerializer)new SPTrust13RequestSerializer();
		ULS.SendTraceTag(832261u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Changed WSTrist13RequestSerializer to use SPRequestSecurityTokenerializer.");
		ConfigureTokenHandlerCollectionForLocalIssuer(local, securityTokenHandlerCollectionManager, "OnBehalfOf");
		ConfigureTokenHandlerCollectionForLocalIssuer(local, securityTokenHandlerCollectionManager, "ActAs");
		ULS.SendTraceTag(1431124u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Successfully completed configuration.");
	}

	internal static IEnumerable<SecurityTokenHandler> GetSecurityTokenHandlers()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		List<SecurityTokenHandler> list = new List<SecurityTokenHandler>();
		list.Add((SecurityTokenHandler)new SPSaml11BaseTokenHandler());
		list.Add((SecurityTokenHandler)(object)new SPJsonWebSecurityBaseTokenHandler(SPJsonWebSecurityTokenHandlerMode.OAuth2Point0));
		SPIdentityProofTokenHandler val = new SPIdentityProofTokenHandler(new X509EncryptingCredentials(SPSecurityTokenServiceManager.LocalOrThrow.LocalLoginProviderOrThrow.EncryptionCertificate));
		val.SetCreateSecurityTokenHandlerCollectionCallback(new CreateSecurityTokenHandlerCollection(GetSecurityTokenHandlers));
		list.Add((SecurityTokenHandler)(object)val);
		return list;
	}

	private static void ConfigureSigningAndEnctyption(SPSecurityTokenServiceConfiguration configuration, SPSecurityTokenServiceManager stsManager)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)stsManager)
		{
			throw new ArgumentNullException("stsManager");
		}
		try
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)stsManager.LocalLoginProvider)
			{
				ULS.SendTraceTag(1431125u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Configuration: Local Login Provider is missing.");
			}
			else if (((SPTrustedProviderBase)stsManager.LocalLoginProvider).SigningCertificate == null)
			{
				ULS.SendTraceTag(1431126u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Configuration: Local Login Provider is missing it's signing certificate.");
			}
			else
			{
				((SecurityTokenServiceConfiguration)configuration).SigningCredentials = (SigningCredentials)new X509SigningCredentials(((SPTrustedProviderBase)stsManager.LocalLoginProvider).SigningCertificate);
			}
			ULS.SendTraceTag(1431127u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Successfully configured signing certificate.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1431128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Configuration: Failed to configure signing certificate. Exception: '{0}'.", new object[1] { ex.ToString() });
			throw;
		}
	}

	private static void ConfigureDefaultTokenHandlerCollection(SecurityTokenHandlerCollectionManager collectionManager)
	{
		if (collectionManager == null)
		{
			throw new ArgumentNullException("collectionManager");
		}
		IEnumerable<SecurityTokenHandler> securityTokenHandlers = GetSecurityTokenHandlers();
		foreach (SecurityTokenHandler item in securityTokenHandlers)
		{
			collectionManager[""].AddOrReplace(item);
			ULS.SendTraceTag(1431129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Added handler to collection. Handler: '{0}'.", new object[1] { item });
		}
	}

	private static void ConfigureTokenHandlerCollectionForLocalIssuer(SPSecurityTokenServiceManager manager, SecurityTokenHandlerCollectionManager collectionManager, string key)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		ULS.SendTraceTag(1431131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Configuring Security Token Handler collection. OperationType: '{0}'.", new object[1] { key });
		SecurityTokenHandlerCollection val = default(SecurityTokenHandlerCollection);
		SPSecurityTokenServiceManager.ConfigureTokenHandlerCollection(manager, collectionManager, key, ref val);
		if (string.Equals(key, "OnBehalfOf", StringComparison.OrdinalIgnoreCase))
		{
			val.AddOrReplace((SecurityTokenHandler)(object)new SPFormsUserNameSecurityTokenHandler());
			ULS.SendTraceTag(1431132u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Added SPFormsUserNameSecurityTokenHandler instance to handler collection for OnBehalOf.");
			val.AddOrReplace((SecurityTokenHandler)(object)new SPJsonWebSecurityBaseTokenHandler(SPJsonWebSecurityTokenHandlerMode.OAuth2Point0));
			ULS.SendTraceTag(832262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Added SPJsonWebSecurityBaseTokenHandler instnace to handler collection for OnBehalOf.");
			SPIdentityProofTokenHandler val2 = new SPIdentityProofTokenHandler(new X509EncryptingCredentials(SPSecurityTokenServiceManager.LocalOrThrow.LocalLoginProviderOrThrow.EncryptionCertificate));
			val2.SetCreateSecurityTokenHandlerCollectionCallback(new CreateSecurityTokenHandlerCollection(GetSecurityTokenHandlers));
			val.AddOrReplace((SecurityTokenHandler)(object)val2);
			ULS.SendTraceTag(3536851u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Configuration: Added SPIdentityAndProofTokenHandler instnace to handler collection for OnBehalOf.");
		}
	}
}
