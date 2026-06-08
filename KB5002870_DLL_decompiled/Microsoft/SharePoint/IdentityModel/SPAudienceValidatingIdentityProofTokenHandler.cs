using System;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPAudienceValidatingIdentityProofTokenHandler : SPIdentityProofTokenHandler
{
	private static readonly Guid s_UseTokenUlsCategoryKillSwitch = new Guid("D3D45D1A-2B30-4A03-8B57-F777AD73E87F");

	private static ULSCat Category
	{
		get
		{
			ULSCat result = ULSCat.msoulscat_WSS_ClaimsAuthentication;
			if (!SPKillSwitch.IsActivated(s_UseTokenUlsCategoryKillSwitch, "7/5/2017", "Use token uls category."))
			{
				result = ULSCat.msoulscat_WSS_SecurityTokenHandler;
			}
			return result;
		}
	}

	public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(8175968u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		ClaimsIdentityCollection result = ((SPIdentityProofTokenHandler)this).ValidateToken(token);
		SPIdentityProofToken val = (SPIdentityProofToken)(object)((token is SPIdentityProofToken) ? token : null);
		if (val != null)
		{
			ValidateAudience(val);
		}
		else
		{
			ULS.SendTraceTag(8175969u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "The token is not an SPIdentityProofToken. TokenType: '{0}'.", new object[1] { token.GetType() });
		}
		return result;
	}

	public void ValidateAudience(SPIdentityProofToken identityProofToken)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (identityProofToken == null)
		{
			ULS.SendTraceTag(8175970u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The identityProofToken is null.");
			throw new ArgumentNullException("identityProofToken");
		}
		SPAudienceValidator sPAudienceValidator = new SPAudienceValidator(SPAudienceValidationMode.ProofTokenLogin);
		SecurityToken proofToken = identityProofToken.ProofToken;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((proofToken is JsonWebSecurityToken) ? proofToken : null);
		if (val != null)
		{
			Uri uri = new Uri(val.Audience, UriKind.Relative);
			if (!sPAudienceValidator.ValidateAudience(uri))
			{
				ULS.SendTraceTag(8175971u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "The identityProofToken is failing audience validation for the proof token.");
				throw new SPInvalidAudienceUriOAuthException(uri, new AudienceUriValidationFailedException());
			}
		}
		SecurityToken identityToken = identityProofToken.IdentityToken;
		JsonWebSecurityToken val2 = (JsonWebSecurityToken)(object)((identityToken is JsonWebSecurityToken) ? identityToken : null);
		if (val2 != null)
		{
			Uri uri2 = new Uri(val2.Audience, UriKind.Relative);
			if (!sPAudienceValidator.ValidateAudience(uri2))
			{
				ULS.SendTraceTag(8176000u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "The identityProofToken is failing audience validation for the identity token.");
				throw new SPInvalidAudienceUriOAuthException(uri2, new AudienceUriValidationFailedException());
			}
		}
	}
}
