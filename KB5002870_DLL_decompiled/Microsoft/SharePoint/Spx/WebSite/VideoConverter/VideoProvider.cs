using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Spx.WebSite.VideoConverter;

public class VideoProvider
{
	public const string VIDEOID = "{videoId}";

	private string serviceName;

	private string serviceId;

	private string embedFormat;

	private string urlFormat;

	private string urlPattern;

	private EmbedPattern[] embedPatterns;

	private int width;

	private int height;

	private string useBackgroundColor;

	private string appId;

	private string[] publishPingUrls;

	private string editorFormat;

	private bool urlConvertError;

	private string urlAtomPattern;

	private string urlAtomFormat;

	public string UrlAtomPattern => urlAtomPattern;

	public string UrlAtomFormat => urlAtomFormat;

	public bool UrlConvertError => urlConvertError;

	public string ServiceName => serviceName;

	public string ServiceId => serviceId;

	public string AppId => appId;

	public string UseBackgroundColor => useBackgroundColor;

	public string EditorFormat => editorFormat;

	public string[] PublishPingUrls => publishPingUrls;

	public bool IsSoapbox => string.Compare(serviceId, "A64F0391-DC63-46cc-B106-D1E6B4EFA9EB", ignoreCase: true, CultureInfo.CurrentCulture) == 0;

	public bool IsYouTube => string.Compare(serviceId, "56744E0A-1892-4b56-B7FF-3A2568EE2D27", ignoreCase: true, CultureInfo.CurrentCulture) == 0;

	public VideoProvider(string serviceName, string serviceId, string embedFormat, string editorFormat, string urlFormat, EmbedPattern[] embedPatterns, string urlPattern, bool urlConvertError, int width, int height, string useBackgroundColor, string appId, string[] publishPingUrls, string urlAtomPattern, string urlAtomFormat)
	{
		this.serviceName = serviceName;
		this.serviceId = serviceId;
		this.embedFormat = embedFormat;
		this.urlFormat = urlFormat;
		this.urlPattern = urlPattern;
		this.embedPatterns = embedPatterns;
		this.width = width;
		this.height = height;
		this.useBackgroundColor = useBackgroundColor;
		this.appId = appId;
		this.publishPingUrls = publishPingUrls;
		this.urlAtomPattern = urlAtomPattern;
		this.urlAtomFormat = urlAtomFormat;
		this.urlConvertError = urlConvertError;
		if (!string.IsNullOrEmpty(editorFormat))
		{
			this.editorFormat = editorFormat;
		}
		else
		{
			this.editorFormat = embedFormat;
		}
	}

	public static string GenerateEmbedHtml(string strEmbedCode, Video v)
	{
		string text = strEmbedCode;
		if (v != null)
		{
			string text2 = v.EmbedFormat;
			string id = v.Id;
			Size size = new Size(v.Width, v.Height);
			string format = text2.Replace("{videoId}", id).Replace("{width}", "{0}").Replace("{height}", "{1}");
			text = string.Format(CultureInfo.InvariantCulture, format, new object[2] { size.Width, size.Height });
		}
		if (text.IndexOf("<embed", StringComparison.OrdinalIgnoreCase) != -1)
		{
			string value = "wmode=";
			int num = 0;
			int num2 = -1;
			while (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) != -1)
			{
				num = text.IndexOf(value, StringComparison.OrdinalIgnoreCase);
				num2 = text.IndexOf(" ", num, StringComparison.OrdinalIgnoreCase);
				if (num2 == -1)
				{
					num2 = text.IndexOf(">", num, StringComparison.OrdinalIgnoreCase);
				}
				text = text.Substring(0, num) + text.Substring(num2);
			}
			string value2 = " wmode=\"transparent\"";
			return text.Insert(text.IndexOf("<embed", StringComparison.OrdinalIgnoreCase) + 6, value2);
		}
		return "mapping_error";
	}

	public bool MatchesUrl(string input)
	{
		return Regex.IsMatch(input, urlPattern, RegexOptions.IgnoreCase);
	}

	public Video VideoFromUrl(string input)
	{
		string text = IdFromUrl(input);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return new Video(text, input, embedFormat, editorFormat, this, width, height);
	}

	public Video VideoFromId(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		string url = MakeUrl(id);
		return new Video(id, url, embedFormat, editorFormat, this, width, height);
	}

	public Video CreateBlankVideo()
	{
		return new Video(null, urlFormat, embedFormat, editorFormat, this, width, height);
	}

	private string MakeUrl(string id)
	{
		return urlFormat.Replace("{videoId}", id);
	}

	private string IdFromUrl(string input)
	{
		Match match = Regex.Match(input, urlPattern, RegexOptions.IgnoreCase);
		if (match.Success)
		{
			return match.Groups["id"].Value;
		}
		return string.Empty;
	}
}
