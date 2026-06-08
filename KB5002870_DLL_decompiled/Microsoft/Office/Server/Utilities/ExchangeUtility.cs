using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Utilities;

public sealed class ExchangeUtility
{
	public const string UserAgent_EDiscovery = "EDiscovery";

	public const string UserAgent_PhotoImport = "PhotoImport";

	public const string UserAgent_SendMailExtensionControl = "SendMailExtensionControl";

	public const string UserAgent_SiteMailboxPolicy = "SiteMailboxPolicy";

	public const string UserAgent_SiteMailboxApp = "SiteMailboxApp";

	internal const string ExchangeAutodiscoverDomainProperty = "ExchangeAutodiscoverDomain";

	internal const string RealmProperty = "OAuthRealm";

	internal const string SPRealmProperty = "MS.SP.AuthRealm";

	private const string ExchangeAutodiscoverDomainFallbackPrefix = "autodiscover.";

	private ExchangeUtility()
	{
	}

	public static string GetAutodiscoverDomain(SPServiceContext context, SPWebApplication webApplication)
	{
		return GetAutodiscoverDomain(context, webApplication, null);
	}

	public static string GetAutodiscoverDomain(SPServiceContext context, SPWebApplication webApplication, string fallbackDomain)
	{
		return GetAutodiscoverDomain(context, webApplication, fallbackDomain, null);
	}

	public static string GetAutodiscoverDomain(SPServiceContext context, SPWebApplication webApplication, string fallbackDomain, string userEmail)
	{
		string configuredProperty = GetConfiguredProperty(context, webApplication, "ExchangeAutodiscoverDomain");
		if (string.IsNullOrEmpty(configuredProperty) && !string.IsNullOrEmpty(fallbackDomain))
		{
			ULS.SendTraceTag(2188737u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.VerboseEx, "GetAutodiscoverDomain: Returning fallback Domain: {0}", fallbackDomain);
			return fallbackDomain;
		}
		ULS.SendTraceTag(2188738u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.VerboseEx, "GetAutodiscoverDomain: Returning Domain: {0}", configuredProperty);
		return configuredProperty;
	}

	public static string GetRealm(SPServiceContext context, SPWebApplication webApplication = null, string userEmail = "")
	{
		string text = GetConfiguredProperty(context, webApplication, "OAuthRealm");
		if (string.IsNullOrEmpty(text))
		{
			text = ((!string.IsNullOrEmpty(userEmail)) ? GetRealmFromEmail(userEmail) : GetRealmFromEmail(GetUserEmail()));
		}
		return text;
	}

	public static string GetSPRealm(SPServiceContext context, SPWebApplication webApplication = null, string userEmail = "")
	{
		return GetConfiguredProperty(context, webApplication, "MS.SP.AuthRealm", includeAdminProperties: true);
	}

	private static string GetConfiguredProperty(SPServiceContext context, SPWebApplication webApplication, string propertyKey)
	{
		return GetConfiguredProperty(context, webApplication, propertyKey, includeAdminProperties: false);
	}

