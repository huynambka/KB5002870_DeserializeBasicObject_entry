using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPUrlUtility
{
	private static readonly string[] s_rgstrAllowedProtocols = new string[12]
	{
		"http://", "https://", "file://", "file:\\\\", "ftp://", "mailto:", "news:", "nntp:", "rtsp://", "tel:",
		"pnm://", "mms://"
	};

	private static readonly Guid ResourcePathKillSwitch = new Guid("69A8A46B-3F2D-4D2E-BECE-94DC76DCD93F");

	public static string[] AllowedProtocols => s_rgstrAllowedProtocols.Clone() as string[];

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPUrlUtility()
	{
	}

	public static bool IsUrlFull(string url)
	{
		Uri result;
		return Uri.TryCreate(url, UriKind.Absolute, out result);
	}

	public static bool IsUrlRelative(string url)
	{
		Uri result;
		return Uri.TryCreate(url, UriKind.Relative, out result);
	}

	public static bool IsProtocolAllowed(string fullOrRelativeUrl)
	{
		return IsProtocolAllowed(fullOrRelativeUrl, allowRelativeUrl: true);
	}

	public static bool IsProtocolAllowed(string fullOrRelativeUrl, bool allowRelativeUrl)
	{
		if (fullOrRelativeUrl == null || fullOrRelativeUrl.Length <= 0)
		{
			if (allowRelativeUrl)
			{
				return true;
			}
			return false;
		}
		fullOrRelativeUrl = fullOrRelativeUrl.Split('?')[0];
		int num = fullOrRelativeUrl.IndexOf(':');
		if (num == -1)
		{
			if (allowRelativeUrl)
			{
				return true;
			}
			return false;
		}
		if (s_rgstrAllowedProtocols == null)
		{
			return false;
		}
		fullOrRelativeUrl = fullOrRelativeUrl.ToLower(CultureInfo.InvariantCulture).TrimStart();
		string[] array = s_rgstrAllowedProtocols;
		foreach (string value in array)
		{
			if (fullOrRelativeUrl.StartsWith(value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsValidAbsoluteWebUrl(string url)
	{
		if (!IsUrlFull(url))
		{
			return false;
		}
		Uri uri = new Uri(url);
		if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
		{
			return true;
		}
		return false;
	}

	[PoundPercentUnsafe("Use IsLegalCharInLeafName(char, bool), IsLegalCharInLeafName(SPWeb, char), IsLegalCharInFolderName(char, bool), IsLegalCharInFolderName(SPWeb, char), or IsLegalCharInWebUrl(char) instead", "dcdca491-a3eb-4fad-8a26-96a83697d1d8")]
	public static bool IsLegalCharInUrl(char character)
	{
		return SPUtilityInternal.IsLegalCharInUrl(character, fAllowSlash: false);
	}

	public static bool IsLegalCharInLeafName(SPWeb web, char character)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return IsLegalCharInLeafName(character, web.IsPoundPercentLegalInStorePath);
	}

	public static bool IsLegalCharInLeafName(char character, bool allowPoundPercent)
	{
		allowPoundPercent = allowPoundPercent && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "SPUrlUtilityResourcePath");
		return SPUtilityInternal.IsLegalCharInUrl(character, fAllowSlash: false, allowPoundPercent);
	}

	public static bool IsLegalCharInFolderName(SPWeb web, char character)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return IsLegalCharInFolderName(character, web.IsPoundPercentLegalInStorePath);
	}

	public static bool IsLegalCharInFolderName(char character, bool allowPoundPercent)
	{
		return IsLegalCharInLeafName(character, allowPoundPercent);
	}

	public static bool IsLegalCharInWebUrl(char character)
	{
		return SPUtilityInternal.IsLegalCharInUrl(character, fAllowSlash: false, fAllowPoundPercent: false);
	}

	[PoundPercentUnsafe("Use IndexOfIllegalCharInUrlLeafName(string, bool) or IndexOfIllegalCharInUrlLeafName(SPWeb, string) instead", "d5ca8d2f-a3a5-4b02-aecc-5fed71506bd9")]
	public static int IndexOfIllegalCharInUrlLeafName(string strLeafName)
	{
		return IndexOfIllegalCharInUrlLeafName(strLeafName, allowPoundPercent: false);
	}

	public static int IndexOfIllegalCharInUrlLeafName(SPWeb web, string leafName)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return IndexOfIllegalCharInUrlLeafName(leafName, web.IsPoundPercentLegalInStorePath);
	}

	public static int IndexOfIllegalCharInUrlLeafName(string leafName, bool allowPoundPercent)
	{
		allowPoundPercent = allowPoundPercent && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "SPUrlUtilityResourcePath");
		return SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(leafName, allowPoundPercent);
	}

	[PoundPercentUnsafe("Use IsLegalFileName(string name, bool, bool) or IsLegalFileName(SPWeb web, string name) or IsLegalFileNameForContextWeb(string) instead", "69cce4ed-c814-4931-9822-7d76845ac0df")]
	public static bool IsLegalFileName(string name)
	{
		return IsLegalFileName(name, fAllowSlash: false, allowPoundPercent: false);
	}

	public static bool IsLegalFileNameForContextWeb(string filename)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new InvalidOperationException();
		}
		return IsLegalFileName(filename, fAllowSlash: false, SPContext.Current.Web.IsPoundPercentLegalInStorePath);
	}

	public static bool IsLegalFileName(SPWeb web, string name)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return IsLegalFileName(name, fAllowSlash: false, web.IsPoundPercentLegalInStorePath);
	}

	[PoundPercentUnsafe("Use IsLegalFileName(string, bool, bool) instead", "f888a6cf-889c-4cf1-b9d1-2669849dbb0c")]
	internal static bool IsLegalFileName(string name, bool fAllowSlash)
	{
		return IsLegalFileName(name, fAllowSlash, allowPoundPercent: false);
	}

	public static bool IsLegalFileName(string name, bool fAllowSlash, bool allowPoundPercent)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name.Length == 0)
		{
			return false;
		}
		allowPoundPercent = allowPoundPercent && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "SPUrlUtilityResourcePath");
		for (int i = 0; i < name.Length; i++)
		{
			if (!SPUtilityInternal.IsLegalCharInUrl(name[i], fAllowSlash, allowPoundPercent))
			{
				return false;
			}
			if (name[i] == '.' && i == name.Length - 1)
			{
				return false;
			}
		}
		return true;
	}

	public static bool AbsolutePathsEqual(Uri uriA, Uri uriB)
	{
		if (!uriA.IsAbsoluteUri || !uriB.IsAbsoluteUri)
		{
			return string.Equals(uriA.OriginalString, uriB.OriginalString, StringComparison.OrdinalIgnoreCase);
		}
		if (string.Equals(uriA.Scheme, uriB.Scheme, StringComparison.OrdinalIgnoreCase) && uriA.Port == uriB.Port && string.Equals(uriA.Host, uriB.Host, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(SPHttpUtility.UrlPathDecode(uriA.AbsolutePath, allowHashParameter: true), SPHttpUtility.UrlPathDecode(uriB.AbsolutePath, allowHashParameter: true), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static SPResourcePath CombineUrl(SPResourcePath baseUrlPath, SPResourcePath additionalNodes)
	{
		return SPResourcePath.FromDecodedUrl(CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(baseUrlPath), SPResourcePath.GetDecodedUrlOrDefault(additionalNodes)));
	}

	public static string CombineUrl(string baseUrlPath, string additionalNodes)
	{
		if (baseUrlPath == null)
		{
			return additionalNodes;
		}
		if (additionalNodes == null)
		{
			return additionalNodes;
		}
		if (baseUrlPath.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			if (additionalNodes.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				baseUrlPath = baseUrlPath.TrimEnd('/');
			}
			return baseUrlPath + additionalNodes;
		}
		if (additionalNodes.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return baseUrlPath + additionalNodes;
		}
		return baseUrlPath + "/" + additionalNodes;
	}

	internal static string CombineUrl(params string[] segments)
	{
		if (segments == null || segments.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(segments[0]);
		for (int i = 1; i < segments.Length; i++)
		{
			string text = ExtractSegment(segments, i);
			string text2 = ExtractSegment(segments, i - 1);
			bool flag = text.StartsWith("/", StringComparison.Ordinal);
			bool flag2 = text2.EndsWith("/", StringComparison.Ordinal);
			if (flag2 != flag)
			{
				stringBuilder.Append(text);
			}
			else if (flag)
			{
				stringBuilder.Append(text, 1, text.Length - 1);
			}
			else
			{
				stringBuilder.Append("/").Append(text);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string UpdateQueryStringParemeter(string strUrl, string strKey, string strValue)
	{
		if (strUrl == null)
		{
			throw new ArgumentNullException("strUrl");
		}
		if (strKey == null)
		{
			throw new ArgumentNullException("strKey");
		}
		if (strValue == null)
		{
			throw new ArgumentNullException("strValue");
		}
		int num = strUrl.IndexOf('?');
		NameValueCollection nameValueCollection;
		StringBuilder stringBuilder;
		if (num < 0)
		{
			nameValueCollection = new NameValueCollection();
			stringBuilder = new StringBuilder(strUrl);
		}
		else
		{
			nameValueCollection = HttpUtility.ParseQueryString(strUrl.Substring(num + 1));
			stringBuilder = new StringBuilder(strUrl.Substring(0, num + 1));
		}
		nameValueCollection[strKey] = strValue;
		bool flag = false;
		foreach (string item in nameValueCollection)
		{
			if (flag)
			{
				stringBuilder.Append('&');
			}
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item, nameValueCollection[item]));
			flag = true;
		}
		return stringBuilder.ToString();
	}

	private static string ExtractSegment(string[] segments, int index)
	{
		string text = segments[index];
		if (text == null)
		{
			text = "/";
		}
		else if (text.Equals("/", StringComparison.Ordinal))
		{
			text = string.Empty;
		}
		return text;
	}
}
