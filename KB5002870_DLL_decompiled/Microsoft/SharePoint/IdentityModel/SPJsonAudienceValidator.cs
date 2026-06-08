using System;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPJsonAudienceValidator : SPAudienceValidator
{
	public SPJsonAudienceValidator(SPAudienceValidationMode validationMode)
		: base(validationMode)
	{
	}

	private bool TryValidateAudienceGuidAppId(SPAudienceValidationParameters validationParams, SPTrustedSecurityTokenService sts)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426245u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			return false;
		}
		if (!validationParams.GuidApplicationId.HasValue)
		{
			ULS.SendTraceTag(8426246u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams's GuidApplicationId is null.");
			return false;
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)sts)
		{
			ULS.SendTraceTag(8426247u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The sts is null.");
			return false;
		}
		bool flag = false;
		try
		{
			Guid result = Guid.Empty;
			if (!string.IsNullOrWhiteSpace(sts.DefaultClientIdentifier) && Guid.TryParse(sts.DefaultClientIdentifier, out result) && validationParams.GuidApplicationId.Equals(result))
			{
				ULS.SendTraceTag(8426248u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Audience Guid matches security token service default client identifier. Audience: '{0}', STS Default Identifier: '{1}', STS ID: '{2}'.", new object[3]
				{
					validationParams.GuidApplicationId,
					sts.DefaultClientIdentifier,
					((SPPersistedObject)sts).Id
				});
				flag = true;
			}
			else if (sts.ScopedClientIdentifier == null)
			{
				ULS.SendTraceTag(8426249u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Audience Guid does not match security token service default client identifier. Audience: '{0}', STS Default Identifier: '{1}', STS ID: '{2}'.", new object[3]
				{
					validationParams.GuidApplicationId,
					sts.DefaultClientIdentifier,
					((SPPersistedObject)sts).Id
				});
				flag = false;
			}
			else
			{
				foreach (string value in sts.ScopedClientIdentifier.Values)
				{
					if (!string.IsNullOrWhiteSpace(value) && Guid.TryParse(value, out result) && validationParams.GuidApplicationId.Equals(result))
					{
						ULS.SendTraceTag(8426250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Audience Guid matches security token service scoped client identifier. Audience: '{0}', STS Identifier: '{1}', STS ID: '{2}'.", new object[3]
						{
							validationParams.GuidApplicationId,
							value,
							((SPPersistedObject)sts).Id
						});
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(8426251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Audience Guid does not match security token service. Audience: '{0}', STS ID: '{1}'.", new object[2]
					{
						validationParams.GuidApplicationId,
						((SPPersistedObject)sts).Id
					});
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426252u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception validating audience Guid for security token service. Audience: '{0}', STS ID: '{1}', Exception: '{2}'.", new object[3]
			{
				validationParams.GuidApplicationId,
				((SPPersistedObject)sts).Id,
				ex
			});
			flag = false;
		}
		return flag;
	}

	private bool TryValidateAudienceGuidAppId(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426253u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			return false;
		}
		bool flag = false;
		try
		{
			if (!base.ValidationMode.HasFlag(SPAudienceValidationMode.GuidAppId))
			{
				ULS.SendTraceTag(8426254u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The ValidationMode is not set to include app id.");
				flag = false;
			}
			else if (!validationParams.GuidApplicationId.HasValue)
			{
				ULS.SendTraceTag(8426255u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The GuidApplicationId is null.");
				flag = false;
			}
			else if (validationParams.ApplicationId.Equals("00000003-0000-0ff1-ce00-000000000000"))
			{
				ULS.SendTraceTag(8426256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Audience Guid matches current App Id Guid. Audience: '{0}'.", new object[1] { validationParams.ApplicationId });
				flag = true;
			}
			else
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				foreach (SPTrustedSecurityTokenService item in (SPPersistedObjectCollection<SPTrustedSecurityTokenService>)(object)localOrThrow.TrustedSecurityTokenServices)
				{
					if (TryValidateAudienceGuidAppId(validationParams, item))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(8426257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Audience Guid does not match current App Id Guid or any trusted sts client id. Audience: '{0}'.", new object[1] { validationParams.ApplicationId });
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426258u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception validating audience Guid for security token service. Audience: '{0}', Exception: '{1}'.", new object[2] { validationParams.ApplicationId, ex });
			flag = false;
		}
		return flag;
	}

	private bool TryValidateAudienceRelativeUri(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			return false;
		}
		bool flag = false;
		try
		{
			if (!base.ValidationMode.HasFlag(SPAudienceValidationMode.RelativeUri))
			{
				ULS.SendTraceTag(8426260u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The ValidationMode is not set to include relative uri.");
				return false;
			}
			if (null == validationParams.AudienceUri)
			{
				ULS.SendTraceTag(8426261u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The AudienceUri is null.");
				return false;
			}
			if (!ValidateAudienceMatchesCurrentRequest(validationParams.AudienceUri.OriginalString))
			{
				ULS.SendTraceTag(8426262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The relative AudienceUri is NOT valid.");
				return false;
			}
			ULS.SendTraceTag(8426263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The relative AudienceUri is valid.");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426264u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception validating relative audience URI. Audience: '{0}', Exception: '{1}'.", new object[2] { validationParams.AudienceUri, ex });
			return false;
		}
	}

	private bool TryValidateAudienceAbsoluteUri(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426265u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			return false;
		}
		bool flag = false;
		try
		{
			if (!base.ValidationMode.HasFlag(SPAudienceValidationMode.AbsoluteUri))
			{
				ULS.SendTraceTag(8426266u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The ValidationMode is not set to include absolute uri.");
				return false;
			}
			if (null == validationParams.AudienceUri)
			{
				ULS.SendTraceTag(8426267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The AudienceUri is null.");
				return false;
			}
			if (!ValidateAbsoluteUriAudience(validationParams.AudienceUri))
			{
				ULS.SendTraceTag(8426268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The absolute AudienceUri is NOT valid.");
				return false;
			}
			ULS.SendTraceTag(8426269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The absolute AudienceUri is valid.");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception validating absolute audience URI. Audience: '{0}', Exception: '{1}'.", new object[2] { validationParams.AudienceUri, ex });
			return false;
		}
	}

	private bool TryValidateAudienceAbsoluteUriWithTenantId(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			return false;
		}
		bool flag = false;
		try
		{
			if (!base.ValidationMode.HasFlag(SPAudienceValidationMode.AbsoluteUriWithTenantId))
			{
				ULS.SendTraceTag(8426272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The ValidationMode is not set to include absolute uri.");
				return false;
			}
			if (null == validationParams.AudienceUri)
			{
				ULS.SendTraceTag(8426273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The AudienceUri is null.");
				return false;
			}
			if (string.IsNullOrWhiteSpace(validationParams.TenantId))
			{
				ULS.SendTraceTag(8426274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The TenantId is null or empty.");
				return false;
			}
			if (!ValidateAudienceMatchesCurrentRequest(validationParams.AudienceUri, validationParams.TenantId))
			{
				ULS.SendTraceTag(8426275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The AudienceUri and TenantID are NOT valid.");
				return false;
			}
			ULS.SendTraceTag(8426304u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The AudienceUri and TenantID are valid.");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426305u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception validating absolute audience URI. Audience: '{0}', Exception: '{1}'.", new object[2] { validationParams.AudienceUri, ex });
			return false;
		}
	}

	private bool TryValidateAudienceProofToken(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426306u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			return false;
		}
		bool flag = false;
		try
		{
			if (!base.ValidationMode.HasFlag(SPAudienceValidationMode.ProofTokenLogin))
			{
				ULS.SendTraceTag(8426307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The ValidationMode is not set to include absolute uri.");
				return false;
			}
			if (null == validationParams.AudienceUri)
			{
				ULS.SendTraceTag(8426308u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The AudienceUri is null.");
				return false;
			}
			if (!ValidateAudienceMatchesCurrentRequestWithWildCard(validationParams.AudienceUri.OriginalString))
			{
				ULS.SendTraceTag(8426309u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The proof token audience is NOT valid.");
				return false;
			}
			ULS.SendTraceTag(8426310u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The proof token audience is valid.");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception validating absolute audience URI. Audience: '{0}', Exception: '{1}'.", new object[2] { validationParams.AudienceUri, ex });
			return false;
		}
	}

	public override bool ValidateAudience(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8426312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			throw new ArgumentNullException("validationParams");
		}
		bool flag = false;
		if (base.ValidationMode.HasFlag(SPAudienceValidationMode.RelativeUri))
		{
			ULS.SendTraceTag(19220353u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying relative URI audience validation.");
			flag = TryValidateAudienceRelativeUri(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.AbsoluteUriWithTenantId))
		{
			ULS.SendTraceTag(19220354u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying absolute URI with tenant id audience validation.");
			flag = TryValidateAudienceAbsoluteUriWithTenantId(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.AbsoluteUri))
		{
			ULS.SendTraceTag(19220355u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying absolute URI audience validation.");
			flag = TryValidateAudienceAbsoluteUri(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.ProofTokenLogin))
		{
			ULS.SendTraceTag(19220356u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying proof token audience validation.");
			flag = TryValidateAudienceProofToken(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.GuidAppId))
		{
			ULS.SendTraceTag(19220357u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying application id audience validation.");
			flag = TryValidateAudienceGuidAppId(validationParams);
		}
		if (!flag)
		{
			ULS.SendTraceTag(8426313u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams are NOT valid. Mode: '{0}'.", new object[1] { base.ValidationMode });
		}
		else
		{
			ULS.SendTraceTag(8426314u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The validationParams are valid. Mode: '{0}'.", new object[1] { base.ValidationMode });
		}
		return flag;
	}

	private bool TryToGetRelativeUriParametersFromToken(JsonWebSecurityToken token, out SPAudienceValidationParameters validationParams)
	{
		if (token == null)
		{
			ULS.SendTraceTag(18945034u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token is null.");
			validationParams = null;
			return false;
		}
		bool flag = false;
		validationParams = null;
		try
		{
			Uri result = null;
			if (!Uri.TryCreate(token.Audience, UriKind.Relative, out result))
			{
				ULS.SendTraceTag(18945035u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The token audience is not a relative URI.");
				flag = false;
			}
			else
			{
				validationParams = new SPAudienceValidationParameters
				{
					AudienceUri = result
				};
				flag = true;
				ULS.SendTraceTag(18945036u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The token has a relative audience uri.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18945037u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception building audience paramters. Exception: '{0}'.", new object[1] { ex.ToString() });
			flag = false;
		}
		return flag;
	}

	private bool TryToGetAbsoluteUriParametersFromToken(JsonWebSecurityToken token, out SPAudienceValidationParameters validationParams)
	{
		if (token == null)
		{
			ULS.SendTraceTag(18945038u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token is null.");
			validationParams = null;
			return false;
		}
		bool flag = false;
		validationParams = null;
		try
		{
			Uri result = null;
			if (!Uri.TryCreate(token.Audience, UriKind.Absolute, out result))
			{
				ULS.SendTraceTag(18945039u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The token audience is not an absolute URI.");
				flag = false;
			}
			else
			{
				validationParams = new SPAudienceValidationParameters
				{
					AudienceUri = result
				};
				flag = true;
				ULS.SendTraceTag(18945040u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The token has an absolute audience uri.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18945041u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception building audience paramters. Exception: '{0}'.", new object[1] { ex });
			flag = false;
		}
		return flag;
	}

	private bool TryToGetAppIdParametersFromToken(JsonWebSecurityToken token, out SPAudienceValidationParameters validationParams)
	{
		if (token == null)
		{
			ULS.SendTraceTag(18945042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token is null.");
			validationParams = null;
			return false;
		}
		bool flag = false;
		validationParams = null;
		try
		{
			if (!Guid.TryParse(token.Audience, out var result))
			{
				ULS.SendTraceTag(18945043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The token audience is not a GUID.");
				flag = false;
			}
			else
			{
				validationParams = new SPAudienceValidationParameters
				{
					ApplicationId = result.ToString()
				};
				flag = true;
				ULS.SendTraceTag(18945044u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The token has a GUID audience.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18945045u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception building audience paramters. Exception: '{0}'.", new object[1] { ex });
			flag = false;
		}
		return flag;
	}

	private bool TryToGetAbsoluteUriWithTenantIdParametersFromToken(JsonWebSecurityToken token, out SPAudienceValidationParameters validationParams)
	{
		if (token == null)
		{
			ULS.SendTraceTag(8426315u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token is null.");
			validationParams = null;
			return false;
		}
		bool flag = false;
		validationParams = null;
		try
		{
			Uri result = null;
			_ = string.Empty;
			if (!Uri.TryCreate(token.Audience, UriKind.Absolute, out result))
			{
				ULS.SendTraceTag(8426316u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The token audience is not an absolute URI.");
				flag = false;
			}
			else
			{
				JsonWebTokenClaim singleClaim = token.Claims.GetSingleClaim("tid");
				if (singleClaim == null)
				{
					ULS.SendTraceTag(8426317u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token has no tenant identifier claim. ClaimType: '{0}'.", new object[1] { "tid" });
					flag = false;
				}
				else
				{
					validationParams = new SPAudienceValidationParameters
					{
						AudienceUri = result,
						TenantId = singleClaim.Value
					};
					flag = true;
					ULS.SendTraceTag(8426318u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The token has an absolute audience uri and a tenant id.");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8426319u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Exception building audience paramters. Exception: '{0}'.", new object[1] { ex.ToString() });
			flag = false;
		}
		return flag;
	}

	public bool ValidateAudience(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(8426320u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		ULS.SendTraceTag(19220358u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Validating Json token audience.");
		bool flag = false;
		SPAudienceValidationParameters validationParams = null;
		if (base.ValidationMode.HasFlag(SPAudienceValidationMode.RelativeUri) && TryToGetRelativeUriParametersFromToken(token, out validationParams))
		{
			ULS.SendTraceTag(19220359u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying relative URI audience validation.");
			flag = TryValidateAudienceRelativeUri(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.AbsoluteUriWithTenantId) && TryToGetAbsoluteUriWithTenantIdParametersFromToken(token, out validationParams))
		{
			ULS.SendTraceTag(19220360u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying absolute URI with tenant id audience validation.");
			flag = TryValidateAudienceAbsoluteUriWithTenantId(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.AbsoluteUri) && TryToGetAbsoluteUriParametersFromToken(token, out validationParams))
		{
			ULS.SendTraceTag(19220361u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying absolute URI audience validation.");
			flag = TryValidateAudienceAbsoluteUri(validationParams);
		}
		if (!flag && base.ValidationMode.HasFlag(SPAudienceValidationMode.GuidAppId) && TryToGetAppIdParametersFromToken(token, out validationParams))
		{
			ULS.SendTraceTag(19220362u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Trying application id audience validation.");
			flag = TryValidateAudienceGuidAppId(validationParams);
		}
		if (!flag)
		{
			ULS.SendTraceTag(8426321u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The token audience is NOT valid. Audience: '{0}', Mode: '{1}'.", new object[2] { token.Audience, base.ValidationMode });
		}
		else
		{
			ULS.SendTraceTag(8426322u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The token audience is valid. Audience: '{0}', Mode: '{1}'.", new object[2] { token.Audience, base.ValidationMode });
		}
		return flag;
	}
}
