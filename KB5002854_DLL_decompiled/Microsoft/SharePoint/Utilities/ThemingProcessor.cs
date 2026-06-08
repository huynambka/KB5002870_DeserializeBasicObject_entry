using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.ThemingParser;

namespace Microsoft.SharePoint.Utilities;

internal class ThemingProcessor
{
	private const string _attribute = "/\\*\\s*\\[(?<attr>\\w+)(\\(\\s*(?<value>[^\\)]+)\\s*\\))?\\]\\s*\\*/";

	private const string _matchedFont = "font-family(?>\\s*):(?>\\s*)(?<fontname>[^;}]*)";

	private const string percent = "([0-9]+(.[0-9]+)?%)";

	private const string length = "((0(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc)?)|([0-9]+(.[0-9]+)?(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc){1}))";

	private const string lengthValue = "(((0(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc)?)|([0-9]+(.[0-9]+)?(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc){1}))|([0-9]+(.[0-9]+)?%))";

	private const string DXGRADIENTFILTER = "progid:DXImageTransform.Microsoft.gradient";

	private const string DXALPHAIMAGEFILTER = "progid:DXImageTransform.Microsoft.AlphaImageLoader";

	private ISPTheme m_Theme;

	private ThemingTable m_Table;

	private SPWeb m_Web;

	private int m_WebLanguage;

	private int m_CurrentLanguage;

	private CultureInfo m_Culture;

	private static readonly Regex parsedAttribute = new Regex("/\\*\\s*\\[(?<attr>\\w+)(\\(\\s*(?<value>[^\\)]+)\\s*\\))?\\]\\s*\\*/", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Singleline | RegexOptions.CultureInvariant);