	private static string GetConfiguredProperty(SPServiceContext context, SPWebApplication webApplication, string propertyKey, bool includeAdminProperties)
	{
		if (context == (SPServiceContext)null)
		{
			ULS.SendTraceTag(2188739u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "GetConfiguredProperty: Null Service Context");
			return null;
		}
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
		string text = default(string);
		if (settings != null && SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId) != Guid.Empty)
		{
			settings.TryGetProperty(propertyKey, ref text);
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2188740u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "GetConfiguredProperty: Returning Site Subscription Property Key: {0} Value: {1}", propertyKey, text);
				return text;
			}
			if (includeAdminProperties)
			{
				settings.TryGetAdminProperty(propertyKey, ref text);
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(20035738u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "GetConfiguredProperty: Returning Site Subscription Admin Property Key: {0} Value: {1}", propertyKey, text);
					return text;
				}
			}
		}
		if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2188741u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "GetConfiguredProperty: Null Web Application");
			return null;
		}
		text = ((SPPersistedObject)webApplication).Properties[propertyKey] as string;
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2188742u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "GetConfiguredProperty: Returning Web Application Property Key: {0} Value: {1}", propertyKey, text);
			return text;
		}
		ULS.SendTraceTag(2188743u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "GetConfiguredProperty: No Property Configured for {0}; returning null", propertyKey);
		return null;
	}

	public static string GetRealmFromEmail(string upn)
	{
		char[] separator = new char[1] { '@' };
		if (string.IsNullOrEmpty(upn))
		{
			return null;
		}
		string[] array = upn.Split(separator);
		if (array.Length == 2)
		{
			return array[1];
		}
		return null;
	}

	public static void GetPhotoUrls(SPWebApplication webApp, string email, out Uri photosUri, out Uri ecpPhotoUri, out string onlineUser, string userAgent = "")
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		photosUri = null;
		ecpPhotoUri = null;
		onlineUser = null;
		AutodiscoverResponse val = Autodiscover((IEnumerable<AutodiscoverSetting>)(object)new AutodiscoverSetting[3]
		{
			(AutodiscoverSetting)6,
			(AutodiscoverSetting)7,
			(AutodiscoverSetting)8
		}, email, webApp, userAgent);
		if ((int)val.Error == 0)
		{
			photosUri = val.Urls[(AutodiscoverSetting)6];
			ecpPhotoUri = val.Urls[(AutodiscoverSetting)7];
			Uri uri = val.Urls[(AutodiscoverSetting)8];
			if (uri != null)
			{
				onlineUser = uri.ToString();
			}
		}
	}

	public static void GetPhotoUrls(SPWebApplication webApp, string email, out Uri photosUri, out Uri ecpPhotoUri, out string onlineUser, out string responseError, string userAgent = "")
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		photosUri = null;
		ecpPhotoUri = null;
		onlineUser = null;
		responseError = null;
		AutodiscoverResponse val = Autodiscover((IEnumerable<AutodiscoverSetting>)(object)new AutodiscoverSetting[3]
		{
			(AutodiscoverSetting)6,
			(AutodiscoverSetting)7,
			(AutodiscoverSetting)8
		}, email, webApp, userAgent);
		if ((int)val.Error == 0)
		{
			photosUri = val.Urls[(AutodiscoverSetting)6];
			ecpPhotoUri = val.Urls[(AutodiscoverSetting)7];
			Uri uri = val.Urls[(AutodiscoverSetting)8];
			if (uri != null)
			{
				onlineUser = uri.ToString();
			}
		}
		else
		{
			responseError = ((object)val.Error).ToString();
			ULS.SendTraceTag(25823248u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "AutodiscoverResponse returned this error - {0}", responseError);
		}
	}

	public static Uri GetEwsUrl(SPWebApplication webApp, string email, string userAgent = "")
	{
		ExchangeSettings exchangeSettings = GetExchangeSettings(SPServiceContext.Current, webApp, userAgent);
		exchangeSettings.UserEmail = email;
		return GetEwsUrl(exchangeSettings);
	}

	public static Uri GetEwsUrl(ExchangeSettings exchangeSettings)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (exchangeSettings == null)
		{
			return null;
		}
		AutodiscoverResponse val = Autodiscover((IEnumerable<AutodiscoverSetting>)(object)new AutodiscoverSetting[1] { (AutodiscoverSetting)5 }, exchangeSettings.UserEmail, exchangeSettings);
		if ((int)val.Error == 0)
		{
			return val.Urls[(AutodiscoverSetting)5];
		}
		return null;
	}

	public static Uri GetEwsUrl(SPWebApplication webApp)
	{
		return GetEwsUrl(webApp, GetUserEmail());
	}

	public static string GetUserEmail()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null || !((IIdentity)val).IsAuthenticated)
		{
			return null;
		}
		return GetUserEmail((IEnumerable<Claim>)val.Claims, null);
	}

	public static string GetUserEmail(IEnumerable<Claim> claims, string currentUserEmail)
	{
		string text = string.Empty;
		string result = string.Empty;
		if (claims != null)
		{
			foreach (Claim claim in claims)
			{
				if (SPClaimTypes.Equals(SPClaimTypes.SMTP, claim.ClaimType))
				{
					text = claim.Value;
					break;
				}
				if (SPClaimTypes.Equals(SPClaimTypes.UserPrincipalName, claim.ClaimType))
				{
					result = claim.Value;
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!string.IsNullOrEmpty(currentUserEmail))
		{
			return currentUserEmail;
		}
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && !string.IsNullOrEmpty(SPContext.Current.Web.CurrentUser.Email))
		{
			return SPContext.Current.Web.CurrentUser.Email;
		}
		return result;
	}

	public static AutodiscoverResponse Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, ExchangeSettings exchangeSettings)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("AutodiscoverSettings", string.Join(",", request));
		Dictionary<string, object> dictionary2 = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExchangeUtility - Autodiscover", TaggingUtilities.ReserveTag(18938056u), TaggingUtilities.ReserveTag(18938057u), TaggingUtilities.ReserveTag(18938058u), SPComponentId.UserProfileApplication, SPFeatureId.UserProfile_ProfilePictureRequest, SPOperationId.ExchangeUtility, (SPLogType)0, dictionary2);
		ExchangeWrapper val = new ExchangeWrapper();
		AutodiscoverResponse val2 = val.Autodiscover(request, emailAddress, exchangeSettings);
		if ((int)val2.Error == 10 || (int)val2.Error == 4)
		{
			dictionary2.Add("Response.Error", val2.Error);
			if (exchangeSettings != null && !string.IsNullOrEmpty(exchangeSettings.AutodiscoverDomain))
			{
				string autodiscoverDomain = exchangeSettings.AutodiscoverDomain;
				exchangeSettings.AutodiscoverDomain = "autodiscover." + exchangeSettings.AutodiscoverDomain;
				ULS.SendTraceTag(2422864u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Unable to autodiscover using {0} as autodiscover domain, trying {1}.", autodiscoverDomain, exchangeSettings.AutodiscoverDomain);
				AutodiscoverResponse val3 = val.Autodiscover(request, emailAddress, exchangeSettings);
				exchangeSettings.AutodiscoverDomain = autodiscoverDomain;
				if ((int)val3.Error != 0)
				{
					dictionary2.Add("FallbackResponse.Error", val3.Error);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18938059u), "Failed fallback autodiscovery", dictionary2);
				}
				else
				{
					sPReliabilityMonitor.Success(dictionary2);
				}
				return val3;
			}
		}
		else if ((int)val2.Error != 0)
		{
			dictionary2.Add("Response.Error", val2.Error);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18938060u), "Failed autodiscovery", dictionary2);
		}
		else
		{
			sPReliabilityMonitor.Success(dictionary2);
		}
		return val2;
	}

	public static AutodiscoverResponse Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, SPWebApplication webapp, string userAgent = "")
	{
		ExchangeSettings exchangeSettings = GetExchangeSettings(SPServiceContext.Current, webapp, userAgent);
		return Autodiscover(request, emailAddress, exchangeSettings);
	}

	public static ExchangeSettings GetExchangeSettings(SPServiceContext context, SPWebApplication webapp, string userAgent = "", string userEmail = "")
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ExchangeSettings val = new ExchangeSettings();
		val.AutodiscoverDomain = GetAutodiscoverDomain(context, webapp);
		val.Realm = GetRealm(context, webapp, userEmail);
		if (string.IsNullOrEmpty(userEmail))
		{
			val.UserEmail = GetUserEmail();
		}
		else
		{
			val.UserEmail = userEmail;
		}
		if (context != (SPServiceContext)null && context.SiteSubscriptionId != (SPSiteSubscriptionIdentifier)null)
		{
			val.SiteSubscriptionId = context.SiteSubscriptionId.Id.ToString();
		}
		val.UserAgent = userAgent;
		return val;
	}

	public static ExchangeSettings GetExchangeSettings(Guid siteSubscriptionId, SPWebApplication webapp, string userAgent = "", string userEmail = "")
	{
		SPServiceContext serviceContext = GetServiceContext(siteSubscriptionId, SPServiceApplicationUtilities.DefaultPartitionId);
		return GetExchangeSettings(serviceContext, webapp, userAgent, userEmail);
	}

	private static SPServiceContext GetServiceContext(Guid subGuid, Guid defaultGuid)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPSiteSubscriptionIdentifier val = SPSiteSubscriptionIdentifier.Default;
		if (subGuid != defaultGuid)
		{
			val = new SPSiteSubscriptionIdentifier(subGuid);
		}
		return SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val);
	}
}
