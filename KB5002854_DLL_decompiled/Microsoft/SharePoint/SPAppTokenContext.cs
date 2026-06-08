using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal abstract class SPAppTokenContext
{
	internal abstract string GetRemoteAppUrlTokenValue();

	internal abstract string GetAppWebUrlTokenValue();

	internal abstract string GetHostUrlTokenValue();

	internal abstract string GetHostTitleTokenValue();

	internal abstract string GetHostLogoUrlTokenValue();

	internal abstract string GetClientTagTokenValue();

	internal string GetProductNumberTokenValue()
	{
		return SPVersion.FullBuildVersion.ToString(CultureInfo.InvariantCulture);
	}

	internal abstract string GetRedirectTokenValue();

	internal string GetSiteTokenValue()
	{
		string text = string.Empty;
		try
		{
			text = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~site/");
			if (!string.IsNullOrEmpty(text) && '/' == text[text.Length - 1])
			{
				text = text.Substring(0, text.Length - 1);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680145u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the Site token.  Exception: {0}", ex.ToString());
		}
		return text;
	}

	internal string GetSiteCollectionTokenValue()
	{
		string text = string.Empty;
		try
		{
			text = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~siteCollection/");
			if (!string.IsNullOrEmpty(text) && '/' == text[text.Length - 1])
			{
				text = text.Substring(0, text.Length - 1);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680146u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the SiteCollection token.  Exception: {0}", ex.ToString());
		}
		return text;
	}

	internal string GetLanguageTokenValue()
	{
		string result = string.Empty;
		try
		{
			result = SPTenantAppUtils.GetLanguageTokenValue();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680147u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the Language token.  Exception: {0}", ex.ToString());
		}
		return result;
	}

	internal string GetStandardTokensTokenValue()
	{
		string result = string.Empty;
		try
		{
			StringBuilder stringBuilder = new StringBuilder(200);
			AppendQueryParam(stringBuilder, "SPHostUrl", GetHostUrlTokenValue());
			AppendQueryParam(stringBuilder, "SPHostTitle", GetHostTitleTokenValue());
			AppendQueryParam(stringBuilder, "SPAppWebUrl", GetAppWebUrlTokenValue());
			AppendQueryParam(stringBuilder, "SPLanguage", GetLanguageTokenValue());
			AppendQueryParam(stringBuilder, "SPClientTag", GetClientTagTokenValue());
			AppendQueryParam(stringBuilder, "SPProductNumber", GetProductNumberTokenValue());
			result = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1845446u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the StandardTokens token.  Exception: {0}", ex.ToString());
		}
		return result;
	}

	private void AppendQueryParam(StringBuilder builder, string paramName, string paramValue)
	{
		if (builder.Length > 0)
		{
			builder.Append("&");
		}
		builder.Append(paramName);
		builder.Append("=");
		if (!string.IsNullOrEmpty(paramValue))
		{
			builder.Append(SPHttpUtility.UrlKeyValueEncode(paramValue));
		}
	}

	protected string GetHostLogoUrlTokenValueCore(SPWeb hostWeb)
	{
		string result = string.Empty;
		if (hostWeb != null)
		{
			try
			{
				if (string.IsNullOrEmpty(hostWeb.SiteLogoUrl))
				{
					StringBuilder stringBuilder = new StringBuilder(200);
					stringBuilder.Append(SPUtility.GetNonAppDomainWebLayoutsFolder(hostWeb));
					stringBuilder.Append("images/");
					stringBuilder.Append("siteicon.png");
					result = stringBuilder.ToString();
				}
				else
				{
					Uri fullUrlFromUrl = hostWeb.GetFullUrlFromUrl(hostWeb.SiteLogoUrl);
					result = fullUrlFromUrl.ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1716375u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the HostLogoUrl token.  Exception: {0}", ex.ToString());
			}
		}
		return result;
	}
}
