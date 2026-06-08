using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021C3 RID: 8643
	[SubsetCallableType]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ISPTheme))]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTheme : ISPTheme
	{
		// Token: 0x170064FD RID: 25853
		// (get) Token: 0x060153AD RID: 86957 RVA: 0x0082B058 File Offset: 0x00829258
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170064FE RID: 25854
		// (get) Token: 0x060153AE RID: 86958 RVA: 0x0082B060 File Offset: 0x00829260
		// (set) Token: 0x060153AF RID: 86959 RVA: 0x0082B068 File Offset: 0x00829268
		public Uri BackgroundImageUri
		{
			get
			{
				return this.m_backgroundImageUri;
			}
			internal set
			{
				this.m_backgroundImageUri = value;
			}
		}

		// Token: 0x170064FF RID: 25855
		// (get) Token: 0x060153B0 RID: 86960 RVA: 0x0082B071 File Offset: 0x00829271
		public string AccessibleDescription
		{
			get
			{
				return this.m_colorPalette.AccessibleDescription;
			}
		}

		// Token: 0x17006500 RID: 25856
		// (get) Token: 0x060153B1 RID: 86961 RVA: 0x0082B07E File Offset: 0x0082927E
		public bool IsInverted
		{
			get
			{
				return this.m_colorPalette.IsInverted;
			}
		}

		// Token: 0x17006501 RID: 25857
		// (get) Token: 0x060153B2 RID: 86962 RVA: 0x0082B08B File Offset: 0x0082928B
		// (set) Token: 0x060153B3 RID: 86963 RVA: 0x0082B093 File Offset: 0x00829293
		public bool ApplySiteThemeToSuiteNavigation
		{
			get
			{
				return this.m_applySiteThemeToSuiteNavigation;
			}
			set
			{
				this.m_applySiteThemeToSuiteNavigation = value;
			}
		}

		// Token: 0x17006502 RID: 25858
		// (get) Token: 0x060153B4 RID: 86964 RVA: 0x0082B09C File Offset: 0x0082929C
		internal bool BackgroundImageProcessed
		{
			get
			{
				return this.m_backgroundImageProcessed;
			}
		}

		// Token: 0x17006503 RID: 25859
		// (get) Token: 0x060153B5 RID: 86965 RVA: 0x0082B0A4 File Offset: 0x008292A4
		internal string BackgroundImageOutputFileName
		{
			get
			{
				return this.m_backgroundImageOutputFileName;
			}
		}

		// Token: 0x17006504 RID: 25860
		// (get) Token: 0x060153B6 RID: 86966 RVA: 0x0082B0AC File Offset: 0x008292AC
		private string UniqueIdentifier
		{
			get
			{
				if (this.m_uniqueIdentifier == null)
				{
					this.m_uniqueIdentifier = this.m_colorPalette.ServerRelativeUrl ?? this.m_colorPalette.Name;
					if (this.m_fontScheme != null)
					{
						this.m_uniqueIdentifier = this.m_uniqueIdentifier + "|" + this.m_fontScheme.ServerRelativeUrl;
					}
					if (null != this.m_backgroundImageUri)
					{
						this.m_uniqueIdentifier = this.m_uniqueIdentifier + "|" + this.m_backgroundImageUri.ToString();
					}
				}
				return this.m_uniqueIdentifier;
			}
		}

		// Token: 0x060153B7 RID: 86967 RVA: 0x0082B13F File Offset: 0x0082933F
		private SPTheme()
		{
		}

		// Token: 0x060153B8 RID: 86968 RVA: 0x0082B148 File Offset: 0x00829348
		private static List<ImageRules> ReduceDuplicates(IList<ImageRules> rulesList)
		{
			SPTheme.SameRecolorImageAttributeComparer sameRecolorImageAttributeComparer = new SPTheme.SameRecolorImageAttributeComparer();
			Dictionary<string, HashSet<ThemingAnnotations.RecolorImageAttribute>> dictionary = new Dictionary<string, HashSet<ThemingAnnotations.RecolorImageAttribute>>();
			foreach (ImageRules imageRules in rulesList)
			{
				if (dictionary.ContainsKey(imageRules.url))
				{
					HashSet<ThemingAnnotations.RecolorImageAttribute> hashSet = dictionary[imageRules.url];
					hashSet.UnionWith(imageRules.operations);
				}
				else
				{
					dictionary.Add(imageRules.url, new HashSet<ThemingAnnotations.RecolorImageAttribute>(imageRules.operations, sameRecolorImageAttributeComparer));
				}
			}
			List<ImageRules> list = new List<ImageRules>();
			foreach (KeyValuePair<string, HashSet<ThemingAnnotations.RecolorImageAttribute>> keyValuePair in dictionary)
			{
				list.Add(new ImageRules(keyValuePair.Key, new List<ThemingAnnotations.RecolorImageAttribute>(keyValuePair.Value)));
			}
			return list;
		}

		// Token: 0x060153B9 RID: 86969 RVA: 0x0082B23C File Offset: 0x0082943C
		private IList<ImageRules> GetImageRules(SPWeb web, uint lcid)
		{
			int compatibilityLevel = web.Site.CompatibilityLevel;
			if (!SPTheme.s_ImageRulesCache.ContainsKey(compatibilityLevel))
			{
				SPTheme.s_ImageRulesCache[compatibilityLevel] = new SPVolatileCache<uint, List<ImageRules>>();
			}
			SPVolatileCache<uint, List<ImageRules>> spvolatileCache = SPTheme.s_ImageRulesCache[compatibilityLevel];
			if (!spvolatileCache.ContainsKey(lcid))
			{
				if (lcid == 0U)
				{
					spvolatileCache[lcid] = SPTheme.ReduceDuplicates(ThemingProcessor.GetForegroundImageRules(web, this, 0U));
				}
				else
				{
					IList<ImageRules> imageRules = this.GetImageRules(web, 0U);
					IList<ImageRules> foregroundImageRules = ThemingProcessor.GetForegroundImageRules(web, this, lcid);
					List<ImageRules> list = this.MergeImageRules(imageRules, foregroundImageRules);
					spvolatileCache[lcid] = SPTheme.ReduceDuplicates(list);
				}
			}
			IList<ImageRules> list2 = spvolatileCache[lcid].AsReadOnly();
			List<ImageRules> customForegroundImageRules = ThemingProcessor.GetCustomForegroundImageRules(web, this, lcid);
			if (customForegroundImageRules.Count != 0)
			{
				return this.MergeImageRules(list2, customForegroundImageRules).AsReadOnly();
			}
			return list2;
		}

		// Token: 0x060153BA RID: 86970 RVA: 0x0082B300 File Offset: 0x00829500
		private List<ImageRules> MergeImageRules(IList<ImageRules> first, IList<ImageRules> second)
		{
			List<ImageRules> list = new List<ImageRules>(first.Count + second.Count);
			list.AddRange(first);
			list.AddRange(second);
			return list;
		}

		// Token: 0x060153BB RID: 86971 RVA: 0x0082B330 File Offset: 0x00829530
		private static IDictionary<string, string> GetColorNames(uint lcid)
		{
			if (!SPTheme.s_LocalizedColorNames.ContainsKey(lcid))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(SPTheme.s_ColorKeys.Length);
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)lcid);
				foreach (string text in SPTheme.s_ColorKeys)
				{
					dictionary.Add(text, ThemeColor.GetLocalizedColorName(text, cultureInfo));
				}
				SPTheme.s_LocalizedColorNames[lcid] = dictionary;
			}
			return SPTheme.s_LocalizedColorNames[lcid];
		}

		// Token: 0x060153BC RID: 86972 RVA: 0x0082B3A0 File Offset: 0x008295A0
		internal string ToJson(SPWeb web)
		{
			return this.ToJson(web, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
		}

		// Token: 0x060153BD RID: 86973 RVA: 0x0082B3B8 File Offset: 0x008295B8
		internal string ToJson(SPWeb web, uint lcid)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<string, object> dictionary = new Dictionary<string, object>(10);
			dictionary["Version"] = "1";
			dictionary["ThemeCacheToken"] = web.ThemeToken;
			dictionary["IsInverted"] = this.IsInverted;
			dictionary["IsDefault"] = this.m_isDefault;
			dictionary["NoImageRecoloring"] = this.m_isDefault;
			dictionary["BackgroundImageUri"] = this.BackgroundImageUri;
			dictionary["Palette"] = this.m_colorPalette;
			dictionary["Fonts"] = this.m_fontScheme;
			dictionary["ColorNames"] = SPTheme.GetColorNames(lcid);
			dictionary["ForegroundImageRules"] = this.GetImageRules(web, lcid);
			dictionary["ApplySiteThemeToSuiteNavigation"] = this.m_applySiteThemeToSuiteNavigation;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.MaxJsonLength = 16777216;
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[]
			{
				new JavaScriptColorConverter(true),
				new SPTheme.JavaScriptRectangleConverter(),
				new SPTheme.RecolorImageAttributeConverter(),
				new SPTheme.ThemeColorConverter()
			});
			javaScriptSerializer.Serialize(dictionary, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x060153BE RID: 86974 RVA: 0x0082B4FF File Offset: 0x008296FF
		public static SPTheme OpenFromXml(SPFile spthemeXml)
		{
			return SPTheme.OpenFromXml(spthemeXml, false);
		}

		// Token: 0x060153BF RID: 86975 RVA: 0x0082B508 File Offset: 0x00829708
		public static SPTheme OpenFromXml(SPFile spthemeXml, bool readPublishedVersion)
		{
			SPTheme sptheme = null;
			if (spthemeXml != null && spthemeXml.Exists)
			{
				Stream stream = null;
				try
				{
					if (readPublishedVersion)
					{
						string text;
						string text2;
						stream = SPFile.GetFileStream(spthemeXml.Web, SPResourcePath.FromDecodedUrlUnsafe(spthemeXml.Url, false), SPFileLevel.Published, OpenBinaryFlags.OpenBinaryFlags_None, null, out text, out text2);
					}
					else
					{
						stream = spthemeXml.OpenBinaryStream();
					}
					XmlDocument xmlDocument = new XmlDocument();
					XmlReader xmlReader = XmlReader.Create(stream);
					xmlDocument.Load(xmlReader);
					XPathNavigator xpathNavigator = xmlDocument.CreateNavigator();
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xpathNavigator.NameTable);
					xmlNamespaceManager.AddNamespace("dml", "http://schemas.microsoft.com/sharepoint/");
					XPathNavigator xpathNavigator2 = xpathNavigator.SelectSingleNode("./dml:theme/@name", xmlNamespaceManager);
					if (xpathNavigator2 == null)
					{
						throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPThemeAttribute", new object[] { "name" }));
					}
					string value = xpathNavigator2.Value;
					XPathNavigator xpathNavigator3 = xpathNavigator.SelectSingleNode("./dml:theme/@colorPaletteUrl", xmlNamespaceManager);
					if (xpathNavigator3 == null)
					{
						throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPThemeAttribute", new object[] { "colorPaletteUrl" }));
					}
					string text3 = xpathNavigator3.Value;
					text3 = SPUrlUtility.CombineUrl("/" + SPUtility.GetUrlDirectory(spthemeXml.ServerRelativeUrl), text3);
					SPFile file = spthemeXml.Web.GetFile(text3);
					if (file == null || !file.Exists)
					{
						throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPColorFileNotFound", new object[] { spthemeXml.Name }), text3);
					}
					XPathNavigator xpathNavigator4 = xpathNavigator.SelectSingleNode("./dml:theme/@applySiteThemeToSuiteNavigation", xmlNamespaceManager);
					bool flag = xpathNavigator4 != null && bool.Parse(xpathNavigator4.Value);
					SPFile spfile = null;
					XPathNavigator xpathNavigator5 = xpathNavigator.SelectSingleNode("./dml:theme/@fontSchemeUrl", xmlNamespaceManager);
					if (xpathNavigator5 != null)
					{
						string text4 = xpathNavigator5.Value;
						text4 = SPUrlUtility.CombineUrl("/" + SPUtility.GetUrlDirectory(spthemeXml.ServerRelativeUrl), text4);
						spfile = spthemeXml.Web.GetFile(text4);
						if (spfile == null || !spfile.Exists)
						{
							throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPFontFileNotFound", new object[] { spthemeXml.Name }), text4);
						}
					}
					Uri uri = null;
					XPathNavigator xpathNavigator6 = xpathNavigator.SelectSingleNode("./dml:theme/@backgroundImageUrl", xmlNamespaceManager);
					if (xpathNavigator6 != null)
					{
						string text5 = xpathNavigator6.Value;
						text5 = SPUrlUtility.CombineUrl("/" + SPUtility.GetUrlDirectory(spthemeXml.ServerRelativeUrl), text5);
						try
						{
							uri = new Uri(text5, UriKind.Relative);
						}
						catch (UriFormatException ex)
						{
							ULS.SendExceptionTag(1669333U, ULSCat.msoulscat_WSS_General, ex, "Invalid background image URI '{0}' in sptheme file '{1}'", new object[] { text5, spthemeXml.ServerRelativeUrl });
							throw new SPException(ex.Message, ex);
						}
					}
					sptheme = SPTheme.Open(value, file, spfile, uri);
					sptheme.ApplySiteThemeToSuiteNavigation = flag;
				}
				catch (XmlException ex2)
				{
					ULS.SendExceptionTag(1669334U, ULSCat.msoulscat_WSS_General, ex2, "Invalid theme XML", new object[0]);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPThemeXml", new object[0]), ex2);
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			}
			return sptheme;
		}

		// Token: 0x060153C0 RID: 86976 RVA: 0x0082B868 File Offset: 0x00829A68
		public static SPTheme Open(string name, SPFile colorPaletteFile)
		{
			return SPTheme.Open(name, colorPaletteFile, null, null);
		}

		// Token: 0x060153C1 RID: 86977 RVA: 0x0082B873 File Offset: 0x00829A73
		public static SPTheme Open(string name, SPFile colorPaletteFile, SPFile fontSchemeFile)
		{
			return SPTheme.Open(name, colorPaletteFile, fontSchemeFile, null);
		}

		// Token: 0x060153C2 RID: 86978 RVA: 0x0082B880 File Offset: 0x00829A80
		public static SPTheme Open(string name, SPFile colorPaletteFile, SPFile fontSchemeFile, Uri backgroundImageUri)
		{
			SPTheme sptheme = new SPTheme();
			sptheme.m_name = name;
			sptheme.m_colorPalette = SPColor.Open(colorPaletteFile, true);
			if (fontSchemeFile != null)
			{
				sptheme.m_fontScheme = SPFont.Open(fontSchemeFile, true);
			}
			sptheme.m_backgroundImageUri = backgroundImageUri;
			if (null != backgroundImageUri)
			{
				string urlLeafExtension = SPUtility.GetUrlLeafExtension(backgroundImageUri.ToString());
				string text;
				switch (text = urlLeafExtension.ToUpperInvariant())
				{
				case "BMP":
				case "GIF":
				case "JPG":
				case "JPEG":
				case "PNG":
				case "THEMEDBMP":
				case "THEMEDGIF":
				case "THEMEDJPG":
				case "THEMEDPNG":
					return sptheme;
				}
				ULS.SendTraceTag(1669335U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "\"{0}\" is not a valid file extension for use as a background image in a theme", new object[] { urlLeafExtension });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidImageExtensionExceptionMessage", new object[0]));
			}
			return sptheme;
		}

		// Token: 0x060153C3 RID: 86979 RVA: 0x0082B9E4 File Offset: 0x00829BE4
		internal static SPTheme Open(string name, SPColor colorPalette, SPFont fontScheme, bool isDefault = false, bool applySiteThemeToSuiteNavigation = false)
		{
			return new SPTheme
			{
				m_name = name,
				m_colorPalette = colorPalette,
				m_fontScheme = fontScheme,
				m_isDefault = isDefault,
				m_applySiteThemeToSuiteNavigation = applySiteThemeToSuiteNavigation
			};
		}

		// Token: 0x060153C4 RID: 86980 RVA: 0x0082BA1C File Offset: 0x00829C1C
		internal ThemeColor GetThemeColorByName(string colorName)
		{
			if (!this.m_colorPalette.Colors.ContainsKey(colorName))
			{
				return null;
			}
			return this.m_colorPalette.Colors[colorName];
		}

		// Token: 0x060153C5 RID: 86981 RVA: 0x0082BA44 File Offset: 0x00829C44
		public Color GetThemeShadeByName(string colorName)
		{
			Color? themeShadeByNameOrNull = this.GetThemeShadeByNameOrNull(colorName, true);
			if (themeShadeByNameOrNull != null)
			{
				return themeShadeByNameOrNull.Value;
			}
			throw new KeyNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidThemeColorName", new object[0]));
		}

		// Token: 0x060153C6 RID: 86982 RVA: 0x0082BA85 File Offset: 0x00829C85
		public Color? GetThemeShadeByNameOrNull(string colorName)
		{
			return this.GetThemeShadeByNameOrNull(colorName, true);
		}

		// Token: 0x060153C7 RID: 86983 RVA: 0x0082BA8F File Offset: 0x00829C8F
		public Color? GetThemeShadeByNameOrNull(string colorName, bool fixContrast)
		{
			return this.m_colorPalette.GetColorShadeByName(colorName, fixContrast);
		}

		// Token: 0x060153C8 RID: 86984 RVA: 0x0082BA9E File Offset: 0x00829C9E
		public ThemeFont GetThemeFontByName(string fontName)
		{
			if (this.m_fontScheme == null)
			{
				return null;
			}
			return this.m_fontScheme.GetFont(fontName);
		}

		// Token: 0x060153C9 RID: 86985 RVA: 0x0082BAB6 File Offset: 0x00829CB6
		public void ApplyTo(SPWeb web, bool shareGenerated)
		{
			this.ApplyToInternal(web, shareGenerated, true, null);
		}

		// Token: 0x060153CA RID: 86986 RVA: 0x0082BC00 File Offset: 0x00829E00
		internal string ApplyToInternal(SPWeb web, bool shareGenerated, bool setWebTheme, string newThemedCssFolderName = null)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.Site.CompatibilityLevel < 15)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
			}
			string newThemedCssFolderUrl = null;
			string oldThemedCssFolderUrl = null;
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				oldThemedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
				newThemedCssFolderUrl = ThmxTheme.GetThemedStylesFolderUrl(shareGenerated, elevatedWeb, this.UniqueIdentifier);
				if (!string.IsNullOrEmpty(newThemedCssFolderName))
				{
					newThemedCssFolderUrl = string.Concat(new object[]
					{
						'/',
						SPUtility.GetUrlDirectory(newThemedCssFolderUrl),
						'/',
						newThemedCssFolderName
					});
				}
				this.GenerateThemedStyles(shareGenerated, elevatedWeb, newThemedCssFolderUrl, true);
				if (setWebTheme)
				{
					if (!SPKillSwitch.IsActivated(SPTheme.IndexWebSPThemePrimaryKillSwitch, "02/28/2018", "IndexWebSPThemePrimaryKillSwitch"))
					{
						ThemeColor themeColorByName = this.GetThemeColorByName("themePrimary");
						string text;
						if (themeColorByName != null)
						{
							Color defaultColor = themeColorByName.DefaultColor;
							text = ThemingColors.GetColorString(themeColorByName.DefaultColor, false);
						}
						else
						{
							text = string.Empty;
						}
						string text2 = text;
						elevatedWeb.AllProperties["ThemePrimary"] = text2;
						if (!elevatedWeb.IndexedPropertyKeys.Contains("ThemePrimary"))
						{
							elevatedWeb.IndexedPropertyKeys.Add("ThemePrimary");
						}
					}
					SPTheme.ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, true);
				}
			});
			return newThemedCssFolderUrl;
		}

		// Token: 0x060153CB RID: 86987 RVA: 0x0082BCB4 File Offset: 0x00829EB4
		private void GenerateThemedStyles(bool shareGenerated, SPWeb web, string themedStylesFolder, bool alreadyElevated)
		{
			if (!alreadyElevated)
			{
				ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
				{
					this.GenerateThemedStyles(shareGenerated, elevatedWeb, themedStylesFolder, true);
				});
			}
			SPFolder themedStylesFolder2 = ThmxTheme.GetThemedStylesFolder(shareGenerated, web, this.UniqueIdentifier, themedStylesFolder);
			if (ThemingUtils.UseClientSideThemingWithoutProcessingFiles(web))
			{
				this.SaveBackgroundImage(themedStylesFolder2);
			}
			else
			{
				ThemingProcessor themingProcessor = new ThemingProcessor(this, web, themedStylesFolder2);
				themingProcessor.Process(shareGenerated);
			}
			this.SaveCopy(themedStylesFolder2);
		}

		// Token: 0x060153CC RID: 86988 RVA: 0x0082BDC8 File Offset: 0x00829FC8
		public static bool EnsureThemedStylesForLocales(SPWeb web, HashSet<int> languages)
		{
			ULS.SendTraceTag(2110150U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ensuring themed styles for the following locales: {0}", new object[] { string.Join<int>(", ", languages) });
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.ThemedCssFolderUrl == null)
			{
				return false;
			}
			if (languages == null || languages.Count == 0)
			{
				throw new ArgumentNullException("languages");
			}
			foreach (int num in languages)
			{
				try
				{
					new CultureInfo(num);
				}
				catch (ArgumentOutOfRangeException)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidLocaleException", new object[] { num.ToString(CultureInfo.InvariantCulture) }));
				}
				catch (CultureNotFoundException)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidLocaleException", new object[] { num.ToString(CultureInfo.InvariantCulture) }));
				}
			}
			bool ret = false;
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				SPTheme sptheme = SPTheme.OpenAppliedTheme(elevatedWeb, elevatedSite, true);
				if (sptheme == null)
				{
					ret = false;
					return;
				}
				string themedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
				bool flag = ThmxTheme.IsThemeShared(elevatedWeb);
				SPFolder spfolder;
				if (flag)
				{
					spfolder = elevatedSite.RootWeb.GetFolder(themedCssFolderUrl);
				}
				else
				{
					spfolder = elevatedWeb.GetFolder(themedCssFolderUrl);
				}
				if (spfolder == null)
				{
					ret = false;
					return;
				}
				SPTheme.TrimAlreadyGeneratedLanguages(spfolder, languages);
				ThemingProcessor themingProcessor = new ThemingProcessor(sptheme, elevatedWeb, spfolder);
				themingProcessor.Process(languages);
				ret = true;
			});
			return ret;
		}

		// Token: 0x060153CD RID: 86989 RVA: 0x0082BF2C File Offset: 0x0082A12C
		private static void TrimAlreadyGeneratedLanguages(SPFolder outputFolder, HashSet<int> languages)
		{
			if (outputFolder == null)
			{
				throw new ArgumentNullException("outputFolder");
			}
			if (languages == null)
			{
				throw new ArgumentNullException("languages");
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int num in languages)
			{
				SPFile fileByUrlNoThrow = outputFolder.Files.GetFileByUrlNoThrow(SPUrlUtility.CombineUrl(outputFolder.ServerRelativeUrl, num + ".themedlcid"));
				if (fileByUrlNoThrow != null && fileByUrlNoThrow.Exists)
				{
					ULS.SendTraceTag(2110152U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing {0} from list of languages to generate themed styles for since themed files already exist for this language.", new object[] { num });
					hashSet.Add(num);
				}
			}
			foreach (int num2 in hashSet)
			{
				languages.Remove(num2);
			}
		}

		// Token: 0x060153CE RID: 86990 RVA: 0x0082C03C File Offset: 0x0082A23C
		private void SaveCopy(SPFolder folder)
		{
			if (folder == null)
			{
				throw new ArgumentNullException("folder");
			}
			if (!folder.Exists)
			{
				throw new FileNotFoundException();
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlWriter xmlWriter = null;
				try
				{
					xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
					{
						Indent = true,
						NewLineOnAttributes = true
					});
					xmlWriter.WriteStartElement("s", "theme", "http://schemas.microsoft.com/sharepoint/");
					xmlWriter.WriteAttributeString("xmlns", "s", null, "http://schemas.microsoft.com/sharepoint/");
					xmlWriter.WriteAttributeString("name", this.Name);
					this.m_colorPalette.SaveCopy(folder);
					xmlWriter.WriteAttributeString("colorPaletteUrl", "theme.spcolor");
					xmlWriter.WriteAttributeString("applySiteThemeToSuiteNavigation", (!this.m_applySiteThemeToSuiteNavigation) ? "False" : this.m_applySiteThemeToSuiteNavigation.ToString());
					if (this.m_fontScheme != null)
					{
						this.m_fontScheme.SaveCopy(folder);
						xmlWriter.WriteAttributeString("fontSchemeUrl", "theme.spfont");
					}
					if (null != this.m_backgroundImageUri && this.m_backgroundImageProcessed && this.m_backgroundImageOutputFileName != null)
					{
						xmlWriter.WriteAttributeString("backgroundImageUrl", this.m_backgroundImageOutputFileName.Replace("?ctag", string.Empty));
					}
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
				}
				finally
				{
					if (xmlWriter != null)
					{
						xmlWriter.Close();
					}
				}
				folder.Files.Add("theme.sptheme", memoryStream, true);
			}
		}

		// Token: 0x060153CF RID: 86991 RVA: 0x0082C1F4 File Offset: 0x0082A3F4
		internal static void ApplyGeneratedTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				SPTheme.ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, true);
			});
		}

		// Token: 0x060153D0 RID: 86992 RVA: 0x0082C227 File Offset: 0x0082A427
		private static void ApplyGeneratedTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl, bool alreadyElevated)
		{
			if (!alreadyElevated)
			{
				SPTheme.ApplyGeneratedTheme(web, newThemedCssFolderUrl, oldThemedCssFolderUrl);
			}
			web.ThemedCssFolderUrl = newThemedCssFolderUrl;
			SPTheme.OnPostApplyTheme(web, newThemedCssFolderUrl, oldThemedCssFolderUrl);
		}

		// Token: 0x060153D1 RID: 86993 RVA: 0x0082C244 File Offset: 0x0082A444
		public static void OnPostApplyTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl)
		{
			if (!SPKillSwitch.IsActivated(SPTheme.IndexWebSPThemePrimaryKillSwitch, "02/28/2018", "IndexWebSPThemePrimaryKillSwitch"))
			{
				web.ClientTag += 1;
				web.Update();
				web.ClearMasterCssUrlCache();
			}
			else
			{
				web.ClearMasterCssUrlCache();
				web.ClientTag += 1;
				web.Update();
			}
			if (!string.Equals(oldThemedCssFolderUrl, newThemedCssFolderUrl, StringComparison.OrdinalIgnoreCase) && !ThmxTheme.IsThemeShared(web))
			{
				ThmxTheme.DeleteThemeFiles(web, oldThemedCssFolderUrl);
			}
			web.ClearMasterCssCaches();
		}

		// Token: 0x060153D2 RID: 86994 RVA: 0x0082C2EC File Offset: 0x0082A4EC
		public static void EnforceThemedStylesForWeb(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.ThemedCssFolderUrl == null)
			{
				return;
			}
			bool isShared = ThmxTheme.IsThemeShared(web);
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				SPTheme sptheme = SPTheme.OpenAppliedTheme(elevatedWeb, elevatedSite, true);
				sptheme.ApplyTo(elevatedWeb, isShared);
			});
		}

		// Token: 0x060153D3 RID: 86995 RVA: 0x0082C334 File Offset: 0x0082A534
		public static SPTheme OpenAppliedTheme(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPTheme sptheme = null;
			try
			{
				sptheme = SPTheme.OpenAppliedTheme(web, web.Site, false);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(2110153U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenAppliedTheme failed because one or more files referenced by the SPTheme XML could not be found. Details: {0}", new object[] { ex.Message });
				return null;
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(2110154U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenAppliedTheme failed due to an error when opening the SPTheme file. Details: {0}", new object[] { ex2.Message });
				return null;
			}
			return sptheme;
		}

		// Token: 0x060153D4 RID: 86996 RVA: 0x0082C3E0 File Offset: 0x0082A5E0
		internal static SPTheme OpenAppliedTheme(SPWeb web, SPSite site, bool alreadyElevated)
		{
			return SPTheme.OpenThemeFromFolder(web, site, alreadyElevated, null);
		}

		// Token: 0x060153D5 RID: 86997 RVA: 0x0082C418 File Offset: 0x0082A618
		private static SPTheme OpenThemeFromFolder(SPWeb web, SPSite site, bool alreadyElevated, string cssFolderUrl = null)
		{
			if (!alreadyElevated)
			{
				SPTheme ret = null;
				ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
				{
					ret = SPTheme.OpenThemeFromFolder(elevatedWeb, elevatedSite, true, cssFolderUrl);
				});
				return ret;
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (string.IsNullOrEmpty(cssFolderUrl))
			{
				cssFolderUrl = web.ThemedCssFolderUrl;
			}
			if (cssFolderUrl == null)
			{
				return null;
			}
			bool flag = ThmxTheme.IsThemeShared(web, cssFolderUrl);
			string text = SPUrlUtility.CombineUrl(cssFolderUrl, "theme.sptheme");
			SPFile spfile;
			if (flag)
			{
				spfile = site.RootWeb.GetFile(text);
			}
			else
			{
				spfile = web.GetFile(text);
			}
			if (spfile == null || !spfile.Exists)
			{
				return null;
			}
			return SPTheme.OpenFromXml(spfile);
		}

		// Token: 0x060153D6 RID: 86998 RVA: 0x0082C4F4 File Offset: 0x0082A6F4
		internal static SPTheme OpenRequestTheme(SPWeb web, bool alreadyElevated)
		{
			SPTheme sptheme = null;
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ThemeOverride");
				sptheme = SPTheme.OpenThemeFromFolder(web, web.Site, alreadyElevated, value);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(5809224U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenRequestTheme failed because one or more files referenced by the SPTheme XML could not be found. Details: {0}", new object[] { ex.Message });
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(5809225U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenRequestTheme failed due to an error when opening the SPTheme file. Details: {0}", new object[] { ex2.Message });
			}
			return sptheme;
		}

		// Token: 0x060153D7 RID: 86999 RVA: 0x0082C5A0 File Offset: 0x0082A7A0
		internal void SaveBackgroundImage(SPFolder outputFolder)
		{
			if (outputFolder == null || this.m_backgroundImageUri == null)
			{
				return;
			}
			Stream stream = null;
			MemoryStream memoryStream = null;
			try
			{
				string text = this.m_backgroundImageUri.ToString();
				stream = ThemingUtils.OpenImage(text, outputFolder, ThemingFileType.BackgroundImage);
				if (stream != null)
				{
					bool flag = false;
					if (stream.Length > 153600L)
					{
						using (Image image = Image.FromStream(stream))
						{
							if (ImageFormat.Bmp.Guid == image.RawFormat.Guid || ImageFormat.Jpeg.Guid == image.RawFormat.Guid)
							{
								memoryStream = new MemoryStream();
								ImageInfo.ResizeCompressAndSaveImage(image, memoryStream, ImageFormat.Jpeg, 80, 50, 1024);
								flag = true;
							}
						}
						if (flag)
						{
							stream.Close();
							stream = memoryStream;
							memoryStream = null;
						}
					}
					string text2 = (flag ? "jpeg" : SPUtility.GetUrlLeafExtension(text));
					string text3 = Guid.NewGuid().ToString() + "bkimage." + text2;
					string text4 = SPUrlUtility.CombineUrl(outputFolder.ServerRelativeUrl, ThmxTheme.GetUniqueNameFromUrl(text3, null, true, true, new bool?(true)));
					SPFile spfile = outputFolder.ParentWeb.GetFile(text4);
					if (spfile != null && spfile.Exists)
					{
						spfile.SaveBinary(stream);
					}
					else
					{
						spfile = outputFolder.Files.Add(text4, stream);
					}
					if (spfile.DocumentLibrary != null && spfile.Item.ParentList.ForceCheckout)
					{
						spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
					}
					this.m_backgroundImageOutputFileName = SPHttpUtility.UrlPathEncode(spfile.Name, true, true) + "?ctag";
					this.m_backgroundImageProcessed = true;
				}
			}
			catch (SPException ex)
			{
				ULS.SendExceptionTag(1859614U, ULSCat.msoulscat_WSS_General, ex, "Could not save the background image to folder: {0}.", new object[] { outputFolder.Url });
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(1669336U, ULSCat.msoulscat_WSS_General, ex2, "Could not save the background image to folder: {0}. Unexpected error.", new object[] { outputFolder.Url });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidImageExceptionMessage", new object[0]), ex2);
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
			}
		}

		// Token: 0x0400DC84 RID: 56452
		private const string ThemePrimary = "ThemePrimary";

		// Token: 0x0400DC85 RID: 56453
		private const string OutputFilename = "theme.sptheme";

		// Token: 0x0400DC86 RID: 56454
		private string m_name;

		// Token: 0x0400DC87 RID: 56455
		private SPColor m_colorPalette;

		// Token: 0x0400DC88 RID: 56456
		private SPFont m_fontScheme;

		// Token: 0x0400DC89 RID: 56457
		private Uri m_backgroundImageUri;

		// Token: 0x0400DC8A RID: 56458
		private string m_uniqueIdentifier;

		// Token: 0x0400DC8B RID: 56459
		private bool m_backgroundImageProcessed;

		// Token: 0x0400DC8C RID: 56460
		private string m_backgroundImageOutputFileName;

		// Token: 0x0400DC8D RID: 56461
		private bool m_isDefault;

		// Token: 0x0400DC8E RID: 56462
		private bool m_applySiteThemeToSuiteNavigation;

		// Token: 0x0400DC8F RID: 56463
		private static SPVolatileCache<int, SPVolatileCache<uint, List<ImageRules>>> s_ImageRulesCache = new SPVolatileCache<int, SPVolatileCache<uint, List<ImageRules>>>();

		// Token: 0x0400DC90 RID: 56464
		private static SPVolatileCache<uint, IDictionary<string, string>> s_LocalizedColorNames = new SPVolatileCache<uint, IDictionary<string, string>>();

		// Token: 0x0400DC91 RID: 56465
		private static readonly string[] s_ColorKeys = new string[]
		{
			"Aqua", "Black", "Blue", "BlueGray", "BrightGreen", "Brown", "Coral", "DarkBlue", "DarkGreen", "DarkPurple",
			"DarkRed", "DarkTeal", "DarkYellow", "Gold", "Gray25", "Gray50", "Gray80", "Green", "IceBlue", "Indigo",
			"Lavender", "LightBlue", "LightGreen", "LightOrange", "LightTurquoise", "LightYellow", "Lime", "OliveGreen", "Orange", "PaleBlue",
			"Periwinkle", "Pink", "Plum", "Purple", "Red", "Rose", "SkyBlue", "Tan", "Teal", "Turquoise",
			"White", "Yellow"
		};

		// Token: 0x0400DC92 RID: 56466
		private static readonly Guid IndexWebSPThemePrimaryKillSwitch = new Guid("911A3D1C-7213-4C2F-982E-E8FC069C08ED");

		// Token: 0x020021C4 RID: 8644
		private class SameRecolorImageAttributeComparer : EqualityComparer<ThemingAnnotations.RecolorImageAttribute>
		{
			// Token: 0x060153D9 RID: 87001 RVA: 0x0082C9E3 File Offset: 0x0082ABE3
			public override bool Equals(ThemingAnnotations.RecolorImageAttribute lhs, ThemingAnnotations.RecolorImageAttribute rhs)
			{
				return lhs.hashOverride == rhs.hashOverride && lhs.themeColor == rhs.themeColor && lhs.includeRectangle == rhs.includeRectangle;
			}

			// Token: 0x060153DA RID: 87002 RVA: 0x0082CA21 File Offset: 0x0082AC21
			public override int GetHashCode(ThemingAnnotations.RecolorImageAttribute ria)
			{
				return (ria.hashOverride + ria.themeColor).GetHashCode();
			}
		}

		// Token: 0x020021C5 RID: 8645
		internal class JavaScriptRectangleConverter : JavaScriptConverter
		{
			// Token: 0x17006505 RID: 25861
			// (get) Token: 0x060153DC RID: 87004 RVA: 0x0082CA44 File Offset: 0x0082AC44
			public override IEnumerable<Type> SupportedTypes
			{
				get
				{
					return new Type[] { typeof(Rectangle) };
				}
			}

			// Token: 0x060153DD RID: 87005 RVA: 0x0082CA68 File Offset: 0x0082AC68
			public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
			{
				Rectangle rectangle = ((obj == null) ? new Rectangle(0, 0, 0, 0) : ((Rectangle)obj));
				Dictionary<string, object> dictionary = new Dictionary<string, object>(4);
				dictionary["x"] = rectangle.X;
				dictionary["y"] = rectangle.Y;
				dictionary["width"] = rectangle.Width;
				dictionary["height"] = rectangle.Height;
				return dictionary;
			}

			// Token: 0x060153DE RID: 87006 RVA: 0x0082CAF0 File Offset: 0x0082ACF0
			public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
			{
				object obj = null;
				if (type == typeof(Rectangle))
				{
					obj = new Rectangle((int)dictionary["x"], (int)dictionary["y"], (int)dictionary["width"], (int)dictionary["height"]);
				}
				return obj;
			}
		}

		// Token: 0x020021C6 RID: 8646
		internal class ThemeColorConverter : JavaScriptConverter
		{
			// Token: 0x17006506 RID: 25862
			// (get) Token: 0x060153E0 RID: 87008 RVA: 0x0082CB68 File Offset: 0x0082AD68
			public override IEnumerable<Type> SupportedTypes
			{
				get
				{
					return new Type[] { typeof(ThemeColor) };
				}
			}

			// Token: 0x060153E1 RID: 87009 RVA: 0x0082CB8C File Offset: 0x0082AD8C
			public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>(1);
				object obj2 = null;
				if (obj != null && obj is ThemeColor)
				{
					ThemeColor themeColor = obj as ThemeColor;
					obj2 = themeColor.DefaultColor;
				}
				dictionary["DefaultColor"] = obj2;
				return dictionary;
			}

			// Token: 0x060153E2 RID: 87010 RVA: 0x0082CBD0 File Offset: 0x0082ADD0
			public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
			{
				object obj = null;
				if (type == typeof(ThemeColor))
				{
					obj = new ThemeColor(Color.FromArgb((int)dictionary["A"], (int)dictionary["R"], (int)dictionary["G"], (int)dictionary["B"]));
				}
				return obj;
			}
		}

		// Token: 0x020021C7 RID: 8647
		internal class RecolorImageAttributeConverter : JavaScriptConverter
		{
			// Token: 0x17006507 RID: 25863
			// (get) Token: 0x060153E4 RID: 87012 RVA: 0x0082CC48 File Offset: 0x0082AE48
			public override IEnumerable<Type> SupportedTypes
			{
				get
				{
					return new Type[] { typeof(ThemingAnnotations.RecolorImageAttribute) };
				}
			}

			// Token: 0x060153E5 RID: 87013 RVA: 0x0082CC6C File Offset: 0x0082AE6C
			public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>(10);
				ThemingAnnotations.RecolorImageAttribute recolorImageAttribute = ((obj == null) ? new ThemingAnnotations.RecolorImageAttribute() : ((ThemingAnnotations.RecolorImageAttribute)obj));
				if (!string.IsNullOrEmpty(recolorImageAttribute.lightThemeColor))
				{
					dictionary["lightThemeColor"] = recolorImageAttribute.lightThemeColor;
				}
				if (!string.IsNullOrEmpty(recolorImageAttribute.lightColor))
				{
					dictionary["lightColor"] = recolorImageAttribute.lightColor;
				}
				if (!string.IsNullOrEmpty(recolorImageAttribute.darkThemeColor))
				{
					dictionary["darkThemeColor"] = recolorImageAttribute.darkThemeColor;
				}
				if (!string.IsNullOrEmpty(recolorImageAttribute.darkColor))
				{
					dictionary["darkColor"] = recolorImageAttribute.darkColor;
				}
				dictionary["themeColor"] = recolorImageAttribute.themeColor;
				dictionary["method"] = recolorImageAttribute.method;
				if (recolorImageAttribute.detach)
				{
					dictionary["detach"] = recolorImageAttribute.detach;
				}
				dictionary["hashOverride"] = recolorImageAttribute.hashOverride;
				if (!recolorImageAttribute.includeRectangle.IsEmpty)
				{
					dictionary["includeRectangle"] = recolorImageAttribute.includeRectangle;
				}
				if (!recolorImageAttribute.excludeRectangle.IsEmpty)
				{
					dictionary["excludeRectangle"] = recolorImageAttribute.excludeRectangle;
				}
				return dictionary;
			}

			// Token: 0x060153E6 RID: 87014 RVA: 0x0082CDA4 File Offset: 0x0082AFA4
			public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
			{
				ThemingAnnotations.RecolorImageAttribute recolorImageAttribute = new ThemingAnnotations.RecolorImageAttribute();
				if (type == typeof(ThemingAnnotations.RecolorImageAttribute))
				{
					recolorImageAttribute.lightThemeColor = dictionary["lightThemeColor"] as string;
					recolorImageAttribute.lightColor = dictionary["lightColor"] as string;
					recolorImageAttribute.darkThemeColor = dictionary["darkThemeColor"] as string;
					recolorImageAttribute.darkColor = dictionary["darkColor"] as string;
					recolorImageAttribute.themeColor = dictionary["themeColor"] as string;
					recolorImageAttribute.method = dictionary["method"] as string;
					recolorImageAttribute.detach = dictionary.ContainsKey("detach") && (bool)dictionary["detach"];
					recolorImageAttribute.hashOverride = dictionary["hashOverride"] as string;
					if (dictionary.ContainsKey("includeRectangle"))
					{
						recolorImageAttribute.includeRectangle = (Rectangle)dictionary["includeRectangle"];
					}
					if (dictionary.ContainsKey("excludeRectangle"))
					{
						recolorImageAttribute.excludeRectangle = (Rectangle)dictionary["excludeRectangle"];
					}
				}
				return recolorImageAttribute;
			}
		}
	}
}
