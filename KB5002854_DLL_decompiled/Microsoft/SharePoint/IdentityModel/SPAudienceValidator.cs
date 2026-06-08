using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPAudienceValidator
{
	public SPIisSettings IisSettings { get; private set; }

	public SPWebApplication RequestWebApplication { get; private set; }

	public SPUrlZone RequestZone { get; private set; }

	public IEnumerable<string> TrustedLoginProviderNames { get; private set; }

	public SPAudienceValidationMode ValidationMode { get; private set; }

	public SPAudienceValidator(SPAudienceValidationMode validationMode)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		ValidationMode = validationMode;
		SPWebApplication requestWebApplication = null;
		SPUrlZone requestZone = (SPUrlZone)0;
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			IisSettings = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri, ref requestWebApplication, ref requestZone);
			RequestZone = requestZone;
			RequestWebApplication = requestWebApplication;
		}
		if (IisSettings != null)
		{
			TrustedLoginProviderNames = IisSettings.TrustedClaimsAuthenticationProviderNames;
			ULS.SendTraceTag(9197086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Audience validator intialized.");
		}
		else
		{
			ULS.SendTraceTag(832194u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "IisSettings couldn't be retrieved for current context.");
		}
	}

	public bool ValidateAudiences(IEnumerable<Uri> audienceUris)
	{
		if (audienceUris == null)
		{
			ULS.SendTraceTag(8176001u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUris is null.");
			throw new ArgumentNullException("audienceUris");
		}
		bool result = false;
		foreach (Uri audienceUri in audienceUris)
		{
			if (ValidateAudience(audienceUri))
			{
				result = true;
				ULS.SendTraceTag(832195u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)200, "Audience validation succeeded. AudienceUri: '{0}'.", new object[1] { audienceUri.OriginalString });
				break;
			}
		}
		return result;
	}

	public bool ValidateAudience(Uri audienceUri)
	{
		if (null == audienceUri)
		{
			ULS.SendTraceTag(8176002u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null.");
			throw new ArgumentNullException("audienceUri");
		}
		bool flag = false;
		SPAudienceValidationParameters sPAudienceValidationParameters = new SPAudienceValidationParameters();
		sPAudienceValidationParameters.AudienceUri = audienceUri;
		SPAudienceValidationParameters validationParams = sPAudienceValidationParameters;
		return ValidateAudience(validationParams);
	}

	public virtual bool ValidateAudience(SPAudienceValidationParameters validationParams)
	{
		if (validationParams == null)
		{
			ULS.SendTraceTag(8176003u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The validationParams is null.");
			throw new ArgumentNullException("validationParams");
		}
		if (null == validationParams.AudienceUri)
		{
			ULS.SendTraceTag(4478162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)20, "Uri is required for audience validation.");
			throw new ArgumentException(null, "validationParams");
		}
		bool flag = false;
		Uri audienceUri = validationParams.AudienceUri;
		switch (ValidationMode)
		{
		case SPAudienceValidationMode.RelativeUri:
			flag = ValidateAudienceMatchesCurrentRequest(audienceUri.OriginalString);
			break;
		case SPAudienceValidationMode.AbsoluteUri:
			flag = ValidateAbsoluteUriAudience(audienceUri);
			break;
		case SPAudienceValidationMode.ProofTokenLogin:
			flag = ValidateAudienceMatchesCurrentRequestWithWildCard(audienceUri.OriginalString);
			break;
		case SPAudienceValidationMode.AbsoluteUriWithTenantId:
			flag = ValidateAudienceMatchesCurrentRequest(audienceUri, validationParams.TenantId);
			break;
		default:
			ULS.SendTraceTag(1430989u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Unkown validation mode. SPAudienceValidationMode: '{0}'.", new object[1] { ValidationMode });
			throw new SPAudienceValidatorInitializationException();
		}
		if (!flag)
		{
			ULS.SendTraceTag(832196u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Audience parameter is not valid for the request context. Mode: '{0}', Parameters: '{1}'.", new object[2]
			{
				ValidationMode,
				validationParams.ToString()
			});
		}
		return flag;
	}

	protected virtual bool ValidateAbsoluteUriAudience(Uri audienceUri)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (null == audienceUri)
		{
			ULS.SendTraceTag(8426244u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null.");
			throw new ArgumentNullException("audienceUri");
		}
		if (IisSettings == null)
		{
			ULS.SendTraceTag(832197u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "IisSettings are not loaded, they are required for SPAudienceValidationMode.AbsoluteUri mode.");
			throw new SPAudienceValidatorInitializationException();
		}
		bool flag = ValidateSingleAudienceCondition(audienceUri, ((SPPersistedObject)RequestWebApplication).Id, RequestZone, TrustedLoginProviderNames);
		if (!flag)
		{
			ULS.SendTraceTag(9197087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The absolute uri validation failed. AudienceUri: '{0}'.", new object[1] { ULSSanitizer.SanitizeAbsoluteUri(audienceUri) });
		}
		else
		{
			ULS.SendTraceTag(9197088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The absolute uri validation succeeded. AudienceUri: '{0}'.", new object[1] { ULSSanitizer.SanitizeAbsoluteUri(audienceUri) });
		}
		return flag;
	}

	public static bool ValidateSingleAudienceCondition(Uri audienceUri, Guid requestWebAppId, SPUrlZone requestZone, IEnumerable<string> trustedLoginProviderNames)
	{
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		if (null == audienceUri)
		{
			ULS.SendTraceTag(8176004u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null.");
			throw new ArgumentNullException("audienceUri");
		}
		bool flag = false;
		if (RetrieveWebApplicationIdAndZoneFromUri(audienceUri, out var webAppId, out var zone) && webAppId == requestWebAppId && ((object)zone).Equals((object)requestZone))
		{
			ULS.SendTraceTag(9197089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The audience uri loads a web application matches. AudienceUri: '{0}', InputWebApplicationId: '{1}', InputUrlZone: '{2}'.", new object[3]
			{
				ULSSanitizer.SanitizeAbsoluteUri(audienceUri),
				requestWebAppId,
				requestZone
			});
			flag = true;
		}
		else if (trustedLoginProviderNames != null)
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			foreach (string trustedLoginProviderName in trustedLoginProviderNames)
			{
				if (((SPPersistedObjectCollection<SPTrustedLoginProvider>)(object)local.TrustedLoginProviders)[trustedLoginProviderName].DefaultProviderRealm.Equals(audienceUri.ToString()))
				{
					ULS.SendTraceTag(9197090u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The audience uri matches a trusted login provider default provider realm. AudienceUri: '{0}', InputWebApplicationId: '{1}', InputUrlZone: '{2}', LoginProviderName: '{3}'.", new object[4]
					{
						ULSSanitizer.SanitizeAbsoluteUri(audienceUri),
						requestWebAppId,
						requestZone,
						trustedLoginProviderName
					});
					flag = true;
				}
				else
				{
					foreach (string value in ((SPPersistedObjectCollection<SPTrustedLoginProvider>)(object)local.TrustedLoginProviders)[trustedLoginProviderName].ProviderRealms.Values)
					{
						if (value.Equals(audienceUri.ToString()))
						{
							ULS.SendTraceTag(9197091u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The audience uri matches a trusted login provider provider realm. AudienceUri: '{0}', InputWebApplicationId: '{1}', InputUrlZone: '{2}', LoginProviderName: '{3}'.", new object[4]
							{
								ULSSanitizer.SanitizeAbsoluteUri(audienceUri),
								requestWebAppId,
								requestZone,
								trustedLoginProviderName
							});
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(9197120u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audience uri did not match a web application or trusted provider. AudienceUri: '{0}', InputWebApplicationId: '{1}', InputUrlZone: '{2}'.", new object[3]
			{
				ULSSanitizer.SanitizeAbsoluteUri(audienceUri),
				requestWebAppId,
				requestZone
			});
			flag = false;
		}
		return flag;
	}

	private static bool RetrieveWebApplicationIdAndZoneFromUri(Uri context, out Guid webAppId, out SPUrlZone zone)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		bool flag = false;
		webAppId = Guid.Empty;
		zone = (SPUrlZone)0;
		if (null != context)
		{
			SPAlternateUrl val2 = default(SPAlternateUrl);
			ISPSiteLookupInfo val3 = default(ISPSiteLookupInfo);
			bool flag2 = default(bool);
			SPWebApplication val = SPWebApplication.Lookup(SPFarm.Local, context, false, ref val2, ref val3, ref flag2);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				webAppId = ((SPPersistedObject)val).Id;
				if (val2 != null)
				{
					zone = (SPUrlZone)(int)val2.UrlZone;
				}
				else if (val3 != null)
				{
					zone = (SPUrlZone)(int)SPSiteCache.LookupZoneForHostHeaderSite(context, SPFarm.Local);
				}
				else
				{
					zone = (SPUrlZone)0;
				}
				ULS.SendTraceTag(9197121u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Found a web application that matched the context. Context: '{0}', WebApplicationId: '{1}', UrlZone: '{2}'.", new object[3] { context, webAppId, zone });
				return true;
			}
			ULS.SendTraceTag(9197122u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Could not find a web application that matches the context. Context: '{0}'.", new object[1] { context });
			return false;
		}
		ULS.SendTraceTag(9197123u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The context is null.");
		return false;
	}

	protected bool ValidateAudienceMatchesCurrentRequest(Uri audienceUri, string audienceTenantId)
	{
		if (null == audienceUri)
		{
			ULS.SendTraceTag(8176005u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null.");
			throw new ArgumentNullException("audienceUri");
		}
		bool isSPO = SPGlobal.GetIsSPO(true);
		if (!isSPO && !ValidateApplicationEndpointWithFallback(out var endPoint))
		{
			ULS.SendTraceTag(16808158u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "There is no application identity at the requested endpoint.");
			return false;
		}
		if (isSPO && !SPApplicationAuthenticationModule.TryMatchAllowedApplicationEndPoint(SPAlternateUrl.ContextUri, out endPoint))
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenValidateOAuthPoliciesForNonOAuthEndpoints))
			{
				ULS.SendTraceTag(4478163u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "There is no application identity at the requested request.");
				return false;
			}
			ULS.SendTraceTag(19443806u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "AudienceValidator is occuring for an OAuth token on an unallowed endpoint.");
		}
		else if ((SPServiceContext)null == SPServiceContext.Current)
		{
			ULS.SendTraceTag(18945032u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "There is no service context to validate the tenant id with.");
			return false;
		}
		bool flag = DoesAudienceMatch(audienceUri);
		bool flag2 = false;
		if (!flag)
		{
			ULS.SendTraceTag(4478164u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "SPAudienceValidator: Audience Uri doesn't match Current Request Uri Authority. Token Audience: '{0}'", new object[1] { audienceUri });
		}
		else
		{
			string text = default(string);
			if (SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(SPServiceContext.Current, ref text))
			{
				ULS.SendTraceTag(4478165u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Matching audience tenant identifier against cached realm. Realm: '{0}', InputRealm: '{1}'.", new object[2]
				{
					text,
					audienceTenantId ?? string.Empty
				});
				flag2 = SPRealmComparer.Compare(text, audienceTenantId);
			}
			if (!flag2)
			{
				text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
				ULS.SendTraceTag(4478166u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Matching audience tenant identifier against freshly-fetched realm. Realm: '{0}', InputRealm: '{1}'.", new object[2]
				{
					text,
					audienceTenantId ?? string.Empty
				});
				flag2 = SPRealmComparer.Compare(text, audienceTenantId);
			}
			if (!flag2)
			{
				ULS.SendTraceTag(18358871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)20, "The tenant identifier dit not match. Realm: '{0}', InputRealm: '{1}'.", new object[2]
				{
					text,
					audienceTenantId ?? string.Empty
				});
			}
		}
		if (flag && flag2)
		{
			ULS.SendTraceTag(9197124u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "The audience uri matched and so did the tenant. AudienceUri: '{0}', SudienceTenantId: '{1}'.", new object[2]
			{
				audienceUri,
				audienceTenantId ?? string.Empty
			});
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	protected bool ValidateAudienceMatchesCurrentRequestWithWildCard(string audienceUri)
	{
		if (string.IsNullOrWhiteSpace(audienceUri))
		{
			ULS.SendTraceTag(8176006u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null or empty.");
			throw new ArgumentNullException("audienceUri");
		}
		bool flag = false;
		string applicationId = "00000003-0000-0ff1-ce00-000000000000";
		string text = default(string);
		if (SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(SPServiceContext.Current, ref text))
		{
			ULS.SendTraceTag(2450402u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Matching audience uri, with wildcard, against cached realm. CachedRealm: '{0}'.", new object[1] { text });
			flag = DoesAudienceMatchWithWildCard(audienceUri, applicationId, text);
		}
		if (!flag)
		{
			text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
			ULS.SendTraceTag(2450403u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Matching audience uri, with wildcard, against freshly-fetched realm. Realm: '{0}'.", new object[1] { text });
			flag = DoesAudienceMatchWithWildCard(audienceUri, applicationId, text);
		}
		return flag;
	}

	protected bool ValidateAudienceMatchesCurrentRequest(string audienceUri)
	{
		if (string.IsNullOrWhiteSpace(audienceUri))
		{
			ULS.SendTraceTag(8176007u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null or empty.");
			throw new ArgumentNullException("audienceUri");
		}
		SPApplicationAuthenticationAllowedEndPoint endPoint = null;
		bool isSPO = SPGlobal.GetIsSPO(true);
		if (!isSPO && !ValidateApplicationEndpointWithFallback(out endPoint))
		{
			ULS.SendTraceTag(16808159u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "There is no application identity at the requested endpoint.");
			return false;
		}
		if (isSPO && !SPApplicationAuthenticationModule.TryMatchAllowedApplicationEndPoint(SPAlternateUrl.ContextUri, out endPoint))
		{
			ULS.SendTraceTag(1430990u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "There is no application identity at the requested endpoint.");
			return false;
		}
		if ((SPServiceContext)null == SPServiceContext.Current)
		{
			ULS.SendTraceTag(18945033u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "There is no service context to validate the tenant id with.");
			return false;
		}
		bool flag = false;
		string text = default(string);
		if (SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(SPServiceContext.Current, ref text))
		{
			ULS.SendTraceTag(3536832u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Matching audience uri against cached realm. CachedRealm: '{0}'.", new object[1] { text });
			flag = DoesAudienceMatch(audienceUri, endPoint.ApplicationId, text);
		}
		if (!flag)
		{
			text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
			ULS.SendTraceTag(3536833u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "Matching audience uri against freshly-fetched realm. Realm: '{0}'.", new object[1] { text });
			flag = DoesAudienceMatch(audienceUri, endPoint.ApplicationId, text);
		}
		return flag;
	}

	private bool ValidateApplicationEndpointWithFallback(out SPApplicationAuthenticationAllowedEndPoint endPoint)
	{
		bool result = false;
		if (SPApplicationAuthenticationModule.TryMatchAllowedApplicationEndPoint(SPAlternateUrl.ContextUri, out endPoint))
		{
			ULS.SendTraceTag(16808160u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Matched standard endpoint. URL: '{0}'", new object[1] { endPoint.RelativeEndPoint });
			result = true;
		}
		else if (HttpContext.Current == null)
		{
			ULS.SendTraceTag(16808161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Cannot fall back because the current context is NULL");
		}
		else if (HttpContext.Current.Request == null)
		{
			ULS.SendTraceTag(16808162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Cannot fall back because the current request is null");
		}
		else if (SPApplicationAuthenticationModule.TryMatchAllowedApplicationEndPoint(SPAlternateUrl.GetOriginalUriFromRequest(HttpContext.Current.Request), out endPoint))
		{
			ULS.SendTraceTag(16808163u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Matched the fallback endpoint. URL: '{0}'", new object[1] { endPoint.RelativeEndPoint });
			result = true;
		}
		else
		{
			ULS.SendTraceTag(16809984u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Both endpoints failed to match");
		}
		return result;
	}

	private bool DoesAudienceMatch(Uri audienceUri)
	{
		bool flag = DoesAudienceMatch(audienceUri, SPAlternateUrl.ContextUri);
		if (flag)
		{
			ULS.SendTraceTag(16809985u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The incoming token audience matches the ContextUri.");
		}
		else if (SPGlobal.GetIsSPO(true))
		{
			ULS.SendTraceTag(16809986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Could not match the token audience against the ContextUri and we do not execute fallback logic in SPO.");
		}
		else if (HttpContext.Current == null && HttpContext.Current.Request == null)
		{
			ULS.SendTraceTag(16809987u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Current request is missing from the HttpContext.  Cannot fall back.");
		}
		else
		{
			ULS.SendTraceTag(16809988u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Failed to match audience URI with the internal URI.  Trying the external URI.");
			flag = DoesAudienceMatch(audienceUri, SPAlternateUrl.GetOriginalUriFromRequest(HttpContext.Current.Request));
		}
		return flag;
	}

	private bool DoesAudienceMatch(Uri audienceUri, Uri requestUri)
	{
		if (null == audienceUri)
		{
			ULS.SendTraceTag(8176008u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "The audienceUri is null.");
			throw new ArgumentNullException("audienceUri");
		}
		bool result = false;
		if (audienceUri.IsAbsoluteUri)
		{
			Uri uri = new Uri(requestUri.GetLeftPart(UriPartial.Authority), UriKind.Absolute);
			result = audienceUri == uri;
		}
		return result;
	}

	private static bool DoesAudienceMatch(string audienceUri, string applicationId, string realm)
	{
		bool flag = false;
		string uriString = null;
		string text = null;
		if (HttpContext.Current != null && FileServiceHelper.IsCurrentRequestVroomCall(HttpContext.Current.Request) && FileServiceHelper.TryGetTokenFromVroomSharesId(HttpContext.Current.Request, ref text, ref uriString))
		{
			ULS.SendTraceTag(24479491u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "DoesAudienceMatch: This is a shares request with tempauth token. Audience validation will be done against the url in the shares id.");
			flag = DoesAudienceMatch(audienceUri, applicationId, realm, new Uri(uriString));
		}
		else
		{
			flag = DoesAudienceMatch(audienceUri, applicationId, realm, SPAlternateUrl.ContextUri);
		}
		if (flag)
		{
			ULS.SendTraceTag(16809989u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "The incoming token audience matches the ContextUri.");
		}
		else if (SPGlobal.GetIsSPO(true))
		{
			ULS.SendTraceTag(16809990u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Could not match the token audience against the ContextUri and we do not execute fallback logic in SPO.");
		}
		else if (HttpContext.Current == null && HttpContext.Current.Request == null)
		{
			ULS.SendTraceTag(16809991u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Current request is missing from the HttpContext.  Cannot fall back.");
		}
		else
		{
			ULS.SendTraceTag(16809992u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Failed to match audience URI with the internal URI.  Tring the external URI.");
			flag = DoesAudienceMatch(audienceUri, applicationId, realm, SPAlternateUrl.GetOriginalUriFromRequest(HttpContext.Current.Request));
		}
		return flag;
	}

	private static bool DoesAudienceMatch(string audienceUri, string applicationId, string realm, Uri requestUri)
	{
		OAuth2EndpointIdentity val = OAuth2EndpointIdentity.Create(realm, applicationId, requestUri);
		if (!audienceUri.Equals(((object)val).ToString(), StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1381219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Audience validation failed. Expected Audience:'{0}', Received Audience:'{1}'.", new object[2]
			{
				((object)val).ToString(),
				audienceUri
			});
			return false;
		}
		return true;
	}

	private static bool DoesAudienceMatchWithWildCard(string audienceUri, string applicationId, string realm)
	{
		OAuth2EndpointIdentity val = OAuth2EndpointIdentity.Create(realm, applicationId, SPAlternateUrl.ContextUri);
		OAuth2EndpointIdentity val2 = OAuth2EndpointIdentity.Create(realm, applicationId, (Uri)null);
		if (!SPTrustedIssuerComparer.Matches(audienceUri, ((object)val).ToString()) && !SPTrustedIssuerComparer.Matches(audienceUri, ((object)val2).ToString()))
		{
			ULS.SendTraceTag(3536834u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Audience validation failed. Expected Audience 1: '{0}' Expected Audience 2: '{1}', Received Audience: '{2}'.", new object[3]
			{
				((object)val).ToString(),
				((object)val2).ToString(),
				audienceUri
			});
			return false;
		}
		ULS.SendTraceTag(3536835u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Audience validation succeeded. Expected Audience 1: '{0}' Expected Audience 2: '{1}', Received Audience: '{2}'.", new object[3]
		{
			((object)val).ToString(),
			((object)val2).ToString(),
			audienceUri
		});
		return true;
	}
}
