using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Text;
using System.Xml;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Saml11;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSaml11SecurityTokenHandler : SPSaml11BaseTokenHandler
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

	internal SPSaml11SecurityTokenHandler()
	{
	}

	internal SPSaml11SecurityTokenHandler(XmlNodeList customConfigElements)
		: base(customConfigElements)
	{
	}

	private static bool ValidateAudienceConditions(SamlConditions conditions)
	{
		bool flag = false;
		try
		{
			SPAudienceValidator sPAudienceValidator = new SPAudienceValidator(SPAudienceValidationMode.AbsoluteUri);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SamlCondition condition in conditions.Conditions)
			{
				if (!(condition is SamlAudienceRestrictionCondition { Audiences: not null } samlAudienceRestrictionCondition))
				{
					continue;
				}
				if (sPAudienceValidator.ValidateAudiences(samlAudienceRestrictionCondition.Audiences))
				{
					flag = true;
					break;
				}
				foreach (Uri audience in samlAudienceRestrictionCondition.Audiences)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'{0}', ", new object[1] { audience.OriginalString });
				}
			}
			if (!flag)
			{
				string text = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(text) && text.Length != 0)
				{
					text = text.Substring(0, text.Length - 1);
				}
				ULS.SendTraceTag(1431058u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Audience validation failed for saml token request. RequestUri: '{0}', TokenAudienceURIs: '{1}'.", new object[2]
				{
					SPAlternateUrl.ContextUri,
					stringBuilder.ToString()
				});
			}
			else
			{
				ULS.SendTraceTag(1431059u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Audience validation succeeded for saml token request. RequestUri: '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			}
		}
		catch (SPAudienceValidatorInitializationException)
		{
			ULS.SendTraceTag(832224u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Audience validator failed to initialize, swallowing the exception and failing validation for saml token.");
			flag = false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8176016u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Exeption validating audience, swallowing the exception and failing validation for saml token. Exception: '{0}'.", new object[1] { ex2 });
			flag = false;
		}
		return flag;
	}

	internal static bool ValidateTokenAudienceConditions(SecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(8176017u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		if (!(token is SamlSecurityToken samlSecurityToken))
		{
			ULS.SendTraceTag(8176018u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is not a SamlSecurityToken token. TokenType: '{0}'.", new object[1] { token.GetType().ToString() });
			throw new ArgumentException(null, "token");
		}
		if (samlSecurityToken.Assertion == null)
		{
			ULS.SendTraceTag(8176019u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The saml token has no assertions.");
			throw new ArgumentException(null, "token");
		}
		return ValidateAudienceConditions(samlSecurityToken.Assertion.Conditions);
	}

	protected override void ValidateConditions(SamlConditions conditions, bool enforceAudienceRestriction)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!enforceAudienceRestriction)
		{
			ULS.SendTraceTag(8176020u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Not validating SAML token audience restriction conditions.");
		}
		else
		{
			if (!ValidateAudienceConditions(conditions))
			{
				ULS.SendTraceTag(8176021u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Saml token failed to satisfy the audience restriction conditions.");
				throw new FailedAuthenticationException(SPResource.GetString("UnvalidatedAudienceUris", new object[0]));
			}
			ULS.SendTraceTag(8176022u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Saml token successfully satisfied the audience restriction conditions.");
		}
		((Saml11SecurityTokenHandler)this).ValidateConditions(conditions, false);
	}
}
