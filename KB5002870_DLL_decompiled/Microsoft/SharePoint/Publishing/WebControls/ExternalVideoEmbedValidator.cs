using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class ExternalVideoEmbedValidator
{
	private const string EmbedVideoError = "Embed video is not in correct format.";

	private const string IframeAttributeRegexString = "<\\s*iframe[^>]* {0}=[\\\"|'](?<{0}>[^\\\"|']*)[\\\"|'][^>]*>";

	private const string IframeStyleAttributeRegexString = "<\\s*iframe[^>]* style=[\\\"|'][^\\\"|'|>]*{0}:(?<{0}>[^\\\"|'|>|:|;]*)px[^\\\"|'|>]*[\\\"|'][^>]*>";

	private const string IframeOutputString = "<iframe src='{0}' width='{1}' height='{2}' frameborder='{3}'{4}></iframe>";

	private const string AttributeOutputString = "{0}='{1}'";

	private const string WidthAttributeName = "width";

	private const string HeightAttributeName = "height";

	private const string FrameBorderAttributeName = "frameborder";

	private const string SourceAttributeName = "src";

	private const string VideoTypeAttributeName = "type";

	private static int DefaultWidth;

	private static int DefaultHeight;

	private int width;

	private int height;

	private int frameBorder;

	private string source;

	private string videoType;

	internal int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	internal int Height
	{
		get
		{
			return height;
		}
		set
		{
			height = value;
		}
	}

	internal int FrameBorder
	{
		get
		{
			return frameBorder;
		}
		set
		{
			frameBorder = value;
		}
	}

	internal string Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
		}
	}

	internal string VideoType
	{
		get
		{
			return videoType;
		}
		set
		{
			videoType = value;
		}
	}

	private ExternalVideoEmbedValidator()
	{
		Height = 0;
		Width = 0;
		Source = string.Empty;
	}

	internal static ExternalVideoEmbedValidator GetExternalVideoEmbed(string embedCode)
	{
		ExternalVideoEmbedValidator externalVideoEmbedValidator = new ExternalVideoEmbedValidator();
		externalVideoEmbedValidator.Source = GetAttributeValue(embedCode, "src");
		externalVideoEmbedValidator.VideoType = GetAttributeValue(embedCode, "type");
		externalVideoEmbedValidator.FrameBorder = GetIntAttributeValue(embedCode, "frameborder");
		externalVideoEmbedValidator.Width = GetIntAttributeValue(embedCode, "<\\s*iframe[^>]* style=[\\\"|'][^\\\"|'|>]*{0}:(?<{0}>[^\\\"|'|>|:|;]*)px[^\\\"|'|>]*[\\\"|'][^>]*>", "width");
		externalVideoEmbedValidator.Height = GetIntAttributeValue(embedCode, "<\\s*iframe[^>]* style=[\\\"|'][^\\\"|'|>]*{0}:(?<{0}>[^\\\"|'|>|:|;]*)px[^\\\"|'|>]*[\\\"|'][^>]*>", "height");
		if (externalVideoEmbedValidator.Width == 0 || externalVideoEmbedValidator.Height == 0)
		{
			externalVideoEmbedValidator.Width = GetIntAttributeValue(embedCode, "width");
			externalVideoEmbedValidator.Height = GetIntAttributeValue(embedCode, "height");
		}
		externalVideoEmbedValidator.AdjustVideoHeightAndWidth();
		if (string.IsNullOrEmpty(externalVideoEmbedValidator.Source) || !externalVideoEmbedValidator.IsSourceValidUrl())
		{
			throw new ArgumentException("Embed video is not in correct format.");
		}
		return externalVideoEmbedValidator;
	}

	private static string GetAttributeValue(string embedCode, string attributeName)
	{
		return GetAttributeValue(embedCode, "<\\s*iframe[^>]* {0}=[\\\"|'](?<{0}>[^\\\"|']*)[\\\"|'][^>]*>", attributeName);
	}

	private static string GetAttributeValue(string embedCode, string regexString, string attributeName)
	{
		string result = string.Empty;
		Regex regex = new Regex(string.Format(CultureInfo.InvariantCulture, regexString, new object[1] { attributeName }), RegexOptions.IgnoreCase | RegexOptions.Compiled);
		if (regex.IsMatch(embedCode))
		{
			result = regex.Match(embedCode).Groups[attributeName].Value.Trim();
		}
		return result;
	}

	internal static int GetIntFromString(string strValue)
	{
		if (!int.TryParse(strValue, out var result))
		{
			return 0;
		}
		return result;
	}

	private static int GetIntAttributeValue(string embedCode, string attributeName)
	{
		return GetIntAttributeValue(embedCode, "<\\s*iframe[^>]* {0}=[\\\"|'](?<{0}>[^\\\"|']*)[\\\"|'][^>]*>", attributeName);
	}

	private static int GetIntAttributeValue(string embedCode, string regexString, string attributeName)
	{
		string attributeValue = GetAttributeValue(embedCode, regexString, attributeName);
		return GetIntFromString(attributeValue);
	}

	internal bool IsEmbedVideoSafe(SPSite site)
	{
		if (site.IsScriptSafe(Source))
		{
			return MediaWebPart.IsEmbedVideoSafe(site, Source);
		}
		return false;
	}

	internal string GetEmbedCode()
	{
		string embedCodeOptions = GetEmbedCodeOptions();
		return string.Format(CultureInfo.InvariantCulture, "<iframe src='{0}' width='{1}' height='{2}' frameborder='{3}'{4}></iframe>", Source, Width, Height, FrameBorder, embedCodeOptions);
	}

	private string GetEmbedCodeOptions()
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(VideoType))
		{
			result = " " + string.Format(CultureInfo.InvariantCulture, "{0}='{1}'", new object[2] { "type", VideoType });
		}
		return result;
	}

	private bool IsSourceValidUrl()
	{
		bool result = false;
		if (!string.IsNullOrEmpty(Source))
		{
			result = Uri.TryCreate(Source, UriKind.RelativeOrAbsolute, out var _);
		}
		return result;
	}

	private void AdjustVideoHeightAndWidth()
	{
		if (Height > 0 && Width > 0)
		{
			Height = checked(DefaultWidth * Height) / Width;
			Width = DefaultWidth;
		}
		else
		{
			Height = DefaultHeight;
			Width = DefaultWidth;
		}
	}

	static ExternalVideoEmbedValidator()
	{
		checked
		{
			DefaultWidth = (int)MediaConstants.DefaultMediaWebPartWidth.Value;
			DefaultHeight = (int)MediaConstants.DefaultMediaWebPartHeight.Value;
		}
	}
}