	private static readonly Regex parsedFont = new Regex("font-family(?>\\s*):(?>\\s*)(?<fontname>[^;}]*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Singleline | RegexOptions.CultureInvariant);

	private Color m_LastColorRead;

	private static readonly HashSet<string> s_NamedColors = new HashSet<string>(new string[168]
	{
		"aliceblue", "antiquewhite", "aqua", "aquamarine", "azure", "beige", "bisque", "black", "blanchedalmond", "blue",
		"blueviolet", "brown", "burlywood", "cadetblue", "chartreuse", "chocolate", "coral", "cornflowerblue", "cornsilk", "crimson",
		"cyan", "darkblue", "darkcyan", "darkgoldenrod", "darkgray", "darkgreen", "darkkhaki", "darkmagenta", "darkolivegreen", "darkorange",
		"darkorchid", "darkred", "darksalmon", "darkseagreen", "darkslateblue", "darkslategray", "darkturquoise", "darkviolet", "deeppink", "deepskyblue",
		"dimgray", "dodgerblue", "firebrick", "floralwhite", "forestgreen", "fuchsia", "gainsboro", "ghostwhite", "gold", "goldenrod",
		"gray", "green", "greenyellow", "honeydew", "hotpink", "indianred", "indigo", "ivory", "khaki", "lavender",
		"lavenderblush", "lawngreen", "lemonchiffon", "lightblue", "lightcoral", "lightcyan", "lightgoldenrodyellow", "lightgrey", "lightgreen", "lightpink",
		"lightsalmon", "lightseagreen", "lightskyblue", "lightslategray", "lightsteelblue", "lightyellow", "lime", "limegreen", "linen", "magenta",
		"maroon", "mediumaquamarine", "mediumblue", "mediumorchid", "mediumpurple", "mediumseagreen", "mediumslateblue", "mediumspringgreen", "mediumturquoise", "mediumvioletred",
		"midnightblue", "mintcream", "mistyrose", "moccasin", "navajowhite", "navy", "oldlace", "olive", "olivedrab", "orange",
		"orangered", "orchid", "palegoldenrod", "palegreen", "paleturquoise", "palevioletred", "papayawhip", "peachpuff", "peru", "pink",
		"plum", "powderblue", "purple", "red", "rosybrown", "royalblue", "saddlebrown", "salmon", "sandybrown", "seagreen",
		"seashell", "sienna", "silver", "skyblue", "slateblue", "slategray", "snow", "springgreen", "steelblue", "tan",
		"teal", "thistle", "tomato", "turquoise", "violet", "wheat", "white", "whitesmoke", "yellow", "yellowgreen",
		"activeborder", "activecaption", "appworkspace", "background", "buttonface", "buttonhighlight", "buttonshadow", "buttontext", "captiontext", "graytext",
		"highlight", "highlighttext", "inactiveborder", "inactivecaption", "inactivecaptiontext", "infobackground", "infotext", "menu", "menutext", "scrollbar",
		"threeddarkshadow", "threedface", "threedhighlight", "threedlightshadow", "threedshadow", "window", "windowframe", "windowtext"
	});

	public ThemingProcessor(ISPTheme theme, SPWeb web, SPFolder outputFolder)
	{
		m_Theme = theme;
		m_Web = web;
		m_Table = new ThemingTable(theme, outputFolder, web);
		m_WebLanguage = (int)m_Web.Language;
		SetLanguage(m_WebLanguage);
	}

	private void SetLanguage(int lang)
	{
		m_CurrentLanguage = ((lang == 0) ? m_WebLanguage : lang);
		m_Culture = new CultureInfo(m_CurrentLanguage);
		m_Table.AddLanguage(lang);
	}

	public void Process()
	{
		Process(bAllLangsInSPSite: false);
	}

	internal void Process(bool bAllLangsInSPSite)
	{
		Process(bAllLangsInSPSite, null);
	}

	internal void Process(HashSet<int> languages)
	{
		Process(bAllLangsInSPSite: false, languages);
	}

	internal static List<ImageRules> GetForegroundImageRules(SPWeb web, SPTheme theme, uint lcid)
	{
		ThemingProcessor themingProcessor = new ThemingProcessor(theme, web, null);
		return themingProcessor.GetForegroundImageRulesForLanguage((lcid == 0) ? null : SPRegionalSettings.GetServerLanguage(web.Request, null, lcid), web.Site.CompatibilityLevel);
	}

	private List<ImageRules> GetForegroundImageRulesForLanguage(SPLanguage language, int compatibilityLevel)
	{
		ThemingLocation fSThemableStylesFolderForLanguage = ThemingLocations.GetFSThemableStylesFolderForLanguage(language, compatibilityLevel);
		if (Directory.Exists(fSThemableStylesFolderForLanguage.Path))
		{
			foreach (string item in ThmxTheme.GetThemableCssFilesFileSystem(fSThemableStylesFolderForLanguage.Path, "*foregroundimages.css"))
			{
				string fileUrl = item.Replace(fSThemableStylesFolderForLanguage.Path, fSThemableStylesFolderForLanguage.Url).Replace("\\", "/");
				SetLanguage(fSThemableStylesFolderForLanguage.LCID);
				Parse(item, fileUrl);
			}
		}
		return m_Table.GenerateImageRulesList();
	}

	internal static List<ImageRules> GetCustomForegroundImageRules(SPWeb web, SPTheme theme, uint lcid)
	{
		ThemingProcessor themingProcessor = new ThemingProcessor(theme, web, null);
		return themingProcessor.GetCustomForegroundImageRulesForLocale(lcid);
	}

	private List<ImageRules> GetCustomForegroundImageRulesForLocale(uint lcid)
	{
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add((int)lcid);
		ParseThemableCssFromDatabase(bAllLangsInSPSite: false, hashSet);
		return m_Table.GenerateImageRulesList();
	}

	private void Process(bool bAllLangsInSPSite, HashSet<int> languages)
	{
		HashSet<int> hashSet = languages ?? ThemingLocations.GetFilteredLanguagesForWeb(m_Web, bAllLangsInSPSite);
		IEnumerable<ThemingLocation> fSThemableStylesFolders = ThemingLocations.GetFSThemableStylesFolders(m_Web, bAllLangsInSPSite, hashSet, m_Web.Site.CompatibilityLevel);
		foreach (ThemingLocation item in fSThemableStylesFolders)
		{
			if (!Directory.Exists(item.Path))
			{
				continue;
			}
			foreach (string item2 in ThmxTheme.GetThemableCssFilesFileSystem(item.Path))
			{
				string fileUrl = item2.Replace(item.Path, item.Url).Replace("\\", "/");
				SetLanguage(item.LCID);
				Parse(item2, fileUrl);
			}
		}
		ParseThemableCssFromDatabase(bAllLangsInSPSite, hashSet);
		m_Table.GenerateThemeFiles();
	}

	private void ParseThemableCssFromDatabase(bool bAllLangsInSPSite, HashSet<int> webEnabledLanguages)
	{
		IEnumerable<ThemingLocation> themableStylesFolders = ThemingLocations.GetThemableStylesFolders(m_Web, includeFileSystem: false, bAllLangsInSPSite, webEnabledLanguages);
		SPWeb rootWeb = m_Web.Site.RootWeb;
		SPFolder sPFolder = null;
		foreach (ThemingLocation item in themableStylesFolders)
		{
			string url = item.Url;
			sPFolder = rootWeb.GetFolder(url);
			if (!sPFolder.Exists)
			{
				continue;
			}
			foreach (KeyValuePair<string, byte[]> item2 in ThmxTheme.GetThemableCssFilesDatabase(sPFolder))
			{
				using Stream stream = new MemoryStream(item2.Value);
				SetLanguage(item.LCID);
				Parse(stream, item2.Key);
			}
		}
	}

	public void Process(Stream stream, string fileUrl)
	{
		Parse(stream, fileUrl);
		m_Table.GenerateThemeFiles();
	}

	private void Parse(string filePath, string fileUrl)
	{
		FileStream fileStream = null;
		try
		{
			fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				Parse(fileStream, fileUrl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4023693u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to parse {0} for theming. Exception encountered: {1}", filePath, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1702311986u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to open {0} for theming. Exception encountered: {1}", filePath, ex2.ToString());
		}
		finally
		{
			fileStream?.Close();
		}
	}

	private void Parse(Stream stream, string fileUrl)
	{
		using StreamReader streamReader = new StreamReader(stream);
		string fileContents = streamReader.ReadToEnd();
		ParseString(fileContents, fileUrl);
	}

	private void ParseString(string fileContents, string fileUrl)
	{
		m_Table.AddFile(fileUrl);
		Scanner scanner = new Scanner(m_Table, this);
		scanner.SetSource(fileContents, 0);
		scanner.yylex();
	}

	internal bool CommentIsAttribute(string comment, AttributeCollection ac)
	{
		Match match = parsedAttribute.Match(comment);
		if (!match.Success)
		{
			return false;
		}
		string text = match.Result("${attr}");
		string text2 = match.Result("${value}");
		string input = "{" + text2 + "}";
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		try
		{
			switch (text)
			{
			case "RecolorImage":
				ac.RecolorImageAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.RecolorImageAttribute>(input);
				break;
			case "ReplaceBGImage":
				ac.ReplaceBGImageAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceBGImageAttribute>(input);
				break;
			case "ReplaceColor":
				ac.ReplaceColorAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceColorAttribute>(input);
				break;
			case "ReplaceTwoColors":
				ac.ReplaceTwoColorsAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceTwoColorsAttribute>(input);
				break;
			case "ReplaceFont":
				ac.ReplaceFontAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceFontAttribute>(input);
				break;
			case "ColorName":
				ac.ColorNameAttribute = true;
				break;
			default:
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private Color NormalizeRgbColor(string originalColor)
	{
		string[] array = originalColor.Substring(4, originalColor.Length - 5).Split(',');
		if (3 != array.Length)
		{
			return Color.Black;
		}
		int[] array2 = new int[3];
		for (int i = 0; i < 3; i++)
		{
			string text = array[i].Trim();
			if (text.EndsWith("%", StringComparison.Ordinal))
			{
				int val = int.Parse(text.TrimEnd('%'), CultureInfo.InvariantCulture);
				array2[i] = 255 * Math.Min(val, 100) / 100;
			}
			else
			{
				array2[i] = Math.Min(int.Parse(text, CultureInfo.InvariantCulture), 255);
			}
		}
		return Color.FromArgb(array2[0], array2[1], array2[2]);
	}

	private Color NormalizeRgbaColor(string originalColor)
	{
		string[] array = originalColor.Substring(5, originalColor.Length - 6).Split(',');
		if (4 != array.Length)
		{
			return Color.Black;
		}
		int[] array2 = new int[3];
		int num = 255;
		for (int i = 0; i < 3; i++)
		{
			string text = array[i].Trim();
			if (text.EndsWith("%", StringComparison.Ordinal))
			{
				int val = int.Parse(text.TrimEnd('%'), CultureInfo.InvariantCulture);
				array2[i] = 255 * Math.Min(val, 100) / 100;
			}
			else
			{
				array2[i] = Math.Min(int.Parse(text, CultureInfo.InvariantCulture), 255);
			}
		}
		if (!double.TryParse(array[3], NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result))
		{
			result = 1.0;
		}
		num = (int)Math.Floor(result * 255.0);
		return Color.FromArgb(num, array2[0], array2[1], array2[2]);
	}

	private Color NormalizeMsFilterGradientColor(string originalColor)
	{
		string argb = originalColor.Substring(14, 9);
		try
		{
			return ThemingColors.GetColorFromARGB(argb);
		}
		catch (ArgumentException)
		{
			return Color.Black;
		}
	}

	internal string ReplaceColor(string originalColor, AttributeCollection ac, ThemingColorType colorType)
	{
		ThemingAnnotations.ReplaceColorAttribute replaceColorAttribute = ac.ReplaceColorAttribute;
		ThemingAnnotations.ReplaceTwoColorsAttribute replaceTwoColorsAttribute = ac.ReplaceTwoColorsAttribute;
		bool flag = replaceTwoColorsAttribute != null && replaceColorAttribute == null;
		if ((replaceColorAttribute == null || (replaceColorAttribute.themeColor == null && replaceColorAttribute.color == null)) && (replaceTwoColorsAttribute == null || (replaceTwoColorsAttribute.themeColor1 == null && replaceTwoColorsAttribute.color1 == null) || (replaceTwoColorsAttribute.themeColor2 == null && replaceTwoColorsAttribute.color2 == null)))
		{
			if (ac.IsCommited)
			{
				switch (colorType)
				{
				case ThemingColorType.ColorRGB:
					m_LastColorRead = NormalizeRgbColor(originalColor);
					break;
				case ThemingColorType.ColorValue:
					m_LastColorRead = ColorTranslator.FromHtml(originalColor);
					break;
				case ThemingColorType.ColorRGBA:
					m_LastColorRead = NormalizeRgbaColor(originalColor);
					break;
				case ThemingColorType.MsFilterGradient:
					m_LastColorRead = NormalizeMsFilterGradientColor(originalColor);
					break;
				}
			}
			return originalColor;
		}
		string themeColor;
		string color;
		float themeShade;
		float themeTint;
		float opacity;
		if (flag)
		{
			replaceTwoColorsAttribute.colorIndex++;
			if (replaceTwoColorsAttribute.colorIndex == 1)
			{
				themeColor = replaceTwoColorsAttribute.themeColor1;
				color = replaceTwoColorsAttribute.color1;
				themeShade = replaceTwoColorsAttribute.themeShade1;
				themeTint = replaceTwoColorsAttribute.themeTint1;
				opacity = replaceTwoColorsAttribute.opacity1;
			}
			else
			{
				themeColor = replaceTwoColorsAttribute.themeColor2;
				color = replaceTwoColorsAttribute.color2;
				themeShade = replaceTwoColorsAttribute.themeShade2;
				themeTint = replaceTwoColorsAttribute.themeTint2;
				opacity = replaceTwoColorsAttribute.opacity2;
			}
		}
		else
		{
			themeColor = replaceColorAttribute.themeColor;
			color = replaceColorAttribute.color;
			themeShade = replaceColorAttribute.themeShade;
			themeTint = replaceColorAttribute.themeTint;
			opacity = replaceColorAttribute.opacity;
		}
		return ReplaceColorInternal(themeColor, color, themeShade, themeTint, opacity, colorType, originalColor);
	}

	private string ReplaceColorInternal(string themeColor, string color, float themeShade, float themeTint, float opacity, ThemingColorType colorType, string originalColor)
	{
		Color color2;
		if (themeColor != null)
		{
			Color? themeShadeByNameOrNull = m_Theme.GetThemeShadeByNameOrNull(themeColor, fixContrast: true);
			if (!themeShadeByNameOrNull.HasValue)
			{
				return originalColor;
			}
			color2 = themeShadeByNameOrNull.Value;
		}
		else
		{
			color2 = ThemingColors.GetColorFromARGB(color);
		}
		bool flag = (double)themeShade > 0.0 && (double)themeShade <= 1.0;
		bool flag2 = (double)themeTint > 0.0 && (double)themeTint <= 1.0;
		if (flag || flag2)
		{
			HslColor hslColor = HslColor.FromRgbColor(color2);
			if (flag)
			{
				if (m_Theme.IsInverted)
				{
					hslColor.Darken(1f - themeShade);
				}
				else
				{
					hslColor.Darken(themeShade);
				}
			}
			if (flag2)
			{
				if (m_Theme.IsInverted)
				{
					hslColor.Lighten(1f - themeTint);
				}
				else
				{
					hslColor.Lighten(themeTint);
				}
			}
			color2 = hslColor.ToRgbColor();
		}
		if (opacity >= 0f)
		{
			if (opacity > 1f)
			{
				ULS.SendTraceTag(1099718u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Opacity level set in CSS theming annotation was out of range. Opacity must be between 0.0 and 1.0");
				opacity = 1f;
			}
			byte alpha = (byte)(255.0 * (double)opacity);
			color2 = Color.FromArgb(alpha, color2.R, color2.G, color2.B);
		}
		m_LastColorRead = color2;
		if (colorType == ThemingColorType.MsFilterGradient)
		{
			return ThemingColors.GetMsFilterGradientColorString(color2);
		}
		return ThemingColors.GetColorString(color2, crunch: true);
	}

	internal string ReplaceFont(string originalFont, AttributeCollection ac)
	{
		ThemingAnnotations.ReplaceFontAttribute replaceFontAttribute = ac.ReplaceFontAttribute;
		if (replaceFontAttribute == null || replaceFontAttribute.themeFont == null)
		{
			return originalFont;
		}
		Match match = parsedFont.Match(originalFont);
		if (match.Success)
		{
			ThemeFont themeFontByName = m_Theme.GetThemeFontByName(replaceFontAttribute.themeFont);
			if (themeFontByName != null)
			{
				string text = match.Result("${fontname}");
				ThemeFontFace fontFaceForLanguage = themeFontByName.GetFontFaceForLanguage((uint)m_CurrentLanguage);
				if (fontFaceForLanguage.IsWebFont)
				{
					m_Table.AddFontFaceBlock(fontFaceForLanguage.GenerateFontFaceBlock(m_Web.ClientTag));
				}
				return originalFont.Insert(originalFont.Length - text.Length, SPHttpUtility.AddQuoteAndEscape(fontFaceForLanguage.Name) + ",");
			}
		}
		return originalFont;
	}

	internal string ReplaceBGImage(string originalBGImage, AttributeCollection ac, bool outputForFilter = false)
	{
		if (!(m_Theme is SPTheme sPTheme) || null == sPTheme.BackgroundImageUri)
		{
			return originalBGImage;
		}
		ThemingAnnotations.ReplaceBGImageAttribute replaceBGImageAttribute = ac.ReplaceBGImageAttribute;
		if (replaceBGImageAttribute == null)
		{
			return originalBGImage;
		}
		if (!sPTheme.BackgroundImageProcessed)
		{
			sPTheme.SaveBackgroundImage(m_Table.OutputFolder);
		}
		if (sPTheme.BackgroundImageProcessed && !string.IsNullOrEmpty(sPTheme.BackgroundImageOutputFileName))
		{
			string text = SPUrlUtility.CombineUrl(m_Table.OutputFolder.ServerRelativeUrl, sPTheme.BackgroundImageOutputFileName);
			text = text.Replace("'", "%27").Replace("\"", "%22").Replace("(", "%28")
				.Replace(")", "%29");
			if (outputForFilter)
			{
				return text;
			}
			return "url(\"" + text + "\")";
		}
		if (outputForFilter)
		{
			return null;
		}
		return "none";
	}

	internal string ReplaceString(string original, AttributeCollection ac)
	{
		if (ac.ReplaceColorAttribute != null && original.IndexOf("progid:DXImageTransform.Microsoft.gradient", StringComparison.OrdinalIgnoreCase) > -1)
		{
			int num = original.IndexOf("(", StringComparison.OrdinalIgnoreCase);
			int num2 = original.IndexOf(")", StringComparison.OrdinalIgnoreCase);
			if (num < 0 || num2 < 0)
			{
				return original;
			}
			string originalColor = original.Substring(num + 1, num2 - num - 1);
			string text = ReplaceColor(originalColor, ac, ThemingColorType.MsFilterGradient);
			return string.Format(CultureInfo.InvariantCulture, "\"progid:DXImageTransform.Microsoft.gradient({0});\"", new object[1] { text });
		}
		if (ac.ReplaceBGImageAttribute != null && original.IndexOf("progid:DXImageTransform.Microsoft.AlphaImageLoader", StringComparison.OrdinalIgnoreCase) > -1)
		{
			int num3 = original.IndexOf("src='", StringComparison.OrdinalIgnoreCase);
			int num4 = original.IndexOf("'", num3 + 5, StringComparison.OrdinalIgnoreCase);
			string text2 = original.Substring(num3 + 5, num4 - num3 - 5);
			string text3 = ReplaceBGImage(text2, ac, outputForFilter: true);
			if (text3 != null)
			{
				return original.Replace(text2, text3);
			}
			return "none";
		}
		if (ac.ColorNameAttribute)
		{
			return string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { ThemeColor.GetScreenNameForColor(m_LastColorRead, m_Culture) });
		}
		return original;
	}

	internal static bool IsNamedColor(string original)
	{
		return s_NamedColors.Contains(original.ToLowerInvariant());
	}
}
