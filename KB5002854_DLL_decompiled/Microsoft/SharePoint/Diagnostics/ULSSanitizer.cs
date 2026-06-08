using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Diagnostics;

internal static class ULSSanitizer
{
	private const string SanitizedValue = "...";

	private const string SanitizedKeyFormatString = "<scrubbed{0}>";

	private const string SanitizationFailedMessage = "<urisanitizationfailed>";

	private const string GuestAccessTokenKey = "guestaccesstoken";

	private const string SanitizedGuestAccessTokenKey = "<scrubbedaccesstoken>";

	private const string SanitizedGuestAccessTokenValue = "...";

	private static readonly Guid AdditionalScrubbedQueryStringValuesKillSwitch = new Guid("cb05ef5e-fd50-4162-8232-4249f433ae45");

	private static readonly string[] KeysToSanitize = new string[5] { "guestaccesstoken", "access_token", "prooftoken", "tempauth", "share" };

	public static string SanitizeValidAbsoluteUriString(string input)
	{
		if (!TrySanitizeAbsoluteUriString(input, out var result))
		{
			result = "<urisanitizationfailed>";
			ULS.SendTraceTag(19181705u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize valid absolute URI string");
		}
		return result;
	}

	public static bool TrySanitizeAbsoluteUriString(string input, out string result)
	{
		if (string.IsNullOrWhiteSpace(input) || !Uri.TryCreate(input, UriKind.Absolute, out var result2))
		{
			result = "<urisanitizationfailed>";
			return false;
		}
		result2 = SanitizeAbsoluteUri(result2);
		if (result2 == null)
		{
			result = "<urisanitizationfailed>";
			return false;
		}
		result = result2.ToString();
		return true;
	}

	public static Uri SanitizeAbsoluteUri(Uri uri)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(AdditionalScrubbedQueryStringValuesKillSwitch, "8/17/2017", "Add new scrubbed query string values"))
			{
				if (uri == null || string.IsNullOrEmpty(uri.Query))
				{
					return uri;
				}
				UriBuilder uriBuilder = new UriBuilder(uri);
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
				bool flag = false;
				string[] keysToSanitize = KeysToSanitize;
				foreach (string text in keysToSanitize)
				{
					bool flag2 = false;
					string[] allKeys = nameValueCollection.AllKeys;
					foreach (string text2 in allKeys)
					{
						if (string.Equals(text2, text, StringComparison.InvariantCultureIgnoreCase))
						{
							nameValueCollection.Remove(text2);
							ULS.SendTraceTag(24446921u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Sanitizing {0} field from uri", text);
							flag2 = true;
							flag = true;
							break;
						}
					}
					if (flag2)
					{
						nameValueCollection.Add($"<scrubbed{text}>", "...");
					}
					flag2 = false;
				}
				if (!flag)
				{
					return uri;
				}
				uriBuilder.Query = nameValueCollection.ToString();
				return uriBuilder.Uri;
			}
			if (uri == null || string.IsNullOrEmpty(uri.Query) || uri.Query.IndexOf("guestaccesstoken", StringComparison.OrdinalIgnoreCase) == -1)
			{
				return uri;
			}
			UriBuilder uriBuilder2 = new UriBuilder(uri);
			NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(uri.Query);
			bool flag3 = false;
			string[] allKeys2 = nameValueCollection2.AllKeys;
			foreach (string text3 in allKeys2)
			{
				if (text3.Length == "guestaccesstoken".Length && text3.IndexOf("guestaccesstoken", StringComparison.OrdinalIgnoreCase) == 0)
				{
					nameValueCollection2.Remove(text3);
					flag3 = true;
				}
			}
			if (!flag3)
			{
				return uri;
			}
			nameValueCollection2.Add("<scrubbedaccesstoken>", "...");
			uriBuilder2.Query = nameValueCollection2.ToString();
			return uriBuilder2.Uri;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19181706u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize absolute URI - was it a relative URI? {0} - {1}", ex.GetType(), ex.StackTrace);
			return null;
		}
	}

	public static string UriForLogging(string uri)
	{
		Uri result = null;
		if (string.IsNullOrWhiteSpace(uri))
		{
			return string.Empty;
		}
		if (!Uri.TryCreate(uri, UriKind.RelativeOrAbsolute, out result))
		{
			ULS.SendTraceTag(41787393u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize URI string because it's not a valid URI.");
			return "<urisanitizationfailed>";
		}
		result = SanitizeUri(result);
		if (null == result)
		{
			return "<urisanitizationfailed>";
		}
		return result.ToString();
	}

	public static Uri SanitizeUri(Uri uri)
	{
		try
		{
			if (uri == null)
			{
				return uri;
			}
			if (!uri.IsAbsoluteUri)
			{
				Uri baseUri = new Uri("https://localhost/");
				Uri uri2 = new Uri(baseUri, uri);
				Uri uri3 = SanitizeAbsoluteUri(uri2);
				string text = uri.ToString();
				string components = uri3.GetComponents(UriComponents.PathAndQuery | UriComponents.Fragment, UriFormat.SafeUnescaped);
				if (text[0] == '/')
				{
					return new Uri(components, UriKind.Relative);
				}
				return new Uri(components.Substring(1), UriKind.Relative);
			}
			return SanitizeAbsoluteUri(uri);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(38081744u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize URI {0} - {1}", ex.GetType(), ex.StackTrace);
			return null;
		}
	}
}
