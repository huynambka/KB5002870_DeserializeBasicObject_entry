using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.IdentityModel.Tokens;
using System.Security.Principal;
using System.Web;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.FederatedDirectory;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPTokenCache : SessionSecurityTokenHandler
{
	private const string WorkaroundXmlElementName = "SP";

	internal const string DontCacheToken = "SPTokenCacheDontCacheToken";

	private const int DisableRealUserCachingCheck = 52017;

	private static ReadOnlyCollection<CookieTransform> s_Transforms = new List<CookieTransform> { (CookieTransform)new DeflateCookieTransform() }.AsReadOnly();

	private SPDistributedSecurityTokenCache m_distributedTokenCache;

	private static bool s_shouldUseDistributedCache = SPDistributedCacheClusterConfigHelper.ShouldUseDistributedCache();

	private static Guid GenevaLogSwitch = new Guid("77a837bd-1897-4d1f-89a4-da2451592e87");

	private static Guid SPTokenCacheLogForUpdatedCookie = new Guid("ee5d66da-3255-40d1-8142-687a8d2bd11e");

	private static Guid SiteLoadKillSwitch = new Guid("D24D1484-9689-43B1-8F95-884CF1BF3D2E");

	private static readonly Guid SessionCookieLifetimeKillSwitch = new Guid("acb47402-aad1-4116-b5c9-c9ef8f656300");

	private static Guid GenevaLog4OIDCKillSwitch = new Guid("e1605c2d-1f17-4cee-93bc-8f827b35b892");

	internal static readonly Guid SiteLevelPolicyBehaviorFlag = new Guid("173bb1bf-6a04-4a88-8fd7-8414e7ee40d8");

	internal static readonly Guid AppEnforcedRestrictionsForToaaDefault = new Guid("694254fa-be2f-474e-b4fa-92724f4851a0");

	protected SessionSecurityToken AnonymousSessionSecurityToken => (SessionSecurityToken)(object)new SPDummySessionSecurityToken();

	internal static SPTokenCache Current => FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers[typeof(SessionSecurityToken)] as SPTokenCache;

	internal static bool UseDistributedCache => s_shouldUseDistributedCache;

	private SPWfeSecurityTokenCache WFETokenCache => SPDistributedSecurityTokenCacheInitializer.LocalTokenCache;

	private SPDistributedSecurityTokenCache DistributedTokenCache
	{
		get
		{
			if (m_distributedTokenCache == null)
			{
				m_distributedTokenCache = SPDistributedSecurityTokenCacheInitializer.DistributedTokenCache;
			}
			return m_distributedTokenCache;
		}
	}

	public SPTokenCache()
		: base(s_Transforms)
	{
	}

	public SPTokenCache(ReadOnlyCollection<CookieTransform> transforms)
		: base(s_Transforms)
	{
	}

	public SPTokenCache(XmlNodeList customConfigElements)
		: base(customConfigElements)
	{
	}

	public SPTokenCache(ReadOnlyCollection<CookieTransform> transforms, SecurityTokenCache tokenCache, TimeSpan tokenLifetime)
		: base(s_Transforms, tokenCache, tokenLifetime)
	{
	}

	[Obsolete("Please Use SPUtility.GetSubscriptionIdFromContext or GetSiteSubscriptionIdFromUri.")]
	internal static string GetSubscriptionIdFromContext(string context)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (context == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160773u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The context is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("context");
		}
		string text2 = null;
		try
		{
			SPSite val = new SPSite(SPFarm.Local, new Uri(context), true, SPUserToken.SystemAccount);
			try
			{
				if (val.SiteSubscription != null)
				{
					text2 = ((object)val.SiteSubscription.Id).ToString();
					ULS.SendTraceTag(1431136u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: Got site subscription. Value: '{0}', SPSite: '{1}', Context: '{2}'.", new object[3] { text2, val.ID, context });
				}
				else
				{
					ULS.SendTraceTag(2160774u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: No site subscription. SPSite: '{0}', Context: '{1}'.", new object[2] { val.ID, context });
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			string text3 = SPUtility.ExceptionTraceString((Exception)ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160775u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Could not find SPSite. Context: '{0}', Stack: '{1}'.", new object[2] { context, text3 });
		}
		return text2;
	}

	public virtual string GetSiteSubscriptionIdFromUri(Uri context)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(SiteLoadKillSwitch, "7/24/2017", "Use the old way of doing this."))
		{
			return GetSubscriptionIdFromContext(context.AbsoluteUri);
		}
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24155401u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "context", context);
		string text = null;
		try
		{
			SPSite val = new SPSite(context.AbsoluteUri, SPUserToken.SystemAccount);
			try
			{
				if (val.SiteSubscription != null)
				{
					text = ((object)val.SiteSubscription.Id).ToString();
					ULS.SendTraceTag(24155402u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: Found side subscription. Value: '{0}', SPSite: '{1}', Uri: '{2}'.", new object[3] { text, val.ID, context });
				}
				else
				{
					ULS.SendTraceTag(24155403u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: No site subscription. SPSite: '{0}', Uri: '{1}'.", new object[2] { val.ID, context });
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			string text2 = SPUtility.ExceptionTraceString((Exception)ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(24155404u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Could not find SPSite. Uri: '{0}', Stack: '{1}'.", new object[2] { context, text2 });
		}
		return text;
	}

	protected virtual Claim GetSingleClaimFromToken(SessionSecurityToken sessionToken, string claimType)
	{
		Claim result = null;
		if (sessionToken == null)
		{
			ULS.SendTraceTag(5592839u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "GetSingleClaimFromToken: Supplied session token was null.");
		}
		else
		{
			result = SPSessionSecurityTokenExtensions.GetSingleClaim(sessionToken, claimType);
		}
		return result;
	}

	[Obsolete("This shouldn't be used. There's very specific scenarios that are still allowed to call this.")]
	protected virtual bool GetCookieInformationFromToken(SessionSecurityToken sessionToken, SPSessionSecurityTokenCookieValueOption cookieOption, out SPSessionSecurityTokenCookieValue cookieObject, out string cookieString)
	{
		bool result = false;
		Claim singleClaimFromToken = GetSingleClaimFromToken(sessionToken, SPClaimTypes.TokenReference);
		cookieObject = null;
		cookieString = null;
		if (singleClaimFromToken == null)
		{
			ULS.SendTraceTag(5592845u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: No token reference in claims identity on session token.");
		}
		else if (string.IsNullOrEmpty(singleClaimFromToken.Value))
		{
			ULS.SendTraceTag(5592846u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: No token reference value in claims identity on session token.");
		}
		else if ((cookieObject = SPClaimsUtility.GetCookieValueHandler()) == null)
		{
			ULS.SendTraceTag(5592847u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not get cookie value handler.");
		}
		else if (!cookieObject.Initialize(singleClaimFromToken.Value, cookieOption))
		{
			ULS.SendTraceTag(5592848u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not parse token reference.");
			cookieObject = null;
		}
		else
		{
			ULS.SendTraceTag(5592849u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Got cookie information for user token. Username: <name>'{0}'</name>.", new object[1] { cookieObject.UserName });
			cookieString = singleClaimFromToken.Value;
			result = true;
		}
		return result;
	}

	[Obsolete("Cookie shouldn't be read directly from the token.")]
	protected virtual string GetCookieStringFromToken(SessionSecurityToken sessionToken, SPSessionSecurityTokenCookieValueOption cookieOption)
	{
		string cookieString = null;
		SPSessionSecurityTokenCookieValue cookieObject = null;
		if (!GetCookieInformationFromToken(sessionToken, cookieOption, out cookieObject, out cookieString))
		{
			ULS.SendTraceTag(6030869u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not get cookie string from token.");
			cookieString = null;
		}
		else
		{
			ULS.SendTraceTag(6030870u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Got cookie string from token.");
		}
		return cookieString;
	}

	[Obsolete("Cookie should not be read from the token anymore. Use token claims or the current cookie on the request instead.")]
	protected virtual SPSessionSecurityTokenCookieValue GetCookieObjectFromToken(SessionSecurityToken sessionToken, SPSessionSecurityTokenCookieValueOption cookieOption)
	{
		SPSessionSecurityTokenCookieValue cookieObject = null;
		string cookieString = null;
		if (!GetCookieInformationFromToken(sessionToken, cookieOption, out cookieObject, out cookieString))
		{
			ULS.SendTraceTag(6030871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not get cookie object from token.");
			cookieObject = null;
		}
		else
		{
			ULS.SendTraceTag(6030872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Got cookie object from token.");
		}
		return cookieObject;
	}

	internal static byte[] WriteTokenXml(string tokenValue)
	{
		byte[] array = null;
		SPTokenCache current = Current;
		return current.WriteTokenToBytes(tokenValue);
	}

	protected byte[] WriteTokenToBytes(string tokenValue)
	{
		if (tokenValue == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160779u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The tokenValue is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("tokenValue");
		}
		byte[] result = null;
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			using (XmlWriter writer = XmlWriter.Create(memoryStream))
			{
				using XmlWriter xmlWriter = XmlDictionaryWriter.CreateDictionaryWriter(writer);
				xmlWriter.WriteStartElement("SP");
				xmlWriter.WriteValue(tokenValue);
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
			}
			result = memoryStream.ToArray();
			ULS.SendTraceTag(1431139u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Successfully wrote token XML.");
		}
		catch (Exception ex)
		{
			string text2 = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(1431168u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache:  Failed to read token XML. Exception: '{0}', Stack: '{1}'.", new object[2] { ex, text2 });
		}
		return result;
	}

	public string ReadTokenFromBytes(byte[] tokenValue)
	{
		if (tokenValue == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160780u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache:  The tokenValue is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("tokenValue");
		}
		if (tokenValue.Length == 0)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160781u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache:  The tokenValue is empty. Stack: '{0}'.", new object[1] { text2 });
			throw new ArgumentException(null, "tokenValue");
		}
		string result = null;
		try
		{
			using XmlReader reader = XmlDictionaryReader.CreateTextReader(tokenValue, XmlDictionaryReaderQuotas.Max);
			using XmlReader xmlReader = XmlDictionaryReader.CreateDictionaryReader(reader);
			if (xmlReader.IsStartElement("SP"))
			{
				result = xmlReader.ReadElementContentAsString();
				ULS.SendTraceTag(1431169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache:  Successfully read tokenValue XML.");
			}
		}
		catch (Exception ex)
		{
			string text3 = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(1431170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache:  Failed to read tokenValue XML. Exception: '{0}', Stack: '{1}'.", new object[2] { ex, text3 });
		}
		return result;
	}

	public override byte[] WriteToken(SessionSecurityToken sessionToken)
	{
		if (sessionToken == null)
		{
			return new byte[0];
		}
		if (sessionToken.ClaimsPrincipal == null)
		{
			return new byte[0];
		}
		if (sessionToken.ClaimsPrincipal.Identities == null || sessionToken.ClaimsPrincipal.Identities.Count == 0)
		{
			return new byte[0];
		}
		if (sessionToken.ClaimsPrincipal.Identities[0].Claims == null || sessionToken.ClaimsPrincipal.Identities[0].Claims.Count == 0)
		{
			return new byte[0];
		}
		Claim singleClaimFromToken = GetSingleClaimFromToken(sessionToken, SPClaimTypes.TokenReference);
		string userkey = null;
		string text = "";
		if (singleClaimFromToken == null)
		{
			ULS.SendTraceTag(1857117u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Could not find token refence claim in sessionToken to be written. Trying ApplicationTokenCacheKey");
			singleClaimFromToken = GetSingleClaimFromToken(sessionToken, SPClaimTypes.ApplicationTokenCacheKey);
			if (singleClaimFromToken == null)
			{
				ULS.SendTraceTag(1431171u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not find token refence claim in sessionToken to be written.");
			}
			else
			{
				text = singleClaimFromToken.Value;
				userkey = singleClaimFromToken.Value;
			}
		}
		else
		{
			text = singleClaimFromToken.Value;
			SPSessionSecurityTokenCookieValue cookieValueHandler = SPClaimsUtility.GetCookieValueHandler();
			if (cookieValueHandler == null)
			{
				userkey = null;
				ULS.SendTraceTag(1644430u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not get cookie value handler.");
			}
			else if (string.IsNullOrEmpty(text))
			{
				userkey = null;
				ULS.SendTraceTag(1644431u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token refence claim value is empty.");
			}
			else if (!cookieValueHandler.Initialize(text, SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation))
			{
				userkey = null;
			}
			else
			{
				userkey = cookieValueHandler.UserKey;
				ULS.SendTraceTag(5592897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Writing token out as cookie. '{0}'.", new object[1] { cookieValueHandler.LogString() });
			}
		}
		HandleTokenCacheForWriteToken(userkey, sessionToken);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(19400082u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: New cookie value is empty. Throwing.");
			throw new InvalidOperationException();
		}
		return WriteTokenXml(text);
	}

	public override SecurityToken ReadToken(byte[] token)
	{
		SecurityToken securityToken = null;
		securityToken = ((HttpContext.Current.Request.Url.AbsolutePath.StartsWith("/_windows", StringComparison.OrdinalIgnoreCase) && SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "loginasanotheruser", "true", StringComparison.OrdinalIgnoreCase)) ? ((SecurityToken)(object)AnonymousSessionSecurityToken) : (SPUtility.UseCookieForClaimsAuth(HttpContext.Current) ? ReadTokenForCookieBasedAuthentication(token) : ReadTokenForClaimsWindowsAuthenticationOnly(token)));
		if (securityToken == null)
		{
			ULS.SendTraceTag(6173898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Did not find a security token for request.");
			securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		return securityToken;
	}

	protected virtual SPFormsAuthenticationOption GetRebuildTokenForFormsUserOptions(SPSessionSecurityTokenCookieValue cookieValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFormsAuthenticationOption val = (SPFormsAuthenticationOption)0;
		if (cookieValue.IsPersistent)
		{
			val = (SPFormsAuthenticationOption)(val | 1);
		}
		return val;
	}

	[Obsolete("Please use RebuildTokenForFormUser(SPSessionSecurityTokenRequestData requestData) instead.", false)]
	protected virtual SessionSecurityToken RebuildTokenForFormUser(SPSessionSecurityTokenCookieValue cookieValue, string key)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		if (cookieValue == null)
		{
			throw new ArgumentNullException("cookieValue");
		}
		Uri contextUri = SPAlternateUrl.ContextUri;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
		if (settingsForContext == null)
		{
			ULS.SendTraceTag(2205127u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get SPIisSettings for url. Uri: '{0}'.", new object[1] { contextUri });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IISSettingsNotFound", new object[0]));
		}
		if (!settingsForContext.UseClaimsAuthentication || !settingsForContext.UseFormsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(2205128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Not in claims forms auth for url. Uri: '{0}'.", new object[1] { contextUri });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "FormsNotEnabledForContext", new object[0]));
		}
		SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = settingsForContext.FormsClaimsAuthenticationProvider;
		SecurityToken securityToken = null;
		SessionSecurityToken val = null;
		try
		{
			SPFormsAuthenticationOption rebuildTokenForFormsUserOptions = GetRebuildTokenForFormsUserOptions(cookieValue);
			securityToken = SPSecurityContext.SecurityTokenForFormsAuthentication(SPSecurityContext.GetSafeAppliesToFromHttpContext(), formsClaimsAuthenticationProvider.MembershipProvider, formsClaimsAuthenticationProvider.RoleProvider, cookieValue.UserName, key, rebuildTokenForFormsUserOptions);
			if (securityToken != null)
			{
				IClaimsPrincipal val2 = SPFederationAuthenticationModule.AuthenticateUser(securityToken);
				val = new SessionSecurityToken(val2, (string)null, (DateTime?)securityToken.ValidFrom, (DateTime?)securityToken.ValidTo);
				val.IsPersistent = cookieValue.IsPersistent;
			}
		}
		catch (Exception ex)
		{
			if (SPSecurityTokenServiceFailureUtilities.IsSpecificTokenIssuanceFailureException(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure", "SessionRevokedByIdentityProvider"))
			{
				throw;
			}
			ULS.SendTraceTag(898079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Failed to rebuild the token for the user. UserName: <name>'{0}'</name>, Exception: '{1}'.", new object[2]
			{
				cookieValue.UserName,
				ex.ToString()
			});
		}
		return val;
	}

	internal static string GetWindowsUserKey(string userName)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		string text = null;
		NTAccount nTAccount = null;
		try
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(userName);
			nTAccount = SPActiveDirectoryClaimProvider.GetNTAccountFromClaim(val);
			userName = nTAccount.Value;
		}
		catch (ArgumentException)
		{
			nTAccount = new NTAccount(userName);
		}
		try
		{
			string text2 = null;
			SPMonitoredScope val2 = new SPMonitoredScope("GetWindowsUserKey: Translate NTAccount to SecurityIdentifier");
			try
			{
				text2 = nTAccount.Translate(typeof(SecurityIdentifier)).Value;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.PrimarySid, text2, SPClaimValueTypes.String, SPOriginalIssuers.Format((SPOriginalIssuerType)119));
		}
		catch (IdentityNotMappedException)
		{
			return null;
		}
	}

	internal static string GetWindowsUserNameFromContext(HttpContext context)
	{
		string result = string.Empty;
		if (!SPUtility.UseCookieForClaimsAuth(context))
		{
			bool flag = false;
			if (string.Equals(context.Request.ServerVariables["AUTH_TYPE"], "NTLM", StringComparison.OrdinalIgnoreCase) || string.Equals(context.Request.ServerVariables["AUTH_TYPE"], "Negotiate", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			if (!flag)
			{
				string text = context.Request.ServerVariables["HTTP_AUTHORIZATION"];
				if (!string.IsNullOrEmpty(text) && (text.StartsWith("NTLM", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Negotiate", StringComparison.OrdinalIgnoreCase)))
				{
					flag = true;
				}
			}
			if (flag)
			{
				result = context.Request.ServerVariables["AUTH_USER"];
			}
		}
		return result;
	}

	private bool ShouldForceReauthentication(SPTokenCacheEntry entry, SPSessionSecurityTokenCookieValue incomingCookie, string userName)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		if (incomingCookie == null)
		{
			throw new ArgumentNullException("incomingCookie");
		}
		ULS.SendTraceTag(6113439u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ShouldForceReauthentication: Performing session revocation check. Username: <name>'{0}'</name>, Cookie (UTC): '{1}', Token (UTC): '{2}'.", new object[3]
		{
			userName ?? string.Empty,
			incomingCookie.AuthenticationValidFromUtc.HasValue ? incomingCookie.AuthenticationValidFromUtc.Value.ToString() : "No value",
			entry.AuthenticationValidFromUtc.HasValue ? entry.AuthenticationValidFromUtc.Value.ToString() : "No value"
		});
		bool result = false;
		if (!entry.AuthenticationValidFromUtc.HasValue)
		{
			ULS.SendTraceTag(6113440u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "NeedToForceReauthentication: Token has never received a revocation signal. Requestor does not need to reauthenticate.");
			result = false;
		}
		else if (!incomingCookie.AuthenticationValidFromUtc.HasValue || incomingCookie.AuthenticationValidFromUtc.Value < entry.AuthenticationValidFromUtc.Value)
		{
			ULS.SendTraceTag(6113441u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)15, "ShouldForceReauthentication: Cookie valid-from time is absent or older than token valid-from time. Requestor must reauthenticate. Username: <name>'{0}'</name> Cookie (UTC): '{1}', ValidFrom (UTC): '{2}'.", new object[3]
			{
				userName ?? string.Empty,
				incomingCookie.AuthenticationValidFromUtc.HasValue ? incomingCookie.AuthenticationValidFromUtc.Value.ToString() : "No value",
				entry.AuthenticationValidFromUtc.Value.ToString()
			});
			result = true;
		}
		return result;
	}

	private SecurityToken ForceReauthentication(string userName, SPOriginalIssuerType issuerType)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between I4 and Unknown
		ULS.SendTraceTag(6113442u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Forcing reauthentication. UserName: <name>'{0}'</name>.", new object[1] { userName ?? string.Empty });
		if (!SPUtility.UseCookieForClaimsAuth(HttpContext.Current) || 119 == (int)issuerType)
		{
			HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
		}
		else
		{
			FederatedAuthentication.SessionAuthenticationModule.SignOut();
		}
		return (SecurityToken)(object)AnonymousSessionSecurityToken;
	}

	protected virtual SPSessionSecurityTokenRequestData CreateSessionSecurityTokenRequestData()
	{
		return new SPSessionSecurityTokenRequestData();
	}

	protected virtual bool IsRequestExcludedFromCookieRewrite(SPSessionSecurityTokenRequestData requestData)
	{
		bool result = false;
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (null == contextUri)
		{
			result = true;
			ULS.SendTraceTag(6173761u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Request uri is null.");
		}
		else if (SPUtility.IsLayoutsItemUri(contextUri, "SignOut.aspx") || SPUtility.IsLayoutsItemUri(contextUri, "Authenticate.aspx") || SPUtility.IsLayoutsItemUri(contextUri, "error.aspx") || IsClaimsAuthUriLocation(contextUri))
		{
			result = true;
			ULS.SendTraceTag(6173762u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Request uri is excluded from cookie re-write. Uri: '{0}'.", new object[1] { contextUri });
		}
		return result;
	}

	protected virtual bool IsRequestExcludedFromCookieRefresh(SPSessionSecurityTokenRequestData requestData)
	{
		bool result = false;
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (null == contextUri)
		{
			result = true;
			ULS.SendTraceTag(6173763u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Request uri is null.");
		}
		else if (SPUtility.IsLayoutsItemUri(contextUri, "SignOut.aspx") || SPUtility.IsLayoutsItemUri(contextUri, "Authenticate.aspx") || SPUtility.IsLayoutsItemUri(contextUri, "error.aspx") || IsClaimsAuthUriLocation(contextUri))
		{
			result = true;
			ULS.SendTraceTag(6173764u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Request uri is excluded from cookie refresh. Uri: '{0}'.", new object[1] { contextUri });
		}
		return result;
	}

	protected virtual bool IsRequestExcludedFromTokenRefresh(SPSessionSecurityTokenRequestData requestData)
	{
		bool result = false;
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (null == contextUri)
		{
			result = true;
			ULS.SendTraceTag(6173765u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Request uri is null.");
		}
		else if (SPUtility.IsLayoutsItemUri(contextUri, "SignOut.aspx") || SPUtility.IsLayoutsItemUri(contextUri, "Authenticate.aspx") || SPUtility.IsLayoutsItemUri(contextUri, "error.aspx") || IsClaimsAuthUriLocation(contextUri))
		{
			result = true;
			ULS.SendTraceTag(6173766u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Request uri is excluded from cookie refresh. Uri: '{0}'.", new object[1] { contextUri });
		}
		return result;
	}

	protected virtual bool IsClaimsAuthUriLocation(Uri uriToCheck)
	{
		if (null == uriToCheck)
		{
			throw new ArgumentNullException("uriToCheck");
		}
		if (!uriToCheck.IsAbsoluteUri)
		{
			uriToCheck = new Uri(new Uri("http://localhost/"), uriToCheck);
		}
		bool result = false;
		string text = HttpUtility.UrlDecode(uriToCheck.AbsolutePath);
		if (text.StartsWith(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls("_login", "default.aspx")), StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		else if (text.StartsWith(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls("_forms", "default.aspx")), StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		else if (text.StartsWith(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls("_windows", "default.aspx")), StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		else if (text.StartsWith(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls("_trust", "default.aspx")), StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	protected virtual bool AreCookiesConsistentForWrite(SPSessionSecurityTokenCookieValue cookieValueOne, SPSessionSecurityTokenCookieValue cookieValueTwo)
	{
		bool flag = false;
		if (cookieValueOne == null)
		{
			ULS.SendTraceTag(6173767u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValueOne is null.");
			return false;
		}
		if (cookieValueTwo == null)
		{
			ULS.SendTraceTag(6173768u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValueTwo is null.");
			return false;
		}
		if (cookieValueOne.IsPersistent != cookieValueTwo.IsPersistent)
		{
			ULS.SendTraceTag(6173769u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Cookies are NOT consistent on IsPersistent.");
			return false;
		}
		ULS.SendTraceTag(6173770u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Cookies are consistent on IsPersistent.");
		return true;
	}

	protected virtual bool IsCookieDataValidForWrite(SPSessionSecurityTokenRequestData requestData, SPSessionSecurityTokenRequestDataKind cookieKind)
	{
		bool result = false;
		bool flag = SPSessionSecurityTokenRequestDataKind.Update == cookieKind;
		if (requestData == null)
		{
			ULS.SendTraceTag(7156169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The requestData is null.");
		}
		else if (cookieKind == SPSessionSecurityTokenRequestDataKind.None)
		{
			ULS.SendTraceTag(7156170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookieKind is None.");
		}
		else if (flag && !requestData.CheckCookieData(SPSessionSecurityTokenRequestDataKind.Current))
		{
			ULS.SendTraceTag(7156171u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: This is marked as an update but there is no original cookie data.");
		}
		else if (flag && !AreCookiesConsistentForWrite(requestData.GetCookieValue(SPSessionSecurityTokenRequestDataKind.Current), requestData.GetCookieValue(cookieKind)))
		{
			ULS.SendTraceTag(7156172u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie value to write isn't consistent with the current cookie value.");
		}
		else if (flag)
		{
			ULS.SendTraceTag(7156173u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Cookies are consistent for write update.");
			result = true;
		}
		else
		{
			ULS.SendTraceTag(7156174u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Cookie is valid for rewrite.");
			result = true;
		}
		return result;
	}

	protected virtual bool AreTokenAndCookieConsistentForWrite(SPSessionSecurityTokenCookieValue cookieValue, SessionSecurityToken sessionToken)
	{
		bool flag = false;
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = null;
		if (cookieValue == null)
		{
			ULS.SendTraceTag(6173771u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			return false;
		}
		if (sessionToken == null)
		{
			ULS.SendTraceTag(6173772u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: SessionToken is null.");
			return false;
		}
		if ((sPSessionSecurityTokenCookieValue = GetCookieObjectFromToken(sessionToken, SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation)) == null)
		{
			ULS.SendTraceTag(6173773u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Cookie value couldn't be obtained from token so declining to refresh token.");
			return false;
		}
		if (!AreCookiesConsistentForWrite(cookieValue, sPSessionSecurityTokenCookieValue))
		{
			ULS.SendTraceTag(6173774u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Token and cookie are NOT consistent.");
			return false;
		}
		ULS.SendTraceTag(6173775u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Token and cookie are consistent.");
		return true;
	}

	protected virtual bool DoesCookieNeedToBeRewritten(SPSessionSecurityTokenRequestData requestData)
	{
		bool flag = false;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173776u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return false;
		}
		if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			return false;
		}
		if (requestData.CachedSessionToken == null)
		{
			ULS.SendTraceTag(6173778u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CachedSessionToken is null.");
			return false;
		}
		if (IsRequestExcludedFromCookieRewrite(requestData))
		{
			ULS.SendTraceTag(6173779u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Request is excluded from cookie rewrite.");
			return false;
		}
		return true;
	}

	protected virtual bool DoesCookieNeedToBeRefreshed(SPSessionSecurityTokenRequestData requestData)
	{
		bool flag = false;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173780u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return false;
		}
		if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173781u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			return false;
		}
		if (requestData.CachedSessionToken == null)
		{
			ULS.SendTraceTag(6173782u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CachedSessionToken is null.");
			return false;
		}
		if (IsRequestExcludedFromCookieRefresh(requestData))
		{
			ULS.SendTraceTag(6173783u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Request is excluded from cookie refresh.");
			return false;
		}
		long cookieRefreshWindow = GetCookieRefreshWindow(requestData);
		if (requestData.CookieValue.Expires.Ticks - DateTime.UtcNow.Ticks >= cookieRefreshWindow)
		{
			ULS.SendTraceTag(6173784u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Cookie does not need to be refreshed. CookieExpires: '{0}'.", new object[1] { requestData.CookieValue.Expires });
			return false;
		}
		ULS.SendTraceTag(6173785u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Cookie needs to be refreshed. CookieExpires: '{0}'.", new object[1] { requestData.CookieValue.Expires });
		return true;
	}

	protected virtual long GetCookieRefreshWindow(SPSessionSecurityTokenRequestData requestData)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		long ticks = SPSecurityTokenServiceManager.Local.CookieLifetimeRefreshWindow.Ticks;
		if (SPKillSwitch.IsActivated(SessionCookieLifetimeKillSwitch, "10/13/2017", "AuthZen_SessionCookieLifetime"))
		{
			ULS.SendTraceTag(25180055u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Killswitch AuthZen_SessionCookieLifetime is activated.");
		}
		else
		{
			try
			{
				if (requestData.SubscriptionIdAsGuid == Guid.Empty)
				{
					ULSTraceLevel val = (ULSTraceLevel)100;
					if (SPGlobal.IsSPO)
					{
						val = (ULSTraceLevel)10;
					}
					ULS.SendTraceTag(25180056u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, val, "Token Request Data: SubscriptionId is null or empty.");
				}
				else if (!Flighting.IsExpFeatureEnabledForSubscriptionId(ExpFeatureId.AuthZenSessionCookieLifetime, requestData.SubscriptionIdAsGuid, false))
				{
					ULS.SendTraceTag(25180057u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The AuthZenSessionCookieLifetime flight is not enabled in tenant. SiteSubscriptionId: '{0}'.", new object[1] { requestData.SubscriptionId });
				}
				else if (requestData.CookieValue.IsPersistent)
				{
					ULS.SendTraceTag(25180058u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: CookieValue is persistent so using CookieLifetimeRefreshWindow.");
				}
				else
				{
					ULS.SendTraceTag(25180061u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: CookieValue is session so using SessionCookieLifetimeRefreshWindow.");
					ticks = SPSecurityTokenServiceManager.Local.SessionCookieLifetimeRefreshWindow.Ticks;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25180062u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Problem checking session cookie lifetime. Exception: '{0}'.", new object[1] { ex.ToString() });
			}
		}
		ULS.SendTraceTag(25180063u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Cookie lifetime refresh window value: '{0}'.", new object[1] { ticks });
		return ticks;
	}

	protected virtual bool DoesTokenNeedToBeRefreshed(SPSessionSecurityTokenRequestData requestData)
	{
		bool flag = false;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173786u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			flag = false;
		}
		else if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173787u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			flag = false;
		}
		else if (requestData.CachedSessionToken == null)
		{
			ULS.SendTraceTag(6173788u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CachedSessionToken is null.");
			flag = false;
		}
		else if (IsRequestExcludedFromTokenRefresh(requestData))
		{
			ULS.SendTraceTag(6173789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Request is excluded from token refresh.");
			flag = false;
		}
		else if (!DoesCookieNeedToBeRefreshed(requestData))
		{
			ULS.SendTraceTag(6173790u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Token will not be refreshed because cookie does not needs to be refreshed.");
			flag = false;
		}
		else if (AreTokenAndCookieConsistentForWrite(requestData.CookieValue, requestData.CachedSessionToken))
		{
			ULS.SendTraceTag(6173791u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Token and cookie are consistent so declining to refresh token.");
			flag = false;
		}
		else
		{
			ULS.SendTraceTag(6173792u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Token and cookie are NOT consitent so forcing token refresh.");
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(6173793u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Token needs a refresh.");
		}
		else
		{
			ULS.SendTraceTag(6173794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Token does NOT need a refresh.");
		}
		return flag;
	}

	protected virtual SessionSecurityToken RebuildTokenForFormUser(SPSessionSecurityTokenRequestData requestData, bool initializeFromRebuiltToken, SPFormsAuthenticationOption tokenOptions)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return RebuildTokenForFormUser(requestData, initializeFromRebuiltToken, tokenOptions, null, null);
	}

	private SessionSecurityToken RebuildTokenForFormUser(SPSessionSecurityTokenRequestData requestData, bool initializeFromRebuiltToken, SPFormsAuthenticationOption tokenOptions, SPAuthenticationSessionAttributes? sessionAttributes, SPAuthenticationSessionAttributes? sessionAttributesToUpdate)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		SessionSecurityToken val = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
		if (requestData == null)
		{
			ULS.SendTraceTag(6173795u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			val = null;
			requestData.NewSessionToken = null;
		}
		else if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173824u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			val = null;
			requestData.NewSessionToken = null;
		}
		else if (settingsForContext == null)
		{
			ULS.SendTraceTag(6173825u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get SPIisSettings for url. Uri: '{0}'.", new object[1] { contextUri });
			val = null;
			requestData.NewSessionToken = null;
		}
		else if (!settingsForContext.UseClaimsAuthentication || !settingsForContext.UseFormsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(6173826u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Not in claims forms auth for url. Uri: '{0}'.", new object[1] { contextUri });
			val = null;
			requestData.NewSessionToken = null;
		}
		else
		{
			SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = settingsForContext.FormsClaimsAuthenticationProvider;
			SecurityToken securityToken = null;
			try
			{
				securityToken = ((!initializeFromRebuiltToken) ? SPSecurityContext.SecurityTokenForFormsAuthentication(SPSecurityContext.GetSafeAppliesToFromHttpContext(), formsClaimsAuthenticationProvider.MembershipProvider, formsClaimsAuthenticationProvider.RoleProvider, requestData.CookieValue.UserName, requestData.CookieString, tokenOptions, (bool?)true, sessionAttributes, sessionAttributesToUpdate, (string)null, (long?)null, (DateTime?)null, (DateTime?)null) : SPSecurityContext.SecurityTokenForFormsAuthentication(SPSecurityContext.GetSafeAppliesToFromHttpContext(), formsClaimsAuthenticationProvider.MembershipProvider, formsClaimsAuthenticationProvider.RoleProvider, requestData.CookieValue.UserName, requestData.CookieString, tokenOptions, (bool?)false));
				if (securityToken == null)
				{
					ULS.SendTraceTag(6173827u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Failed to rebuild a token for the user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
					val = null;
					requestData.NewSessionToken = null;
				}
				else
				{
					IClaimsPrincipal val2 = null;
					if (initializeFromRebuiltToken)
					{
						ULS.SendTraceTag(21516356u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Authenticating user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
						val2 = SPFederationAuthenticationModule.AuthenticateUser(securityToken);
					}
					else
					{
						ULS.SendTraceTag(21516357u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Getting principal for user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
						val2 = SPFederationAuthenticationModule.GetPrincipalFromToken(securityToken);
					}
					val = new SessionSecurityToken(val2, (string)null, (DateTime?)securityToken.ValidFrom, (DateTime?)securityToken.ValidTo);
					val.IsPersistent = requestData.CookieValue.IsPersistent;
					requestData.NewSessionToken = val;
				}
			}
			catch (Exception ex)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsSpecificTokenIssuanceFailureException(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure", "SessionRevokedByIdentityProvider"))
				{
					throw;
				}
				ULS.SendTraceTag(6173828u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Failed to rebuild the token for the user. Username: <name>'{0}'</name>: '{1}'.", new object[2]
				{
					requestData.CookieValue.UserName,
					ex.ToString()
				});
				val = null;
			}
		}
		return val;
	}

	protected virtual SessionSecurityToken RebuildTokenForFormUser(SPSessionSecurityTokenRequestData requestData)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SessionSecurityToken val = null;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173829u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return null;
		}
		if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173830u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			return null;
		}
		SPFormsAuthenticationOption rebuildTokenForFormsUserOptions = GetRebuildTokenForFormsUserOptions(requestData.CookieValue);
		return RebuildTokenForFormUser(requestData, initializeFromRebuiltToken: true, rebuildTokenForFormsUserOptions);
	}

	private SecurityToken RebuildTokenIfPossible(SPSessionSecurityTokenRequestData requestData)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between I4 and Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between I4 and Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		SecurityToken result = null;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173831u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			result = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		else if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173832u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
			result = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		else if (119 == (int)requestData.CookieValue.IssuerType)
		{
			ULS.SendTraceTag(22897117u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Identity is for windows so no rebuild is possible.");
			HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
			result = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		else if (102 == (int)requestData.CookieValue.IssuerType)
		{
			SessionSecurityToken val = null;
			bool flag = false;
			try
			{
				val = RebuildTokenForFormUser(requestData);
			}
			catch (Exception ex)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsSpecificTokenIssuanceFailureException(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure", "SessionRevokedByIdentityProvider"))
				{
					ULS.SendTraceTag(6332625u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token cache: Received session revocation signal for user. Forcing reauthentication. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
					flag = true;
				}
				else
				{
					if (ValidateNonCookieReferenceToken(val))
					{
						ULS.SendMappedEventTag(6173833u, (ULSEventBase)(object)ULSEvent.eventAuthentication_TokenRefreshFailed_EventId_8347, new object[2]
						{
							"Token refresh SCOM monitor event. This event is expected and should not be used by itself for SPO incident diagnosis. Exception: '{0}'.",
							ex.ToString()
						});
						throw;
					}
					val = null;
				}
			}
			if (flag)
			{
				result = ForceReauthentication(requestData);
			}
			else if (val == null)
			{
				ULS.SendTraceTag(6173834u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Failed to rebuild forms user token for user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
			}
			else
			{
				ULS.SendTraceTag(6173835u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Successfully rebuilt forms user token for user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
				requestData.NewCacheEntry = new SPTokenCacheEntry((SecurityToken)(object)val);
				AddCachedToken(requestData.SubscriptionId, requestData.CookieValue.UserKey, requestData.NewCacheEntry);
				if (ShouldForceReauthentication(requestData, SPSessionSecurityTokenRequestDataKind.Update))
				{
					result = ForceReauthentication(requestData);
				}
				else
				{
					ReplaceCookieFromNewToken(requestData);
					result = (SecurityToken)(object)val;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(6173836u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Failed to find token for user so signing out the user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
			SessionAuthenticationModule sessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule;
			sessionAuthenticationModule.SignOut();
			result = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		return result;
	}

	protected virtual void WriteCookie(SPSessionSecurityTokenRequestData requestData, SPSessionSecurityTokenRequestDataKind cookieKind)
	{
		if (requestData == null)
		{
			ULS.SendTraceTag(7156175u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The requestData is null.");
			return;
		}
		if (cookieKind == SPSessionSecurityTokenRequestDataKind.None)
		{
			ULS.SendTraceTag(7156176u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookieKind is None.");
			return;
		}
		if (!requestData.CheckCookieData(cookieKind))
		{
			ULS.SendTraceTag(7156177u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie data is missing.");
			return;
		}
		if (!IsCookieDataValidForWrite(requestData, cookieKind))
		{
			ULS.SendTraceTag(7156178u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie value to write isn't valid.");
			return;
		}
		bool isPersistent = requestData.GetCookieValue(cookieKind).IsPersistent;
		DateTime dateTime = (isPersistent ? requestData.GetCookieValue(cookieKind).Expires : DateTime.MinValue);
		ULS.SendTraceTag(7156179u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Writing cookie. CookieOperationKind: '{0}', Persistance: '{1}', Expiration: '{2}'.", new object[3] { cookieKind, isPersistent, dateTime });
		SessionAuthenticationModule sessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule;
		sessionAuthenticationModule.CookieHandler.Write(requestData.GetCookieBinaryData(cookieKind), sessionAuthenticationModule.CookieHandler.Name, dateTime, HttpContext.Current);
	}

	[Obsolete("Cookie is not generated or renewed on token rebuild anymore.")]
	protected void ReplaceCookieFromNewToken(SPSessionSecurityTokenRequestData requestData)
	{
		SPSessionSecurityTokenCookieValue cookieObject = null;
		string cookieString = null;
		if (requestData == null)
		{
			ULS.SendTraceTag(7156180u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return;
		}
		if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(7156181u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CurrentCookieValue is null.");
			return;
		}
		if (requestData.NewSessionToken == null)
		{
			ULS.SendTraceTag(7156182u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: NewSessionToken is null.");
			return;
		}
		if (!GetCookieInformationFromToken(requestData.NewSessionToken, SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation, out cookieObject, out cookieString))
		{
			ULS.SendTraceTag(7156183u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: New Cookie string couldn't be obtained from token.");
			return;
		}
		byte[] newCookieBinaryData = WriteTokenToBytes(cookieString);
		requestData.NewCookieString = cookieString;
		requestData.NewCookieBinaryData = newCookieBinaryData;
		requestData.NewCookieValue = cookieObject;
		WriteCookie(requestData, SPSessionSecurityTokenRequestDataKind.Update);
	}

	protected virtual void RewriteCookie(SPSessionSecurityTokenRequestData requestData)
	{
		if (requestData == null)
		{
			ULS.SendTraceTag(6173848u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return;
		}
		ULS.SendTraceTag(7156184u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Re-writing cookie.");
		WriteCookie(requestData, SPSessionSecurityTokenRequestDataKind.Current);
	}

	protected virtual void RefreshCookie(SPSessionSecurityTokenRequestData requestData)
	{
		if (requestData == null)
		{
			ULS.SendTraceTag(6173852u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return;
		}
		ULS.SendTraceTag(7156185u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Refreshing cookie from cached token.");
		requestData.NewSessionToken = requestData.CachedSessionToken;
		ReplaceCookieFromNewToken(requestData);
	}

	protected virtual SecurityToken RebuildTokenForCacheMiss(SPSessionSecurityTokenRequestData requestData)
	{
		SecurityToken result = null;
		if (requestData == null)
		{
			ULS.SendTraceTag(7684931u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
		}
		else
		{
			ULS.SendTraceTag(6173893u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Entry missing for user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
			result = RebuildTokenIfPossible(requestData);
		}
		return result;
	}

	protected virtual SecurityToken RefreshToken(SPSessionSecurityTokenRequestData requestData)
	{
		SecurityToken result = null;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173854u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
		}
		else
		{
			ULS.SendTraceTag(6173894u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Refreshing token for user. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName });
			result = RebuildTokenIfPossible(requestData);
		}
		return result;
	}

	private void UpdateCookieIfNecessary(SPSessionSecurityTokenRequestData requestData)
	{
		if (requestData == null)
		{
			ULS.SendTraceTag(6173855u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
		}
		else if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173856u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieValue is null.");
		}
		else if (requestData.CachedSessionToken == null)
		{
			ULS.SendTraceTag(6173857u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CachedToken is null.");
		}
		else if (requestData.CookieBinaryData == null)
		{
			ULS.SendTraceTag(6173858u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: CookieBinaryData is null.");
		}
		else if (requestData.CachedSessionToken != null && requestData.CookieValue != null && DoesCookieNeedToBeRefreshed(requestData))
		{
			RefreshCookie(requestData);
		}
		else if (requestData.CachedSessionToken != null && requestData.CookieValue != null && DoesCookieNeedToBeRewritten(requestData))
		{
			RewriteCookie(requestData);
		}
	}

	protected virtual bool InitializeAndValidateRequest(SPSessionSecurityTokenRequestData requestData, byte[] cookieBinaryData)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173859u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null.");
			return false;
		}
		if (!requestData.InitializeAndValidate(cookieBinaryData))
		{
			ULS.SendTraceTag(6173888u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Couldn't initialize data for request.");
			return false;
		}
		ULS.SendTraceTag(6173889u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Initialized and validated request data. Username: <name>'{0}'</name>, IssuerType: '{1}'.", new object[2]
		{
			requestData.CookieValue.UserName,
			requestData.CookieValue.IssuerType
		});
		return true;
	}

	private void CachePersistencyState(bool isPersisted)
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.ServerVariables != null)
		{
			ULS.SendTraceTag(6173890u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Token Cache: Storing is persisted value on HttpContext to make it available for later. IsPersistent: '{0}'.", new object[1] { isPersisted });
			SPSessionTokenWriteType sPSessionTokenWriteType = SPSessionTokenWriteType.WriteSessionCookie;
			if (isPersisted)
			{
				sPSessionTokenWriteType = SPSessionTokenWriteType.WritePersistentCookie;
			}
			NameValueCollection serverVariables = HttpContext.Current.Request.ServerVariables;
			int num = (int)sPSessionTokenWriteType;
			serverVariables["usePersistentCookie"] = num.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(6173891u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Token Cache: Stored is persisted value on HttpContext to make it available for later. IsPersistent: '{0}', ValueStored: '{1}'.", new object[2]
			{
				isPersisted,
				sPSessionTokenWriteType.ToString()
			});
		}
	}

	private SecurityToken ReadTokenForCookieBasedAuthentication(byte[] cookieBinaryData)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between I4 and Unknown
		SecurityToken securityToken = null;
		SPSessionSecurityTokenRequestData sPSessionSecurityTokenRequestData = CreateSessionSecurityTokenRequestData();
		bool flag = false;
		if (!InitializeAndValidateRequest(sPSessionSecurityTokenRequestData, cookieBinaryData))
		{
			securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		else if (sPSessionSecurityTokenRequestData.CachedToken != null && 119 == (int)sPSessionSecurityTokenRequestData.CookieValue.IssuerType)
		{
			NTAccount ntAccount = new NTAccount(sPSessionSecurityTokenRequestData.CookieValue.UserName);
			if (SPWindowsClaimsAuthenticationHttpModule.IsWindowsIdentityNeededAndMissing(HttpContext.Current, ntAccount))
			{
				ULS.SendTraceTag(6173892u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Found entry for user but we need the windows identity so force full windows auth cycle so we can cache the windows identity when we get it. Username: <name>'{0}'</name>.", new object[1] { sPSessionSecurityTokenRequestData.CookieValue.UserName });
				HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
				securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
			}
			else
			{
				securityToken = sPSessionSecurityTokenRequestData.CachedToken;
			}
		}
		else if (sPSessionSecurityTokenRequestData.CachedToken == null)
		{
			securityToken = RebuildTokenForCacheMiss(sPSessionSecurityTokenRequestData);
		}
		else if (sPSessionSecurityTokenRequestData.CachedSessionToken != null && DoesTokenNeedToBeRefreshed(sPSessionSecurityTokenRequestData))
		{
			securityToken = RefreshToken(sPSessionSecurityTokenRequestData);
		}
		else
		{
			flag = true;
		}
		if (flag | (sPSessionSecurityTokenRequestData.CachedSessionToken != null && securityToken != null && (object)securityToken != AnonymousSessionSecurityToken))
		{
			ULS.SendTraceTag(18985820u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Checking to see if we need to update the requestor's cookie.");
			if (ShouldForceReauthentication(sPSessionSecurityTokenRequestData, SPSessionSecurityTokenRequestDataKind.Current))
			{
				securityToken = ForceReauthentication(sPSessionSecurityTokenRequestData);
			}
			else
			{
				UpdateCookieIfNecessary(sPSessionSecurityTokenRequestData);
				if (securityToken == null)
				{
					securityToken = sPSessionSecurityTokenRequestData.CachedToken;
				}
			}
		}
		if (securityToken == null)
		{
			ULS.SendTraceTag(6173895u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Failed handle missing token for user. Username: <name>'{0}'</name>. SessionId: '{1}'.", new object[2]
			{
				(sPSessionSecurityTokenRequestData.CookieValue != null) ? sPSessionSecurityTokenRequestData.CookieValue.UserName : "N/A",
				"N/A"
			});
			securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		if (sPSessionSecurityTokenRequestData.CookieValue != null)
		{
			CachePersistencyState(sPSessionSecurityTokenRequestData.CookieValue.IsPersistent);
		}
		return securityToken;
	}

	private SecurityToken ReadTokenForClaimsWindowsAuthenticationOnly(byte[] token)
	{
		SecurityToken securityToken = null;
		string text = null;
		string text2 = null;
		if (token != null)
		{
			ReadTokenFromBytes(token);
		}
		if ((text = GetWindowsUserNameFromContext(HttpContext.Current)) == null || string.IsNullOrEmpty(text))
		{
			HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
			securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		else if ((text2 = GetWindowsUserKey(text)) == null || string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(6173896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Could not get user key so can't look up token. Username: <name>'{0}'</name>", new object[1] { text });
			securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
		}
		else
		{
			string siteSubscriptionIdFromUri = GetSiteSubscriptionIdFromUri(SPAlternateUrl.ContextUri);
			securityToken = TryGetCachedToken(siteSubscriptionIdFromUri, text2);
			if (securityToken == null)
			{
				HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
				securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
			}
			else
			{
				NTAccount ntAccount = new NTAccount(text);
				if (SPWindowsClaimsAuthenticationHttpModule.IsWindowsIdentityNeededAndMissing(HttpContext.Current, ntAccount))
				{
					ULS.SendTraceTag(6173897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Found entry for user but discarding to force windows auth because we need the windows identity object. Username: <name>'{0}'</name>.", new object[1] { text });
					HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
					securityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
				}
			}
		}
		return securityToken;
	}

	protected virtual bool ShouldForceReauthentication(SPSessionSecurityTokenRequestData requestData, SPSessionSecurityTokenRequestDataKind tokenKind)
	{
		bool result = false;
		if (requestData == null)
		{
			ULS.SendTraceTag(6173899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The RequestData is null.");
		}
		else if (tokenKind == SPSessionSecurityTokenRequestDataKind.None)
		{
			ULS.SendTraceTag(7156186u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The tokenKind is None.");
		}
		else if (requestData.GetCacheEntry(tokenKind) == null)
		{
			ULS.SendTraceTag(6173900u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The CacheEntry is null.");
		}
		else if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173901u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The CookieValue is null.");
		}
		else if (!requestData.GetCacheEntry(tokenKind).AuthenticationValidFromUtc.HasValue)
		{
			ULS.SendTraceTag(6173902u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Token has never received a revocation signal. Requestor does not need to reauthenticate.");
		}
		else if (!requestData.CookieValue.AuthenticationValidFromUtc.HasValue)
		{
			ULS.SendTraceTag(6173903u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Cookie valid-from time is absent. Requestor must reauthenticate. Username: <name>'{0}'</name>.", new object[1] { requestData.CookieValue.UserName ?? string.Empty });
			result = true;
		}
		else if (requestData.CookieValue.AuthenticationValidFromUtc.Value < requestData.GetCacheEntry(tokenKind).AuthenticationValidFromUtc.Value)
		{
			ULS.SendTraceTag(6173904u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)15, "Token Cache: Cookie valid-from time is older than token valid-from time. Requestor must reauthenticate. Username: <name>'{0}'</name>, Cookie (UTC): '{1}', ValidFrom (UTC): '{2}'.", new object[3]
			{
				requestData.CookieValue.UserName ?? string.Empty,
				requestData.CookieValue.AuthenticationValidFromUtc.HasValue ? requestData.CookieValue.AuthenticationValidFromUtc.Value.ToString() : "No value",
				requestData.GetCacheEntry(tokenKind).AuthenticationValidFromUtc.Value.ToString()
			});
			result = true;
		}
		return result;
	}

	protected virtual SecurityToken ForceReauthentication(SPSessionSecurityTokenRequestData requestData)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between I4 and Unknown
		if (requestData == null)
		{
			ULS.SendTraceTag(6173905u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The RequestData is null.");
			throw new ArgumentNullException("requestData");
		}
		if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(6173906u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The CookieValue is null.");
			throw new InvalidOperationException();
		}
		SecurityToken anonymousSessionSecurityToken = (SecurityToken)(object)AnonymousSessionSecurityToken;
		if (119 == (int)requestData.CookieValue.IssuerType)
		{
			HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
			ULS.SendTraceTag(6173907u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Forcing reauthentication by using windows authentication challenge. UserName: <name>'{0}'</name>", new object[1] { requestData.CookieValue.UserName ?? string.Empty });
		}
		else
		{
			FederatedAuthentication.SessionAuthenticationModule.SignOut();
			ULS.SendTraceTag(20805719u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: Forcing reauthentication by clearing the FedAuth cookie. UserName: <name>'{0}'</name>. SessionId: '{1}', SignIn: '{2}', Renewal: '{3}'.", new object[4]
			{
				requestData.CookieValue.UserName ?? string.Empty,
				"N/A",
				"N/A",
				"N/A"
			});
		}
		return anonymousSessionSecurityToken;
	}

	private bool ValidateNonCookieReferenceToken(SessionSecurityToken token)
	{
		bool flag = false;
		if (token == null)
		{
			ULS.SendTraceTag(18424655u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token is null");
			return false;
		}
		if (token.ClaimsPrincipal == null)
		{
			ULS.SendTraceTag(18424656u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token has null claims principal.");
			return false;
		}
		if (token.ClaimsPrincipal.Identities == null)
		{
			ULS.SendTraceTag(18424657u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token has null claims identities.");
			return false;
		}
		if (token.ClaimsPrincipal.Identities.Count != 1)
		{
			ULS.SendTraceTag(18424658u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token has incorrect identity count.");
			return false;
		}
		if (token.ClaimsPrincipal.Identities[0] == null)
		{
			ULS.SendTraceTag(18424659u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token has null claims identity.");
			return false;
		}
		if (token.ClaimsPrincipal.Identities[0].Claims == null)
		{
			ULS.SendTraceTag(18424660u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token has null claims.");
			return false;
		}
		if (token.ClaimsPrincipal.Identities[0].Claims.Count <= 5)
		{
			ULS.SendTraceTag(18424661u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The token identity has incorrect claim count. Count: '{0}'.", new object[1] { token.ClaimsPrincipal.Identities[0].Claims.Count });
			return false;
		}
		ULS.SendTraceTag(18424662u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: The token appears valid.");
		return true;
	}

	private bool ValidateCookieReferenceToken(SessionSecurityToken cookieReferenceToken)
	{
		bool flag = false;
		if (cookieReferenceToken == null)
		{
			ULS.SendTraceTag(18424663u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token is null.");
			return false;
		}
		if (cookieReferenceToken.ClaimsPrincipal == null)
		{
			ULS.SendTraceTag(18424664u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token has null claims principal.");
			return false;
		}
		if (cookieReferenceToken.ClaimsPrincipal.Identities == null)
		{
			ULS.SendTraceTag(18424665u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token has null claims identities.");
			return false;
		}
		if (cookieReferenceToken.ClaimsPrincipal.Identities.Count != 1)
		{
			ULS.SendTraceTag(18424666u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token has incorrect identity count.");
			return false;
		}
		if (cookieReferenceToken.ClaimsPrincipal.Identities[0] == null)
		{
			ULS.SendTraceTag(18424667u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token has null claims identity.");
			return false;
		}
		if (cookieReferenceToken.ClaimsPrincipal.Identities[0].Claims == null)
		{
			ULS.SendTraceTag(18424668u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token claims identity has null claims.");
			return false;
		}
		if (cookieReferenceToken.ClaimsPrincipal.Identities[0].Claims.Count != 1)
		{
			ULS.SendTraceTag(18424669u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token claims identity has incorrect claim count. Count: '{0}'.", new object[1] { cookieReferenceToken.ClaimsPrincipal.Identities[0].Claims.Count });
			return false;
		}
		Claim singleClaimFromToken = GetSingleClaimFromToken(cookieReferenceToken, SPClaimTypes.TokenReference);
		if (singleClaimFromToken == null)
		{
			ULS.SendTraceTag(18424670u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token identity does not have token reference claim.");
			return false;
		}
		ULS.SendTraceTag(18424671u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: The cookie token appears valid.");
		return true;
	}

	private bool SetNewCookieInformationFromCookieReferenceToken(SPSessionSecurityTokenRequestData requestData, SessionSecurityToken cookieReferenceToken)
	{
		bool flag = false;
		SPSessionSecurityTokenCookieValue cookieObject = null;
		string cookieString = null;
		requestData.NewCookieString = null;
		requestData.NewCookieBinaryData = null;
		requestData.NewCookieValue = null;
		if (requestData == null)
		{
			ULS.SendTraceTag(18424672u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: RequestData is null");
			return false;
		}
		if (requestData.CookieValue == null)
		{
			ULS.SendTraceTag(18424673u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: Current cookie value is null");
			return false;
		}
		if (cookieReferenceToken == null)
		{
			ULS.SendTraceTag(18424674u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token is null");
			return false;
		}
		if (!ValidateCookieReferenceToken(cookieReferenceToken))
		{
			ULS.SendTraceTag(18424675u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: The cookie token is not a cookie token");
			return false;
		}
		if (!GetCookieInformationFromToken(cookieReferenceToken, SPSessionSecurityTokenCookieValueOption.SkipSignatureValidation, out cookieObject, out cookieString))
		{
			ULS.SendTraceTag(18424704u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Token Cache: New cookie string couldn't be obtained from the cookie token request");
			return false;
		}
		byte[] newCookieBinaryData = WriteTokenToBytes(cookieString);
		requestData.NewCookieString = cookieString;
		requestData.NewCookieBinaryData = newCookieBinaryData;
		requestData.NewCookieValue = cookieObject;
		ULS.SendTraceTag(18424705u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token Cache: New cookie value obtained.");
		return true;
	}

	protected static string EncodeClaimIntoFormsSuffix(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		return SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer);
	}

	protected void InvalidateCachedToken(string cacheKey)
	{
		if (string.IsNullOrWhiteSpace(cacheKey))
		{
			ULS.SendTraceTag(8996619u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "InvalidateVelocityToken: cacheKey is null/empty.");
			throw new ArgumentNullException("cacheKey");
		}
		InvalidateVelocityToken(cacheKey);
		InvalidateLocalCacheToken(cacheKey);
	}

	private void InvalidateVelocityToken(string cacheKey)
	{
		if (string.IsNullOrWhiteSpace(cacheKey))
		{
			ULS.SendTraceTag(8996620u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "InvalidateVelocityToken: Invalid cacheKey.");
			throw new ArgumentNullException("cacheKey");
		}
		if (!UseDistributedCache || !SPDistributedSecurityTokenCacheInitializer.IsInitialized)
		{
			ULS.SendTraceTag(8996621u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "InvalidateVelocityToken: Distributed cache is not available.");
		}
		else if (DistributedTokenCache.GetObject(cacheKey) == null)
		{
			ULS.SendTraceTag(8996622u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Did not find an entry in velocity with key. Key: '{0}'.", new object[1] { cacheKey });
		}
		else
		{
			ULS.SendTraceTag(8996623u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Invalidating velocity cache for entry. Key: '{0}'.", new object[1] { cacheKey });
			((SPDistributedCache)DistributedTokenCache).Remove(cacheKey);
		}
	}

	private void InvalidateLocalCacheToken(string cacheKey)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(cacheKey))
		{
			ULS.SendTraceTag(8996624u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "InvalidateLocalCacheToken: Invalid cacheKey.");
			throw new ArgumentNullException("cacheKey");
		}
		WFETokenCache.TryGetValue(cacheKey, out var result);
		if (result == null)
		{
			ULS.SendTraceTag(8996625u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Did not find an entry in local cache with key. Key: '{0}'.", new object[1] { cacheKey });
			return;
		}
		ULS.SendTraceTag(8996626u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Invalidating local cache for entry. Key: '{0}'.", new object[1] { cacheKey });
		SPTokenCacheEntry token = new SPTokenCacheEntry((SecurityToken)(object)AnonymousSessionSecurityToken);
		WFETokenCache.Add(cacheKey, token);
	}

	protected static string GetCacheKey(string subscriptionId, string userKeyClaimValue)
	{
		if (string.IsNullOrEmpty(userKeyClaimValue))
		{
			ULS.SendTraceTag(8996627u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "GetCacheKey: UserKey parameter can't be null/empty.");
			throw new ArgumentNullException("userKeyClaimValue");
		}
		if (SPGlobal.IsSPO && string.IsNullOrEmpty(subscriptionId))
		{
			ULS.SendTraceTag(8996628u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "GetCacheKey: SubscriptionId parameter is null/empty in SPO. Ignoring.");
		}
		string text = null;
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			userKeyClaimValue.ToLowerInvariant(),
			subscriptionId ?? string.Empty
		});
	}

	internal SecurityToken TryGetCachedToken(string subscriptionId, string identity)
	{
		SPTokenCacheEntry val = TryGetCacheEntry(subscriptionId, identity);
		SecurityToken result = null;
		if (val != null)
		{
			result = val.Token;
		}
		return result;
	}

	internal SPTokenCacheEntry TryGetCacheEntry(string subscriptionId, string identity)
	{
		if (identity == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160776u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPTokenCache.TryGetCachedToken: The identity is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("identity");
		}
		SPTokenCacheEntry val = null;
		string cacheKey = GetCacheKey(subscriptionId, identity);
		try
		{
			val = TryGetCacheEntry(cacheKey);
			ULS.SendTraceTag(1431137u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: {0} a token from cache. Identity: '{1}', SiteSubscription: '{2}'.", new object[3]
			{
				(val == null) ? "Did not get" : "Got",
				identity,
				subscriptionId
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2188441u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)15, "Token Cache: Failed to get token from cache. Identity: '{0}', SiteSubscription: '{1}', Exception: '{2}'.", new object[3]
			{
				identity,
				subscriptionId,
				ex.ToString()
			});
		}
		return val;
	}

	internal void AddCachedToken(string subscriptionId, string identity, SPTokenCacheEntry value)
	{
		if (identity == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPTokenCache.AddCachedToken: The identity is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("identity");
		}
		if (value == null)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160778u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPTokenCache.AddCachedToken: The value is null. Stack: '{0}'.", new object[1] { text2 });
			throw new ArgumentNullException("value");
		}
		string cacheKey = GetCacheKey(subscriptionId, identity);
		try
		{
			AddCachedToken(cacheKey, value);
			ULS.SendTraceTag(1431138u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Successfully added token to cache. Identity: '{0}', SubscriptionId: '{1}'.", new object[2] { identity, subscriptionId });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2188442u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)15, "Token Cache: Failed to add token to cache. Identity: '{0}', SubscriptionId: '{1}', Exception: '{2}'.", new object[3]
			{
				identity,
				subscriptionId,
				ex.ToString()
			});
		}
	}

	private void AddCachedToken(string cachekey, SPTokenCacheEntry value)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenMemoryCacheOnlyRealUsers))
		{
			AddCachedTokenV2(cachekey, value);
		}
		else
		{
			AddCachedTokenV1(cachekey, value);
		}
	}

	private void AddCachedTokenV1(string cachekey, SPTokenCacheEntry value)
	{
		string text = string.Empty;
		if (UseDistributedCache)
		{
			try
			{
				if (SPDistributedSecurityTokenCacheInitializer.IsInitialized)
				{
					((SPDistributedCache)DistributedTokenCache).Put(cachekey, (object)value);
					text = "Token Cache: Added token to distributed cache.";
				}
				else
				{
					ULS.SendTraceTag(2168672u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Failed to add token from distributed cache. Key: '{0}'.(This is expected during the process warm up or if data cache Initialization is getting done by some other thread).", new object[1] { cachekey });
					ULS.SendTraceTag(2168673u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Reverting to local cache to Add the token. Key: '{0}'.", new object[1] { cachekey });
					WFETokenCache.Add(cachekey, value);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2168674u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "Token Cache: Failed to add token from distributed cache. Key: '{0}', Exception: '{1}'.", new object[2]
				{
					cachekey,
					ex.ToString()
				});
				ULS.SendTraceTag(2168675u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "Token Cache: Reverting to local cache to Add the token. Key: '{0}'.", new object[1] { cachekey });
				WFETokenCache.Add(cachekey, value);
			}
		}
		else
		{
			WFETokenCache.Add(cachekey, value);
			text = "Token Cache: Added token to local cache.";
		}
		ULS.SendTraceTag(1431178u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, text);
	}

	private void AddCachedTokenV2(string cachekey, SPTokenCacheEntry value)
	{
		bool flag = true;
		if (!SPFarm.Local.ServerDebugFlags.Contains(52017) && value != null && value.SessionToken != null && value.SessionToken.ClaimsPrincipal != null && ((IPrincipal)value.SessionToken.ClaimsPrincipal).Identity != null)
		{
			flag = IsRealUser(HttpContext.Current, ((IPrincipal)value.SessionToken.ClaimsPrincipal).Identity.Name);
		}
		string text = string.Empty;
		if (UseDistributedCache)
		{
			try
			{
				if (SPDistributedSecurityTokenCacheInitializer.IsInitialized)
				{
					DistributedTokenCache.PutV2(cachekey, value, flag);
					text = "Token Cache: Added token to distributed cache.";
				}
				else if (flag)
				{
					ULS.SendTraceTag(16873558u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Failed to add token from distributed cache. Key: '{0}'.(This is expected during the process warm up or if data cache Initialization is getting done by some other thread).", new object[1] { cachekey });
					ULS.SendTraceTag(16873559u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Reverting to local cache to Add the token. Key: '{0}'.", new object[1] { cachekey });
					WFETokenCache.Add(cachekey, value);
				}
			}
			catch (Exception ex)
			{
				if (flag)
				{
					ULS.SendTraceTag(16873560u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "Token Cache: Failed to add token from distributed cache. Key: '{0}', Exception: '{1}'.", new object[2]
					{
						cachekey,
						ex.ToString()
					});
					ULS.SendTraceTag(16873561u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "Token Cache: Reverting to local cache to Add the token. Key: '{0}'.", new object[1] { cachekey });
					WFETokenCache.Add(cachekey, value);
				}
			}
		}
		else if (flag)
		{
			WFETokenCache.Add(cachekey, value);
			text = "Token Cache: Added token to local cache.";
		}
		ULS.SendTraceTag(16873562u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, text);
	}

	private void AddCachedTokenWithoutTokenReference(SessionSecurityToken sessionToken, string siteSubscriptionId, string userKey)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (sessionToken == null)
		{
			ULS.SendTraceTag(18985821u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "AddCachedTokenWithoutTokenReference: Failed to find a new sessionToken.");
			throw new ArgumentNullException("sessionToken");
		}
		Claim singleClaimFromToken;
		if ((singleClaimFromToken = GetSingleClaimFromToken(sessionToken, SPClaimTypes.TokenReference)) == null)
		{
			ULS.SendTraceTag(18985822u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "AddCachedTokenWithoutTokenReference: No token reference in claims identity on session token.");
		}
		else if (!SPSessionSecurityTokenExtensions.TryRemoveClaim(sessionToken, singleClaimFromToken))
		{
			ULS.SendTraceTag(18985823u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "AddCachedTokenWithoutTokenReference: Failed to remove token reference claim from the new session token.");
		}
		SPTokenCacheEntry value = new SPTokenCacheEntry((SecurityToken)(object)sessionToken);
		AddCachedToken(siteSubscriptionId, userKey, value);
	}

	private SPTokenCacheEntry TryGetCacheEntry(string cacheKey)
	{
		SPTokenCacheEntry result = null;
		string text = string.Empty;
		if (UseDistributedCache)
		{
			try
			{
				text = "distributed";
				if (SPDistributedSecurityTokenCacheInitializer.IsInitialized)
				{
					SPTokenCacheEntry val = DistributedTokenCache.GetObject(cacheKey);
					if (val == null)
					{
						return null;
					}
					result = val;
				}
				else
				{
					ULS.SendTraceTag(2168704u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Failed to get token from distributed cache. Key: '{0}'.(This is expected during the process warm up or if data cache Initialization is getting done by some other thread).", new object[1] { cacheKey });
					ULS.SendTraceTag(2168705u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Reverting to local cache to get the token. Key: '{0}'.", new object[1] { cacheKey });
					WFETokenCache.TryGetValue(cacheKey, out result);
				}
			}
			catch (Exception ex)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthzenImprovedLoggingForEscalations) && SPGlobal.GetIsSPO(true))
				{
					string text2 = "Token Cache: Failed to get token from distributed cache. Key: '{0}'. (This is expected during the process warm up or if data cache Initialization is getting done by some other thread). If this occurs upwards of 1000 times in 60 seconds engage the Distributed Cache team to reset the cache cluster. Exception: '{1}'.";
					ULS.SendTraceTag(20289568u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, text2, new object[2]
					{
						cacheKey,
						ex.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(2168706u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "Token Cache: Failed to get token from distributed cache. Key: '{0}'.(This is expected during the process warm up or if data cache Initialization is getting done by some other thread). Exception: '{1}'.", new object[2]
					{
						cacheKey,
						ex.ToString()
					});
				}
				ULS.SendTraceTag(2168707u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "Token Cache: Reverting to local cache to get the token. Key: '{0}'.", new object[1] { cacheKey });
				WFETokenCache.TryGetValue(cacheKey, out result);
			}
		}
		else
		{
			text = "local";
			WFETokenCache.TryGetValue(cacheKey, out result);
		}
		if (result != null)
		{
			ULS.SendTraceTag(1431179u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: Got token from cache. CacheType: '{0}'.", new object[1] { text });
		}
		else
		{
			ULS.SendTraceTag(1431180u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Token Cache: Failed to get token from cache. CacheType: '{0}'.", new object[1] { text });
		}
		return result;
	}

	private void HandleTokenCacheForWriteToken(string userkey, SessionSecurityToken sessionToken)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20730898u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "sessionToken", sessionToken);
		if (SPThreadContext.Items["SPTokenCacheDontCacheToken"] != null)
		{
			ULS.SendTraceTag(2483840u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token Cache: Not adding token to cache because key value is not null. Key: '{0}'.", new object[1] { "SPTokenCacheDontCacheToken" });
		}
		else if (!string.IsNullOrEmpty(userkey))
		{
			SPTokenCacheEntry value = new SPTokenCacheEntry((SecurityToken)(object)sessionToken);
			if (SPKillSwitch.IsActivated(SiteLoadKillSwitch, "7/24/2017", "Use the old way of doing this."))
			{
				AddCachedToken(GetSubscriptionIdFromContext(SPAlternateUrl.ContextUri.AbsoluteUri), userkey, value);
			}
			else
			{
				AddCachedToken(GetSiteSubscriptionIdFromUri(SPAlternateUrl.ContextUri), userkey, value);
			}
		}
	}

	internal static void RecordCacheEvent(SPClaimsAuthenticationTimeCategory eventCategory)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
		SPClaimsCounter val = null;
		if (local == null)
		{
			ULS.SendTraceTag(2160782u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPTokenCache: No SPRequestUsageMonitoredScope available.");
			return;
		}
		if ((val = ((SPMonitoredScope)local).GetMonitor<SPClaimsCounter>()) == null)
		{
			ULS.SendTraceTag(2160783u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPTokenCache: No SPClaimsCounter available on SPRequestUsageMonitoredScope.");
			return;
		}
		ULS.SendTraceTag(2495042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPTokenCache: Event recorded. Value: '{0}'.", new object[1] { eventCategory });
		val.ClaimsAuthenticationTimeType = eventCategory;
	}

	private static string GetUserAgentFromContext(HttpContext context)
	{
		string result = string.Empty;
		if (context != null && context.Request != null && context.Request.Headers != null)
		{
			result = context.Request.Headers["User-Agent"];
		}
		return result;
	}

	private static bool IsRealUser(HttpContext context, string userLogin)
	{
		bool flag = true;
		if (context != null)
		{
			string userAgentFromContext = GetUserAgentFromContext(context);
			if (userAgentFromContext != null && !string.IsNullOrEmpty(userAgentFromContext))
			{
				userAgentFromContext = userAgentFromContext.ToUpperInvariant();
				if (userAgentFromContext.Contains("MSDPLATFORM") || userAgentFromContext.Contains("ACTIVEMONITORING") || userAgentFromContext.Contains("MS SEARCH 6.0 ROBOT") || userAgentFromContext.Contains("SPORUNNERS") || userAgentFromContext.Contains("BING.COM"))
				{
					flag = false;
				}
			}
		}
		if (flag && userLogin != null && !string.IsNullOrEmpty(userLogin))
		{
			userLogin = userLogin.ToUpperInvariant();
			if (userLogin.Contains(".CCSCTP.NET") || userLogin.Contains(".YAMMER.COM"))
			{
				flag = false;
			}
		}
		return flag;
	}
}
