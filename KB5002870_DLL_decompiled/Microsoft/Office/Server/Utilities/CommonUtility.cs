using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommonUtility
{
	internal const string WebRelativeUrlPrefix = "~site/";

	internal const string SiteRelativeUrlPrefix = "~sitecollection/";

	internal const string WebLanguageUrlToken = "~language";

	private const string DefaultSPContextKey = "DefaultSPContext";

	private const string HttpHandlerSPWebKey = "HttpHandlerSPWeb";

	public static Uri CurrentUri => SPAlternateUrl.ContextUri;

	private CommonUtility()
	{
	}

	public static string ExpandUrlTokens(string sourceUrl, string serverRelativeSiteCollectionUrl, string serverRelativeWebUrl, string webLocaleName)
	{
		string text = sourceUrl;
		if (text.StartsWith("~sitecollection/", StringComparison.OrdinalIgnoreCase))
		{
			if (serverRelativeSiteCollectionUrl == null || !serverRelativeSiteCollectionUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw new ArgumentException(StringResourceManager.GetString("ExpandUrlTokensMissingSite"), "serverRelativeSiteCollectionUrl");
			}
			text = SPUrlUtility.CombineUrl(serverRelativeSiteCollectionUrl, text.Substring("~sitecollection/".Length));
		}
		if (text.StartsWith("~site/", StringComparison.OrdinalIgnoreCase))
		{
			if (serverRelativeWebUrl == null || !serverRelativeWebUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw new ArgumentException(StringResourceManager.GetString("ExpandUrlTokensMissingSiteCollection"), "serverRelativeWebUrl");
			}
			text = SPUrlUtility.CombineUrl(serverRelativeWebUrl, text.Substring("~site/".Length));
		}
		if (webLocaleName != null)
		{
			int num = text.IndexOf("~language", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				StringBuilder stringBuilder = new StringBuilder(text.Substring(0, num), text.Length);
				stringBuilder.Append(webLocaleName);
				stringBuilder.Append(text.Substring(checked(num + "~language".Length)));
				text = stringBuilder.ToString();
			}
		}
		return text;
	}

	public static void ConfirmNotNull(object value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	public static SPField TryGetField(SPFieldCollection fields, Guid fieldId)
	{
		if (fields == null)
		{
			return null;
		}
		SPField val = null;
		try
		{
			return fields[fieldId];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private static bool IsCurrentContextInitialized()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items["DefaultSPContext"] != null && current.Items["HttpHandlerSPWeb"] != null)
		{
			return true;
		}
		return false;
	}

	internal static SPContext TryGetCurrentContext()
	{
		if (IsCurrentContextInitialized())
		{
			return SPContext.Current;
		}
		return null;
	}

	internal static SPSite TryGetCurrentContextSite()
	{
		if (IsCurrentContextInitialized())
		{
			return SPContext.Current.Site;
		}
		return null;
	}

	internal static SPWeb TryGetCurrentContextWeb()
	{
		if (IsCurrentContextInitialized())
		{
			return SPContext.Current.Web;
		}
		return null;
	}
}
