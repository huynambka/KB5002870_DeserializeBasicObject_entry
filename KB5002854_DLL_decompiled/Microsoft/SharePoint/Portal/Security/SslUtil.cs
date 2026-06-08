using System;
using System.Globalization;
using System.Net;
using System.Security;
using Microsoft.Office.Server.Utilities.Security;

namespace Microsoft.SharePoint.Portal.Security;

internal class SslUtil
{
	internal class MalformedUrlException : Exception
	{
		internal MalformedUrlException()
		{
		}
	}

	internal const ushort defaultSslPort = 443;

	public static bool IsUrlSslAccessible(Uri url, ushort sslPort)
	{
		if (!url.Scheme.Equals("http") && !url.Scheme.Equals("https"))
		{
			throw new MalformedUrlException();
		}
		if (url.Scheme.Equals("http"))
		{
			url = ConvertUrlToUseSsl(url, sslPort);
		}
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			CASUtil.UsernameReadEnvironmentPermission.Assert();
			try
			{
				httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			httpWebRequest.GetResponse();
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public static Uri ConvertUrlToUseSsl(Uri url, ushort sslPort)
	{
		if (url.Scheme.Equals("http"))
		{
			string text = "https://";
			string text2 = url.Host;
			if (sslPort != 443)
			{
				text2 = text2 + ":" + sslPort.ToString(NumberFormatInfo.InvariantInfo);
			}
			text = text + text2 + url.PathAndQuery;
			return new Uri(text);
		}
		throw new MalformedUrlException();
	}
}
