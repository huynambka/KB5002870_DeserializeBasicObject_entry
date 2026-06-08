using System;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

public static class DataAdapterBdcUtil
{
	private static string GetAuthenticationPage(AuthenticationException bdcAuthenticationException)
	{
		string result = null;
		if (bdcAuthenticationException.CredentialEntryUrl != null)
		{
			string text = null;
			if (bdcAuthenticationException.CredentialEntryUrl.IsAbsoluteUri)
			{
				text = bdcAuthenticationException.CredentialEntryUrl.AbsoluteUri;
			}
			else
			{
				string text2 = bdcAuthenticationException.CredentialEntryUrl.ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					if (text2.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
					{
						text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
						text = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text2);
					}
					else
					{
						text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
						text = SPUrlUtility.CombineUrl(SPContext.Current.Site.Url, text2);
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				result = GetMappedUrl(text);
			}
		}
		return result;
	}

	private static string GetMappedUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		int num = url.IndexOf('?');
		string text;
		if (num == -1)
		{
			text = null;
		}
		else
		{
			text = url.Substring(num);
			url = url.Substring(0, num);
		}
		url = ServerApplication.GetCanonicalUrl(url);
		url = ServerApplication.GetMappedUrl(url);
		url = SPHttpUtility.UrlPathDecode(url, true);
		if (text != null)
		{
			return url + text;
		}
		return url;
	}

	internal static bool ShouldWrapExecuteException(Exception exception)
	{
		if (!(exception is BdcException) && !(exception is InvalidOperationException) && !(exception is ArgumentException))
		{
			return exception is AuthenticationException;
		}
		return true;
	}

	internal static void HandleAuthenticationException(AuthenticationException exception, IDataAdapterInformation dataAdapterInformation)
	{
		string authenticationPage = GetAuthenticationPage(exception);
		if (!string.IsNullOrEmpty(authenticationPage))
		{
			throw new DataAdapterException(dataAdapterInformation, DataAdapterExceptionType.UserReadable, (Exception)(object)exception, InfoPathResourceManager.Ids.DataAdapterBdcInvalidCredentialsUrl, authenticationPage);
		}
		throw new DataAdapterException(dataAdapterInformation, DataAdapterExceptionType.UserReadable, (Exception)(object)exception, InfoPathResourceManager.Ids.DataAdapterBdcInvalidCredentialsNoUrl);
	}
}
