using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.ThemingParser;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021E1 RID: 8673
	internal class ThemingProcessor
	{
		// Token: 0x060154A0 RID: 87200 RVA: 0x00833344 File Offset: 0x00831544
		public ThemingProcessor(ISPTheme theme, SPWeb web, SPFolder outputFolder)
		{
			this.m_Theme = theme;
			this.m_Web = web;
			this.m_Table = new ThemingTable(theme, outputFolder, web);
			this.m_WebLanguage = (int)this.m_Web.Language;
			this.SetLanguage(this.m_WebLanguage);
		}

		// Token: 0x060154A1 RID: 87201 RVA: 0x00833390 File Offset: 0x00831590
		private void SetLanguage(int lang)
		{
			this.m_CurrentLanguage = ((lang == 0) ? this.m_WebLanguage : lang);
			this.m_Culture = new CultureInfo(this.m_CurrentLanguage);
			this.m_Table.AddLanguage(lang);
		}

		// Token: 0x060154A2 RID: 87202 RVA: 0x008333C1 File Offset: 0x008315C1
		public void Process()
		{
			this.Process(false);
		}

		// Token: 0x060154A3 RID: 87203 RVA: 0x008333CA File Offset: 0x008315CA
		internal void Process(bool bAllLangsInSPSite)
		{
			this.Process(bAllLangsInSPSite, null);
		}

		// Token: 0x060154A4 RID: 87204 RVA: 0x008333D4 File Offset: 0x008315D4
		internal void Process(HashSet<int> languages)
		{
			this.Process(false, languages);
		}

		// Token: 0x060154A5 RID: 87205 RVA: 0x008333E0 File Offset: 0x008315E0
		internal static List<ImageRules> GetForegroundImageRules(SPWeb web, SPTheme theme, uint lcid)
		{
			ThemingProcessor themingProcessor = new ThemingProcessor(theme, web, null);
			return themingProcessor.GetForegroundImageRulesForLanguage((lcid == 0U) ? null : SPRegionalSettings.GetServerLanguage(web.Request, null, lcid), web.Site.CompatibilityLevel);
		}

		// Token: 0x060154A6 RID: 87206 RVA: 0x0083341C File Offset: 0x0083161C
		private List<ImageRules> GetForegroundImageRulesForLanguage(SPLanguage language, int compatibilityLevel)
		{
			ThemingLocation fsthemableStylesFolderForLanguage = ThemingLocations.GetFSThemableStylesFolderForLanguage(language, compatibilityLevel);
			if (Directory.Exists(fsthemableStylesFolderForLanguage.Path))
			{
				foreach (string text in ThmxTheme.GetThemableCssFilesFileSystem(fsthemableStylesFolderForLanguage.Path, "*foregroundimages.css"))
				{
					string text2 = text.Replace(fsthemableStylesFolderForLanguage.Path, fsthemableStylesFolderForLanguage.Url).Replace("\\", "/");
					this.SetLanguage(fsthemableStylesFolderForLanguage.LCID);
					this.Parse(text, text2);
				}
			}
			return this.m_Table.GenerateImageRulesList();
		}

		// Token: 0x060154A7 RID: 87207 RVA: 0x008334C4 File Offset: 0x008316C4
		internal static List<ImageRules> GetCustomForegroundImageRules(SPWeb web, SPTheme theme, uint lcid)
		{
			ThemingProcessor themingProcessor = new ThemingProcessor(theme, web, null);
			return themingProcessor.GetCustomForegroundImageRulesForLocale(lcid);
		}

		// Token: 0x060154A8 RID: 87208 RVA: 0x008334E4 File Offset: 0x008316E4
		private List<ImageRules> GetCustomForegroundImageRulesForLocale(uint lcid)
		{
			this.ParseThemableCssFromDatabase(false, new HashSet<int> { (int)lcid });
			return this.m_Table.GenerateImageRulesList();
		}

		// Token: 0x060154A9 RID: 87209 RVA: 0x00833514 File Offset: 0x00831714
		private void Process(bool bAllLangsInSPSite, HashSet<int> languages)
		{
			HashSet<int> hashSet = languages ?? ThemingLocations.GetFilteredLanguagesForWeb(this.m_Web, bAllLangsInSPSite);
			IEnumerable<ThemingLocation> fsthemableStylesFolders = ThemingLocations.GetFSThemableStylesFolders(this.m_Web, bAllLangsInSPSite, hashSet, this.m_Web.Site.CompatibilityLevel);
			foreach (ThemingLocation themingLocation in fsthemableStylesFolders)
			{
				if (Directory.Exists(themingLocation.Path))
				{
					foreach (string text in ThmxTheme.GetThemableCssFilesFileSystem(themingLocation.Path, "*.css"))
					{
						string text2 = text.Replace(themingLocation.Path, themingLocation.Url).Replace("\\", "/");
						this.SetLanguage(themingLocation.LCID);
						this.Parse(text, text2);
					}
				}
			}
			this.ParseThemableCssFromDatabase(bAllLangsInSPSite, hashSet);
			this.m_Table.GenerateThemeFiles();
		}

		// Token: 0x060154AA RID: 87210 RVA: 0x0083362C File Offset: 0x0083182C
		private void ParseThemableCssFromDatabase(bool bAllLangsInSPSite, HashSet<int> webEnabledLanguages)
		{
			IEnumerable<ThemingLocation> themableStylesFolders = ThemingLocations.GetThemableStylesFolders(this.m_Web, false, bAllLangsInSPSite, webEnabledLanguages);
			SPWeb rootWeb = this.m_Web.Site.RootWeb;
			foreach (ThemingLocation themingLocation in themableStylesFolders)
			{
				string url = themingLocation.Url;
				SPFolder folder = rootWeb.GetFolder(url);
				if (folder.Exists)
				{
					foreach (KeyValuePair<string, byte[]> keyValuePair in ThmxTheme.GetThemableCssFilesDatabase(folder))
					{
						using (Stream stream = new MemoryStream(keyValuePair.Value))
						{
							this.SetLanguage(themingLocation.LCID);
							this.Parse(stream, keyValuePair.Key);
						}
					}
				}
			}
		}

		// Token: 0x060154AB RID: 87211 RVA: 0x00833734 File Offset: 0x00831934
		public void Process(Stream stream, string fileUrl)
		{
			this.Parse(stream, fileUrl);
			this.m_Table.GenerateThemeFiles();
		}

		// Token: 0x060154AC RID: 87212 RVA: 0x0083374C File Offset: 0x0083194C
		private void Parse(string filePath, string fileUrl)
		{
			FileStream fileStream = null;
			try
			{
				fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
				try
				{
					this.Parse(fileStream, fileUrl);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4023693U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to parse {0} for theming. Exception encountered: {1}", new object[]
					{
						filePath,
						ex.ToString()
					});
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1702311986U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to open {0} for theming. Exception encountered: {1}", new object[]
				{
					filePath,
					ex2.ToString()
				});
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x060154AD RID: 87213 RVA: 0x00833808 File Offset: 0x00831A08
		private void Parse(Stream stream, string fileUrl)
		{
			using (StreamReader streamReader = new StreamReader(stream))
			{
				string text = streamReader.ReadToEnd();
				this.ParseString(text, fileUrl);
			}
		}

		// Token: 0x060154AE RID: 87214 RVA: 0x00833848 File Offset: 0x00831A48
		private void ParseString(string fileContents, string fileUrl)
		{
			this.m_Table.AddFile(fileUrl);
			Scanner scanner = new Scanner(this.m_Table, this);
			scanner.SetSource(fileContents, 0);
			scanner.yylex();
		}

		// Token: 0x060154AF RID: 87215 RVA: 0x00833880 File Offset: 0x00831A80
		internal bool CommentIsAttribute(string comment, AttributeCollection ac)
		{
			Match match = ThemingProcessor.parsedAttribute.Match(comment);
			if (!match.Success)
			{
				return false;
			}
			string text = match.Result("${attr}");
			string text2 = match.Result("${value}");
			string text3 = "{" + text2 + "}";
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			try
			{
				string text4;
				if ((text4 = text) != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6014e15-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6014e15-1 = new Dictionary<string, int>(6)
						{
							{ "RecolorImage", 0 },
							{ "ReplaceBGImage", 1 },
							{ "ReplaceColor", 2 },
							{ "ReplaceTwoColors", 3 },
							{ "ReplaceFont", 4 },
							{ "ColorName", 5 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6014e15-1.TryGetValue(text4, out num))
					{
						switch (num)
						{
						case 0:
							ac.RecolorImageAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.RecolorImageAttribute>(text3);
							break;
						case 1:
							ac.ReplaceBGImageAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceBGImageAttribute>(text3);
							break;
						case 2:
							ac.ReplaceColorAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceColorAttribute>(text3);
							break;
						case 3:
							ac.ReplaceTwoColorsAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceTwoColorsAttribute>(text3);
							break;
						case 4:
							ac.ReplaceFontAttribute = javaScriptSerializer.Deserialize<ThemingAnnotations.ReplaceFontAttribute>(text3);
							break;
						case 5:
							ac.ColorNameAttribute = true;
							break;
						default:
							goto IL_0139;
						}
						return true;
					}
				}
				IL_0139:
				return false;
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x060154B0 RID: 87216 RVA: 0x008339E8 File Offset: 0x00831BE8
		private Color NormalizeRgbColor(string originalColor)
		{
			string[] array = originalColor.Substring(4, originalColor.Length - 5).Split(new char[] { ',' });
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
					int num = int.Parse(text.TrimEnd(new char[] { '%' }), CultureInfo.InvariantCulture);
					array2[i] = 255 * Math.Min(num, 100) / 100;
				}
				else
				{
					array2[i] = Math.Min(int.Parse(text, CultureInfo.InvariantCulture), 255);
				}
			}
			return Color.FromArgb(array2[0], array2[1], array2[2]);
		}

		// Token: 0x060154B1 RID: 87217 RVA: 0x00833AB0 File Offset: 0x00831CB0
		private Color NormalizeRgbaColor(string originalColor)
		{
			string[] array = originalColor.Substring(5, originalColor.Length - 6).Split(new char[] { ',' });
			if (4 != array.Length)
			{
				return Color.Black;
			}
			int[] array2 = new int[3];
			for (int i = 0; i < 3; i++)
			{
				string text = array[i].Trim();
				if (text.EndsWith("%", StringComparison.Ordinal))
				{
					int num = int.Parse(text.TrimEnd(new char[] { '%' }), CultureInfo.InvariantCulture);
					array2[i] = 255 * Math.Min(num, 100) / 100;
				}
				else
				{
					array2[i] = Math.Min(int.Parse(text, CultureInfo.InvariantCulture), 255);
				}
			}
			double num2;
			if (!double.TryParse(array[3], NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out num2))
			{
				num2 = 1.0;
			}
			int num3 = (int)Math.Floor(num2 * 255.0);
			return Color.FromArgb(num3, array2[0], array2[1], array2[2]);
		}

		// Token: 0x060154B2 RID: 87218 RVA: 0x00833BB8 File Offset: 0x00831DB8
		private Color NormalizeMsFilterGradientColor(string originalColor)
		{
			string text = originalColor.Substring(14, 9);
			Color color;
			try
			{
				color = ThemingColors.GetColorFromARGB(text);
			}
			catch (ArgumentException)
			{
				color = Color.Black;
			}
			return color;
		}

		// Token: 0x060154B3 RID: 87219 RVA: 0x00833BF4 File Offset: 0x00831DF4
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
					case ThemingColorType.ColorValue:
						this.m_LastColorRead = ColorTranslator.FromHtml(originalColor);
						break;
					case ThemingColorType.ColorRGB:
						this.m_LastColorRead = this.NormalizeRgbColor(originalColor);
						break;
					case ThemingColorType.ColorRGBA:
						this.m_LastColorRead = this.NormalizeRgbaColor(originalColor);
						break;
					case ThemingColorType.MsFilterGradient:
						this.m_LastColorRead = this.NormalizeMsFilterGradientColor(originalColor);
						break;
					}
				}
				return originalColor;
			}
			string text;
			string text2;
			float num;
			float num2;
			float num3;
			if (flag)
			{
				replaceTwoColorsAttribute.colorIndex++;
				if (replaceTwoColorsAttribute.colorIndex == 1)
				{
					text = replaceTwoColorsAttribute.themeColor1;
					text2 = replaceTwoColorsAttribute.color1;
					num = replaceTwoColorsAttribute.themeShade1;
					num2 = replaceTwoColorsAttribute.themeTint1;
					num3 = replaceTwoColorsAttribute.opacity1;
				}
				else
				{
					text = replaceTwoColorsAttribute.themeColor2;
					text2 = replaceTwoColorsAttribute.color2;
					num = replaceTwoColorsAttribute.themeShade2;
					num2 = replaceTwoColorsAttribute.themeTint2;
					num3 = replaceTwoColorsAttribute.opacity2;
				}
			}
			else
			{
				text = replaceColorAttribute.themeColor;
				text2 = replaceColorAttribute.color;
				num = replaceColorAttribute.themeShade;
				num2 = replaceColorAttribute.themeTint;
				num3 = replaceColorAttribute.opacity;
			}
			return this.ReplaceColorInternal(text, text2, num, num2, num3, colorType, originalColor);
		}

		// Token: 0x060154B4 RID: 87220 RVA: 0x00833D5C File Offset: 0x00831F5C
		private string ReplaceColorInternal(string themeColor, string color, float themeShade, float themeTint, float opacity, ThemingColorType colorType, string originalColor)
		{
			Color color2;
			if (themeColor != null)
			{
				Color? themeShadeByNameOrNull = this.m_Theme.GetThemeShadeByNameOrNull(themeColor, true);
				if (themeShadeByNameOrNull == null)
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
					if (this.m_Theme.IsInverted)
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
					if (this.m_Theme.IsInverted)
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
					ULS.SendTraceTag(1099718U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Opacity level set in CSS theming annotation was out of range. Opacity must be between 0.0 and 1.0");
					opacity = 1f;
				}
				byte b = (byte)(255.0 * (double)opacity);
				color2 = Color.FromArgb((int)b, (int)color2.R, (int)color2.G, (int)color2.B);
			}
			this.m_LastColorRead = color2;
			if (colorType == ThemingColorType.MsFilterGradient)
			{
				return ThemingColors.GetMsFilterGradientColorString(color2);
			}
			return ThemingColors.GetColorString(color2, true);
		}

		// Token: 0x060154B5 RID: 87221 RVA: 0x00833EBC File Offset: 0x008320BC
		internal string ReplaceFont(string originalFont, AttributeCollection ac)
		{
			ThemingAnnotations.ReplaceFontAttribute replaceFontAttribute = ac.ReplaceFontAttribute;
			if (replaceFontAttribute == null || replaceFontAttribute.themeFont == null)
			{
				return originalFont;
			}
			Match match = ThemingProcessor.parsedFont.Match(originalFont);
			if (match.Success)
			{
				ThemeFont themeFontByName = this.m_Theme.GetThemeFontByName(replaceFontAttribute.themeFont);
				if (themeFontByName != null)
				{
					string text = match.Result("${fontname}");
					ThemeFontFace fontFaceForLanguage = themeFontByName.GetFontFaceForLanguage((uint)this.m_CurrentLanguage);
					if (fontFaceForLanguage.IsWebFont)
					{
						this.m_Table.AddFontFaceBlock(fontFaceForLanguage.GenerateFontFaceBlock((int)this.m_Web.ClientTag));
					}
					return originalFont.Insert(originalFont.Length - text.Length, SPHttpUtility.AddQuoteAndEscape(fontFaceForLanguage.Name) + ",");
				}
			}
			return originalFont;
		}

		// Token: 0x060154B6 RID: 87222 RVA: 0x00833F74 File Offset: 0x00832174
		internal string ReplaceBGImage(string originalBGImage, AttributeCollection ac, bool outputForFilter = false)
		{
			SPTheme sptheme = this.m_Theme as SPTheme;
			if (sptheme == null || null == sptheme.BackgroundImageUri)
			{
				return originalBGImage;
			}
			if (ac.ReplaceBGImageAttribute == null)
			{
				return originalBGImage;
			}
			if (!sptheme.BackgroundImageProcessed)
			{
				sptheme.SaveBackgroundImage(this.m_Table.OutputFolder);
			}
			if (sptheme.BackgroundImageProcessed && !string.IsNullOrEmpty(sptheme.BackgroundImageOutputFileName))
			{
				string text = SPUrlUtility.CombineUrl(this.m_Table.OutputFolder.ServerRelativeUrl, sptheme.BackgroundImageOutputFileName);
				text = text.Replace("'", "%27").Replace("\"", "%22").Replace("(", "%28")
					.Replace(")", "%29");
				if (outputForFilter)
				{
					return text;
				}
				return "url(\"" + text + "\")";
			}
			else
			{
				if (outputForFilter)
				{
					return null;
				}
				return "none";
			}
		}

		// Token: 0x060154B7 RID: 87223 RVA: 0x00834054 File Offset: 0x00832254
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
				string text = original.Substring(num + 1, num2 - num - 1);
				string text2 = this.ReplaceColor(text, ac, ThemingColorType.MsFilterGradient);
				return string.Format(CultureInfo.InvariantCulture, "\"progid:DXImageTransform.Microsoft.gradient({0});\"", new object[] { text2 });
			}
			else
			{
				if (ac.ReplaceBGImageAttribute == null || original.IndexOf("progid:DXImageTransform.Microsoft.AlphaImageLoader", StringComparison.OrdinalIgnoreCase) <= -1)
				{
					string text3;
					if (ac.ColorNameAttribute)
					{
						text3 = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[] { ThemeColor.GetScreenNameForColor(this.m_LastColorRead, this.m_Culture) });
					}
					else
					{
						text3 = original;
					}
					return text3;
				}
				int num3 = original.IndexOf("src='", StringComparison.OrdinalIgnoreCase);
				int num4 = original.IndexOf("'", num3 + 5, StringComparison.OrdinalIgnoreCase);
				string text4 = original.Substring(num3 + 5, num4 - num3 - 5);
				string text5 = this.ReplaceBGImage(text4, ac, true);
				if (text5 != null)
				{
					return original.Replace(text4, text5);
				}
				return "none";
			}
		}

		// Token: 0x060154B8 RID: 87224 RVA: 0x0083417E File Offset: 0x0083237E
		internal static bool IsNamedColor(string original)
		{
			return ThemingProcessor.s_NamedColors.Contains(original.ToLowerInvariant());
		}

		// Token: 0x0400DD2A RID: 56618
		private const string _attribute = "/\\*\\s*\\[(?<attr>\\w+)(\\(\\s*(?<value>[^\\)]+)\\s*\\))?\\]\\s*\\*/";

		// Token: 0x0400DD2B RID: 56619
		private const string _matchedFont = "font-family(?>\\s*):(?>\\s*)(?<fontname>[^;}]*)";

		// Token: 0x0400DD2C RID: 56620
		private const string percent = "([0-9]+(.[0-9]+)?%)";

		// Token: 0x0400DD2D RID: 56621
		private const string length = "((0(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc)?)|([0-9]+(.[0-9]+)?(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc){1}))";

		// Token: 0x0400DD2E RID: 56622
		private const string lengthValue = "(((0(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc)?)|([0-9]+(.[0-9]+)?(em|ex|px|gd|rem|vw|vh|vm|ch|in|cm|mm|pt|pc){1}))|([0-9]+(.[0-9]+)?%))";

		// Token: 0x0400DD2F RID: 56623
		private const string DXGRADIENTFILTER = "progid:DXImageTransform.Microsoft.gradient";

		// Token: 0x0400DD30 RID: 56624
		private const string DXALPHAIMAGEFILTER = "progid:DXImageTransform.Microsoft.AlphaImageLoader";

		// Token: 0x0400DD31 RID: 56625
		private ISPTheme m_Theme;

		// Token: 0x0400DD32 RID: 56626
		private ThemingTable m_Table;

		// Token: 0x0400DD33 RID: 56627
		private SPWeb m_Web;

		// Token: 0x0400DD34 RID: 56628
		private int m_WebLanguage;

		// Token: 0x0400DD35 RID: 56629
		private int m_CurrentLanguage;

		// Token: 0x0400DD36 RID: 56630
		private CultureInfo m_Culture;

		// Token: 0x0400DD37 RID: 56631
		private static readonly Regex parsedAttribute = new Regex("/\\*\\s*\\[(?<attr>\\w+)(\\(\\s*(?<value>[^\\)]+)\\s*\\))?\\]\\s*\\*/", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Singleline | RegexOptions.CultureInvariant);

		// Token: 0x0400DD38 RID: 56632
		private static readonly Regex parsedFont = new Regex("font-family(?>\\s*):(?>\\s*)(?<fontname>[^;}]*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Singleline | RegexOptions.CultureInvariant);

		// Token: 0x0400DD39 RID: 56633
		private Color m_LastColorRead;

		// Token: 0x0400DD3A RID: 56634
		private static readonly HashSet<string> s_NamedColors = new HashSet<string>(new string[]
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
	}
}
