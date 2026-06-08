using System;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

public class SPSessionSecurityTokenRequestData
{
	private byte[] m_CookieBytes;

	private string m_CookieString;

	private SPSessionSecurityTokenCookieValue m_CookieValue;

	private SPTokenCacheEntry m_CacheEntry;

	private string m_SubscriptionId;

	private byte[] m_NewCookieBytes;

	private string m_NewCookieString;

	private SPSessionSecurityTokenCookieValue m_NewCookieValue;

	private SecurityToken m_NewToken;

	private SPTokenCacheEntry m_NewEntry;

	public byte[] CookieBinaryData
	{
		get
		{
			return m_CookieBytes;
		}
		set
		{
			m_CookieBytes = value;
		}
	}

	public string CookieString
	{
		get
		{
			return m_CookieString;
		}
		protected set
		{
			m_CookieString = value;
		}
	}

	public SPSessionSecurityTokenCookieValue CookieValue
	{
		get
		{
			return m_CookieValue;
		}
		protected set
		{
			m_CookieValue = value;
		}
	}

	public SecurityToken CachedToken
	{
		get
		{
			SecurityToken result = null;
			if (m_CacheEntry != null)
			{
				result = m_CacheEntry.Token;
			}
			return result;
		}
	}

	internal SPTokenCacheEntry CacheEntry
	{
		get
		{
			return m_CacheEntry;
		}
		set
		{
			m_CacheEntry = value;
		}
	}

	public SessionSecurityToken CachedSessionToken
	{
		get
		{
			SecurityToken cachedToken = CachedToken;
			SessionSecurityToken val = (SessionSecurityToken)(object)((cachedToken is SessionSecurityToken) ? cachedToken : null);
			if (val == null && CachedToken != null)
			{
				ULS.SendTraceTag(6173708u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: CachedToken is not SessionSecurityToken.");
			}
			return val;
		}
	}

	public string SubscriptionId
	{
		get
		{
			return m_SubscriptionId;
		}
		protected set
		{
			m_SubscriptionId = value;
		}
	}

	public Guid SubscriptionIdAsGuid
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			Guid result = Guid.Empty;
			if (string.IsNullOrWhiteSpace(SubscriptionId))
			{
				ULSTraceLevel val = (ULSTraceLevel)100;
				if (SPGlobal.IsSPO)
				{
					val = (ULSTraceLevel)10;
				}
				ULS.SendTraceTag(25180053u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, val, "Token Request Data: SubscriptionId is null or empty.");
			}
			else if (!Guid.TryParse(m_SubscriptionId, out result))
			{
				ULS.SendTraceTag(25180054u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: SubscriptionId is not a guid. Value: '{0}'.", new object[1] { m_SubscriptionId });
			}
			return result;
		}
	}

	public byte[] NewCookieBinaryData
	{
		get
		{
			return m_NewCookieBytes;
		}
		internal set
		{
			m_NewCookieBytes = value;
		}
	}

	public string NewCookieString
	{
		get
		{
			return m_NewCookieString;
		}
		internal set
		{
			m_NewCookieString = value;
		}
	}

	public SPSessionSecurityTokenCookieValue NewCookieValue
	{
		get
		{
			return m_NewCookieValue;
		}
		internal set
		{
			m_NewCookieValue = value;
		}
	}

	public SecurityToken NewToken => m_NewToken;

