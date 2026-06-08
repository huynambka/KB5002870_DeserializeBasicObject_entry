using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.SecurityTokenService;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPApplicationSecurityTokenServiceConfiguration
{
	private X509SigningCredentials signingCredentials;

	private X509EncryptingCredentials encryptingCredentials;

	private JsonWebSecurityTokenHandler tokenHandler;

	internal string IssuerName => SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier;

	internal X509SigningCredentials SigningCredentials => signingCredentials;

	internal X509EncryptingCredentials EncryptingCredentials => encryptingCredentials;

	internal JsonWebSecurityTokenHandler TokenHandler => tokenHandler;

	internal TimeSpan AccessTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.ApplicationTokenLifetime;

	internal TimeSpan AuthenticatorTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.AuthenticatorTokenLifetime;

	internal TimeSpan LoopbackTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.LoopbackTokenLifetime;

	internal TimeSpan ProofTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.ProofTokenLifetime;

	internal TimeSpan ImpersonationTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.ImpersonationTokenLifetime;

	internal TimeSpan PreAuthWopiTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.PreAuthWopiTokenLifetime;

	internal TimeSpan AppPlusUserWopiTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.AppPlusUserWopiTokenLifetime;

	internal TimeSpan ImplicitFlowTokenLifetime => SPSecurityTokenServiceManager.LocalOrThrow.ImplicitFlowTokenLifetime;

	internal SPApplicationSecurityTokenServiceConfiguration()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		X509Certificate2 signingCertificate = ((SPTrustedProviderBase)localOrThrow.LocalLoginProviderOrThrow).SigningCertificate;
		signingCredentials = new X509SigningCredentials(signingCertificate);
		X509Certificate2 encryptionCertificate = localOrThrow.LocalLoginProviderOrThrow.EncryptionCertificate;
		encryptingCredentials = new X509EncryptingCredentials(encryptionCertificate);
		JsonWebSecurityTokenRequirement val = new JsonWebSecurityTokenRequirement();
		val.AllowActorToken = true;
		JsonWebSecurityTokenRequirement val2 = val;
		tokenHandler = new JsonWebSecurityTokenHandler(val2);
	}
}
