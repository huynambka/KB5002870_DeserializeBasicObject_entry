using System;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.Office.Project.Server.Diagnostics;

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
			if (uri == null || string.IsNullOrEmpty(uri.Query) || uri.Query.IndexOf("guestaccesstoken", StringComparison.OrdinalIgnoreCase) == -1)
			{
				return uri;
			}
			UriBuilder uriBuilder = new UriBuilder(uri);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			bool flag = false;
			string[] allKeys = nameValueCollection.AllKeys;
			foreach (string text in allKeys)
			{
				if (text.Length == "guestaccesstoken".Length && text.IndexOf("guestaccesstoken", StringComparison.OrdinalIgnoreCase) == 0)
				{
					nameValueCollection.Remove(text);
					flag = true;
				}
			}
			if (!flag)
			{
				return uri;
			}
			nameValueCollection.Add("<scrubbedaccesstoken>", "...");
			uriBuilder.Query = nameValueCollection.ToString();
			return uriBuilder.Uri;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19181706u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize absolute URI - was it a relative URI? {0} - {1}", ex.GetType(), ex.StackTrace);
			return null;
		}
	}

	public static string UriForLogging(string uri)
	{
		return uri;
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