	public SessionSecurityToken NewSessionToken
	{
		get
		{
			SecurityToken newToken = NewToken;
			SessionSecurityToken val = (SessionSecurityToken)(object)((newToken is SessionSecurityToken) ? newToken : null);
			if (val == null && NewToken != null)
			{
				ULS.SendTraceTag(7156131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: NewToken is not SessionSecurityToken.");
			}
			return val;
		}
		internal set
		{
			m_NewToken = (SecurityToken)(object)value;
		}
	}

	internal SPTokenCacheEntry NewCacheEntry
	{
		get
		{
			return m_NewEntry;
		}
		set
		{
			m_NewEntry = value;
		}
	}

	public virtual bool InitializeAndValidate(byte[] cookieBinaryData)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		CookieBinaryData = cookieBinaryData;
		if (cookieBinaryData == null)
		{
			ULS.SendTraceTag(6173709u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The CookieBinaryData is null.");
		}
		else if (!InitializeCookieDataForRequest())
		{
			ULS.SendTraceTag(6173710u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Couldn't initialize cook data for request.");
			result = false;
		}
		else if (!InitializeSiteSubscription())
		{
			ULS.SendTraceTag(18712602u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Failure initializing site subscription for request. Uri: '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			result = false;
		}
		else if (!ValidateCookieValue())
		{
			ULS.SendTraceTag(6173711u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Token Request Data: Couldn't validate request cookie.");
			result = false;
		}
		else if ((int)CookieValue.IssuerType == 0)
		{
			ULS.SendTraceTag(6173712u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Unknown issuer type for cookie's identity. UserName: '{0}'.", new object[1] { CookieValue.UserName });
			result = false;
		}
		else if (!InitializeTokenDataForRequest())
		{
			ULS.SendTraceTag(6173714u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Failure intializing token for request. UserName: '{0}'.", new object[1] { CookieValue.UserName });
			result = false;
		}
		else
		{
			ULS.SendTraceTag(6173715u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Initialized and validated request data. UserName: '{0}', IssuerType: '{1}'.", new object[2] { CookieValue.UserName, CookieValue.IssuerType });
			result = true;
		}
		return result;
	}

	protected virtual bool InitializeCookieDataForRequest()
	{
		bool flag = false;
		string text = null;
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = null;
		if (CookieBinaryData == null)
		{
			flag = false;
			ULS.SendTraceTag(6173716u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: No cookie bytes.");
		}
		else if ((sPSessionSecurityTokenCookieValue = SPClaimsUtility.GetCookieValueHandler()) == null)
		{
			flag = false;
			ULS.SendTraceTag(6173717u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Could not get cookie value handler.");
		}
		else if ((text = SPTokenCache.Current.ReadTokenFromBytes(CookieBinaryData)) == null)
		{
			flag = false;
			ULS.SendTraceTag(6173718u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Null decoded cookie value in the request.");
		}
		else if (string.IsNullOrEmpty(text))
		{
			flag = false;
			ULS.SendTraceTag(6173719u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Empty decoded cookie value in the request.");
		}
		else if (!sPSessionSecurityTokenCookieValue.Initialize(text))
		{
			flag = false;
			ULS.SendTraceTag(6173720u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Cookie didn't initialize properly.");
		}
		else
		{
			flag = true;
			CookieString = text;
			CookieValue = sPSessionSecurityTokenCookieValue;
			ULS.SendTraceTag(6173721u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Cookie value is intialized. UserName: '{0}'.", new object[1] { sPSessionSecurityTokenCookieValue.UserName });
		}
		return flag;
	}

	[Obsolete("Method deprecated.")]
	protected virtual bool InitializeSiteSubscriptionForRequest()
	{
		bool flag = false;
		try
		{
			SubscriptionId = SPTokenCache.Current.GetSiteSubscriptionIdFromUri(SPAlternateUrl.ContextUri);
			flag = true;
			ULS.SendTraceTag(6173722u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Successfully intialized SubscriptionId data for request. SubscriptionId: '{0}'.", new object[1] { SubscriptionId });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6173723u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Exception intializing SubscriptionId data for request. Exception: '{0}'.", new object[1] { ex });
			flag = false;
		}
		return flag;
	}

	private bool InitializeSiteSubscription()
	{
		bool flag = false;
		try
		{
			Guid siteSubscriptionId = Guid.Empty;
			bool flag2 = false;
			if (SPClaimsUtility.TryGetCurrentSiteSubscriptionId(null, out siteSubscriptionId))
			{
				SubscriptionId = siteSubscriptionId.ToString();
				if (flag2)
				{
					ULS.SendTraceTag(18944992u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Found subscription id in legacy auth mode: '{0}'.", new object[1] { siteSubscriptionId });
				}
			}
			else
			{
				ULS.SendTraceTag(18944993u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: SubscriptionId set to null. LegacyMode: '{0}'.", new object[1] { flag2 });
				SubscriptionId = null;
			}
			flag = true;
			ULS.SendTraceTag(18905242u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Successfully initialized SubscriptionId data for request. SubscriptionId: '{0}'.", new object[1] { SubscriptionId });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18905243u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Exception intializing SubscriptionId data for request. Exception: '{0}'.", new object[1] { ex.ToString() });
			flag = false;
		}
		return flag;
	}

	private bool ValidateCookieAudience(Guid webApplicationId, SPUrlZone urlZone)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPAudienceValidationMode validationMode = CookieValue.ValidationMode;
		if (validationMode == SPAudienceValidationMode.AbsoluteUri)
		{
			if (CookieValue.AudienceUri == null)
			{
				ULS.SendTraceTag(18905250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Cookie does not have audience Uri set.");
				return false;
			}
			if (!SPAudienceValidator.ValidateSingleAudienceCondition(CookieValue.AudienceUri, webApplicationId, urlZone, null))
			{
				ULS.SendTraceTag(18905251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Cookie has failed audience validation. AudienceUri: '{0}'.", new object[1] { CookieValue.AudienceUri });
				return false;
			}
			ULS.SendTraceTag(18905280u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Request Data: Cookie audience validation was successful. AudienceUri: '{0}'.", new object[1] { CookieValue.AudienceUri });
			return true;
		}
		ULS.SendTraceTag(18905281u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Cookie has failed audience validation. Validation mode not supported: '{0}'.", new object[1] { CookieValue.ValidationMode });
		return false;
	}

	protected virtual bool InitializeTokenDataForRequest()
	{
		bool flag = false;
		if (CookieValue == null)
		{
			ULS.SendTraceTag(6173724u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: No cookie data for request.");
			return false;
		}
		CacheEntry = SPTokenCache.Current.TryGetCacheEntry(SubscriptionId, CookieValue.UserKey);
		return true;
	}

	protected virtual bool ValidateCookieValue()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Invalid comparison between I4 and Unknown
		bool flag = false;
		SPUrlZone urlZone = (SPUrlZone)0;
		SPWebApplication val = null;
		if (CookieValue == null)
		{
			ULS.SendTraceTag(6173725u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: CookieValue is null.");
			return false;
		}
		if (!CookieValue.IsValid)
		{
			ULS.SendTraceTag(6173726u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Cookie isn't valid. UserName: '{0}'.", new object[1] { CookieValue.UserName });
			return false;
		}
		if (SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri, ref val, ref urlZone) == null)
		{
			ULS.SendTraceTag(6173727u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Couldn't get IIS settings.");
			return false;
		}
		if (!ValidateCookieAudience(((SPPersistedObject)val).Id, urlZone))
		{
			ULS.SendTraceTag(18905282u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: Cookie has failed audience validation. Cookie validation mode: '{0}'.", new object[1] { CookieValue.ValidationMode });
			return false;
		}
		if (CookieValue.IsExpired)
		{
			ULS.SendTraceTag(6173729u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Request Data: Found expired session authentication cookie for user so ignoring it. UserName: '{0}'.", new object[1] { CookieValue.UserName });
			HttpContext.Current.Response.Headers.Add("SPSessionAuthentication", "cookie-expired");
			if ((int)CookieValue.IssuerType == 0 || 116 == (int)CookieValue.IssuerType)
			{
				ULS.SendTraceTag(6173730u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Expired cookie found so signing the user out. UserName: '{0}'. Expiration date: '{1}'.", new object[2] { CookieValue.UserName, CookieValue.Expires });
				SessionAuthenticationModule sessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule;
				sessionAuthenticationModule.SignOut();
			}
			else
			{
				ULS.SendTraceTag(6173731u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Expired cookie so marking the cookie as invalid. UserName: '{0}'. Expiration date: '{1}'.", new object[2] { CookieValue.UserName, CookieValue.Expires });
			}
			return false;
		}
		ULS.SendTraceTag(6173760u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Request Data: Cookie is valid. UserName: '{0}'.", new object[1] { CookieValue.UserName });
		return true;
	}

	public byte[] GetCookieBinaryData(SPSessionSecurityTokenRequestDataKind kind)
	{
		byte[] array = null;
		switch (kind)
		{
		case SPSessionSecurityTokenRequestDataKind.Current:
			array = CookieBinaryData;
			break;
		case SPSessionSecurityTokenRequestDataKind.Update:
			array = NewCookieBinaryData;
			break;
		default:
			array = null;
			ULS.SendTraceTag(7156160u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The kind is unsupported. Kind: '{0}'.", new object[1] { kind });
			break;
		}
		return array;
	}

	public string GetCookieString(SPSessionSecurityTokenRequestDataKind kind)
	{
		string text = null;
		switch (kind)
		{
		case SPSessionSecurityTokenRequestDataKind.Current:
			text = CookieString;
			break;
		case SPSessionSecurityTokenRequestDataKind.Update:
			text = NewCookieString;
			break;
		default:
			text = null;
			ULS.SendTraceTag(7156161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The kind is unsupported. Kind: '{0}'.", new object[1] { kind });
			break;
		}
		return text;
	}

	public SPSessionSecurityTokenCookieValue GetCookieValue(SPSessionSecurityTokenRequestDataKind kind)
	{
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = null;
		switch (kind)
		{
		case SPSessionSecurityTokenRequestDataKind.Current:
			sPSessionSecurityTokenCookieValue = CookieValue;
			break;
		case SPSessionSecurityTokenRequestDataKind.Update:
			sPSessionSecurityTokenCookieValue = NewCookieValue;
			break;
		default:
			sPSessionSecurityTokenCookieValue = null;
			ULS.SendTraceTag(7156162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The kind is unsupported. Kind: '{0}'.", new object[1] { kind });
			break;
		}
		return sPSessionSecurityTokenCookieValue;
	}

	public SecurityToken GetToken(SPSessionSecurityTokenRequestDataKind kind)
	{
		SecurityToken securityToken = null;
		switch (kind)
		{
		case SPSessionSecurityTokenRequestDataKind.Current:
			securityToken = CachedToken;
			break;
		case SPSessionSecurityTokenRequestDataKind.Update:
			securityToken = NewToken;
			break;
		default:
			securityToken = null;
			ULS.SendTraceTag(7156163u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The kind is unsupported. Kind: '{0}'.", new object[1] { kind });
			break;
		}
		return securityToken;
	}

	public SessionSecurityToken GetSessionToken(SPSessionSecurityTokenRequestDataKind kind)
	{
		SessionSecurityToken val = null;
		switch (kind)
		{
		case SPSessionSecurityTokenRequestDataKind.Current:
			val = CachedSessionToken;
			break;
		case SPSessionSecurityTokenRequestDataKind.Update:
			val = NewSessionToken;
			break;
		default:
			val = null;
			ULS.SendTraceTag(7156164u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The kind is unsupported. Kind: '{0}'.", new object[1] { kind });
			break;
		}
		return val;
	}

	internal SPTokenCacheEntry GetCacheEntry(SPSessionSecurityTokenRequestDataKind kind)
	{
		SPTokenCacheEntry val = null;
		switch (kind)
		{
		case SPSessionSecurityTokenRequestDataKind.Current:
			val = CacheEntry;
			break;
		case SPSessionSecurityTokenRequestDataKind.Update:
			val = NewCacheEntry;
			break;
		default:
			val = null;
			ULS.SendTraceTag(7156165u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Request Data: The kind is unsupported. Kind: '{0}'.", new object[1] { kind });
			break;
		}
		return val;
	}

	public bool CheckCookieData(SPSessionSecurityTokenRequestDataKind kind)
	{
		bool flag = false;
		if (GetCookieBinaryData(kind) == null || GetCookieBinaryData(kind).Length == 0)
		{
			ULS.SendTraceTag(7156166u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The cookies bytes are null or empty. Kind: '{0}'.", new object[1] { kind });
			return false;
		}
		if (string.IsNullOrEmpty(GetCookieString(kind)))
		{
			ULS.SendTraceTag(7156167u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The cookies strign is null or empty. Kind: '{0}'.", new object[1] { kind });
			return false;
		}
		if (GetCookieValue(kind) == null)
		{
			ULS.SendTraceTag(7156168u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The cookie value is null. Kind: '{0}'.", new object[1] { kind });
			return false;
		}
		return true;
	}

	internal bool TryGetSiteSubscriptionSettings(out SPSiteSubscriptionSettings settings, out Guid siteSubscriptionId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		settings = null;
		siteSubscriptionId = Guid.Empty;
		bool flag = false;
		try
		{
			if (string.IsNullOrEmpty(SubscriptionId) || !Guid.TryParse(SubscriptionId, out siteSubscriptionId) || siteSubscriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(19502082u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "TryGetSiteSubscriptionSettings: Could not find a valid site subscription id for the request.");
				flag = false;
			}
			else if ((settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(siteSubscriptionId), true)) == null)
			{
				ULS.SendTraceTag(19502083u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "TryGetSiteSubscriptionSettings: Failed to load site subscription settings.");
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(19502084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "TryGetSiteSubscriptionSettings: Failed to load site subscription settings. SiteSubscriptionId: '{0}'. Ex: '{1}'.", new object[2]
			{
				SubscriptionId,
				ex.ToString()
			});
		}
		return flag;
	}
}
