using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Util;

public static class OsiUrlUtility
{
	private static readonly string[] s_rgstrAllowedProtocols = new string[12]
	{
		"http://", "https://", "file://", "file:\\\\", "ftp://", "mailto:", "news:", "nntp:", "rtsp://", "tel:",
		"pnm://", "mms://"
	};

	public static string[] AllowedProtocols => s_rgstrAllowedProtocols.Clone() as string[];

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
		if (fullOrRelativeUrl.IndexOf(':') == -1)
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
		checked
		{
			for (int i = 1; i < segments.Length; i++)
			{
				string text = ExtractSegment(segments, i);
				string text2 = ExtractSegment(segments, i - 1);
				bool flag = text.StartsWith("/", StringComparison.Ordinal);
				if (text2.EndsWith("/", StringComparison.Ordinal) != flag)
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
