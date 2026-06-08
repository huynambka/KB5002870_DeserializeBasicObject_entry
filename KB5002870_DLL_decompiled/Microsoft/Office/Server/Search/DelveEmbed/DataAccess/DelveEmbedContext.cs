using System;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess;

internal sealed class DelveEmbedContext
{
	private const string DefaultLanguage = "en-US";

	private static readonly string[] DelveEmbedSupportedLanguages = new string[52]
	{
		"az-AZ", "bs-BA", "cy-GB", "en-US", "es-ES", "fa-AF", "ja-JP", "tr-TR", "fr-FR", "de-DE",
		"nb-NO", "ru-RU", "bg-BG", "ca-ES", "cs-CZ", "nl-NL", "da-DK", "el-GR", "et-EE", "eu-ES",
		"fi-FI", "gl-ES", "ga-IE", "hr-HR", "hu-HU", "id-ID", "it-IT", "kk-KZ", "ko-KR", "lv-LV",
		"lt-LT", "mk-MK", "ms-MY", "pl-PL", "pt-BR", "pt-PT", "ro-RO", "sk-SK", "sl-SI", "sv-SE",
		"th-TH", "uk-UA", "vi-VN", "zh-CN", "zh-TW", "ar-SA", "he-IL", "hi-IN", "sr-latn-CS", "sr-latn-RS",
		"sr-cyrl-CS", "sr-cyrl-RS"
	};

	private readonly SPContext spContext;

	private readonly HttpContext delveEmbedRequestContext;

	private string sharePointUrl;

	public SPContext SPContext { get; private set; }

	public static CultureInfo UserLocale { get; internal set; }

	public HttpContext DelveEmbedRequestContext => delveEmbedRequestContext;

	public Uri SharePointServerUrl
	{
		get
		{
			if (string.IsNullOrEmpty(sharePointUrl))
			{
				try
				{
					HttpRequest request = delveEmbedRequestContext.Request;
					string text = request.ServerVariables["HTTP_HOST"];
					string scheme = request.Url.Scheme;
					string serverRelativeUrl = spContext.Site.ServerRelativeUrl;
					sharePointUrl = string.Format(CultureInfo.InvariantCulture, "{0}://{1}{2}", new object[3] { scheme, text, serverRelativeUrl });
					ULS.SendTraceTag(8409746u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DelveEmbed:: Detected SharePoint root URL: {0}", sharePointUrl);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8409747u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DelveEmbed:: Detection of SharePoint URL failed: {0}", ex);
				}
			}
			return new Uri(sharePointUrl);
		}
	}

	public string UserDisplayName
	{
		get
		{
			if (spContext.Web != null && spContext.Web.CurrentUser != null)
			{
				return ((SPPrincipal)spContext.Web.CurrentUser).Name;
			}
			return null;
		}
	}

	public string UserName
	{
		get
		{
			if (spContext.Web != null && spContext.Web.CurrentUser != null)
			{
				if (!string.IsNullOrEmpty(spContext.Web.CurrentUser.Email))
				{
					return spContext.Web.CurrentUser.Email;
				}
				try
				{
					SPClaimProviderManager local = SPClaimProviderManager.Local;
					if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
					{
						return local.DecodeClaim(((SPPrincipal)spContext.Web.CurrentUser).LoginName).Value;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8409748u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Unable to get user name using login name, exception: {0}", ex);
				}
			}
			return null;
		}
	}

	public DelveEmbedContext(HttpContext httpContext)
	{
		if (SPContext.Current == null)
		{
			throw new ArgumentNullException("SharePoint Context is null");
		}
		spContext = SPContext.Current;
		delveEmbedRequestContext = httpContext;
	}

	public static void SetUserLocale(string locale)
	{
		try
		{
			if (!string.IsNullOrEmpty(locale))
			{
				if (DelveEmbedSupportedLanguages.Any(locale.Contains))
				{
					ULS.SendTraceTag(8946319u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Requested locale is supported. Trying to create culture.");
					UserLocale = CultureInfo.CreateSpecificCulture(locale);
				}
				else
				{
					ULS.SendTraceTag(8946320u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Requested locale is not supported. Setting to default.");
					UserLocale = new CultureInfo("en-US");
				}
			}
			else
			{
				ULS.SendTraceTag(8946321u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "locale is not specified in the request. Trying with using user profile.");
				UserLocale = GetUserCultureInfo();
			}
		}
		catch (CultureNotFoundException ex)
		{
			ULS.SendTraceTag(8946322u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Unexpected, "Exception occured while trying to create culture with provided locale: {0}", ex);
			UserLocale = new CultureInfo("en-US");
		}
	}

	private static CultureInfo GetUserCultureInfo()
	{
		UserProfile userProfile = null;
		string[] array = new string[0];
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			userProfile = profileLoader.GetUserProfile();
			if (userProfile != null)
			{
				ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("SPS-MUILanguages");
				if (profileValueCollection != null && !string.IsNullOrWhiteSpace(profileValueCollection.Value as string))
				{
					array = ((string)profileValueCollection.Value).Split(',');
				}
				string empty = string.Empty;
				if (!SPLanguageSettings.TryDetermineLanguage(DelveEmbedSupportedLanguages, array, ref empty))
				{
					ULS.SendTraceTag(8946323u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Couldn't get best matching language. Setting to default language.");
					return new CultureInfo("en-US");
				}
				ULS.SendTraceTag(8946324u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Best matching language found: {0}", empty);
				return CultureInfo.GetCultureInfo(empty);
			}
			ULS.SendTraceTag(8946325u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "User profile is null. Setting to default language.");
			return new CultureInfo("en-US");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8946326u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Unexpected, "Exception occured while trying to get user locale from user profile : {0}", ex);
			return new CultureInfo("en-US");
		}
	}
}
